using AutoMapper;
using Lurnyx.Data.Models;
using Lurnyx.Services.ServiceModels;
using Microsoft.Extensions.DependencyInjection;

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

            this._services.AddSingleton<IMapper>(sp => mapperConfiguration.CreateMapper());
        }

        private class AutoMapperProfileConfiguration : Profile
        {
            public AutoMapperProfileConfiguration()
            {
                CreateMap<UserViewModel, User>();
                CreateMap<User, UserViewModel>()
                    .ForMember(dest => dest.Password, opt => opt.Ignore())
                    .ForMember(dest => dest.ConfirmPassword, opt => opt.Ignore());
                CreateMap<TrainingCategory, TrainingCategoryViewModel>();
                CreateMap<TrainingCategoryViewModel, TrainingCategory>();
                CreateMap<Training, TrainingViewModel>()
                    .ForMember(dest => dest.CategoryName,
                        opt => opt.MapFrom(src => ((src.TrainingCategoryId == null) ? "Unassigned" : src.TrainingCategory.Name)))
                    .ForMember(dest => dest.Author,
                        opt => opt.MapFrom(src => $"{src.UpdatedByUser.LastName}, {src.UpdatedByUser.FirstName}"))
                    .ForMember(dest => dest.TrainingCatgories,
                        opt => opt.Ignore())
                    .ForMember(dest => dest.Topics,
                        opt => opt.MapFrom(src => src.Topics));

                CreateMap<TrainingViewModel, Training>()
                   .ForMember(dest => dest.UpdatedAt,
                       opt => opt.MapFrom(_ => DateTime.UtcNow)) 
                   .ForMember(dest => dest.Difficulty,
                       opt => opt.MapFrom(src => src.Difficulty))
                   .ForMember(dest => dest.IsFeatured,
                       opt => opt.MapFrom(src => src.IsFeatured))
                   .ForMember(dest => dest.UpdatedByUser,
                       opt => opt.Ignore());
                CreateMap<Topic, TopicViewModel>()
                    .ForMember(dest => dest.TrainingId, opt => opt.MapFrom(src => src.Training.Id))
                    .ForMember(dest => dest.Training, opt => opt.MapFrom(src => src.Training));
                CreateMap<TopicViewModel, Topic>();

            }
        }
    }
}
