using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces.Users;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Lurnyx.Services.Services.Users
{
    public class UserResourceDownloadService : IUserResourceDownloadService
    {
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _currentUserId;

        // Repositories
        private readonly IUserResourceDownloadRepository _userResourceDownloadRepository;

        public UserResourceDownloadService(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IUserResourceDownloadRepository userResourceDownloadRepository
            )
        {
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _userResourceDownloadRepository = userResourceDownloadRepository;
            _unitOfWork = unitOfWork;
            _currentUserId = GetCurrentUserId();
        }

        #region Helpers
        
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var currentUserId))
            {
                return 0;
            }
            return currentUserId;
        }

        private void EnsureUserIsAuthenticated(int userId)
        {
            if (userId == 0)
            {
                throw new UnauthorizedAccessException(Resources.Messages.Errors.UserNotAuth);
            }
        }

        #endregion

        #region Create / Update

        public async Task RecordDownloadAsync(int resourceMaterialId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var existingDownload = await _userResourceDownloadRepository.GetResourceDownloadAsync(_currentUserId, resourceMaterialId);

            if (existingDownload != null)
            {
                _userResourceDownloadRepository.Update(existingDownload, _currentUserId);
            }
            else
            {
                var newDownload = new UserResourceDownload
                {
                    ResourceMaterialId = resourceMaterialId,
                };
                await _userResourceDownloadRepository.AddAsync(newDownload, _currentUserId);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        #endregion

        #region Read

        public async Task<bool> IsDownloaded(int resourceMaterialId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var downloadedResources = await _userResourceDownloadRepository.GetResourceDownloadAsync(_currentUserId, resourceMaterialId);
            return downloadedResources != null ? true : false;
        }

        #endregion
    }
}
