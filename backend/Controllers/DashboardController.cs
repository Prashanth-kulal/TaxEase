using Microsoft.AspNetCore.Mvc;

using TaxEase.Services;

namespace TaxEase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly ReportService _reportService;

        public DashboardController(ReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("summary")]
        public IActionResult GetSummary()
        {
            try
            {
                var summary = _reportService.GetDashboardSummary();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching dashboard summary.", error = ex.Message });
            }
        }
    }
}
