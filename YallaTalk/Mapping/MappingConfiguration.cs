using Mapster;
using YallaTalk.Consts;
using YallaTalk.Contracts.Account.Responses;
using YallaTalk.Contracts.Auth.Requests;
using YallaTalk.Models;

namespace YallaTalk.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {

            // You Make Manual Mapping  Property Name Is Different

            config.NewConfig<RegisterRequest, ApplicationUser>()
                .Map(dest => dest.UserName, src => src.Email);

            config.NewConfig<ApplicationUser, UserProfileResponse>()
                .Map(dest => dest.HasPassword, src => src.PasswordHash != null);

            config.NewConfig<ApplicationUser, UserProfileResponse>()
                .Map(dest => dest.ImageProfileUrl,
                src => string.IsNullOrEmpty(src.ImageProfile) ? null : $"/{ImageProfileSettings.StoredFolderName}/{src.ImageProfile}");
        }
    }
}
