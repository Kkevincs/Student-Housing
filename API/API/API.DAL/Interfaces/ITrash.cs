using API.API.DAL.Models;
using API.Repository.Models;

namespace API.API.DAL.Interfaces
{
    public interface ITrash
    {
        public Task Create(Trash trash);
        public Task Update(Trash trash);
        public Task Delete(int id);
        public Task<List<Trash>> GetAll();
        public Task<Trash> GetById(int id);
    }
}
