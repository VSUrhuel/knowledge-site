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
        public async Task AddResourceMaterialAsync(ResourceMaterialViewModel model)
        {
            EnsureUserIsAuthenticated();

            if (model.File == null || model.File.Length == 0)
            {
                throw new InvalidDataException("A file must be provided to create a resource material.");
            }

            // Ensure the parent topic exists
            await _topicRepository.GetByIdAsync(model.TopicId);

            var material = _mapper.Map<ResourceMaterial>(model);

            // Upload file and set properties
            var fileUrl = await _fileStorageService.UploadImageAsync(model.File, Enums.FolderName.ResourceMaterials.GetDescription());
            material.FileAccessUrl = fileUrl;
            material.Name = model.File.FileName;
            material.FileType = model.File.ContentType;
            material.FileSize = (int)model.File.Length;

            await _repository.AddAsync(material, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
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
        public async Task DeleteResourceMaterialAsync(int id)
        {
            EnsureUserIsAuthenticated();
            var material = await _repository.GetByIdAsync(id);

            // First, delete the physical file from storage.
            // This is safer than deleting the DB record first.
            if (!string.IsNullOrEmpty(material.FileAccessUrl))
            {
                await _fileStorageService.DeleteFileAsync(material.FileAccessUrl);
            }

            // Next, delete the database record.
            await _repository.DeleteAsync(id, _currentUserId);
            await _unitOfWork.SaveChangesAsync();
        }
        #endregion
    }
}
