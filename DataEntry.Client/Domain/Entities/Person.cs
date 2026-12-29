using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Entidade central para dados pessoais - Modelo agnóstico
    /// Pessoas externas que podem ter múltiplos cargos e contatos centralizados
    /// </summary>
    [Table("Person", Schema = "Client")]
    public class Person
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único da pessoa
        /// </summary>
        [Key]
        public int PersonID { get; set; }
        
        #endregion

        #region Informações Pessoais
        
        /// <summary>
        /// Primeiro nome da pessoa
        /// </summary>
        [Required]
        [StringLength(255)]
        public string FirstName { get; set; } = string.Empty;
        
        /// <summary>
        /// Nome do meio da pessoa
        /// </summary>
        [StringLength(100)]
        public string? MiddleName { get; set; }
        
        /// <summary>
        /// Sobrenome da pessoa
        /// </summary>
        [StringLength(100)]
        public string? LastName { get; set; }
        
        /// <summary>
        /// Número do documento de identificação
        /// </summary>
        [Required]
        [StringLength(20)]
        public string DocumentNumber { get; set; } = string.Empty;
        
        #endregion

        #region Chaves Estrangeiras
        
        /// <summary>
        /// Tipo do documento de identificação (CPF, CNPJ, NIF)
        /// </summary>
        public int? DocumentTypeID { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Indica se a pessoa está ativa
        /// </summary>
        public bool IsActive { get; set; }
        
        #endregion

        #region Auditoria
        
        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
        
        #endregion

        #region Navegação
        
        // Navegação para DocumentsType será configurada no DataEntry.Infrastructure
        // através das configurações do Entity Framework (cross-context)
        
        /// <summary>
        /// Coleção de pessoas do BCK (executivos do cliente)
        /// </summary>
        public virtual ICollection<BCKPerson> BCKPeople { get; set; } = new List<BCKPerson>();
        
        /// <summary>
        /// Coleção de contatos da pessoa
        /// </summary>
        public virtual ICollection<PersonContacts> PersonContacts { get; set; } = new List<PersonContacts>();
        
        #endregion
    }
} 