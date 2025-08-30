using Microsoft.VisualStudio.TestTools.UnitTesting;
using WordpressHostingService.Infrastructure.Data.Repositories;
using System.Threading.Tasks;

namespace WordpressHostingService.Infrastructure.Tests.Repositories
{
    [TestClass]
    public class WordpressInstanceRepositoryTests
    {
        private WordpressInstanceRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            // Initialize the repository with necessary dependencies
            _repository = new WordpressInstanceRepository(/* dependencies */);
        }

        [TestMethod]
        public async Task AddWordpressInstance_ShouldAddInstance()
        {
            // Arrange
            var instance = new WordpressInstance
            {
                // Set properties for the WordpressInstance
            };

            // Act
            await _repository.AddAsync(instance);

            // Assert
            var result = await _repository.GetByIdAsync(instance.InstanceId);
            Assert.IsNotNull(result);
            // Additional assertions
        }

        [TestMethod]
        public async Task GetWordpressInstance_ShouldReturnInstance()
        {
            // Arrange
            var instanceId = /* existing instance ID */;

            // Act
            var result = await _repository.GetByIdAsync(instanceId);

            // Assert
            Assert.IsNotNull(result);
            // Additional assertions
        }

        [TestMethod]
        public async Task DeleteWordpressInstance_ShouldRemoveInstance()
        {
            // Arrange
            var instanceId = /* existing instance ID */;

            // Act
            await _repository.DeleteAsync(instanceId);

            // Assert
            var result = await _repository.GetByIdAsync(instanceId);
            Assert.IsNull(result);
        }
    }
}