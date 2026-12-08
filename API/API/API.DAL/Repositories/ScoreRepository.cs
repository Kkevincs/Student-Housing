using API;
using API.Repository;
using API.Repository.Interfaces;
using API.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace API.API.DAL.Repositories
{
    public class ScoreRepository : IScore
    {
        private readonly HousingDbContext _housingDbContext;

        public ScoreRepository(HousingDbContext housingDbContext)
        {
            _housingDbContext = housingDbContext;
        }

        public async Task Create(Score Score)
        {
            _housingDbContext.Scores.Add(Score);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            Score deleteable = await _housingDbContext.Scores.FindAsync(id);
            _housingDbContext.Scores.Remove(deleteable);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task<List<Score>> GetAll()
        {
            return await _housingDbContext.Scores.ToListAsync();
        }

        // The student's score, or null when they have none yet
        public async Task<Score?> GetByStudentId(int studentId)
        {
            return await _housingDbContext.Scores.FirstOrDefaultAsync(s => s.StudentId == studentId);
        }

        public async Task<Score> GetById(int id)
        {
            return await _housingDbContext.Scores.FindAsync(id);
        }

        public async Task Update(Score score)
        {

            _housingDbContext.Scores.Update(score);
            await _housingDbContext.SaveChangesAsync();
        }
    }
}
