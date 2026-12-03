using API.API.BLL.DTOs;
using API.API.DAL.Models;

namespace API.API.BLL.Interfaces
{
    public interface ITemperatureService
    {
        public Task<List<GetTemperatureDto>> GetTemperaturesAsync(HueConnection connection);
    }
}
