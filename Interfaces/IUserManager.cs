using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using TrainWise.Models;

namespace Interfaces
{
    public interface IUserManager
    {
        Task<(long userId, bool passwordValid)> ValidateUserAsync(string username, string password);
        Task<long?> RegisterUserAsync(string username, string email, string password);
    }
}
