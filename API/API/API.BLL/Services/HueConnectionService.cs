using API.API.BLL.DTOs;
using API.API.DAL.Models;
using API.API.DAL.Repositories;
using API.API.BLL.Interfaces;

namespace API.API.BLL.Services
{
    public class HueConnectionService : IHueConnectionService
    {
        private readonly HueConnectionRepository _hueConnectionRepository;
        private readonly RoomRepository _roomRepository;
        private readonly HueAuthClient _hueAuthClient;


        public HueConnectionService(HueConnectionRepository hueConnectionRepository, RoomRepository roomRepository, HueAuthClient hueAuthClient)
        {
            _hueConnectionRepository = hueConnectionRepository;
            _roomRepository = roomRepository;
            _hueAuthClient = hueAuthClient;
        }
        public async Task<HueConnection?> GetForStudentAsync(int studentId)
        {
            var houseId = await _roomRepository.GetHouseIdAsync(studentId);
            var connection = await _hueConnectionRepository.GetConnectionHouseIdAsync(houseId);

            if (connection != null && connection.ExpiresAt < DateTime.Now.AddMinutes(60))
            {
                var newToken = await _hueAuthClient.RefreshTokenAsync(connection.RefreshToken);
                if (newToken != null)
                {
                    connection.AccessToken = newToken.AccessToken;
                    connection.RefreshToken = newToken.RefreshToken;
                    connection.ExpiresAt = DateTime.Now.AddSeconds(newToken.ExpiresIn);
                    await _hueConnectionRepository.SaveConnectionAsync(connection);
                }
            }
            return connection;
        }
    }
}
