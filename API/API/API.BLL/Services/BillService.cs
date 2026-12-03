using API.API.BLL.DTOs;
using API.API.BLL.Interfaces;
using API.API.DAL.Interfaces;
using API.API.DAL.Models;
using API.API.DAL.Repositories;
using API.Repository.Interfaces;
using API.Repository.Models;
using AutoMapper;

namespace API.API.BLL.Services
{
    public class BillService : IBillService
    {
        private readonly BillRepository _repo;
        private readonly IMapper _mapper;

        public BillService(BillRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task Create(CreateBillDto bill)
        {
            Bill createable = _mapper.Map<Bill>(bill);
            await _repo.Create(createable);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }

        public async Task<List<Bill>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Bill> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task Update(GetBillDto bill)
        {
            Bill updateable = _mapper.Map<Bill>(bill);
            await _repo.Update(updateable);
        }
    }

}
