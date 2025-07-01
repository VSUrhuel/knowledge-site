using AutoMapper;
using Lurnyx.Data.Interfaces.Trainings;
using Lurnyx.Data.Models;
using Lurnyx.Services.Interfaces;
using Lurnyx.Services.ServiceModels;
using Lurnyx.WebApp.Models;

namespace Lurnyx.Services.Services
{
    /// <summary>
    /// Service for handling public-facing queries, such as the main training catalog.
    /// </summary>
    public class HomeService : IHomeService
    {
        #region Fields and Constructor
        private readonly ITrainingRepository _trainingRepository;
        private readonly ITrainingCategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public HomeService(
            ITrainingRepository trainingRepository,
            ITrainingCategoryRepository categoryRepository,
            IMapper mapper)
        {
            _trainingRepository = trainingRepository ?? throw new ArgumentNullException(nameof(trainingRepository));
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }
        #endregion

        #region Read
        /// <summary>
        /// Gets a paginated and filtered list of trainings for display on the home page.
        /// All filtering and pagination is performed efficiently at the database level.
        /// </summary>
        public async Task<PaginationTrainingsViewModel> GetPaginatedTrainingsAsync(
            int pageNumber, int pageSize, string searchQuery, string ratingFilter, string categoryFilter)
        {
            // 1. Directly call the efficient, database-side filtering and pagination method.
            var paginatedTrainings = await _trainingRepository.GetPaginatedAndFilteredWithDetailsAsync(
                pageNumber, pageSize, searchQuery, ratingFilter, categoryFilter);

            // 2. Manually map the paginated list's contents to the view model type.
            var trainingViewModels = _mapper.Map<List<TrainingViewModel>>(paginatedTrainings.Items);
            var paginatedViewModels = new PaginatedList<TrainingViewModel>(
                trainingViewModels,
                paginatedTrainings.TotalCount,
                paginatedTrainings.PageNumber,
                pageSize);

            // 3. Get all categories for the filter dropdown.
            var allCategories = await _categoryRepository.GetAllAsync();

            // 4. Assemble the final view model to be sent to the UI.
            var viewModel = new PaginationTrainingsViewModel
            {
                Trainings = paginatedViewModels,
                AllCategories = _mapper.Map<List<TrainingCategoryViewModel>>(allCategories),
                CurrentSearchQuery = searchQuery,
                CurrentRatingFilter = ratingFilter,
                CurrentCategoryFilter = categoryFilter
            };

            return viewModel;
        }
        #endregion
    }
}
