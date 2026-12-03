using API.API.DAL.Interfaces;
using API.API.DAL.Models;
using API.Repository;
using API.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace API.API.DAL.Repositories
{
    public class TrashRepository : ITrash
    {
        private readonly HousingDbContext _housingDbContext;

        public TrashRepository(HousingDbContext housingDbContext)
        {
            _housingDbContext = housingDbContext;
        }

        public async Task Create(Trash trash)
        {
            _housingDbContext.Trash.Add(trash);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            Trash deleteable = await _housingDbContext.Trash.FindAsync(id);
            _housingDbContext.Trash.Remove(deleteable);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task<List<Trash>> GetAll()
        {
            return await _housingDbContext.Trash.ToListAsync();
        }

        public async Task<Trash> GetById(int id)
        {
            return await _housingDbContext.Trash.FindAsync(id);
        }

        public async Task Update(Trash trash)
        {
            _housingDbContext.Trash.Update(trash);
            await _housingDbContext.SaveChangesAsync();
        }
    }
}
