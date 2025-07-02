using AutoMapper;
using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;

namespace Lurnyx.WebApp
{
    // AutoMapper configuration
    internal partial class StartupConfigurer
    {
        /// <summary>
        /// Configure auto mapper
        /// </summary>
        private void ConfigureAutoMapper()
        {
            var mapperConfiguration = new MapperConfiguration(config =>
            {
                config.AddProfile(new AutoMapperProfileConfiguration());
            });

            this._services.AddSingleton(sp => mapperConfiguration.CreateMapper());
        }

        private class AutoMapperProfileConfiguration : Profile
        {
            public AutoMapperProfileConfiguration()
            {
                // User Mappings
                CreateMap<UserViewModel, User>()
                    .ForMember(dest => dest.Password, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

                CreateMap<User, UserViewModel>()
                    .ForMember(dest => dest.Password, opt => opt.Ignore())
                    .ForMember(dest => dest.ConfirmPassword, opt => opt.Ignore());

                // Training Category Mappings
                CreateMap<TrainingCategoryViewModel, TrainingCategory>()
                    .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                    .ForMember(dest => dest.CoverImageUrl, opt => opt.Ignore());
                CreateMap<TrainingCategory, TrainingCategoryViewModel>();

                // Training Mappings
                CreateMap<TrainingViewModel, Training>()
                   .ForMember(dest => dest.CoverImageUrl, opt => opt.Ignore())
                   .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                   .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                   .ForMember(dest => dest.UpdatedByUser, opt => opt.Ignore())
                   .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                   .ForMember(dest => dest.TrainingCategory, opt => opt.Ignore())
                   .ForMember(dest => dest.Topics, opt => opt.Ignore());
                CreateMap<Training, TrainingViewModel>()
                    .ForMember(dest => dest.Author,
                        opt => opt.MapFrom(src => (src.UpdatedByUser != null) ? $"{src.UpdatedByUser.LastName}, {src.UpdatedByUser.FirstName}" : "N/A"))
                    .ForMember(dest => dest.CategoryList, opt => opt.Ignore());

                // Topic Mappings
                CreateMap<TopicViewModel, Topic>()
                    .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                    .ForMember(dest => dest.CoverImageUrl, opt => opt.Ignore());
                CreateMap<Topic, TopicViewModel>();

                // Resource Material Mappings
                CreateMap<ResourceMaterial, ResourceMaterialViewModel>().ReverseMap();

                // Training Rating Mappings
                CreateMap<TrainingRating, TrainingRatingViewModel>()
                    .ForMember(dest => dest.Training, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedByUser, opt => opt.MapFrom(src => src.CreatedByUser))
                    .ForMember(dest => dest.CreatedByUser, opt => opt.MapFrom(src => src.CreatedByUser));
                CreateMap<TrainingRatingViewModel, TrainingRating>()
                    .ForMember(dest => dest.Training, opt => opt.Ignore())
                    .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore())
                    .ForMember(dest => dest.UpdatedByUser, opt => opt.Ignore())
                    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
            }
        }
    }
}
