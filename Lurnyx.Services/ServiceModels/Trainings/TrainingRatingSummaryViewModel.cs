using Lurnyx.Services.ServiceModels;

public class TrainingRatingSummaryViewModel
{
    public double AverageRating { get; set; }
    public int RatingCount { get; set; }
    public TrainingRatingViewModel UserRating { get; set; }
}