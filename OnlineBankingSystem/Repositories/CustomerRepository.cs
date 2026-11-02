using Microsoft.EntityFrameworkCore;
using OnlineBankingSystem.Data;
using OnlineBankingSystem.Models;

namespace OnlineBankingSystem.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly BankingDbContext _context;

        public CustomerRepository(BankingDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // GET ALL
        // ==========================================
        public async Task<List<Customer>> GetAll()
        {
            return await _context.Customers.ToListAsync();
        }

        // ==========================================
        // GET BY ID
        // ==========================================
        public async Task<Customer?> GetById(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        // ==========================================
        // CREATE
        // ==========================================
        public async Task<Customer> Create(Customer customer)
        {
            _context.Customers.Add(customer);

            await _context.SaveChangesAsync();

            return customer;
        }

        // ==========================================
        // UPDATE
        // ==========================================
        public async Task<Customer?> Update(Customer customer)
        {
            var existingCustomer =
                await _context.Customers.FindAsync(customer.Id);

            if (existingCustomer == null)
            {
                return null;
            }

            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;
            existingCustomer.Phone = customer.Phone;
            existingCustomer.Address = customer.Address;

            await _context.SaveChangesAsync();

            return existingCustomer;
        }

        // ==========================================
        // DELETE
        // ==========================================
        public async Task<bool> Delete(int id)
        {
            var customer =
                await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return false;
            }

            _context.Customers.Remove(customer);

            await _context.SaveChangesAsync();

            return true;
        }

    }
}