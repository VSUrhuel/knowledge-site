using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;
using static Lurnyx.Resources.Constants.Enums;

namespace Lurnyx.Services.Interfaces
{
    public interface IUserService
    {
        // Create
        void RegisterUser(UserViewModel model);
        void AddNewUser(UserViewModel user);

        // Read
        LoginResult AuthenticateUser(string email, string password, ref User user);
        List<UserViewModel> GetAllUsers();
        UserViewModel GetUserById(int id);
        UserViewModel GetUserByEmail(string email);
        List<UserViewModel> GetUsersExceptSuperAdmin();

        // Update
        void UpdateUser(UserViewModel user);
        string GeneratePasswordResetToken(string email);
        bool ResetPassword(string token, string newPassword);

        // Delete
        void DeleteUser(int id);
    }
}