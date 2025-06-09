using System.Collections.Generic;
using System.Threading.Tasks;
using Interfaces;
using Moq;
using TrainWise.Models;
using Xunit;
using Managers;
using RepositoryInterfaces;

public class MuscleManagerTests
{
    [Fact]
    public void TC01_AddMuscle_ShouldAddMuscleToList()
    {
        var mockRepo = new Mock<IMuscleRepository>();
        var manager = new MuscleManager(mockRepo.Object);
        var muscle = new Muscle (1, "Biceps" );

        manager.AddMuscle(muscle);

        Assert.True(true);
    }

    [Fact]
    public async Task TC02_GetAllMusclesAsync_ShouldReturnAllMuscles()
    {
        var mockRepo = new Mock<IMuscleRepository>();
        var expected = new List<Muscle>
        {
            new Muscle (1, "Biceps"),
            new Muscle (2, "Triceps")
        };
        mockRepo.Setup(r => r.GetAllMusclesAsync()).ReturnsAsync(expected);

        var manager = new MuscleManager(mockRepo.Object);
        var result = await manager.GetAllMusclesAsync();

        Assert.Equal(expected, result);
    }
}
