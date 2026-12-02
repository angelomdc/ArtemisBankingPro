using AutoMapper;
using ABP.Application.DTOs.Users;
using ABP.Application.ViewModels.Users;

namespace ABP.Application.Mappings;

public class GeneralProfile : Profile
{
    public GeneralProfile()
    {
        CreateMap<CreateUserViewModel, CreateUserDto>();

        CreateMap<EditUserViewModel, EditUserDto>();

        CreateMap<UserDto, EditUserViewModel>()
            .ForMember(
                dest => dest.Password,
                opt => opt.Ignore())
            .ForMember(
                dest => dest.ConfirmPassword,
                opt => opt.Ignore())
            .ForMember(
                dest => dest.AdditionalBalance,
                opt => opt.Ignore());
    }
}
