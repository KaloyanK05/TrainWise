using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryInterfaces
{
    public interface IUserRepository
    {
        Task<(long userId, bool passwordValid)> ValidateUserAsync(string username, string password);
        Task<long?> RegisterUserAsync(string? username, string? email, string? password);
    }
}
