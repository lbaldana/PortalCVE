using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Application.DTOs
{
    public class UserPrivacyPolicyAcceptDto
    {
        public int Id { get; set; }
        public int PrivacyPolicyId { get; set; }
        public int UserId { get; set; }
        public DateTime AcceptDate { get; set; }
        public string UserHost { get; set; } = string.Empty;

    }
}



