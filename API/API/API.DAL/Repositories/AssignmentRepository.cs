using API.Repository;
using API.Repository.Interfaces;
using API.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace API.API.DAL.Repositories
{
    public class AssignmentRepository : IAssignment
    {
        private readonly HousingDbContext _housingDbContext;

        public AssignmentRepository(HousingDbContext housingDbContext)
        {
            _housingDbContext = housingDbContext;
        }

        public async Task Create(Assignment assignment)
        {
            _housingDbContext.Assignments.Add(assignment);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            Assignment removable = await _housingDbContext.Assignments.FindAsync(id);
            _housingDbContext.Remove(removable);
            await _housingDbContext.SaveChangesAsync();
        }
        public async Task Update(Assignment assignment) {
        
            _housingDbContext.Assignments.Update(assignment);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task<List<Assignment>> GetAll()
        {
            return await _housingDbContext.Assignments.ToListAsync();
        }

        // All assignments of the chores of one house, with the chore and the student filled in
        public async Task<List<Assignment>> GetByHouseId(int houseId)
        {
            return await _housingDbContext.Assignments
                .Include(a => a.ChoreNav)
                .Include(a => a.StudentNav)
                .Where(a => a.ChoreNav.HouseId == houseId)
                .ToListAsync();
        }

        // Same, but only the days from "from" up to (not including) "to"
        public async Task<List<Assignment>> GetByHouseId(int houseId, DateTime from, DateTime to)
        {
            return await _housingDbContext.Assignments
                .Include(a => a.ChoreNav)
                .Include(a => a.StudentNav)
                .Where(a => a.ChoreNav.HouseId == houseId && a.Date >= from && a.Date < to)
                .ToListAsync();
        }

        // Saves a new schedule in one go: adds the new assignments, removes the old ones.
        // Changes to assignments loaded with GetByHouseId are saved as well.
        public async Task SaveSchedule(List<Assignment> added, List<Assignment> removed)
        {
            _housingDbContext.Assignments.AddRange(added);
            _housingDbContext.Assignments.RemoveRange(removed);
            await _housingDbContext.SaveChangesAsync();
        }

        // One assignment with its chore (for the house and the points)
        public async Task<Assignment?> GetWithChore(int id)
        {
            return await _housingDbContext.Assignments
                .Include(a => a.ChoreNav)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Assignment> GetById(int id)
        {
            return await _housingDbContext.Assignments
                .FindAsync(id);
        }
    }
}
