namespace Lurnyx.WebApp.Models
{
    public class PaginationModel <T>
        where T : class
    {
        public List<T> Items { get; set; } = new List<T>();
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
        public string SearchQuery { get; set; } = string.Empty;
        public string RatingFilter { get; set; } = string.Empty;
        public string CategoryFilter { get; set; } = string.Empty;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}