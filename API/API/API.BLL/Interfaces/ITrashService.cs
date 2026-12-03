using API.API.BLL.DTOs;
using API.API.DAL.Models;
using API.Repository.Models;

namespace API.API.BLL.Interfaces
{
    public interface ITrashService
    {
        public Task Create(CreateTrashDto trash);
        public Task Update(GetTrashDto trash);
        public Task Delete(int id);
        public Task<Trash> GetById(int id);
        public Task<List<Trash>> GetAll();
    }
}
