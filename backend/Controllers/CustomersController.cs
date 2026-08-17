using Microsoft.AspNetCore.Mvc;

using TaxEase.Models;
using TaxEase.Services;

namespace TaxEase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomersController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult GetCustomers([FromQuery] string? search)
        {
            try
            {
                var customers = _customerService.GetCustomers(search);
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching customers.", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetCustomerById(int id)
        {
            try
            {
                var customer = _customerService.GetCustomerById(id);
                if (customer == null)
                {
                    return NotFound(new { message = $"Customer with ID {id} not found." });
                }
                return Ok(customer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching customer details.", error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult CreateCustomer([FromBody] Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                int newId = _customerService.AddCustomer(customer);
                customer.CustomerId = newId;
                return CreatedAtAction(nameof(GetCustomerById), new { id = newId }, customer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating customer.", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCustomer(int id, [FromBody] Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return BadRequest(new { message = "Customer ID in route does not match body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                bool updated = _customerService.UpdateCustomer(customer);
                if (!updated)
                {
                    return NotFound(new { message = $"Customer with ID {id} not found." });
                }
                return Ok(new { message = "Customer updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating customer.", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            try
            {
                bool deleted = _customerService.DeleteCustomer(id);
                if (!deleted)
                {
                    return NotFound(new { message = $"Customer with ID {id} not found." });
                }
                return Ok(new { message = "Customer deleted successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
