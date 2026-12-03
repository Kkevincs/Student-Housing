using API.API.BLL.DTOs;
using API.API.BLL.Interfaces;
using API.API.DAL.Models;
using API.API.DAL.Repositories;
using API.Repository.Interfaces;
using API.Repository.Models;
using AutoMapper;

namespace API.API.BLL.Services
{
    public class TrashService : ITrashService
    {
        private readonly TrashRepository _repo;
        private readonly IMapper _mapper;

        public TrashService(TrashRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task Create(CreateTrashDto trash)
        {
            Trash createable = _mapper.Map<Trash>(trash);
            await _repo.Create(createable);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }

        public async Task<List<Trash>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Trash> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task Update(GetTrashDto trash)
        {
            Trash updateable = _mapper.Map<Trash>(trash);
            await _repo.Update(updateable);
        }
    }
}
