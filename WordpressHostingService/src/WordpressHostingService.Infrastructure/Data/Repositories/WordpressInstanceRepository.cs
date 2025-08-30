using System.Collections.Generic;
using System.Threading.Tasks;
using WordpressHostingService.Core.Entities;
using WordpressHostingService.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WordpressHostingService.Infrastructure.Data.Repositories
{
    public class WordpressInstanceRepository : IWordpressInstanceRepository
    {
        private readonly AppDbContext _context;

        public WordpressInstanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<WordpressInstance> GetByIdAsync(int id)
        {
            return await _context.WordpressInstances.FindAsync(id);
        }

        public async Task<IEnumerable<WordpressInstance>> GetAllAsync()
        {
            return await _context.WordpressInstances.ToListAsync();
        }

        public async Task AddAsync(WordpressInstance instance)
        {
            await _context.WordpressInstances.AddAsync(instance);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(WordpressInstance instance)
        {
            _context.WordpressInstances.Update(instance);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var instance = await GetByIdAsync(id);
            if (instance != null)
            {
                _context.WordpressInstances.Remove(instance);
                await _context.SaveChangesAsync();
            }
        }
    }
}