using AutoMapper;
using Lurnyx.Data.Interfaces;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Resources.Constants;
using Lurnyx.Resources.Helpers;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Lurnyx.Services.Services
{
    public class HomeService : IHomeService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _trainingRepository;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService;


        public HomeService(
            ITrainingRepository trainingRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IFileStorageService fileStorageService)
        {
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
        }
        #endregion

        #region Read
        public async Task<List<TrainingViewModel>> GetTrainingBySearchQueryAsync(
        string searchQuery, string ratingFilter, string categoryFilter)
        {
            var query = _trainingRepository.GetTrainingsWithDetails();

            // Apply filters at the database level
            if (!string.IsNullOrEmpty(searchQuery))
                query = query.Where(t => t.Title.Contains(searchQuery));

            if (!string.IsNullOrEmpty(ratingFilter) && int.TryParse(ratingFilter, out int minRating))
                query = query.Where(t => t.Ratings.Average(r => r.Rating) >= minRating);

            if (!string.IsNullOrEmpty(categoryFilter))
                query = query.Where(t => t.TrainingCategory.Name == categoryFilter);

            var filteredTrainings = await query.ToListAsync();
            return _mapper.Map<List<TrainingViewModel>>(filteredTrainings);
        }
        #endregion
    }
}
