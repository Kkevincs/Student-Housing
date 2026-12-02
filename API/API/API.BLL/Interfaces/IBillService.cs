using API.API.BLL.DTOs;
using API.API.DAL.Models;
using API.Repository.Models;

namespace API.API.BLL.Interfaces
{
    public interface IBillService
    {
        public Task Create(CreateBillDto bill);
        public Task Update(GetBillDto bill);
        public Task Delete(int id);
        public Task<Bill> GetById(int id);
        public Task<List<Bill>> GetAll();
    }
}
