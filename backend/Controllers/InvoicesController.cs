using Microsoft.AspNetCore.Mvc;

using TaxEase.Models;
using TaxEase.Services;

namespace TaxEase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly InvoiceService _invoiceService;

        public InvoicesController(InvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpGet]
        public IActionResult GetInvoices(
            [FromQuery] string? search, 
            [FromQuery] string? status, 
            [FromQuery] DateTime? fromDate, 
            [FromQuery] DateTime? toDate)
        {
            try
            {
                var invoices = _invoiceService.GetInvoices(search, status, fromDate, toDate);
                return Ok(invoices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching invoices.", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetInvoiceById(int id)
        {
            try
            {
                var invoice = _invoiceService.GetInvoiceById(id);
                if (invoice == null)
                {
                    return NotFound(new { message = $"Invoice with ID {id} not found." });
                }
                return Ok(invoice);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching invoice details.", error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult CreateInvoice([FromBody] CreateInvoiceDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                int newInvoiceId = _invoiceService.CreateInvoice(dto);
                var createdInvoice = _invoiceService.GetInvoiceById(newInvoiceId);
                return CreatedAtAction(nameof(GetInvoiceById), new { id = newInvoiceId }, createdInvoice);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating invoice.", error = ex.Message });
            }
        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] StatusUpdateDto dto)
        {
            try
            {
                bool updated = _invoiceService.UpdatePaymentStatus(id, dto.PaymentStatus);
                if (!updated)
                {
                    return NotFound(new { message = $"Invoice with ID {id} not found." });
                }
                return Ok(new { message = "Payment status updated successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating status.", error = ex.Message });
            }
        }
    }

    public class StatusUpdateDto
    {
        public string PaymentStatus { get; set; } = string.Empty;
    }
}
