using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces
{
    public interface IUserRepository
    {
        IQueryable<User> GetUsers();
        User GetUserById(int id);
        bool UserExists(string email);
        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(User user, int userId);
    }
}