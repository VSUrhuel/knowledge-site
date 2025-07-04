using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for managing Topics, aligned with the generic repository pattern.
    /// </summary>
    public class TopicService : ITopicService
    {
        #region Fields and Constructor
        private readonly ITopicRepository _topicRepository;
        private readonly ITrainingRepository _trainingRepository;
        private readonly IResourceMaterialRepository _resourceMaterialRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService; 
        private readonly IResourceMaterialService _resourceMaterialService;
        private readonly int _currentUserId;

        public TopicService(
            ITopicRepository topicRepository,
            ITrainingRepository trainingRepository,
            IResourceMaterialRepository resourceMaterialRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService,
            IResourceMaterialService resourceMaterialService) 
        {
            _topicRepository = topicRepository ?? throw new ArgumentNullException(nameof(topicRepository));
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _resourceMaterialRepository = resourceMaterialRepository ?? throw new ArgumentNullException(nameof(resourceMaterialRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _fileStorageService = fileStorageService; 
            _resourceMaterialService = resourceMaterialService;
            _currentUserId = GetCurrentUserId(httpContextAccessor);
        }
        #endregion

        #region Helpers
        private void EnsureUserIsAuthenticated()
        {
            if (_currentUserId == 0)
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
        }

        private static int GetCurrentUserId(IHttpContextAccessor httpContextAccessor)
        {
            var userIdClaim = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return 0; // Will be caught by EnsureUserIsAuthenticated
            }
            return currentUserId;
        }
        #endregion

        #region Create
        public async Task AddTopicAsync(TopicViewModel model)
        {
            EnsureUserIsAuthenticated();

            if (await TopicExistsAsync(model.Title, model.TrainingId))
            {
                throw new InvalidDataException(Resources.Messages.Errors.TopicExist);
            }

            // 1. Map the view model to the entity
            var topic = _mapper.Map<Topic>(model);

            // 2. Handle the cover image upload
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TopicCoverImages.GetDescription());
                topic.CoverImageUrl = imageUrl;
            }

            // 3. Add the topic to the repository and save it to get its new ID
            await _topicRepository.AddAsync(topic, _currentUserId);
            await _unitOfWork.SaveChangesAsync();

            // 4. Now that the topic has an ID (topic.Id), process its resources
            if (model.NewResources != null && model.NewResources.Any())
            {
                // Process items that are FILE uploads
                var filesToUpload = model.NewResources
                    .Where(r => r.File != null && r.File.Length > 0)
                    .Select(r => new ResourceMaterialViewModel {
                        TopicId = topic.Id, 
                        File = r.File,
                        Metadata = r.Metadata
                    }).ToList();

                if (filesToUpload.Any())
                {
                    await _resourceMaterialService.AddMultipleResourceMaterialsAsync(filesToUpload);
                }

                // Process items that are URL submissions
                var urlsToAdd = model.NewResources
                    .Where(r => !string.IsNullOrEmpty(r.Url))
                    .ToList();

                if (urlsToAdd.Any())
                {
                    await _resourceMaterialService.AddMultipleResourceUrlsAsync(topic.Id, urlsToAdd); 
                }
                
                // 5. Save the newly added resources
                await _unitOfWork.SaveChangesAsync();
            }
        }

        #endregion

        #region Read
        public async Task<PaginatedList<TopicViewModel>> GetPaginatedTopicsAsync(int pageNumber, int pageSize, string searchQuery, int? trainingCategoryId, int? trainingId)
        {
            var paginatedData = await _topicRepository.GetPaginatedWithDetailsAsync(pageNumber, pageSize, searchQuery, trainingCategoryId, trainingId);
            var viewModels = _mapper.Map<List<TopicViewModel>>(paginatedData.Items);
            return new PaginatedList<TopicViewModel>(viewModels, paginatedData.TotalCount, paginatedData.PageNumber, pageSize);
        }
        public async Task<TopicViewModel> GetTopicByIdAsync(int id)
        {
            var topic = await _topicRepository.GetByIdWithDetailsAsync(id);
            var vm = _mapper.Map<TopicViewModel>(topic);

            var trainings = await _trainingRepository.GetAllAsync();
            vm.TrainingList = _mapper.Map<List<TrainingViewModel>>(trainings);

            return vm;
        }

        public async Task<TopicViewModel> GetCreateViewModelAsync(int trainingId)
        {
            var allTrainings = await _trainingRepository.GetAllAsync();
            var trainingList = _mapper.Map<List<TrainingViewModel>>(allTrainings);

            var viewModel = new TopicViewModel
            {
                TrainingList = trainingList,
                TrainingId = trainingId
            };

            if (trainingId > 0)
            {
                var selectedTraining = allTrainings.FirstOrDefault(t => t.Id == trainingId);
                viewModel.Training = _mapper.Map<TrainingViewModel>(selectedTraining);
            }
            
            return viewModel;
        }

        public async Task<bool> TopicExistsAsync(string title, int trainingId)
        {
            var searchTitle = title.ToUpper();
            return await _topicRepository.ExistsAsync(t => t.Title.ToUpper() == searchTitle && t.TrainingId == trainingId);
        }
        #endregion

        #region Update
        public async Task UpdateTopicAndResourcesAsync(TopicViewModel model)
        {
            EnsureUserIsAuthenticated();

            // Step 1: Get the topic from the database.
            var topic = await _topicRepository.GetByIdAsync(model.Id);
            var oldImageUrl = topic.CoverImageUrl;

            if (topic == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TopicDoesNotExist);
            }

            // Step 2: Handle the cover image update, if a new one was provided.
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var imageUrl = await _fileStorageService.UploadImageAsync(model.ImageFile, Enums.FolderName.TopicCoverImages.GetDescription());
                topic.CoverImageUrl = imageUrl;
            }

            // Step 3: Update the topic's own properties.
            _mapper.Map(model, topic);
            _topicRepository.Update(topic, _currentUserId);

            // Step 4: Delete resources marked for deletion.
            var idsToDelete = model.ResourceMaterials?
                                .Where(r => r.IsMarkedForDeletion)
                                .Select(r => r.Id)
                                .ToList();

            if (idsToDelete != null && idsToDelete.Any())
            {
                await _resourceMaterialService.DeleteMultipleResourceMaterialsAsync(idsToDelete);
            }

            // Step 5: Add new resources that were uploaded.
            if (model.NewResources != null && model.NewResources.Any())
            {
                // Process items that are FILE uploads
                var filesToUpload = model.NewResources
                    .Where(r => r.File != null && r.File.Length > 0)
                    .Select(r => new ResourceMaterialViewModel
                    {
                        TopicId = model.Id,
                        File = r.File,
                        Metadata = r.Metadata
                    }).ToList();

                if (filesToUpload.Any())
                {
                    await _resourceMaterialService.AddMultipleResourceMaterialsAsync(filesToUpload);
                }

                // Process items that are URL submissions
                var urlsToAdd = model.NewResources
                    .Where(r => !string.IsNullOrEmpty(r.Url))
                    .ToList();

                if (urlsToAdd.Any())
                {
                    // We will create this new method in the next step
                    await _resourceMaterialService.AddMultipleResourceUrlsAsync(model.Id, urlsToAdd);
                }
            }

            // Step 6: Save all changes to the database in one go.
            await _unitOfWork.SaveChangesAsync();
            
             if (!string.IsNullOrEmpty(oldImageUrl) && oldImageUrl != topic.CoverImageUrl)
            {
                await _fileStorageService.DeleteImageAsync(oldImageUrl);
            }
        }

         public async Task IncrementViewCountAsync(int topicId)
        {
            EnsureUserIsAuthenticated();
            await _topicRepository.IncrementViewCountAsync(topicId, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion

        #region Delete
        public async Task DeleteTopicAsync(int id)
        {
            EnsureUserIsAuthenticated();
            var topic = await _topicRepository.GetByIdWithDetailsAsync(id);
            var imageUrlToDelete = topic.CoverImageUrl;

            if (topic == null)
            {
                throw new KeyNotFoundException(Resources.Messages.Errors.TopicDoesNotExist);
            }

            // Check if there are any associated resources to delete
            if (topic.ResourceMaterials != null && topic.ResourceMaterials.Any())
            {
                // 1. Get the IDs of all resources associated with this topic.
                var resourceIdsToDelete = topic.ResourceMaterials.Select(m => m.Id).ToList();

                // 2. Call the service that handles both physical file deletion and DB record deletion.
                await _resourceMaterialService.DeleteMultipleResourceMaterialsAsync(resourceIdsToDelete);
            }

            // 3. Now, delete the topic itself.
            await _topicRepository.DeleteAsync(id, _currentUserId);

            // 4. Save all changes (topic and resource deletions) in a single transaction.
            await _unitOfWork.SaveChangesAsync();
            
            if (!string.IsNullOrEmpty(imageUrlToDelete))
            {
                await _fileStorageService.DeleteImageAsync(imageUrlToDelete);
            }
        }
        #endregion
    }
}
