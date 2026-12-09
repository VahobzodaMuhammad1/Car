using Npgsql;
using Dapper;
using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Data;
namespace Infrastructure.Repositories;

public class CarRepository : ICar
{
    public async Task AddCarAsync(Car car)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "insert into cars (brand, model, year) values (@brand, @model, @year)";
       await connection.ExecuteAsync(sql, car);
    }

    public async Task DeleteCarAsync(int id)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "delete from cars where id = @id";
        await connection.ExecuteAsync(sql, new { id });
    }

    public async Task<List<Car>> GetAllCarsAsync()
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "select * from cars";
        return (await connection.QueryAsync<Car>(sql)).ToList();
    }

    public async Task<Car> GetCarByIdAsync(int id)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "select * from cars where id = @id";
        return (await connection.QuerySingleAsync<Car>(sql, new { id }));
    }

    public async Task UpdateCarAsync(Car car)
    {
        using var connection = Database.connection();
        connection.Open();
        var sql = "update cars set brand = @brand, model = @model, year = @year where id = @id";
        await connection.ExecuteAsync(sql, car);
    }
    

}
