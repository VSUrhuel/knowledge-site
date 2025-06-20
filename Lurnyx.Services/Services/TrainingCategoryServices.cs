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
    internal class TrainingCategoryServices : ITrainingCategoryService
    {
        private readonly ITrainingCategoryRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TrainingCategoryServices(ITrainingCategoryRepository repository, IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor) 
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }

        public void AddTrainingCategory(TrainingCategoryViewModel model)
        {
            if (_repository.TrainingCategoryExists(model.Name))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryExist);
            }

            var trainingCategory = _mapper.Map<TrainingCategory>(model);
            trainingCategory.CreatedAt = DateTime.Now;
            trainingCategory.UpdatedAt = DateTime.Now;
            trainingCategory.CreatedBy = GetCurrentUserId();
            trainingCategory.UpdatedBy = GetCurrentUserId();

            _repository.AddTrainingCategory(trainingCategory);
            _unitOfWork.SaveChanges();
        }

        public List<TrainingCategoryViewModel> GetAllTrainingCategories()
        {
            var trainingCategories = _repository.GetTrainingCategories().ToList();
            List<TrainingCategoryViewModel> trainingCategoryViewModels = new List<TrainingCategoryViewModel>();
            foreach(var trainingCategory in trainingCategories)
            {
                if(trainingCategory.DeletedAt != null)
                {
                    continue; 
                }   
                var trainingCategoryViewModel = _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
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
            return _mapper.Map<TrainingCategoryViewModel>(trainingCategory);
        }

        public void UpdateTrainingCategory(TrainingCategoryViewModel model)
        {
            var trainingCategory = _repository.GetTrainingCategoryById(model.Id);
            if (trainingCategory.DeletedAt != null)
            {
                throw new InvalidDataException(Resources.Messages.Errors.TrainingCategoryDoesNotExist);
            }

            if (_repository.TrainingCategoryExists(model.Name))
            {
               return;
            }
            trainingCategory.Name = model.Name;
            trainingCategory.Description = model.Description;
            trainingCategory.UpdatedAt = DateTime.Now;
            trainingCategory.UpdatedBy = GetCurrentUserId();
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
            _repository.DeleteTrainingCategory(trainingCategory, GetCurrentUserId());
            _unitOfWork.SaveChanges();
        }


        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);

            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                throw new UnauthorizedAccessException("User is not authenticated");
            }

            return currentUserId;
        }


    }
}
