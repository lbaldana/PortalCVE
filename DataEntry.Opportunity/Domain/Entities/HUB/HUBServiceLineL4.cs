using DataEntry.Auditing.Common.ServiceLine;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

[Table("ServiceLineL4", Schema = "HUB")]
public class HUBServiceLineL4 : BaseEntity
{
    #region properties

    [Required]
    public int SharePointId { get; set; }

    public string? ServiceLineL3 { get; set; } = string.Empty;

    public string? ServiceLineL4 { get; set; } = string.Empty;

    #endregion

}