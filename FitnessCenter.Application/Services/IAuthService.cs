using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FitnessCenter.Core.Entities;
using FitnessCenter.Infrastructure.Repositories;

namespace FitnessCenter.Application.Services
{
    /// <summary>
    /// Interface for authentication services including token refresh and password reset.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Generate a new access token and refresh token for a user.
        /// </summary>
        Task<(string AccessToken, string RefreshToken, DateTime ExpiryDate)> GenerateTokensAsync(IdentityUser user);

        /// <summary>
        /// Validate and exchange a refresh token for a new access token and refresh token.
        /// </summary>
        Task<(string AccessToken, string RefreshToken, DateTime ExpiryDate)?> RefreshTokenAsync(string refreshToken);

        /// <summary>
        /// Revoke a refresh token (typically on logout).
        /// </summary>
        Task<bool> RevokeTokenAsync(string refreshToken);

        /// <summary>
        /// Generate a password reset token for a user.
        /// </summary>
        Task<string> GeneratePasswordResetTokenAsync(IdentityUser user);

        /// <summary>
        /// Reset a user's password using the reset token.
        /// </summary>
        Task<bool> ResetPasswordAsync(string userId, string token, string newPassword);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IUnitOfWork _uow;

        public AuthService(UserManager<IdentityUser> userManager, IConfiguration configuration, IUnitOfWork uow)
        {
            _userManager = userManager;
            _configuration = configuration;
            _uow = uow;
        }

        /// <summary>
        /// Generate JWT access token and refresh token.
        /// Access token: 60 minutes (or configured value)
        /// Refresh token: 7 days, stored in database
        /// </summary>
        public async Task<(string AccessToken, string RefreshToken, DateTime ExpiryDate)> GenerateTokensAsync(IdentityUser user)
        {
            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            // Create JWT claims
            var baseClaims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                baseClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Create access token (short-lived: 60 min default)
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expireMinutes = int.Parse(_configuration["Jwt:ExpireMinutes"] ?? "60");
            var expiryDate = DateTime.UtcNow.AddMinutes(expireMinutes);

            var accessToken = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: baseClaims,
                expires: expiryDate,
                signingCredentials: creds
            );

            var handler = new JwtSecurityTokenHandler();
            var accessTokenString = handler.WriteToken(accessToken);

            // Generate refresh token (long-lived: 7 days)
            var refreshTokenString = GenerateRandomToken();
            var refreshTokenExpiryDate = DateTime.UtcNow.AddDays(7);

            // Store refresh token in database
            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenString,
                ExpiryDate = refreshTokenExpiryDate,
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false,
                IssuedFromIp = "localhost" // In production, capture actual IP from HttpContext
            };

            var refreshTokenRepo = _uow.Repository<RefreshToken>();
            await refreshTokenRepo.AddAsync(refreshTokenEntity);
            await _uow.SaveChangesAsync();

            return (accessTokenString, refreshTokenString, expiryDate);
        }

        /// <summary>
        /// Validate refresh token and issue new tokens if valid.
        /// </summary>
        public async Task<(string AccessToken, string RefreshToken, DateTime ExpiryDate)?> RefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            var refreshTokenRepo = _uow.Repository<RefreshToken>();
            var allTokens = await refreshTokenRepo.GetAllAsync();

            // Find the refresh token
            RefreshToken? tokenEntity = null;
            foreach (var t in allTokens)
            {
                if (t.Token == refreshToken)
                {
                    tokenEntity = t;
                    break;
                }
            }

            if (tokenEntity == null)
                return null;

            // Check if token is expired or revoked
            if (tokenEntity.IsRevoked || tokenEntity.ExpiryDate < DateTime.UtcNow)
                return null;

            // Get the user
            var user = await _userManager.FindByIdAsync(tokenEntity.UserId);
            if (user == null)
                return null;

            // Revoke old token
            tokenEntity.IsRevoked = true;
            tokenEntity.RevokedAt = DateTime.UtcNow;
            refreshTokenRepo.Update(tokenEntity);
            await _uow.SaveChangesAsync();

            // Generate new tokens
            return await GenerateTokensAsync(user);
        }

        /// <summary>
        /// Revoke a refresh token (for logout).
        /// </summary>
        public async Task<bool> RevokeTokenAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return false;

            var refreshTokenRepo = _uow.Repository<RefreshToken>();
            var allTokens = await refreshTokenRepo.GetAllAsync();

            RefreshToken? tokenEntity = null;
            foreach (var t in allTokens)
            {
                if (t.Token == refreshToken)
                {
                    tokenEntity = t;
                    break;
                }
            }

            if (tokenEntity == null)
                return false;

            tokenEntity.IsRevoked = true;
            tokenEntity.RevokedAt = DateTime.UtcNow;
            refreshTokenRepo.Update(tokenEntity);
            await _uow.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Generate a password reset token (uses ASP.NET Core Identity's built-in token generator).
        /// </summary>
        public async Task<string> GeneratePasswordResetTokenAsync(IdentityUser user)
        {
            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        /// <summary>
        /// Reset password using token (URL-safe).
        /// </summary>
        public async Task<bool> ResetPasswordAsync(string userId, string token, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            // Reset password using Identity's built-in validator
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            return result.Succeeded;
        }

        /// <summary>
        /// Generate a cryptographically secure random refresh token.
        /// </summary>
        private static string GenerateRandomToken()
        {
            var randomNumber = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
    }
}
