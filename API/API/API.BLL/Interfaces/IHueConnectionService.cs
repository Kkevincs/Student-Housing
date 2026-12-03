using API.API.BLL.DTOs;
using API.API.DAL.Models;

namespace API.API.BLL.Interfaces
{
    public interface IHueConnectionService
    {
        public Task<HueConnection?> GetForStudentAsync(int studentId);
    }
}
