using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Threading.Tasks;
using System.Security.Claims;
using FitnessCenter.Application.Services;
using Microsoft.AspNetCore.Authorization;

namespace FitnessCenter.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;

        public TokenController(UserManager<IdentityUser> userManager, IConfiguration configuration, IAuthService authService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _userManager.FindByNameAsync(req.Username);
            if (user == null) return Unauthorized(new { error = "Invalid username or password" });
            
            var ok = await _userManager.CheckPasswordAsync(user, req.Password);
            if (!ok) return Unauthorized(new { error = "Invalid username or password" });

            // Use AuthService to generate tokens
            var (accessToken, refreshToken, expiryDate) = await _authService.GenerateTokensAsync(user);

            // Set refresh token in HTTP-only cookie (optional, for browser-based clients)
            Response.Cookies.Append("refreshToken", refreshToken, new Microsoft.AspNetCore.Http.CookieOptions
            {
                HttpOnly = true,
                Secure = !_configuration.GetValue<bool>("Development"),
                SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict,
                Expires = expiryDate.AddDays(7)
            });

            return Ok(new { 
                accessToken = accessToken, 
                refreshToken = refreshToken,
                expiresIn = (int)(expiryDate - DateTime.UtcNow).TotalSeconds,
                tokenType = "Bearer"
            });
        }

        /// <summary>
        /// Refresh the access token using a valid refresh token.
        /// POST /api/token/refresh
        /// </summary>
        [AllowAnonymous]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.RefreshToken))
            {
                // Try to read from cookie if not provided in body
                if (!Request.Cookies.TryGetValue("refreshToken", out var cookieToken))
                    return BadRequest(new { error = "Refresh token required" });
                req.RefreshToken = cookieToken;
            }

            var result = await _authService.RefreshTokenAsync(req.RefreshToken);
            if (result == null)
                return Unauthorized(new { error = "Invalid or expired refresh token" });

            var (accessToken, refreshToken, expiryDate) = result.Value;

            // Update HTTP-only cookie
            Response.Cookies.Append("refreshToken", refreshToken, new Microsoft.AspNetCore.Http.CookieOptions
            {
                HttpOnly = true,
                Secure = !_configuration.GetValue<bool>("Development"),
                SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict,
                Expires = expiryDate.AddDays(7)
            });

            return Ok(new { 
                accessToken = accessToken, 
                refreshToken = refreshToken,
                expiresIn = (int)(expiryDate - DateTime.UtcNow).TotalSeconds,
                tokenType = "Bearer"
            });
        }

        /// <summary>
        /// Logout by revoking the refresh token.
        /// POST /api/token/logout
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.RefreshToken))
            {
                // Try to read from cookie
                if (!Request.Cookies.TryGetValue("refreshToken", out var cookieToken))
                    return BadRequest(new { error = "Refresh token required" });
                req.RefreshToken = cookieToken;
            }

            await _authService.RevokeTokenAsync(req.RefreshToken);

            // Clear cookie
            Response.Cookies.Delete("refreshToken");

            return Ok(new { message = "Logged out successfully" });
        }

        /// <summary>
        /// Request a password reset token. In production, send this via email.
        /// POST /api/token/forgot-password
        /// </summary>
        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email))
                return BadRequest(new { error = "Email is required" });

            var user = await _userManager.FindByEmailAsync(req.Email);
            if (user == null)
                return Ok(new { message = "If an account exists with this email, a password reset link has been sent" });

            var token = await _authService.GeneratePasswordResetTokenAsync(user);

            // TODO: In production, send this token via email
            // var resetUrl = $"{_configuration["AppUrl"]}/reset-password?userId={user.Id}&token={Uri.EscapeDataString(token)}";
            // await _emailService.SendPasswordResetEmailAsync(user.Email, resetUrl);

            // For development, return the token (remove in production!)
            if (_configuration.GetValue<bool>("Development"))
            {
                return Ok(new { 
                    message = "Password reset token generated", 
                    userId = user.Id,
                    token = token,
                    devOnly = true
                });
            }

            return Ok(new { message = "If an account exists with this email, a password reset link has been sent" });
        }

        /// <summary>
        /// Reset password using the token sent via email.
        /// POST /api/token/reset-password
        /// </summary>
        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.UserId) || string.IsNullOrWhiteSpace(req.Token) || string.IsNullOrWhiteSpace(req.NewPassword))
                return BadRequest(new { error = "UserId, Token, and NewPassword are required" });

            var success = await _authService.ResetPasswordAsync(req.UserId, req.Token, req.NewPassword);
            if (!success)
                return BadRequest(new { error = "Password reset failed. Token may be expired or invalid." });

            return Ok(new { message = "Password reset successfully" });
        }

        /// <summary>
        /// Change password for authenticated user.
        /// POST /api/token/change-password
        /// </summary>
        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, req.CurrentPassword, req.NewPassword);
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            return Ok(new { message = "Password changed successfully" });
        }

        public class LoginRequest
        {
            public string Username { get; set; } = null!;
            public string Password { get; set; } = null!;
        }

        public class RefreshTokenRequest
        {
            public string RefreshToken { get; set; } = null!;
        }

        public class LogoutRequest
        {
            public string RefreshToken { get; set; } = null!;
        }

        public class ForgotPasswordRequest
        {
            public string Email { get; set; } = null!;
        }

        public class ResetPasswordRequest
        {
            public string UserId { get; set; } = null!;
            public string Token { get; set; } = null!;
            public string NewPassword { get; set; } = null!;
        }

        public class ChangePasswordRequest
        {
            public string CurrentPassword { get; set; } = null!;
            public string NewPassword { get; set; } = null!;
        }
    }
}
