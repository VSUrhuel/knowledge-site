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
        #region Fields and Constructor
        private readonly ITrainingCategoryRepository _repository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IUserService _userService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _currentUserId;

        public TrainingCategoryService(ITrainingCategoryRepository repository, ITrainingRepository trainingRepository, IUserService userService, IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _trainingRepository = trainingRepository;
            _userService = userService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _currentUserId = GetCurrentUserId();
        }
        #endregion

        #region Create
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

            _repository.AddTrainingCategory(trainingCategory);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Read
        public List<TrainingCategoryViewModel> GetAllTrainingCategories()
        {
            var trainingCategories = _repository.GetTrainingCategories().ToList();
            var trainingCategoryViewModels = new List<TrainingCategoryViewModel>();

            foreach (var trainingCategory in trainingCategories)
            {
                var viewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
                var trainings = _trainingRepository.GetTrainings()
                    .Where(t => t.TrainingCategoryId == viewModel.Id)
                    .ToList();

                viewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
                viewModel.TrainingCount = viewModel.Trainings.Count;
                trainingCategoryViewModels.Add(viewModel);
            }

            return trainingCategoryViewModels;
        }

        public TrainingCategoryViewModel GetTrainingCategoryById(int id)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            var viewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
            var trainings = _trainingRepository.GetTrainings()
                .Where(t => t.TrainingCategoryId == viewModel.Id)
                .ToList();

            viewModel.Trainings = _mapper.Map<List<TrainingViewModel>>(trainings);
            viewModel.TrainingCount = viewModel.Trainings.Count;

            return viewModel;
        }
        #endregion

        #region Update
        public void UpdateTrainingCategory(TrainingCategoryViewModel model)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(model.Id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            trainingCategory.Name = model.Name;
            trainingCategory.Description = model.Description;
            trainingCategory.UpdatedAt = DateTime.UtcNow;
            trainingCategory.UpdatedBy = _currentUserId;

            _repository.UpdateTrainingCategory(trainingCategory);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Delete
        public void DeleteTrainingCategory(int id)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            _repository.DeleteTrainingCategory(id, _currentUserId);
            _unitOfWork.SaveChanges();
        }
        #endregion

        #region Private Methods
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
        #endregion
    }
}
