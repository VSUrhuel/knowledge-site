using Lurnyx.Data.Models;

namespace Lurnyx.Data.Interfaces
{
    public interface IUserRepository
    {
        // Create
        void AddUser(User user);

        // Read
        IQueryable<User> GetUsers();
        User GetUserById(int id);
        User? GetUserByEmail(string email);
        bool UserExists(string email);

        // Update
        void UpdateUser(User user);

        // Delete
        void DeleteUser(User user, int userId);
    }
}