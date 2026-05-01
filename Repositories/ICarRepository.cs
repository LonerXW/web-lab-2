using CarParkWebApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarParkWebApp.Repositories
{
    public interface ICarRepository
    {
        Task<IEnumerable<Car>> GetAllAsync();
        Task<Car?> GetByIdAsync(int id);
        Task AddAsync(Car car);
        Task UpdateAsync(Car car);
        Task DeleteAsync(int id);
    }
}
