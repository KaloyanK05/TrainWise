using System.Threading.Tasks;
using Interfaces;
using Moq;
using Xunit;
using Managers;
using RepositoryInterfaces;

public class UserManagerTests
{
    [Fact]
    public async Task TC01_ValidateUserAsync_ShouldReturnUserIdAndPasswordValid()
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
    public async Task TC02_RegisterUserAsync_ShouldReturnUserId()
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
}
