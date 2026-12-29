using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.DTOs.User;
using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Identity.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // Mapeamentos de User/UserDto ficam em IdentityProfile
        }
    }
}
