using API.API.DAL.Models;
using API.Repository.Models;

namespace API.API.DAL.Interfaces
{
    public interface IBill
    {
        public Task Create(Bill bill);
        public Task Update(Bill bill);
        public Task Delete(int id);
        public Task<List<Bill>> GetAll();
        public Task<Bill> GetById(int id);
    }
}
