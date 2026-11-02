using OnlineBankingSystem.Models;

namespace OnlineBankingSystem.Repositories
{
    public interface ICustomerRepository
    {
        // Get all customers
        Task<List<Customer>> GetAll();

        // Get customer by ID
        Task<Customer?> GetById(int id);

        // Create customer
        Task<Customer> Create(Customer customer);

        // Update customer
        Task<Customer?> Update(Customer customer);

        // Delete customer
        Task<bool> Delete(int id);
    }
}