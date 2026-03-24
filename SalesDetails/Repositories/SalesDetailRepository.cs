using Microsoft.EntityFrameworkCore;
using SalesDetails.Data;
using SalesDetails.Models;
using SalesDetails.Repositories.Interfaces;

namespace SalesDetails.Repositories
{
    public class SalesDetailRepository : ISalesDetailsRepositorycs
    {
        private readonly AppDbContext _context;

        public SalesDetailRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<SalesDetail>> GetAll()
        {
            return await _context.SalesDetail.ToListAsync();
        }

        public async Task<SalesDetail> GetById(int id)
        {
            return await _context.SalesDetail.FindAsync(id);
        }

        public async Task Add(SalesDetail entity)
        {
            await _context.SalesDetail.AddAsync(entity);
        }

        public Task Update(SalesDetail entity)
        {
            _context.SalesDetail.Update(entity);
            return Task.CompletedTask;
        }

        public Task Delete(SalesDetail entity)
        {
            _context.SalesDetail.Remove(entity);
            return Task.CompletedTask;
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}