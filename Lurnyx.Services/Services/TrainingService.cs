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
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Services.Services
{
    public class TrainingService : ITrainingService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _repository;
        private readonly ITrainingCategoryRepository _trainingCategoryRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITopicRepository _topicRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _currentUserId;
        private readonly User _currentUser;
        private readonly List<TrainingCategory> _trainingCategories;

        public TrainingService(
            ITrainingRepository repository,
            ITrainingCategoryRepository trainingCategoryRepository,
            IUserRepository userRepository,
            ITopicRepository topicRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _trainingCategoryRepository = trainingCategoryRepository;
            _userRepository = userRepository;
            _topicRepository = topicRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currentUserId = GetCurrentUserId();
            _currentUser = GetCurrentUser();
            _trainingCategories = _trainingCategoryRepository.GetTrainingCategories().ToList();
        }
        #endregion

        #region Create
        public void AddTraining(TrainingViewModel model)
        {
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
            training.TrainingCategoryId = GetCategoryIdByName(model.CategoryName);

            _repository.AddTraining(training);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Read
        public List<TrainingViewModel> GetAllTrainings()
        {
            var trainings = _repository.GetTrainings(includeDetails: true).ToList();

            var trainingViewModels = _mapper.Map<List<TrainingViewModel>>(trainings);
            trainingViewModels.ForEach(vm => vm.TrainingCatgories = _trainingCategories);

            return trainingViewModels;
        }

        public TrainingViewModel GetTrainingById(int id)
        {
            var training = _repository.GetTrainingById(id, includeDetails: true);
            if (training == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingDoesNotExist);
            }

            var viewModel = _mapper.Map<TrainingViewModel>(training);
            viewModel.TrainingCatgories = _trainingCategories;

            return viewModel;
        }

        public TrainingViewModel GetCreateViewModel()
        {
            var trainingViewModel = new TrainingViewModel();
            trainingViewModel.TrainingCatgories = _trainingCategories;

            return trainingViewModel;
        }
        #endregion

        #region Update
        public void UpdateTraining(TrainingViewModel model)
        {
            var training = _repository.GetTrainingById(model.Id);
            if (training == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingDoesNotExist);
            }

            _mapper.Map(model, training);
            training.UpdatedAt = DateTime.UtcNow;
            training.UpdatedBy = _currentUserId;
            training.UpdatedByUser = _currentUser;
            training.TrainingCategoryId = GetCategoryIdByName(model.CategoryName);

            _repository.UpdateTraining(training);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Delete
        public void DeleteTraining(int id)
        {
            var training = _repository.GetTrainingById(id);
            if (training == null || training.DeletedAt != null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingDoesNotExist);
            }

            _repository.DeleteTraining(id, _currentUserId);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Private Methods
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }

            return currentUserId;
        }

        private User GetCurrentUser()
        {
            return _userRepository.GetUserById(_currentUserId)
                ?? throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
        }

        private int GetCategoryIdByName(string categoryName)
        {
            var category = _trainingCategoryRepository.GetTrainingCategories()
                .FirstOrDefault(c => c.Name.ToLower() == categoryName.ToLower());
            if (category == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }
            return category.Id;
        }

        #endregion
    }
}