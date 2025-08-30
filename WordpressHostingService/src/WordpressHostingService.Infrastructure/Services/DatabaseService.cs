using System.Threading.Tasks;
using WordpressHostingService.Core.Interfaces;
using WordpressHostingService.Core.Entities;

namespace WordpressHostingService.Infrastructure.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly AppDbContext _context;

        public DatabaseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<WordpressInstance> GetWordpressInstanceByIdAsync(int instanceId)
        {
            return await _context.WordpressInstances.FindAsync(instanceId);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task AddWordpressInstanceAsync(WordpressInstance instance)
        {
            await _context.WordpressInstances.AddAsync(instance);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateWordpressInstanceAsync(WordpressInstance instance)
        {
            _context.WordpressInstances.Update(instance);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await GetUserByIdAsync(userId);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteWordpressInstanceAsync(int instanceId)
        {
            var instance = await GetWordpressInstanceByIdAsync(instanceId);
            if (instance != null)
            {
                _context.WordpressInstances.Remove(instance);
                await _context.SaveChangesAsync();
            }
        }
    }
}