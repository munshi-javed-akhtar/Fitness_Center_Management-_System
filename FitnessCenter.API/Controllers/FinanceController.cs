using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using FitnessCenter.Application.Services;
using FitnessCenter.Core.Entities;
using System.Text;

namespace FitnessCenter.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "SuperAdmin,Manager")]
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _financeService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
        }

        /// <summary>
        /// Get monthly financial summary for a given year.
        /// GET /api/finance/monthly/2024
        /// </summary>
        [HttpGet("monthly/{year}")]
        public async Task<IEnumerable<FinanceSummary>> GetMonthly(int year)
        {
            return await _financeService.GetMonthlySummaryAsync(year);
        }

        /// <summary>
        /// Export monthly financial summary to CSV format.
        /// GET /api/finance/export/csv?year=2024
        /// </summary>
        [HttpGet("export/csv")]
        public async Task<IActionResult> ExportToCSV(int year = 2024)
        {
            try
            {
                var summaries = await _financeService.GetMonthlySummaryAsync(year);
                
                var csv = new StringBuilder();
                csv.AppendLine("Month,Revenue,Expenses,Profit,ProfitMargin%");

                foreach (var summary in summaries)
                {
                    var margin = summary.Revenue > 0 ? ((summary.Profit / summary.Revenue) * 100).ToString("F2") : "0.00";
                    csv.AppendLine($"{summary.Month},{summary.Revenue:F2},{summary.Expenses:F2},{summary.Profit:F2},{margin}");
                }

                var fileBytes = Encoding.UTF8.GetBytes(csv.ToString());
                return File(fileBytes, "text/csv", $"finance-report-{year}.csv");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Export monthly financial summary to JSON format.
        /// GET /api/finance/export/json?year=2024
        /// </summary>
        [HttpGet("export/json")]
        public async Task<IActionResult> ExportToJSON(int year = 2024)
        {
            try
            {
                var summaries = await _financeService.GetMonthlySummaryAsync(year);
                
                var data = new
                {
                    year,
                    generatedAt = DateTime.UtcNow,
                    summary = summaries,
                    totals = new
                    {
                        totalRevenue = summaries.Sum(s => s.Revenue),
                        totalExpenses = summaries.Sum(s => s.Expenses),
                        totalProfit = summaries.Sum(s => s.Profit)
                    }
                };

                var json = System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                var fileBytes = Encoding.UTF8.GetBytes(json);
                return File(fileBytes, "application/json", $"finance-report-{year}.json");
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Get KPI (Key Performance Indicator) summary.
        /// Includes: Total Revenue YTD, Total Expenses YTD, Active Memberships count, Average Member Value
        /// GET /api/finance/kpis?year=2024
        /// </summary>
        [HttpGet("kpis")]
        public async Task<IActionResult> GetKPIs(int year = 2024)
        {
            try
            {
                var summaries = await _financeService.GetMonthlySummaryAsync(year);
                
                var totalRevenue = summaries.Sum(s => s.Revenue);
                var totalExpenses = summaries.Sum(s => s.Expenses);
                var totalProfit = summaries.Sum(s => s.Profit);
                var profitMargin = totalRevenue > 0 ? ((totalProfit / totalRevenue) * 100) : 0;

                var kpis = new
                {
                    year,
                    yearToDate = new
                    {
                        totalRevenue = totalRevenue,
                        totalExpenses = totalExpenses,
                        totalProfit = totalProfit,
                        profitMarginPercent = Math.Round(profitMargin, 2)
                    },
                    monthlyAverages = new
                    {
                        averageMonthlyRevenue = totalRevenue / 12,
                        averageMonthlyExpenses = totalExpenses / 12,
                        averageMonthlyProfit = totalProfit / 12
                    },
                    trend = CalculateTrend(summaries)
                };

                return Ok(kpis);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        private object CalculateTrend(IEnumerable<FinanceSummary> summaries)
        {
            var sortedSummaries = summaries.OrderBy(s => s.Month).ToList();
            
            if (sortedSummaries.Count < 2)
                return new { status = "insufficient_data" };

            var firstHalf = sortedSummaries.Take(6).Sum(s => s.Revenue) / 6;
            var secondHalf = sortedSummaries.Skip(6).Take(6).Sum(s => s.Revenue) / 6;
            var trendPercent = firstHalf > 0 ? ((secondHalf - firstHalf) / firstHalf) * 100 : 0;

            return new
            {
                revenueFirstHalf = firstHalf,
                revenueSecondHalf = secondHalf,
                trendPercent = Math.Round(trendPercent, 2),
                direction = trendPercent > 0 ? "up" : trendPercent < 0 ? "down" : "flat"
            };
        }
    }
}
