using AutoMapper;
using Car_Api.DataContext;
using Car_Api.DTOs;
using Car_Api.Interface;
using Car_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Car_Api.Repository
{
    public class CarServices : ICars
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        public CarServices(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<Cars>> GetAllAsync()
        {
            return await _context.Cars.
                   AsNoTracking()
                   .OrderBy(c => c.Id)
                   .ThenBy(c => c.Make)
                   .ToListAsync();
        }

        public async Task<Cars?> GetByIdAsync(int id)
        {
            var car = await _context.Cars
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            return car == null ? null : _mapper.Map<Cars>(car);
        }


        public async Task<IEnumerable<CarInformation?>> GetByMakeAsync(string make)
        {
            var car = await _context.Cars
                .AsNoTracking()
                .Where(c => c.Make == make)
                .OrderBy(c => c.Make)
                .ToListAsync();

            return car.Any() ? _mapper.Map<IEnumerable<CarInformation?>>(car) : Enumerable.Empty<CarInformation?>();
        }

        public async Task<IEnumerable<CarInformation?>> GetByModelAsync(string model)
        {
            var car = await _context.Cars
                .AsNoTracking()
                .Where(c => c.Model == model)
                .OrderBy(c => c.Model)
                .ToListAsync();

            return car.Any() ? _mapper.Map<IEnumerable<CarInformation?>>(car) : Enumerable.Empty<CarInformation?>();
        }
        public async Task<Cars?> CreateCarAsync(UpdateCarInformation carInfo)
        {
            if (carInfo == null)
                throw new ArgumentNullException(nameof(carInfo));

            try
            {
                // Optional: Prevent duplicate IDs if your business logic requires it
                bool exists = await _context.Cars.AnyAsync(x => x.Id == carInfo.Id);
                if (exists)
                {
                    // You might return null or throw a custom exception
                    return null;
                }

                // Map the input DTO to your entity
                var newCar = _mapper.Map<Cars>(carInfo);

                // Add the new entity
                await _context.Cars.AddAsync(newCar);
                await _context.SaveChangesAsync();

                return newCar;
            }
            catch (Exception ex)
            {
                // Log or handle the exception properly
                Console.WriteLine($"Error creating car: {ex.Message}");
                throw; // Rethrow so upper layers can handle it
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateCarInformation carInfo)
        {
            var existingCar = await _context.Cars.FindAsync(id);
            if (existingCar == null)
            {
                return false;
            }
            _mapper.Map(carInfo, existingCar);
            _context.Cars.Update(existingCar);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var existingCar = await _context.Cars.FindAsync(id);
            if (existingCar == null)
            {
                return false;
            }
            _context.Cars.Remove(existingCar);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
