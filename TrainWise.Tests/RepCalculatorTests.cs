using Xunit;
using TrainWise;
using Helpers;

namespace TrainWise.Tests
{
    public class RepCalculatorTests
    {
        [Theory]
        [InlineData(100, 10, 133.33)]
        [InlineData(80, 5, 93.33)]
        public void CalculateOneRepMax_ReturnsExpectedResult(double weight, int reps, double expected)
        {
            var result = RepCalculatorHelper.CalculateOneRepMax(weight, reps);
            Assert.Equal(expected, result, 2);
        }
    }
}