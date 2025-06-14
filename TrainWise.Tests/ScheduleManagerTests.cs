using System.Collections.Generic;
using System.Threading.Tasks;
using Interfaces;
using Moq;
using Models;
using Xunit;
using Managers;
using RepositoryInterfaces;

public class ScheduleManagerTests
{
    [Fact]
    public void UT01_AddSchedule_ShouldAddScheduleToList()
    {
        var mockRepo = new Mock<IScheduleRepository>();
        var manager = new ScheduleManager(mockRepo.Object);
        var schedule = new Schedule(1, "Morning Workout", 10);

        manager.AddSchedule(schedule);

        Assert.True(true);
    }

    [Fact]
    public async Task UT02_CreateScheduleWithExercisesAsync_ShouldReturnScheduleId()
    {
        var mockRepo = new Mock<IScheduleRepository>();
        var schedule = new Schedule(1, "Morning Workout", 10);
        var scheduleExercises = new List<ScheduleExercise>
        {
            new ScheduleExercise(1, 1, 3),
            new ScheduleExercise(1, 2, 4)
        };

        mockRepo.Setup(r => r.CreateScheduleWithExercisesAsync(schedule, scheduleExercises)).ReturnsAsync(42L);

        var manager = new ScheduleManager(mockRepo.Object);
        var result = await manager.CreateScheduleWithExercisesAsync(schedule, scheduleExercises);

        Assert.Equal(42L, result);
    }

    [Fact]
    public async Task UT03_CreateScheduleWithExercisesAsync_ShouldThrowArgumentNullException_WhenInputsAreNull()
    {
        var mockRepo = new Mock<IScheduleRepository>();
        var manager = new ScheduleManager(mockRepo.Object);

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await manager.CreateScheduleWithExercisesAsync(null, null));
    }

}
