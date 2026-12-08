using API.Repository;
using API.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace API.API.DAL.Repositories
{
    public class AvailabilityRepository
    {
        private readonly HousingDbContext _housingDbContext;

        public AvailabilityRepository(HousingDbContext housingDbContext)
        {
            _housingDbContext = housingDbContext;
        }

        // The days from "from" up to (not including) "to" for these students
        public async Task<List<Availability>> GetForStudents(List<int> studentIds, DateTime from, DateTime to)
        {
            return await _housingDbContext.Availabilities
                .Where(a => studentIds.Contains(a.StudentId) && a.Date >= from && a.Date < to)
                .ToListAsync();
        }

        // Replaces the student's days between "from" and "to" with the given ones
        public async Task Replace(int studentId, DateTime from, DateTime to, List<Availability> days)
        {
            List<Availability> old = await _housingDbContext.Availabilities
                .Where(a => a.StudentId == studentId && a.Date >= from && a.Date < to)
                .ToListAsync();
            _housingDbContext.Availabilities.RemoveRange(old);
            _housingDbContext.Availabilities.AddRange(days);
            await _housingDbContext.SaveChangesAsync();
        }
    }
}
