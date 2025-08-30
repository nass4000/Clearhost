using Xunit;
using Moq;
using WordpressHostingService.Core.Interfaces;
using WordpressHostingService.Api.Services;

namespace WordpressHostingService.Core.Tests.Services
{
    public class WordpressServiceTests
    {
        private readonly Mock<IContainerService> _containerServiceMock;
        private readonly Mock<IDatabaseService> _databaseServiceMock;
        private readonly WordpressService _wordpressService;

        public WordpressServiceTests()
        {
            _containerServiceMock = new Mock<IContainerService>();
            _databaseServiceMock = new Mock<IDatabaseService>();
            _wordpressService = new WordpressService(_containerServiceMock.Object, _databaseServiceMock.Object);
        }

        [Fact]
        public void CreateWordpressInstance_ShouldCallContainerService()
        {
            // Arrange
            var instanceId = "test-instance";
            var domain = "test.com";

            // Act
            _wordpressService.CreateWordpressInstance(instanceId, domain);

            // Assert
            _containerServiceMock.Verify(cs => cs.CreateContainer(instanceId, domain), Times.Once);
        }

        [Fact]
        public void DeleteWordpressInstance_ShouldCallContainerService()
        {
            // Arrange
            var instanceId = "test-instance";

            // Act
            _wordpressService.DeleteWordpressInstance(instanceId);

            // Assert
            _containerServiceMock.Verify(cs => cs.DeleteContainer(instanceId), Times.Once);
        }

        // Additional tests for other methods in WordpressService can be added here
    }
}