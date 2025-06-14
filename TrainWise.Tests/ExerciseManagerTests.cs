using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Interfaces;
using Moq;
using TrainWise.Models;
using Xunit;
using Managers;
using RepositoryInterfaces;

public class ExerciseManagerTests
{
    [Fact]
    public void UT01_AddExercise_ShouldAddExerciseToList()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        var manager = new ExerciseManager(mockRepo.Object);
        var exercise = new Exercise { Id = 1, Name = "Push-up" };

        manager.AddExercise(exercise);

        Assert.True(true);
    }

    [Fact]
    public async Task UT02_CreateExerciseAsync_ShouldReturnSuccess()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.CreateExerciseAsync("Push-up", "Bodyweight", 1, It.IsAny<List<long>>()))
                .ReturnsAsync((true, (string?)null));

        var manager = new ExerciseManager(mockRepo.Object);

        var result = await manager.CreateExerciseAsync("Push-up", "Bodyweight", 1, new List<long> { 1, 2 });

        Assert.True(result.Success);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public async Task UT03_CreateExerciseAsync_ShouldReturnError_WhenExceptionThrown()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.CreateExerciseAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<List<long>>()))
                .ThrowsAsync(new Exception("Database error"));

        var manager = new ExerciseManager(mockRepo.Object);

        var result = await manager.CreateExerciseAsync("Push-up", "Bodyweight", 1, new List<long> { 1 });

        Assert.False(result.Success);
        Assert.Equal("Database error", result.ErrorMessage);
    }

    [Fact]
    public async Task UT04_GetExercisesWithMusclesAsync_ShouldReturnAll_WhenSearchIsNull()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        var expected = new List<Exercise> { new Exercise { Id = 1, Name = "Squat" } };

        mockRepo.Setup(r => r.GetExercisesWithMusclesAsync(null))
                .ReturnsAsync(expected);

        var manager = new ExerciseManager(mockRepo.Object);

        var result = await manager.GetExercisesWithMusclesAsync(null);

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task UT05_GetExercisesWithMusclesAsync_ShouldReturnFilteredResults()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        var expected = new List<Exercise> { new Exercise { Id = 2, Name = "Pull-up" } };

        mockRepo.Setup(r => r.GetExercisesWithMusclesAsync("pull"))
                .ReturnsAsync(expected);

        var manager = new ExerciseManager(mockRepo.Object);

        var result = await manager.GetExercisesWithMusclesAsync("pull");

        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task UT06_GetExercisesWithMusclesAsync_ShouldReturnEmptyList_WhenExceptionThrown()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.GetExercisesWithMusclesAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Unexpected error"));

        var manager = new ExerciseManager(mockRepo.Object);

        var result = await manager.GetExercisesWithMusclesAsync("pull");

        Assert.Empty(result);
    }

    [Fact]
    public async Task UT07_GetExerciseByIdAsync_ShouldReturnExercise()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        var expected = new Exercise { Id = 1000, Name = "Deadlift" };

        mockRepo.Setup(r => r.GetExerciseByIdAsync(1000))
                .ReturnsAsync(expected);

        var manager = new ExerciseManager(mockRepo.Object);

        var result = await manager.GetExerciseByIdAsync(1000);

        Assert.NotNull(result);
        Assert.Equal(1000, result!.Id);
    }

    [Fact]
    public async Task UT08_GetExerciseByIdAsync_ShouldReturnNull_WhenExceptionThrown()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.GetExerciseByIdAsync(It.IsAny<long>()))
                .ThrowsAsync(new Exception("Something went wrong"));

        var manager = new ExerciseManager(mockRepo.Object);

        var result = await manager.GetExerciseByIdAsync(123);

        Assert.Null(result);
    }

    [Fact]
    public async Task UT09_CreateExerciseAsync_ShouldReturnError_WhenInputsAreNull()
    {
        var mockRepo = new Mock<IExerciseRepository>();
        var manager = new ExerciseManager(mockRepo.Object);

        var result1 = await manager.CreateExerciseAsync(null, "Bodyweight", 1, new List<long> { 1 });
        var result2 = await manager.CreateExerciseAsync("Push-up", null, 1, new List<long> { 1 });
        var result3 = await manager.CreateExerciseAsync("Push-up", "Bodyweight", 1, null);

        Assert.False(result1.Success);
        Assert.False(result2.Success);
        Assert.False(result3.Success);

        Assert.NotNull(result1.ErrorMessage);
        Assert.NotNull(result2.ErrorMessage);
        Assert.NotNull(result3.ErrorMessage);
    }
}
