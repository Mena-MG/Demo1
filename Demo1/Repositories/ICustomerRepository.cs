
using Demo1.Models;


namespace Demo1.Repositories
{
    public interface ICustomerRepository : IBaseRepository<Customer>
    {
        
        Task<IEnumerable<Customer>> GetAllCustomersWithDetailsAsync();
    }
}
