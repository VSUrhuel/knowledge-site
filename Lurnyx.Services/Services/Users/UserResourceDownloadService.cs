using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Interfaces.Users;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces.Users;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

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

        #region Generic Helpers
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

        public async Task<bool> IsDownloaded(int resourceMaterialId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var downloadedResources = await _userResourceDownloadRepository.GetResourceDownloadAsync(_currentUserId, resourceMaterialId);
            return downloadedResources != null ? true : false;
            
        }

        public async Task AddUserResourceDownload(int resourceMaterialId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var userResourceDownload = new UserResourceDownload
            {
                ResourceMaterialId = resourceMaterialId,
            };
            await _userResourceDownloadRepository.AddAsync(userResourceDownload, _currentUserId);
        }

        public async Task UpdateUserResourceDownload(int resourceMaterialId)
        {
            EnsureUserIsAuthenticated(_currentUserId);
            var userResourceDownload = await _userResourceDownloadRepository.GetResourceDownloadAsync(_currentUserId, resourceMaterialId);
            _userResourceDownloadRepository.Update(userResourceDownload, _currentUserId);
        }
    }
}
