using Microsoft.EntityFrameworkCore;
using SalesDetails.Data;
using SalesDetails.Models;
using SalesDetails.Repositories.Interfaces;
using static SalesDetails.Repositories.SalesHeaderRespository;

namespace SalesDetails.Repositories
{
    public class SalesHeaderRespository:ISalesHeaderRepsository
    {

        private readonly AppDbContext _context;

        public SalesHeaderRespository(AppDbContext context)
        {
            _context = context;
        }

        

             public async Task<List<SalesHeader>> GetAll()
            {
                return await _context.SalesHeaders
                    .Include(x => x.SalesDetails)
                    .ToListAsync();
            }

            public async Task<SalesHeader> GetById(int id)
            {
                return await _context.SalesHeaders
                    .Include(x => x.SalesDetails)
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task Add(SalesHeader entity)
            {
                await _context.SalesHeaders.AddAsync(entity);
            }

            public Task Update(SalesHeader entity)
            {
                _context.SalesHeaders.Update(entity);
                return Task.CompletedTask;
            }

            public Task Delete(SalesHeader entity)
            {
                _context.SalesHeaders.Remove(entity);
                return Task.CompletedTask;
            }

            public async Task Save()
            {
                await _context.SaveChangesAsync();
            }
        }
}
