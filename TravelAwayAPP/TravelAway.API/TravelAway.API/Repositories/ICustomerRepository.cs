using System.Threading.Tasks;
using TravelAway.API.Models;

namespace TravelAway.API.Repositories
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
    }
}