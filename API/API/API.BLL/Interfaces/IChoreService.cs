using API.API.BLL.DTOs;
using API.Repository.Models;

namespace API.API.BLL.Interfaces
{
    public interface IChoreService
    {
        public Task<bool> Create(CreateChoreDto chore);
        public Task<bool> Update(GetChoreDto chore);
        public Task<bool> Delete(int id);
        public Task<Chore> GetById(int id);
        public Task<List<Chore>> GetAll();
        public Task<List<Chore>> GetByHouseId(int houseId);
    }
}
