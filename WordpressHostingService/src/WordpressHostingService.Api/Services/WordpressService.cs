using System.Threading.Tasks;
using WordpressHostingService.Core.Interfaces;
using WordpressHostingService.Core.Entities;

namespace WordpressHostingService.Api.Services
{
    public class WordpressService : IWordpressService
    {
        private readonly IContainerService _containerService;
        private readonly IDatabaseService _databaseService;

        public WordpressService(IContainerService containerService, IDatabaseService databaseService)
        {
            _containerService = containerService;
            _databaseService = databaseService;
        }

        public async Task<WordpressInstance> CreateInstanceAsync(WordpressInstance instance)
        {
            // Logic to create a Wordpress instance
            await _containerService.CreateContainerAsync(instance);
            await _databaseService.SetupDatabaseAsync(instance);
            return instance;
        }

        public async Task<bool> DeleteInstanceAsync(string instanceId)
        {
            // Logic to delete a Wordpress instance
            await _containerService.RemoveContainerAsync(instanceId);
            return await _databaseService.RemoveDatabaseAsync(instanceId);
        }

        public async Task<WordpressInstance> GetInstanceStatusAsync(string instanceId)
        {
            // Logic to get the status of a Wordpress instance
            return await _databaseService.GetInstanceAsync(instanceId);
        }
    }
}