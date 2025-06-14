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
            if (username == null) throw new ArgumentNullException(nameof(username));
            if (password == null) throw new ArgumentNullException(nameof(password));

            return _userRepository.ValidateUserAsync(username, password);
        }

        public Task<long?> RegisterUserAsync(string username, string email, string password)
        {
            if (username == null) throw new ArgumentNullException(nameof(username));
            if (email == null) throw new ArgumentNullException(nameof(email));
            if (password == null) throw new ArgumentNullException(nameof(password));

            return _userRepository.RegisterUserAsync(username, email, password);
        }
    }
}
