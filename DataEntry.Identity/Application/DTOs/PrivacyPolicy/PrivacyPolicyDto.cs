using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Application.DTOs
{
    public class PrivacyPolicyDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int CreateUserId { get; set; }
        public bool Active { get; set; }

        public virtual UserDto? User { get; set; }


    }
}


