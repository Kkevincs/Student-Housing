using API.API.BLL.DTOs;
using API.API.BLL.Interfaces;
using API.API.DAL.Repositories;
using API.Repository.Interfaces;
using API.Repository.Models;
using AutoMapper;

namespace API.API.BLL.Services
{
    public class ChoreService : IChoreService
    {
        private readonly ChoreRepository _repo;
        private readonly IMapper _mapper;
        private readonly ChoreScheduleService _schedule;

        public ChoreService(ChoreRepository repo, IMapper mapper, ChoreScheduleService schedule)
        {
            _repo = repo;
            _mapper = mapper;
            _schedule = schedule;
        }

        // Creates the chore and plans it in. Returns false when the planning failed (the chore still exists).
        public async Task<bool> Create(CreateChoreDto chore)
        {
            Chore createable = _mapper.Map<Chore>(chore);
            createable.CreatedAt = DateTime.Now;
            await _repo.Create(createable);
            return await _schedule.TrySchedule(createable.HouseId);
        }

        public async Task<bool> Delete(int id)
        {
            Chore deletable = await _repo.GetById(id);
            await _repo.Delete(id);
            return await _schedule.TrySchedule(deletable.HouseId);
        }

        public async Task<List<Chore>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<List<Chore>> GetByHouseId(int houseId)
        {
            return await _repo.GetByHouseId(houseId);
        }

        public async Task<Chore> GetById(int id)
        {
           return await _repo.GetById(id);
        }

        // Only the editable fields change; the creator, house and created date stay as they were
        public async Task<bool> Update(GetChoreDto chore)
        {
            Chore updateable = await _repo.GetById(chore.Id);
            updateable.Name = chore.Name;
            updateable.Description = chore.Description;
            updateable.TimesPerWeek = chore.TimesPerWeek;
            updateable.EveryWeeks = chore.EveryWeeks;
            updateable.Point = chore.Point;
            await _repo.Update(updateable);
            return await _schedule.TrySchedule(updateable.HouseId);
        }
    }
}
