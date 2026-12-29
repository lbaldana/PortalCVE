using System.ComponentModel.DataAnnotations;

namespace DataEntry.Auditing.Common;

public class BaseEntity
{
    #region methods

    public int CompareTo(BaseEntity? other) => other == null ? 1 : other!.Id.CompareTo(Id);

    #endregion

    #region properties

    [Required]
    [Key]
    public long Id { get; set; }
    
    [Required]
    public DateTime CreatedDate { get; set; }

    [Required]
    public DateTime? ModifiedDate { get; set; }

    #endregion
}
