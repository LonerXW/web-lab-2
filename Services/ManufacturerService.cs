using CarParkWebApp.Models;
using CarParkWebApp.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarParkWebApp.Services
{
    public class ManufacturerService : IManufacturerService
    {
        private readonly IManufacturerRepository _manufacturerRepository;

        public ManufacturerService(IManufacturerRepository manufacturerRepository)
        {
            _manufacturerRepository = manufacturerRepository;
        }

        public async Task<IEnumerable<Manufacturer>> GetAllManufacturersAsync()
        {
            return await _manufacturerRepository.GetAllAsync();
        }

        public async Task<Manufacturer?> GetManufacturerByIdAsync(int id)
        {
            return await _manufacturerRepository.GetByIdAsync(id);
        }
    }
}
