namespace Lurnyx.WebApp.Models.UserViewModel
{
    public class TrainingCard
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Instructor { get; set; }
        public string Category { get; set; }
        public string Status { get; set; } // "On Going", "Completed", "New"
        public string ImageUrl { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public string Description { get; set; }
    }
}
