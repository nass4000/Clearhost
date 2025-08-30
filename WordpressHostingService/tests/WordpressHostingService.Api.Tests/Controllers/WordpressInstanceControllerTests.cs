using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace WordpressHostingService.Api.Tests.Controllers
{
    public class WordpressInstanceControllerTests
    {
        private readonly Mock<IWordpressService> _mockWordpressService;
        private readonly Mock<ILogger<WordpressInstanceController>> _mockLogger;
        private readonly WordpressInstanceController _controller;

        public WordpressInstanceControllerTests()
        {
            _mockWordpressService = new Mock<IWordpressService>();
            _mockLogger = new Mock<ILogger<WordpressInstanceController>>();
            _controller = new WordpressInstanceController(_mockWordpressService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task CreateWordpressInstance_ReturnsCreatedResult()
        {
            // Arrange
            var instanceModel = new WordpressInstance { Domain = "example.com" };
            _mockWordpressService.Setup(service => service.CreateInstanceAsync(instanceModel))
                .ReturnsAsync(instanceModel);

            // Act
            var result = await _controller.CreateWordpressInstance(instanceModel);

            // Assert
            var createdResult = Assert.IsType<CreatedResult>(result);
            Assert.Equal(instanceModel, createdResult.Value);
        }

        [Fact]
        public async Task DeleteWordpressInstance_ReturnsNoContentResult()
        {
            // Arrange
            var instanceId = "123";
            _mockWordpressService.Setup(service => service.DeleteInstanceAsync(instanceId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteWordpressInstance(instanceId);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task GetWordpressInstance_ReturnsOkResult()
        {
            // Arrange
            var instanceId = "123";
            var instance = new WordpressInstance { InstanceId = instanceId, Domain = "example.com" };
            _mockWordpressService.Setup(service => service.GetInstanceAsync(instanceId))
                .ReturnsAsync(instance);

            // Act
            var result = await _controller.GetWordpressInstance(instanceId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(instance, okResult.Value);
        }
    }
}