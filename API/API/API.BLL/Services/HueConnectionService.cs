using API.API.BLL.DTOs;
using API.API.DAL.Models;
using API.API.DAL.Repositories;
using API.API.BLL.Interfaces;
using API.Repository.Models;

namespace API.API.BLL.Services
{
    public class HueConnectionService : IHueConnectionService
    {
        private readonly HueConnectionRepository _hueConnectionRepository;
        private readonly RoomRepository _roomRepository;

        public HueConnectionService(HueConnectionRepository hueConnectionRepository, RoomRepository roomRepository)
        {
            _hueConnectionRepository = hueConnectionRepository;
            _roomRepository = roomRepository;
        }
        public async Task<HueConnection?> GetForStudentAsync(int studentId)
        {
            var houseId = await _roomRepository.GetHouseIdAsync(studentId);
            return await _hueConnectionRepository.GetConnectionHouseIdAsync(houseId);
        }

    }
}
