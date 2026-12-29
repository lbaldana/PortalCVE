using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Application.DTOs
{
    public class UserSystemProfileDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SystemProfileId { get; set; }

        public virtual UserDto? User { get; set; }

        public virtual SystemProfileDto? SystemProfile { get; set; }


    }
}


