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
                CreateMap<Training, TrainingViewModel>();
                CreateMap<TrainingViewModel, Training>();

            }
        }
    }
}
