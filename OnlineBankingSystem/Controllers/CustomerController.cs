using Microsoft.AspNetCore.Mvc;
using OnlineBankingSystem.DTOs;
using OnlineBankingSystem.Services;
using Microsoft.AspNetCore.Authorization;

namespace OnlineBankingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }


        // =========================
        // GET ALL CUSTOMERS
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers =
                await _customerService.GetCustomers();

            return Ok(customers);
        }


        // =========================
        // GET CUSTOMER BY ID
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer =
                await _customerService.GetCustomerById(id);

            return Ok(customer);
        }


        // =========================
        // CREATE CUSTOMER
        // =========================
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(
            CreateCustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer =
                await _customerService.CreateCustomer(dto);

            return CreatedAtAction(
                nameof(GetCustomerById),
                new { id = customer.Id },
                customer
            );
        }


        // =========================
        // UPDATE CUSTOMER
        // =========================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(
            int id,
            UpdateCustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var customer =
                await _customerService.UpdateCustomer(id, dto);

            return Ok(customer);
        }


        // =========================
        // DELETE CUSTOMER
        // =========================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            await _customerService.DeleteCustomer(id);

            return NoContent();
        }
    }
}