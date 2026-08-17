using Microsoft.AspNetCore.Mvc;

using TaxEase.Services;

namespace TaxEase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("sales")]
        public IActionResult GetSalesReport([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            try
            {
                var report = _reportService.GetSalesReport(fromDate, toDate);
                return Ok(report);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while generating sales report.", error = ex.Message });
            }
        }
    }
}
