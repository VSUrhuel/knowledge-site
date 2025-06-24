using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Training;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Services.Services
{
    public class TrainingCategoryService : ITrainingCategoryService
    {
        private readonly ITrainingCategoryRepository _repository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IUserService _userService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly User _currentUser;
        private readonly int _currentUserId;

        public TrainingCategoryService(ITrainingCategoryRepository repository, ITrainingRepository trainingRepository, IUserService userService, IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _trainingRepository = trainingRepository;
            _userService = userService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currentUser = GetCurrentUser();
            _currentUserId = GetCurrentUserId();
        }

        public void AddTrainingCategory(TrainingCategoryViewModel model)
        {
            if (_repository.TrainingCategoryExists(model.Name))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryExist);
            }

            var trainingCategory = _mapper.Map<TrainingCategory>(model);

            trainingCategory.CreatedAt = DateTime.UtcNow;
            trainingCategory.UpdatedAt = DateTime.UtcNow;
            trainingCategory.CreatedBy = _currentUserId;
            trainingCategory.UpdatedBy = _currentUserId;
            trainingCategory.UpdatedByUser = _currentUser;

            _repository.AddTrainingCategory(trainingCategory);
            _unitOfWork.SaveChanges();
        }

        public List<TrainingCategoryViewModel> GetAllTrainingCategories()
        {
            var trainingCategories = _repository.GetTrainingCategories().ToList();
            List<TrainingCategoryViewModel> trainingCategoryViewModels = new List<TrainingCategoryViewModel>();
            foreach (var trainingCategory in trainingCategories)
            {
                var trainingCategoryViewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
                var trainings = _trainingRepository.GetTrainings()
                .Where(t => t.TrainingCategoryId == trainingCategoryViewModel.Id)
                .ToList();

                trainingCategoryViewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
                trainingCategoryViewModel.TrainingCount = trainingCategoryViewModel.Trainings.Count;

                trainingCategoryViewModels.Add(trainingCategoryViewModel);
            }
            return trainingCategoryViewModels;
        }

        public TrainingCategoryViewModel GetTrainingCategoryById(int id)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            var trainingCategoryViewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
            var trainings = _trainingRepository.GetTrainings()
                .Where(t => t.TrainingCategoryId == trainingCategoryViewModel.Id)
                .ToList();

            trainingCategoryViewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
            trainingCategoryViewModel.TrainingCount = trainingCategoryViewModel.Trainings.Count;

            return trainingCategoryViewModel;
        }

        public void UpdateTrainingCategory(TrainingCategoryViewModel model)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(model.Id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }
            trainingCategory.Name = model.Name;
            trainingCategory.Description = model.Description;
            trainingCategory.UpdatedAt = DateTime.UtcNow;
            trainingCategory.UpdatedBy = _currentUserId;
            trainingCategory.UpdatedByUser = _currentUser;

            _repository.UpdateTrainingCategory(trainingCategory);
            _unitOfWork.SaveChanges();
        }

        public void DeleteTrainingCategory(int id)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }
            _repository.DeleteTrainingCategory(id, _currentUserId);
            _unitOfWork.SaveChanges();
        }


        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
            return currentUserId;
        }

        private User GetCurrentUser()
        {
            var currentUserId = GetCurrentUserId();
            var user = _userService.GetUserById(currentUserId) ?? throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            return _mapper.Map<User>(user);
        }
    }
}
