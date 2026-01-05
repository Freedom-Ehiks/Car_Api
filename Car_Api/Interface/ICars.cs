using Car_Api.DTOs;
using Car_Api.Models;

namespace Car_Api.Interface
{
    public interface ICars
    {
        public Task<IEnumerable<Cars>> GetAllAsync();
        public Task<Cars?> GetByIdAsync(int id);
        public Task<IEnumerable<CarInformation?>> GetByMakeAsync(string make);
        public Task<IEnumerable<CarInformation?>> GetByModelAsync(string model);
        public Task<Cars?> CreateCarAsync(UpdateCarInformation carInfo);
        public Task<bool>UpdateAsync(int id, UpdateCarInformation carInfo);
        public Task<bool> DeleteAsync(int id);
    }
}
