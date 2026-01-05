using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Car_Api.Interface;
using Car_Api.Models;
using Car_Api.DTOs;

namespace Car_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly ICars _repo;

        public CarsController(ICars repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCars()
        {
            try
            {
                var car = await _repo.GetAllAsync();
                return Ok(car);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Cars))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] UpdateCarInformation carInfo)
        {
            if (carInfo == null)
                return BadRequest("Invalid car information provided.");

            try
            {
                var createdCar = await _repo.CreateCarAsync(carInfo);

                if (createdCar == null)
                    return BadRequest("Unable to create car. The car might already exist.");

                // ✅ Explicitly specify the controller name  
                return CreatedAtRoute(
                    routeName: null,
                    routeValues: new { controller = "Cars", id = createdCar.Id },
                    value: createdCar
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id:int}")] // Added route constraint to avoid ambiguity  
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var car = await _repo.GetByIdAsync(id);
            if (car == null)
                return NotFound();

            return Ok(car);
        }

        [HttpGet("make/{make}")] // Changed route to include "make/" prefix to resolve conflict  
        public async Task<IActionResult> GetByMakeAsync(string make)
        {
            var cars = await _repo.GetByMakeAsync(make);
            if (cars == null || !cars.Any())
                return NotFound();
            return Ok(cars);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var result = await _repo.DeleteAsync(id);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
