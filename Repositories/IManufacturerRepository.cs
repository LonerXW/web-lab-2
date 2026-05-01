using CarParkWebApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarParkWebApp.Repositories
{
    public interface IManufacturerRepository
    {
        Task<IEnumerable<Manufacturer>> GetAllAsync();
        Task<Manufacturer?> GetByIdAsync(int id);
    }
}
