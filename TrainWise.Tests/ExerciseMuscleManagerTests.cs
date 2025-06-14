using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Interfaces;
using Moq;
using TrainWise.Models;
using Xunit;
using Managers;
using RepositoryInterfaces;

public class ExerciseMuscleManagerTests
{
    [Fact]
    public async Task UT01_GetExercisesByMuscleIdAsync_ShouldReturnExercises()
    {
        var mockRepo = new Mock<IExerciseMuscleRepository>();
        var expected = new List<Exercise> { new Exercise { Id = 1, Name = "Bench Press" } };
        mockRepo.Setup(r => r.GetExercisesByMuscleIdAsync(5)).ReturnsAsync(expected);

        var manager = new ExerciseMuscleManager(mockRepo.Object);
        var result = await manager.GetExercisesByMuscleIdAsync(5);

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task UT02_GetExercisesByMuscleIdAsync_ShouldReturnEmptyList_OnException()
    {
        var mockRepo = new Mock<IExerciseMuscleRepository>();
        mockRepo.Setup(r => r.GetExercisesByMuscleIdAsync(It.IsAny<long>())).ThrowsAsync(new Exception());

        var manager = new ExerciseMuscleManager(mockRepo.Object);
        var result = await manager.GetExercisesByMuscleIdAsync(5);

        Assert.Empty(result);
    }

    [Fact]
    public async Task UT03_GetExercisesByMuscleIdAsync_WithSearchTerm_ShouldReturnFilteredExercises()
    {
        var mockRepo = new Mock<IExerciseMuscleRepository>();
        var expected = new List<Exercise> { new Exercise { Id = 2, Name = "Push-up" } };
        mockRepo.Setup(r => r.GetExercisesByMuscleIdAsync(3, "push")).ReturnsAsync(expected);

        var manager = new ExerciseMuscleManager(mockRepo.Object);
        var result = await manager.GetExercisesByMuscleIdAsync(3, "push");

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task UT04_GetExercisesByMuscleIdAsync_WithSearchTerm_ShouldReturnEmptyList_OnException()
    {
        var mockRepo = new Mock<IExerciseMuscleRepository>();
        mockRepo.Setup(r => r.GetExercisesByMuscleIdAsync(It.IsAny<long>(), It.IsAny<string>())).ThrowsAsync(new Exception());

        var manager = new ExerciseMuscleManager(mockRepo.Object);
        var result = await manager.GetExercisesByMuscleIdAsync(3, "push");

        Assert.Empty(result);
    }

    [Fact]
    public async Task UT05_GetExercisesByMuscleIdAsync_WithNullSearch_ShouldReturnAllExercises()
    {
        var mockRepo = new Mock<IExerciseMuscleRepository>();
        var expected = new List<Exercise>
        {
            new Exercise { Id = 1, Name = "Squat" },
            new Exercise { Id = 2, Name = "Lunge" }
        };

        mockRepo.Setup(r => r.GetExercisesByMuscleIdAsync(4, null)).ReturnsAsync(expected);

        var manager = new ExerciseMuscleManager(mockRepo.Object);

        var result = await manager.GetExercisesByMuscleIdAsync(4, null);

        Assert.Equal(expected, result);
    }
}
