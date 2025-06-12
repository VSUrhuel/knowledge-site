using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Interfaces
{
    public interface IUserService
    {
        LoginResult AuthenticateUser(string userid, string password, ref User user);
        void AddUser(UserViewModel model);
    }
}
