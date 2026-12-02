using API.API.DAL.Interfaces;
using API.API.DAL.Models;
using API.Repository;
using API.Repository.Interfaces;
using API.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace API.API.DAL.Repositories
{
    public class BillRepository : IBill
    {
        private readonly HousingDbContext _housingDbContext;

        public BillRepository(HousingDbContext housingDbContext)
        {
            _housingDbContext = housingDbContext;
        }

        public async Task Create(Bill bill)
        {
            _housingDbContext.Bills.Add(bill);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            Bill removable = await _housingDbContext.Bills.FindAsync(id);
            _housingDbContext.Remove(removable);
            await _housingDbContext.SaveChangesAsync();
        }

        public async Task<List<Bill>> GetAll()
        {
            return await _housingDbContext.Bills.ToListAsync();
        }

        public async Task<Bill> GetById(int id)
        {
            return await _housingDbContext.Bills.FindAsync(id);
        }

        public async Task Update(Bill bill)
        {
            _housingDbContext.Bills.Update(bill);
            await _housingDbContext.SaveChangesAsync();
        }
    }
}
