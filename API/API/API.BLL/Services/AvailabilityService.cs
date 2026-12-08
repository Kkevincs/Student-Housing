using API.API.BLL.DTOs;
using API.API.DAL.Repositories;
using API.Repository.Models;
using AutoMapper;

namespace API.API.BLL.Services
{
    public class AvailabilityService
    {
        private readonly AvailabilityRepository _repo;
        private readonly IMapper _mapper;
        private readonly ChoreScheduleService _schedule;

        public AvailabilityService(AvailabilityRepository repo, IMapper mapper, ChoreScheduleService schedule)
        {
            _repo = repo;
            _mapper = mapper;
            _schedule = schedule;
        }

        // The student's days for the planning period (today + 30 days)
        public async Task<List<AvailabilityDto>> GetForStudent(int studentId)
        {
            DateTime from = DateTime.Today;
            List<Availability> days = await _repo.GetForStudents(new List<int> { studentId }, from, from.AddDays(ChoreScheduleService.Days));
            return _mapper.Map<List<AvailabilityDto>>(days.OrderBy(d => d.Date));
        }

        // Replaces the student's days in the planning period, then re-plans the house's chores.
        // Returns whether the re-planning worked.
        public async Task<bool> SaveForStudent(int studentId, List<AvailabilityDto> days)
        {
            DateTime from = DateTime.Today;
            DateTime to = from.AddDays(ChoreScheduleService.Days);

            List<Availability> saved = days
                .Where(d => d.Date.Date >= from && d.Date.Date < to)
                .GroupBy(d => d.Date.Date)
                .Select(g => new Availability { StudentId = studentId, Date = g.Key, Type = g.Last().Type })
                .ToList();
            await _repo.Replace(studentId, from, to, saved);

            return await _schedule.TrySchedule(await _schedule.HouseOf(studentId));
        }
    }
}
