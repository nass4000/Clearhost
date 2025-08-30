using System.Threading.Tasks;
using WordpressHostingService.Core.Interfaces;

namespace WordpressHostingService.Infrastructure.Services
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

        public async Task CreateWordpressInstance(string domain, string hostingPlanId)
        {
            // Logic to create a Wordpress instance
            await _containerService.CreateContainer(domain);
            await _databaseService.SetupDatabase(domain);
        }

        public async Task DeleteWordpressInstance(string domain)
        {
            // Logic to delete a Wordpress instance
            await _containerService.RemoveContainer(domain);
            await _databaseService.RemoveDatabase(domain);
        }

        public async Task<string> GetWordpressInstanceStatus(string domain)
        {
            // Logic to get the status of a Wordpress instance
            return await _containerService.GetContainerStatus(domain);
        }
    }
}