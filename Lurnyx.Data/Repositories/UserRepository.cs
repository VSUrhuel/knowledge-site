using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Lurnyx.Data.Repositories
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        public UserRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {
        }

        public void AddUser(User user)
        {
            this.GetDbSet<User>().Add(user);

            // REMOVED: UnitOfWork.SaveChanges();
            // The service layer (e.g., UserService) is now responsible for calling SaveChanges().
            // This gives it control over the transaction.
        }

        public User GetUserById(int id)
        {
            return this.GetDbSet<User>().FirstOrDefault(x => (x.Id == id && x.DeletedAt == null)) ?? throw new KeyNotFoundException(Resources.Messages.Errors.UserDoesNotExist);
        }
        public bool UserExists(string email)
        {
            return this.GetDbSet<User>().Any(x => x.Email == email);
        }
        public IQueryable<User> GetUsers()
        {
            return this.GetDbSet<User>().Where(t => t.DeletedAt == null);
        }

        public void UpdateUser(User user)
        {
            this.GetDbSet<User>().Update(user);
        }

        public void DeleteUser(User user, int currentUserId)
        {
            var existingUser = GetDbSet<User>().Local.FirstOrDefault(x => x.Id == user.Id);
            var currentUser = GetUserById(currentUserId);
            existingUser.DeletedAt = DateTime.UtcNow;
            existingUser.DeletedBy = currentUserId;
            existingUser.DeletedByUser = currentUser;
            existingUser.UpdatedAt = DateTime.UtcNow;
            existingUser.UpdatedBy = currentUserId;
        }


    }
}