using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace WEB.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarControllers : ControllerBase
{
    private readonly CarRepository c = new CarRepository();

    [HttpGet]
    public async Task<IActionResult> GetAllCars()
    {
        var cars = await c.GetAllCarsAsync();
        return Ok(cars);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCarById(int id)
    {
        var car = await c.GetCarByIdAsync(id);
        return Ok(car);
    }

    [HttpPost]
    public async Task<IActionResult> AddCar(Car car)
    {
        await c.AddCarAsync(car);
        return CreatedAtAction(nameof(GetCarById), new { id = car.Id }, car);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCar(int id, Car car)
    {
        if (id != car.Id)
        {
            return BadRequest();
}

        await c.UpdateCarAsync(car);
        return Ok(car);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCar(int id)
    {
        await c.DeleteCarAsync(id);
        return NoContent();
    }

    
}
