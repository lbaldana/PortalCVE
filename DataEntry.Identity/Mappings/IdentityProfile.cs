using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;

public class IdentityProfile : Profile
{
    public IdentityProfile()
    {

        CreateMap<UserAlertNotification, UserAlertNotificationDto>();
        CreateMap<UserAlertNotificationDto, UserAlertNotification>();


        CreateMap<UserPrivacyPolicyAccept, UserPrivacyPolicyAcceptDto>();
        CreateMap<UserPrivacyPolicyAcceptDto, UserPrivacyPolicyAccept>();

        CreateMap<PrivacyPolicy, PrivacyPolicyDto>();
        CreateMap<PrivacyPolicyDto, PrivacyPolicy>();


        CreateMap<Permission, PermissionDto>();
        CreateMap<PermissionDto, Permission>();

        CreateMap<SystemProfile, SystemProfileDto>();
        CreateMap<SystemProfileDto, SystemProfile>();

        CreateMap<SystemProfilePermission, SystemProfilePermissionDto>();
        CreateMap<SystemProfilePermissionDto, SystemProfilePermission>();

        CreateMap<UserDto, User>();

        // Mapping para Area
        CreateMap<Area, AreaDto>();
        CreateMap<AreaDto, Area>();

        // Mapping para usuários ativos
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserID))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Function, opt => opt.MapFrom(src => src.Function))
            .ForMember(dest => dest.Area, opt => opt.MapFrom(src => src.Area)) // Mapear a entidade Area completa
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

        CreateMap<UserSystemProfile, UserSystemProfileDto>();
        CreateMap<UserSystemProfileDto, UserSystemProfile>();

        CreateMap<DocumentsType, DocumentsTypeDto>();
        CreateMap<DocumentsTypeDto, DocumentsType>();

        CreateMap<ContactsType, ContactsTypeDto>();
        CreateMap<ContactsTypeDto, ContactsType>();
    }
}
