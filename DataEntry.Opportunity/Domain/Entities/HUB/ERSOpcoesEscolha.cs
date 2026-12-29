using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities.HUB;

[Table("ERSOpcoesEscolha", Schema = "HUB")]
public class ERSOpcoesEscolha
{
    #region properties

    [Key]
    public long Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Lista { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Campo { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string NomeInterno { get; set; } = string.Empty;

    [StringLength(200)]
    public string? ColunaTabela { get; set; }
    
    [Required]
    [StringLength(30)]
    public string TipoCampo { get; set; } = string.Empty;

    [Required]
    public bool Obrigatorio { get; set; } = false;

    [StringLength(400)]
    public string? ValorPadrao { get; set; } = string.Empty;
    
    [Required]
    public bool PermitePreenchimento { get; set; } = false;

    [Required]
    public int Ordem { get; set; }

    [Required]
    [StringLength(400)]
    public string Opcao { get; set; } = string.Empty;

    // Texto da opção do campo pai nas listas em cascata (script 05)
    [StringLength(400)]
    public string? OpcaoPai { get; set; }

    #endregion
}
