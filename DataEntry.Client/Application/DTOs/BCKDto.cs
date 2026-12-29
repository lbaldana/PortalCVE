using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para BCK (Background Check)
    /// </summary>
    public class BCKDto
    {
        public int Id { get; set; }
        public string Business { get; set; } = string.Empty;
        public int? BCKTypeId { get; set; }

        public int? ClientId { get; set; }

        public DateTime? LastUpdate { get; set; }
        public BCKTypesDto? BCKType { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? BCKID_SN { get; set; }
        public DateTime? BCKCreation_SN { get; set; }
        public DateTime? BCKFinalization_SN { get; set; }

        //public List<BCKPersonDto> BCKPersons { get; set; }
    }
}
