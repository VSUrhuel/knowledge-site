using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.Manager;
using Lurnyx.Services.ServiceModels;
using static Lurnyx.Resources.Constants.Enums;


namespace Lurnyx.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public LoginResult AuthenticateUser(string email, string password, ref User user)
        {
            var userFromDb = _repository.GetUsers().FirstOrDefault(x => x.Email == email);

            if (userFromDb != null)
            {
                if (PasswordManager.VerifyPassword(password, userFromDb.Password))
                {
                    user = userFromDb;
                    return LoginResult.Success;
                }
            }

            return LoginResult.Failed;
        }

        public void RegisterUser(UserViewModel model)
        {
            if (_repository.UserExists(model.Email))
            {
                // Using the specific error message from the resource file
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            var user = _mapper.Map<User>(model);

            user.Password = PasswordManager.HashPassword(model.Password);

            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;

            // 1. Add the user to the context (this does NOT save to the DB yet)
            _repository.AddUser(user);

            // 2. Save changes for the first time.
            // After this line executes, EF Core populates our 'user' object with the ID from the database.
            _unitOfWork.SaveChanges();

            // 3. Now that user.Id has a value, set the audit fields.
            user.CreatedBy = user.Id;
            user.UpdatedBy = user.Id;

            // 4. Save changes a second time to persist the updated audit fields.
            _unitOfWork.SaveChanges();
        }

        public List<UserViewModel> GetAllUsers()
        {
            var users = _repository.GetUsers().ToList();
            List<UserViewModel> usersViewModels = new List<UserViewModel>();
            foreach (var user in users)
            {
                var userViewModel = _mapper.Map<UserViewModel>(user);
               
                usersViewModels.Add(userViewModel);
            }
            return usersViewModels;
        }

        public UserViewModel GetUserById(int id)
        {
            var user = _repository.GetUserById(id);
            return _mapper.Map<UserViewModel>(user);
            
        }

        public void AddNewUser(UserViewModel model)
        {
            if (_repository.UserExists(model.Email))
            {
                // Using the specific error message from the resource file
                throw new InvalidDataException(Resources.Messages.Errors.UserExists);
            }

            var user = _mapper.Map<User>(model);

            user.Password = "defaultpass";

            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;

            _repository.AddUser(user);

            _unitOfWork.SaveChanges();

            user.CreatedBy = user.Id;
            user.UpdatedBy = user.Id;

            _unitOfWork.SaveChanges();

        }

        public void UpdateUser(UserViewModel model)
        {
            var user = _repository.GetUserById(model.Id);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }
            user.Email = model.Email;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Role = model.Role;
            user.UpdatedAt = DateTime.UtcNow;
            // Logic for getting the current user ID here

            _repository.UpdateUser(user);
            _unitOfWork.SaveChanges();

        }
    }

   
}
