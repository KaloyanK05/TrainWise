using Interfaces;
using MSSQL;
using Models;
using RepositoryInterfaces;

namespace Managers
{
    public class UserManager : IUserManager
    {
        private readonly IUserRepository _userRepository;

        public UserManager(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Task<(long userId, bool passwordValid)> ValidateUserAsync(string username, string password)
        {
            return _userRepository.ValidateUserAsync(username, password);
        }

        public Task<long?> RegisterUserAsync(string username, string email, string password)
        {
            return _userRepository.RegisterUserAsync(username, email, password);
        }
    }
}
