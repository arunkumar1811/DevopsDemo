using DevOpsDemoAPI.Controllers;
using Microsoft.Extensions.Logging;
using Moq;

namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void Get_ShouldReturnForecasts()
        {
            // Arrange
            var mockLogger = new Mock<ILogger<WeatherForecastController>>();
            var controller = new WeatherForecastController(mockLogger.Object);

            // Act
            var result = controller.Get();

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result);
        }
    }
}