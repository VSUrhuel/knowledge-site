using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Interfaces
{
    public interface IUserService
    {
        LoginResult AuthenticateUser(string email, string password, ref User user);
        void RegisterUser(UserViewModel model);
        // Add other methods as needed, e.g., GetUserProfile, UpdateUserProfile, etc.
        List<UserViewModel> GetAllUsers();
        UserViewModel GetUserById(int id);
        void AddNewUser(UserViewModel user);
        void UpdateUser(UserViewModel user);
        void DeleteUser(int id);
    }
}