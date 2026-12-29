using System.ComponentModel.DataAnnotations;

namespace DataEntry.Auditing.Common.ServiceLine;

public class BaseEntity
{
    #region methods

    public int CompareTo(BaseEntity? other) => other == null ? 1 : other!.Id.CompareTo(Id);

    #endregion

    #region properties

    [Required]
    [Key]
    public long Id { get; set; }
    
    #endregion
}
