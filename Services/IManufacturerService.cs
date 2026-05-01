using CarParkWebApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarParkWebApp.Services
{
    public interface IManufacturerService
    {
        Task<IEnumerable<Manufacturer>> GetAllManufacturersAsync();
        Task<Manufacturer?> GetManufacturerByIdAsync(int id);
    }
}
