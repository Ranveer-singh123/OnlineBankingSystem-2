using OnlineBankingSystem.DTOs;
using OnlineBankingSystem.Exceptions;
using OnlineBankingSystem.Models;
using OnlineBankingSystem.Repositories;

namespace OnlineBankingSystem.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        // =========================
        // GET ALL CUSTOMERS
        // =========================
        public async Task<List<CustomerDto>> GetCustomers()
        {
            var customers = await _repository.GetAll();

            var response = customers.Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address
            }).ToList();

            return response;
        }


        // =========================
        // GET CUSTOMER BY ID
        // =========================
        public async Task<CustomerDto> GetCustomerById(int id)
        {
            var customer = await _repository.GetById(id);

            if (customer == null)
            {
                throw new NotFoundException("Customer not found");
            }

            var response = new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address
            };

            return response;
        }


        // =========================
        // CREATE CUSTOMER
        // =========================
        public async Task<CustomerDto> CreateCustomer(
            CreateCustomerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new BadRequestException("Customer name is required");
            }
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new BadRequestException("Customer email is required");
            }

            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };

            var createdCustomer = await _repository.Create(customer);

            var response = new CustomerDto
            {
                Id = createdCustomer.Id,
                Name = createdCustomer.Name,
                Email = createdCustomer.Email,
                Phone = createdCustomer.Phone,
                Address = createdCustomer.Address
            };

            return response;
        }


        // =========================
        // UPDATE CUSTOMER
        // =========================
        public async Task<CustomerDto> UpdateCustomer(
            int id, UpdateCustomerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new BadRequestException(
                    "Customer name is required"
                );
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new BadRequestException(
                    "Customer email is required"
                );
            }

            var customer = new Customer
            {
                Id = id,
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };

            var updatedCustomer =
                await _repository.Update(customer);

            if (updatedCustomer == null)
            {
                throw new NotFoundException("Customer not found");
            }

            var response = new CustomerDto
            {
                Id = updatedCustomer.Id,
                Name = updatedCustomer.Name,
                Email = updatedCustomer.Email,
                Phone = updatedCustomer.Phone,
                Address = updatedCustomer.Address
            };

            return response;
        }


        // =========================
        // DELETE CUSTOMER
        // =========================
        public async Task DeleteCustomer(int id)
        {
            var deleted =
                await _repository.Delete(id);

            if (!deleted)
            {
                throw new NotFoundException("Customer not found");
            }
        }
    }
}