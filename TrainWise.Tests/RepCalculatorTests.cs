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
        [InlineData(60, 12, 84.0)]
        public void CalculateOneRepMax_ValidInputs_ReturnsExpectedResult(double weight, int reps, double expected)
        {
            var result = RepCalculatorHelper.CalculateOneRepMax(weight, reps);
            Assert.Equal(expected, result, 2); // precision: 2 decimal places
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(100, 0)]
        [InlineData(-50, 5)]
        [InlineData(100, -1)]
        public void CalculateOneRepMax_InvalidInputs_ReturnsZero(double weight, int reps)
        {
            var result = RepCalculatorHelper.CalculateOneRepMax(weight, reps);
            Assert.Equal(0, result);
        }

        [Fact]
        public void CalculateOneRepMax_OneRep_ReturnsWeightTimesOnePoint0333()
        {
            var result = RepCalculatorHelper.CalculateOneRepMax(100, 1);
            Assert.Equal(103.33, result, 2);
        }

        [Fact]
        public void CalculateOneRepMax_HighReps_ReturnsReasonableEstimate()
        {
            var result = RepCalculatorHelper.CalculateOneRepMax(100, 100); 
            Assert.Equal(433.33, result, 2);
        }
    }
}
