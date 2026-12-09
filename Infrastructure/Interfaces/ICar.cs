namespace Infrastructure.Interfaces;
using Domain.Models;
public interface ICar
{
    public Task<List<Car>> GetAllCarsAsync();
    public Task<Car> GetCarByIdAsync(int id);
    public Task AddCarAsync(Car car);
    public Task UpdateCarAsync(Car car);
    public Task DeleteCarAsync(int id);
}
