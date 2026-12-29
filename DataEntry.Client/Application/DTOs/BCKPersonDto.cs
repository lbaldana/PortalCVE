namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para criação/atualização de pessoas do BCK
    /// Inclui dados da Person + dados do BCKPerson + contatos
    /// </summary>
    public class CreateBCKPersonDto
    {
        // ID do BCKPerson (para atualizações)
        public int? BCKPersonID { get; set; }
        
        // ID da Person (opcional - se > 0, pessoa já existe; se 0 ou null, criar nova pessoa)
        public int? PersonID { get; set; }
        
        // Dados da Person (obrigatórios para criação)
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public int? DocumentTypeID { get; set; }
        
        // Dados do BCKPerson
        public int ClientID { get; set; }
        public int BCKPersonnelTypeId { get; set; }
        public string? Description { get; set; }
        public int BCKId { get; set; }

        public DateTime? Date_Expiration_BCK_Normal { get; set; }
        public DateTime? Date_Expiration_BCK_Adicional { get; set; }
        public DateTime? Date_Expiration_BCK_Sancoes { get; set; }

        // Contatos da pessoa (opcional)
        public List<CreatePersonContactDto>? Contacts { get; set; }
    }

    /// <summary>
    /// DTO para criação de contatos da pessoa
    /// </summary>
    public class CreatePersonContactDto
    {
        public int PersonID { get; set; }
        public int ContactsTypeID { get; set; }
        public string ContactValue { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// DTO para retorno de dados completos do BCKPerson
    /// Inclui dados da Person + dados do BCKPerson + relacionamentos
    /// </summary>
    public class BCKPersonDto
    {
        public int BCKPersonID { get; set; }
        public int PersonID { get; set; }
        public int ClientID { get; set; }
        public int BCKPersonnelTypeId { get; set; }
        public string? Description { get; set; }
        public int BCKId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public DateTime? Date_Expiration_BCK_Normal { get; set; }
        public DateTime? Date_Expiration_BCK_Adicional { get; set; }
        public DateTime? Date_Expiration_BCK_Sancoes { get; set; }

        // Dados da Person (preenchidos via relacionamento)
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public int? DocumentTypeID { get; set; }
        
        // Dados do tipo de pessoal (preenchidos via relacionamento)
        public string PersonnelTypeName { get; set; } = string.Empty;
        public string PersonnelTypeCode { get; set; } = string.Empty;
        
        // Contatos da pessoa (preenchidos via relacionamento)
        public List<PersonContactDto> Contacts { get; set; } = new();
    }

    /// <summary>
    /// DTO para contatos da pessoa (leitura)
    /// </summary>
    public class PersonContactDto
    {
        public int PersonContactID { get; set; }
        public int PersonID { get; set; }
        public int ContactsTypeID { get; set; }
        public string ContactValue { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        
        // Dados do tipo de contato (preenchidos via relacionamento)
        public string ContactTypeName { get; set; } = string.Empty;
        public string ContactTypeCode { get; set; } = string.Empty;
        
        // Indica se o contato veio do backend (somente leitura) ou foi adicionado pelo usuário
        public bool isFromBackend { get; set; } = false;
    }
}
