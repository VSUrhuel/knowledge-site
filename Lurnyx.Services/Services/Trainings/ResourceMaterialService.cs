using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for managing Resource Materials, including file storage operations.
    /// </summary>
    public class ResourceMaterialService : IResourceMaterialService
    {

        #region Fields and Constructor
        private readonly IResourceMaterialRepository _repository;
        private readonly ITopicRepository _topicRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorageService;
        private readonly int _currentUserId;

        public ResourceMaterialService(
            IResourceMaterialRepository repository,
            ITopicRepository topicRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService)
        {
            _repository = repository;
            _topicRepository = topicRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _fileStorageService = fileStorageService;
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
                return 0;
            }
            return currentUserId;
        }
        #endregion

        #region Create
        public async Task AddMultipleResourceMaterialsAsync(List<ResourceMaterialViewModel> models)
        {
            EnsureUserIsAuthenticated();

            foreach (var model in models)
            {
                if (model.File == null || model.File.Length == 0)
                {
                    continue;
                }

                // Ensure the parent topic exists
                await _topicRepository.GetByIdAsync(model.TopicId);

                var material = _mapper.Map<ResourceMaterial>(model);

                // Upload file and set properties
                var fileUrl = await _fileStorageService.UploadFileAsync(model.File, Enums.FolderName.ResourceMaterials.GetDescription());
                material.FileAccessUrl = fileUrl;
                // Sanitize the filename before saving
                material.Name = FileHelpers.SanitizeFileName(model.File.FileName);
                material.FileType = Path.GetExtension(model.File.FileName)?.TrimStart('.').ToUpper();
                material.FileSize = (int)model.File.Length;

                await _repository.AddAsync(material, _currentUserId);
            }
        }

        public async Task AddMultipleResourceUrlsAsync(int topicId, List<NewResourceInputViewModel> resources)
        {
            EnsureUserIsAuthenticated();

            foreach (var resource in resources)
            {
                if (string.IsNullOrEmpty(resource.Url)) continue;

                var material = new ResourceMaterial
                {
                    TopicId = topicId,
                    Name = !string.IsNullOrEmpty(resource.Name) ? resource.Name : resource.Url,
                    FileAccessUrl = resource.Url,
                    FileType = "URL",
                    Metadata = resource.Metadata,
                    FileSize = null
                };
                await _repository.AddAsync(material, _currentUserId);
            }
        }

        #endregion

        #region Read
        public async Task<ResourceMaterialViewModel> GetResourceMaterialByIdAsync(int id)
        {
            var material = await _repository.GetByIdAsync(id);
            return _mapper.Map<ResourceMaterialViewModel>(material);
        }

        public async Task<List<ResourceMaterialViewModel>> GetResourceMaterialsByTopicIdAsync(int topicId)
        {
            var allMaterials = await _repository.GetAllAsync();
            var topicMaterials = allMaterials.Where(m => m.TopicId == topicId).ToList();
            return _mapper.Map<List<ResourceMaterialViewModel>>(topicMaterials);
        }
        #endregion

        #region Delete
        public async Task DeleteMultipleResourceMaterialsAsync(List<int> ids)
        {
            EnsureUserIsAuthenticated();

            foreach (var id in ids)
            {
                var material = await _repository.GetByIdAsync(id);
                if (material != null)
                {
                    if (!string.IsNullOrEmpty(material.FileAccessUrl))
                    {
                        await _fileStorageService.DeleteFileAsync(material.FileAccessUrl);
                    }
                    await _repository.DeleteAsync(id, _currentUserId);
                }
            }
        }
        #endregion
    }
}
