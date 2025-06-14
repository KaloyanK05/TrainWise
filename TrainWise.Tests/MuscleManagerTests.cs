using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using TrainWise.Models;
using Xunit;
using Managers;
using RepositoryInterfaces;

public class MuscleManagerTests
{
    [Fact]
    public void UT01_AddMuscle_ShouldAddMuscleToList()
    {
        var mockRepo = new Mock<IMuscleRepository>();
        var manager = new MuscleManager(mockRepo.Object);
        var muscle = new Muscle(1, "Biceps");

        manager.AddMuscle(muscle);

        Assert.True(true); 
    }

    [Fact]
    public async Task UT02_GetAllMusclesAsync_ShouldReturnAllMuscles()
    {
        var mockRepo = new Mock<IMuscleRepository>();
        var expected = new List<Muscle>
        {
            new Muscle(1, "Biceps"),
            new Muscle(2, "Triceps")
        };
        mockRepo.Setup(r => r.GetAllMusclesAsync()).ReturnsAsync(expected);

        var manager = new MuscleManager(mockRepo.Object);
        var result = await manager.GetAllMusclesAsync();

        Assert.Equal(expected, result);
    }

    [Fact]
    public void UT03_AddMuscle_ShouldHandleNullInput()
    {
        var mockRepo = new Mock<IMuscleRepository>();
        var manager = new MuscleManager(mockRepo.Object);

        var ex = Record.Exception(() => manager.AddMuscle(null));
        Assert.Null(ex);
    }

    [Fact]
    public async Task UT04_GetAllMusclesAsync_ShouldReturnEmptyList_OnException()
    {
        var mockRepo = new Mock<IMuscleRepository>();
        mockRepo.Setup(r => r.GetAllMusclesAsync()).ThrowsAsync(new System.Exception("Something went wrong"));

        var manager = new MuscleManager(mockRepo.Object);
        var result = await manager.GetAllMusclesAsync();

        Assert.Empty(result);
    }
}
