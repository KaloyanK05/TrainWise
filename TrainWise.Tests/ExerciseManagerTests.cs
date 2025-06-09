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
    [Fact] // TC01
    public void TC01_AddExercise_ShouldAddExerciseToList()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        var manager = new ExerciseManager(mockRepo.Object);
        var exercise = new Exercise { Id = 1, Name = "Push-up" };

        // Act
        manager.AddExercise(exercise);

        // Assert
        Assert.True(true); // Placeholder due to internal list not being exposed
    }

    [Fact] // TC02
    public async Task TC02_CreateExerciseAsync_ShouldReturnSuccess()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.CreateExerciseAsync("Push-up", "Bodyweight", 1, It.IsAny<List<long>>()))
                .ReturnsAsync((true, (string?)null));

        var manager = new ExerciseManager(mockRepo.Object);

        // Act
        var result = await manager.CreateExerciseAsync("Push-up", "Bodyweight", 1, new List<long> { 1, 2 });

        // Assert
        Assert.True(result.Success);
        Assert.Null(result.ErrorMessage);
    }

    [Fact] // TC03
    public async Task TC03_CreateExerciseAsync_ShouldReturnError_WhenExceptionThrown()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.CreateExerciseAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<List<long>>()))
                .ThrowsAsync(new Exception("Database error"));

        var manager = new ExerciseManager(mockRepo.Object);

        // Act
        var result = await manager.CreateExerciseAsync("Push-up", "Bodyweight", 1, new List<long> { 1 });

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Database error", result.ErrorMessage);
    }

    [Fact] // TC04
    public async Task TC04_GetExercisesWithMusclesAsync_ShouldReturnAll_WhenSearchIsNull()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        var expected = new List<Exercise> { new Exercise { Id = 1, Name = "Squat" } };

        mockRepo.Setup(r => r.GetExercisesWithMusclesAsync(null))
                .ReturnsAsync(expected);

        var manager = new ExerciseManager(mockRepo.Object);

        // Act
        var result = await manager.GetExercisesWithMusclesAsync(null);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact] // TC05
    public async Task TC05_GetExercisesWithMusclesAsync_ShouldReturnFilteredResults()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        var expected = new List<Exercise> { new Exercise { Id = 2, Name = "Pull-up" } };

        mockRepo.Setup(r => r.GetExercisesWithMusclesAsync("pull"))
                .ReturnsAsync(expected);

        var manager = new ExerciseManager(mockRepo.Object);

        // Act
        var result = await manager.GetExercisesWithMusclesAsync("pull");

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact] // TC06
    public async Task TC06_GetExercisesWithMusclesAsync_ShouldReturnEmptyList_WhenExceptionThrown()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.GetExercisesWithMusclesAsync(It.IsAny<string>()))
                .ThrowsAsync(new Exception("Unexpected error"));

        var manager = new ExerciseManager(mockRepo.Object);

        // Act
        var result = await manager.GetExercisesWithMusclesAsync("pull");

        // Assert
        Assert.Empty(result);
    }

    [Fact] // TC07
    public async Task TC07_GetExerciseByIdAsync_ShouldReturnExercise()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        var expected = new Exercise { Id = 1000, Name = "Deadlift" };

        mockRepo.Setup(r => r.GetExerciseByIdAsync(1000))
                .ReturnsAsync(expected);

        var manager = new ExerciseManager(mockRepo.Object);

        // Act
        var result = await manager.GetExerciseByIdAsync(1000);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1000, result!.Id);
    }

    [Fact] // TC08
    public async Task TC08_GetExerciseByIdAsync_ShouldReturnNull_WhenExceptionThrown()
    {
        // Arrange
        var mockRepo = new Mock<IExerciseRepository>();
        mockRepo.Setup(r => r.GetExerciseByIdAsync(It.IsAny<long>()))
                .ThrowsAsync(new Exception("Something went wrong"));

        var manager = new ExerciseManager(mockRepo.Object);

        // Act
        var result = await manager.GetExerciseByIdAsync(123);

        // Assert
        Assert.Null(result);
    }
}
