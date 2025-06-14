using System.Threading.Tasks;
using Interfaces;
using Moq;
using Xunit;
using Managers;
using RepositoryInterfaces;

public class UserManagerTests
{
    [Fact]
    public async Task UT01_ValidateUserAsync_ShouldReturnUserIdAndPasswordValid()
    {
        var mockRepo = new Mock<IUserRepository>();
        string username = "testuser";
        string password = "testpass";
        var expectedResult = (userId: 123L, passwordValid: true);

        mockRepo.Setup(r => r.ValidateUserAsync(username, password))
                .ReturnsAsync(expectedResult);

        var manager = new UserManager(mockRepo.Object);

        var result = await manager.ValidateUserAsync(username, password);

        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public async Task UT02_RegisterUserAsync_ShouldReturnUserId()
    {
        var mockRepo = new Mock<IUserRepository>();
        string username = "newuser";
        string email = "newuser@example.com";
        string password = "password123";
        long? expectedUserId = 456;

        mockRepo.Setup(r => r.RegisterUserAsync(username, email, password))
                .ReturnsAsync(expectedUserId);

        var manager = new UserManager(mockRepo.Object);

        var result = await manager.RegisterUserAsync(username, email, password);

        Assert.Equal(expectedUserId, result);
    }

    [Fact]
    public async Task UT03_ValidateUserAsync_ShouldThrowArgumentNullException_WhenUsernameOrPasswordIsNull()
    {
        var mockRepo = new Mock<IUserRepository>();
        var manager = new UserManager(mockRepo.Object);

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await manager.ValidateUserAsync(null, "password"));

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await manager.ValidateUserAsync("username", null));
    }

    [Fact]
    public async Task UT04_RegisterUserAsync_ShouldThrowArgumentNullException_WhenUsernameOrEmailOrPasswordIsNull()
    {
        var mockRepo = new Mock<IUserRepository>();
        var manager = new UserManager(mockRepo.Object);

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await manager.RegisterUserAsync(null, "email@example.com", "password"));

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await manager.RegisterUserAsync("username", null, "password"));

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await manager.RegisterUserAsync("username", "email@example.com", null));
    }
}
