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
    public class TrainingService : ITrainingService
    {
        private readonly ITrainingRepository _repository;
        private readonly ITrainingCategoryRepository _trainingCategoryRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _currentUserId;
        private readonly User _currentUser;

        public TrainingService(
            ITrainingRepository repository,
            ITrainingCategoryRepository trainingCategoryRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _trainingCategoryRepository = trainingCategoryRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currentUserId = GetCurrentUserId();
            _currentUser = GetCurrentUser();
        }

        public void AddTraining(TrainingViewModel model)
        {
            if(model.Title == null || model.Title.Length < 2 || model.Title.Length > 200)
            {
                throw new InvalidDataException("Title must be between 2 and 200 characters.");
            }
            if (_repository.TrainingExists(model.Title))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingDoesExist);
            }

            var training = _mapper.Map<Training>(model);

            training.CreatedAt = DateTime.UtcNow;
            training.UpdatedAt = DateTime.UtcNow;
            training.CreatedBy = _currentUserId;
            training.UpdatedBy = _currentUserId;
            training.UpdatedByUser = _currentUser;
            training.TrainingCategoryId = _trainingCategoryRepository.GetTrainingCategories()
                .FirstOrDefault(c => c.Name == model.CategoryName)?.Id
                ?? throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            training.Difficulty = model.Difficulty;
            training.IsFeatured = model.IsFeatured;

            _repository.AddTraining(training);
            _unitOfWork.SaveChanges();
        }

        public List<TrainingViewModel> GetAllTrainings()
        {
            var trainings = _repository.GetTrainings(includeDetails: true).ToList();
            var allCategories = _trainingCategoryRepository.GetTrainingCategories().ToList();

           var trainingViewModels = new List<TrainingViewModel>();

            foreach (var training in trainings)
            {
                var viewModel = _mapper.Map<TrainingViewModel>(training);
                viewModel.CategoryName = training.TrainingCategory?.Name;
                viewModel.TrainingCatgories = allCategories.Select(tc => tc.Name).ToList();
                viewModel.Author = training.UpdatedByUser?.LastName + ", " + training.UpdatedByUser?.FirstName;
               
                
                trainingViewModels.Add(viewModel);
            }

            return trainingViewModels;
        }

        public TrainingViewModel GetTrainingById(int id)
        {
            var training = _repository.GetTrainingById(id, includeDetails: true);
            if (training == null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingDoesNotExist);
            }
            var allCategories = _trainingCategoryRepository.GetTrainingCategories().ToList();
            var trainingViewModel = _mapper.Map<TrainingViewModel>(training);

            trainingViewModel.TrainingCategoryId = training.TrainingCategoryId;
            trainingViewModel.TrainingCatgories = allCategories.Select(tc => tc.Name).ToList();
            trainingViewModel.CategoryName = training.TrainingCategory.Name;
            trainingViewModel.Author =training.UpdatedByUser?.LastName + ", " + training.UpdatedByUser?.FirstName;

            return trainingViewModel;
        }

        public void UpdateTraining(TrainingViewModel model)
        {
            var training = _repository.GetTrainingById(model.Id);
            if (training == null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingDoesNotExist);
            }

            training.Title = model.Title;
            training.Description = model.Description;
            training.UpdatedAt = DateTime.UtcNow;
            training.UpdatedBy = _currentUserId;
            training.UpdatedByUser = _currentUser;
            training.TrainingCategoryId = _trainingCategoryRepository.GetTrainingCategories()
                .FirstOrDefault(c => c.Name == model.CategoryName)?.Id
                ?? throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            training.TrainingCategory = _trainingCategoryRepository.GetTrainingCategoryById(training.TrainingCategoryId);
            training.Difficulty = model.Difficulty;
            training.IsFeatured = model.IsFeatured;

            _repository.UpdateTraining(training);
            _unitOfWork.SaveChanges();
        }

        public void DeleteTraining(int id)
        {
            var training = _repository.GetTrainingById(id);
            if (training == null || training.DeletedAt != null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            _repository.DeleteTraining(id, _currentUserId);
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
            return _userRepository.GetUserById(_currentUserId)
                ?? throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
        }

      }
}