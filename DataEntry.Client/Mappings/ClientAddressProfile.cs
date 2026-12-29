using AutoMapper;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;

namespace DataEntry.Client.Mappings
{
    /// <summary>
    /// Profile para mapeamentos relacionados a endereços de clientes
    /// </summary>
    public class ClientAddressProfile : Profile
    {
        public ClientAddressProfile()
        {
            // Mapeamento: ClientInfo (entidade) -> ClientAddressDto
            CreateMap<ClientInfo, ClientAddressDto>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address ?? string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City ?? string.Empty))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State ?? string.Empty))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.PostalCode ?? string.Empty))
                .ForMember(dest => dest.CountryId, opt => opt.MapFrom(src => src.CountryID));

            // Mapeamento: ClientInfoDto -> ClientAddressDto
            CreateMap<ClientInfoDto, ClientAddressDto>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address ?? string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City ?? string.Empty))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State ?? string.Empty))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.PostalCode ?? string.Empty))
                .ForMember(dest => dest.CountryId, opt => opt.MapFrom(src => src.CountryID != null ? src.CountryID : (int?)null));

            // Mapeamento: ClientAddressDto -> ClientInfo (para atualizações)
            CreateMap<ClientAddressDto, ClientInfo>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.PostalCode))
                .ForMember(dest => dest.CountryID, opt => opt.MapFrom(src => src.CountryId));

            // Mapeamento: ClientAddressDto -> ClientInfoDto (para atualizações)
            CreateMap<ClientAddressDto, ClientInfoDto>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.PostalCode))
                .ForMember(dest => dest.CountryID, opt => opt.MapFrom(src => 
                    src.CountryId.HasValue ? new { Id = src.CountryId.Value } : null));
        }
    }
}
