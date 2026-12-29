# Implementação de Tabelas Auxiliares para Dropdowns de Cliente

## Visão Geral
Este documento descreve o plano de implementação para converter todos os dropdowns hardcoded em tabelas auxiliares no banco de dados, seguindo o padrão `Client.{Category}`.

## Dropdowns Identificados

### MenuSmartNet (Dados do CRM)

#### 1. Tipo de Documento
- **Campo**: `documentType`
- **Valores atuais**: CNPJ, CPF
- **Tabela proposta**: `Client.DocumentType`
- **Estrutura**:
  ```sql
  CREATE TABLE Client.DocumentType (
      Id INT PRIMARY KEY IDENTITY(1,1),
      Code VARCHAR(10) NOT NULL UNIQUE, -- 'CNPJ', 'CPF'
      Name VARCHAR(50) NOT NULL,        -- 'CNPJ', 'CPF'
      Description VARCHAR(200),
      IsActive BIT DEFAULT 1,
      CreatedAt DATETIME2 DEFAULT GETDATE(),
      UpdatedAt DATETIME2 DEFAULT GETDATE()
  );
  ```

#### 2. Programa do Cliente
- **Campo**: `programaCliente`
- **Valores atuais**: Deloitte Private, Growth, Global Strategic, Global Crow Jewels, Target Regiões
- **Tabela proposta**: `Client.ClientProgram`
- **Estrutura**:
  ```sql
  CREATE TABLE Client.ClientProgram (
      Id INT PRIMARY KEY IDENTITY(1,1),
      Code VARCHAR(50) NOT NULL UNIQUE,
      Name VARCHAR(100) NOT NULL,
      Description VARCHAR(200),
      IsActive BIT DEFAULT 1,
      CreatedAt DATETIME2 DEFAULT GETDATE(),
      UpdatedAt DATETIME2 DEFAULT GETDATE()
  );
  ```

#### 3. Situação
- **Campo**: `situacao`
- **Valores atuais**: Ativa, Inativa
- **Tabela proposta**: `Client.Status`
- **Estrutura**:
  ```sql
  CREATE TABLE Client.Status (
      Id INT PRIMARY KEY IDENTITY(1,1),
      Code VARCHAR(20) NOT NULL UNIQUE, -- 'ACTIVE', 'INACTIVE'
      Name VARCHAR(50) NOT NULL,        -- 'Ativa', 'Inativa'
      Description VARCHAR(200),
      IsActive BIT DEFAULT 1,
      CreatedAt DATETIME2 DEFAULT GETDATE(),
      UpdatedAt DATETIME2 DEFAULT GETDATE()
  );
  ```

#### 4. Categoria de Cliente Privado
- **Campo**: `categoriaClientePrivado`
- **Valores atuais**: Family Company, Private Company, Private Equity, Scale Ups
- **Tabela proposta**: `Client.PrivateClientCategory`
- **Estrutura**:
  ```sql
  CREATE TABLE Client.PrivateClientCategory (
      Id INT PRIMARY KEY IDENTITY(1,1),
      Code VARCHAR(50) NOT NULL UNIQUE,
      Name VARCHAR(100) NOT NULL,
      Description VARCHAR(200),
      IsActive BIT DEFAULT 1,
      CreatedAt DATETIME2 DEFAULT GETDATE(),
      UpdatedAt DATETIME2 DEFAULT GETDATE()
  );
  ```

### MenuPortal (Dados do Portal)

#### 5. Category
- **Campo**: `category`
- **Valores atuais**: Audit Client, Audit Target, Relationship Client
- **Tabela proposta**: `Client.Category`
- **Estrutura**:
  ```sql
  CREATE TABLE Client.Category (
      Id INT PRIMARY KEY IDENTITY(1,1),
      Code VARCHAR(50) NOT NULL UNIQUE,
      Name VARCHAR(100) NOT NULL,
      Description VARCHAR(200),
      IsActive BIT DEFAULT 1,
      CreatedAt DATETIME2 DEFAULT GETDATE(),
      UpdatedAt DATETIME2 DEFAULT GETDATE()
  );
  ```

## Dropdowns já implementados (manter estrutura atual)

### MenuSmartNet
- **Localização**: Já usa `dropdownOptions.localizations` (tabela `Localization`)
- **Tipo de Organização**: Já usa `dropdownOptions.organizationTypes` (tabela `OrganizationType`)

### MenuPortal
- **Tipo de Controladora**: Já usa `dropdownOptions.controllerTypes` (tabela `ControllerType`)

## Implementação Backend

### 1. Entidades (Domain/Entities)

```csharp
// DataEntry.Client/Domain/Entities/ClientDocumentType.cs
public class ClientDocumentType
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// DataEntry.Client/Domain/Entities/ClientProgram.cs
public class ClientProgram
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// DataEntry.Client/Domain/Entities/ClientStatus.cs
public class ClientStatus
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// DataEntry.Client/Domain/Entities/ClientPrivateClientCategory.cs
public class ClientPrivateClientCategory
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// DataEntry.Client/Domain/Entities/ClientCategory.cs
public class ClientCategory
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### 2. DTOs (Application/DTOs)

```csharp
// DataEntry.Client/Application/DTOs/ClientDocumentTypeDto.cs
public class ClientDocumentTypeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

// DataEntry.Client/Application/DTOs/ClientProgramDto.cs
public class ClientProgramDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

// DataEntry.Client/Application/DTOs/ClientStatusDto.cs
public class ClientStatusDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

// DataEntry.Client/Application/DTOs/ClientPrivateClientCategoryDto.cs
public class ClientPrivateClientCategoryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

// DataEntry.Client/Application/DTOs/ClientCategoryDto.cs
public class ClientCategoryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
```

### 3. Interfaces (Domain/Interfaces/Repositories)

```csharp
// DataEntry.Client/Domain/Interfaces/Repositories/IClientDocumentTypeRepository.cs
public interface IClientDocumentTypeRepository : IGenericRepository<ClientDocumentType>
{
    Task<IEnumerable<ClientDocumentType>> GetActiveAsync();
}

// DataEntry.Client/Domain/Interfaces/Repositories/IClientProgramRepository.cs
public interface IClientProgramRepository : IGenericRepository<ClientProgram>
{
    Task<IEnumerable<ClientProgram>> GetActiveAsync();
}

// DataEntry.Client/Domain/Interfaces/Repositories/IClientStatusRepository.cs
public interface IClientStatusRepository : IGenericRepository<ClientStatus>
{
    Task<IEnumerable<ClientStatus>> GetActiveAsync();
}

// DataEntry.Client/Domain/Interfaces/Repositories/IClientPrivateClientCategoryRepository.cs
public interface IClientPrivateClientCategoryRepository : IGenericRepository<ClientPrivateClientCategory>
{
    Task<IEnumerable<ClientPrivateClientCategory>> GetActiveAsync();
}

// DataEntry.Client/Domain/Interfaces/Repositories/IClientCategoryRepository.cs
public interface IClientCategoryRepository : IGenericRepository<ClientCategory>
{
    Task<IEnumerable<ClientCategory>> GetActiveAsync();
}
```

### 4. Repositórios (Infrastructure/Repositories)

```csharp
// DataEntry.Infrastructure/Repositories/ClientDocumentTypeRepository.cs
public class ClientDocumentTypeRepository : GenericRepository<ClientDocumentType>, IClientDocumentTypeRepository
{
    public ClientDocumentTypeRepository(DataEntryDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ClientDocumentType>> GetActiveAsync()
    {
        return await _context.Set<ClientDocumentType>()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }
}

// Implementar os outros repositórios seguindo o mesmo padrão...
```

### 5. Configurações (Infrastructure/Persistence/Configurations/Client)

```csharp
// DataEntry.Infrastructure/Persistence/Configurations/Client/ClientDocumentTypeConfiguration.cs
public class ClientDocumentTypeConfiguration : IEntityTypeConfiguration<ClientDocumentType>
{
    public void Configure(EntityTypeBuilder<ClientDocumentType> builder)
    {
        builder.ToTable("DocumentType", "Client");
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(10);
            
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.Property(x => x.Description)
            .HasMaxLength(200);
            
        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);
            
        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETDATE()");
            
        builder.Property(x => x.UpdatedAt)
            .HasDefaultValueSql("GETDATE()");
            
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

// Implementar as outras configurações seguindo o mesmo padrão...
```

### 6. Serviços (Application/Services)

```csharp
// DataEntry.Client/Application/Services/ClientDocumentTypeService.cs
public class ClientDocumentTypeService : GenericApplicationService<ClientDocumentType, ClientDocumentTypeDto>, IClientDocumentTypeService
{
    private readonly IClientDocumentTypeRepository _repository;

    public ClientDocumentTypeService(IClientDocumentTypeRepository repository, IMapper mapper) 
        : base(repository, mapper)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ClientDocumentTypeDto>> GetActiveOptionsAsync()
    {
        var activeOptions = await _repository.GetActiveAsync();
        return _mapper.Map<IEnumerable<ClientDocumentTypeDto>>(activeOptions);
    }
}

// Implementar os outros serviços seguindo o mesmo padrão...
```

### 7. Atualizar ClientService

```csharp
// DataEntry.Client/Application/Services/ClientService.cs
public class ClientService : IClientService
{
    // ... outros métodos existentes ...

    public async Task<IEnumerable<ClientDocumentTypeDto>> GetDocumentTypeOptionsAsync()
    {
        return await _clientDocumentTypeService.GetActiveOptionsAsync();
    }

    public async Task<IEnumerable<ClientProgramDto>> GetClientProgramOptionsAsync()
    {
        return await _clientProgramService.GetActiveOptionsAsync();
    }

    public async Task<IEnumerable<ClientStatusDto>> GetClientStatusOptionsAsync()
    {
        return await _clientStatusService.GetActiveOptionsAsync();
    }

    public async Task<IEnumerable<ClientPrivateClientCategoryDto>> GetPrivateClientCategoryOptionsAsync()
    {
        return await _clientPrivateClientCategoryService.GetActiveOptionsAsync();
    }

    public async Task<IEnumerable<ClientCategoryDto>> GetClientCategoryOptionsAsync()
    {
        return await _clientCategoryService.GetActiveOptionsAsync();
    }
}
```

### 8. Atualizar ClientController

```csharp
// DataEntry.Presentation/Controllers/Client/ClientController.cs
[HttpGet("dropdown-options")]
public async Task<ActionResult> GetDropdownOptions()
{
    try
    {
        var localizations = await _clientService.GetLocalizationOptionsAsync();
        var organizationTypes = await _clientService.GetOrganizationTypeOptionsAsync();
        var controllerTypes = await _clientService.GetControllerTypeOptionsAsync();
        var statusOptions = await _clientService.GetPortalDataStatusOptionsAsync();
        
        // Novos dropdowns
        var documentTypes = await _clientService.GetDocumentTypeOptionsAsync();
        var clientPrograms = await _clientService.GetClientProgramOptionsAsync();
        var clientStatuses = await _clientService.GetClientStatusOptionsAsync();
        var privateClientCategories = await _clientService.GetPrivateClientCategoryOptionsAsync();
        var clientCategories = await _clientService.GetClientCategoryOptionsAsync();

        return Ok(new
        {
            localizations,
            organizationTypes,
            controllerTypes,
            statusOptions,
            documentTypes,
            clientPrograms,
            clientStatuses,
            privateClientCategories,
            clientCategories
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Erro ao buscar opções de dropdown");
        return StatusCode(500, new { message = "Erro interno do servidor." });
    }
}
```

## Implementação Frontend

### 1. Atualizar tipos (types/clientTypes.ts)

```typescript
// DataEntry.Frontend/src/types/clientTypes.ts
export interface DropdownOptionsResponse {
    localizations: Array<{ id: number; name: string; isoCode?: string }>;
    organizationTypes: Array<{ id: number; name: string; code?: string }>;
    controllerTypes: Array<{ id: number; name: string; code?: string }>;
    statusOptions: Array<{ id: number; name: string; code?: string }>;
    
    // Novos dropdowns
    documentTypes: Array<{ id: number; name: string; code: string }>;
    clientPrograms: Array<{ id: number; name: string; code: string }>;
    clientStatuses: Array<{ id: number; name: string; code: string }>;
    privateClientCategories: Array<{ id: number; name: string; code: string }>;
    clientCategories: Array<{ id: number; name: string; code: string }>;
}
```

### 2. Atualizar MenuSmartNet

```typescript
// DataEntry.Frontend/src/ui/components/MenuSmartNet/MenuSmartNet.tsx
interface MenuSmartNetProps {
    // ... outros props ...
    dropdownOptions?: {
        localizations: Array<{ id: number; name: string; isoCode?: string }>;
        organizationTypes: Array<{ id: number; name: string; code?: string }>;
        documentTypes: Array<{ id: number; name: string; code: string }>;
        clientPrograms: Array<{ id: number; name: string; code: string }>;
        clientStatuses: Array<{ id: number; name: string; code: string }>;
        privateClientCategories: Array<{ id: number; name: string; code: string }>;
    } | null;
}

// No JSX, substituir os MenuItems hardcoded:
<Select value={documentType} onChange={(e) => handleDocumentTypeChange(e.target.value)}>
    <MenuItem value="">Selecione</MenuItem>
    {dropdownOptions?.documentTypes?.map((docType) => (
        <MenuItem key={docType.id} value={docType.code}>
            {docType.name}
        </MenuItem>
    ))}
</Select>

<Select value={data.programaCliente} onChange={(e) => handleFieldChange('programaCliente', e.target.value)}>
    <MenuItem value="">Selecione uma opção</MenuItem>
    {dropdownOptions?.clientPrograms?.map((program) => (
        <MenuItem key={program.id} value={program.code}>
            {program.name}
        </MenuItem>
    ))}
</Select>

<Select value={data.situacao} onChange={(e) => handleFieldChange('situacao', e.target.value)}>
    <MenuItem value="">Selecione uma opção</MenuItem>
    {dropdownOptions?.clientStatuses?.map((status) => (
        <MenuItem key={status.id} value={status.code}>
            {status.name}
        </MenuItem>
    ))}
</Select>

<Select value={data.categoriaClientePrivado} onChange={(e) => handleFieldChange('categoriaClientePrivado', e.target.value)}>
    <MenuItem value="">Selecione uma opção</MenuItem>
    {dropdownOptions?.privateClientCategories?.map((category) => (
        <MenuItem key={category.id} value={category.code}>
            {category.name}
        </MenuItem>
    ))}
</Select>
```

### 3. Atualizar MenuPortal

```typescript
// DataEntry.Frontend/src/ui/components/MenuPortal/MenuPortal.tsx
interface DropdownOptions {
    localizations: DropdownOption[];
    controllerTypes: DropdownOption[];
    statusOptions: DropdownOption[];
    clientCategories: Array<{ id: number; name: string; code: string }>;
}

// No JSX, substituir o MenuItem hardcoded:
<Select value={sanitizedData.category} onChange={(e) => handleFieldChange('category', e.target.value)}>
    <MenuItem value="">Selecione uma opção</MenuItem>
    {dropdownOptions?.clientCategories?.map((category) => (
        <MenuItem key={category.id} value={category.code}>
            {category.name}
        </MenuItem>
    ))}
</Select>
```

## Dados Iniciais (Seed Data)

### 1. Script SQL para inserir dados iniciais

```sql
-- Client.DocumentType
INSERT INTO Client.DocumentType (Code, Name, Description) VALUES
('CNPJ', 'CNPJ', 'Cadastro Nacional da Pessoa Jurídica'),
('CPF', 'CPF', 'Cadastro de Pessoa Física');

-- Client.ClientProgram
INSERT INTO Client.ClientProgram (Code, Name, Description) VALUES
('DELOITTE_PRIVATE', 'Deloitte Private', 'Programa para clientes privados'),
('GROWTH', 'Growth', 'Programa de crescimento'),
('GLOBAL_STRATEGIC', 'Global Strategic', 'Programa estratégico global'),
('GLOBAL_CROW_JEWELS', 'Global Crow Jewels', 'Programa global de joias da coroa'),
('TARGET_REGIOES', 'Target Regiões', 'Programa focado em regiões específicas');

-- Client.Status
INSERT INTO Client.Status (Code, Name, Description) VALUES
('ACTIVE', 'Ativa', 'Cliente ativo'),
('INACTIVE', 'Inativa', 'Cliente inativo');

-- Client.PrivateClientCategory
INSERT INTO Client.PrivateClientCategory (Code, Name, Description) VALUES
('FAMILY_COMPANY', 'Family Company', 'Empresa familiar'),
('PRIVATE_COMPANY', 'Private Company', 'Empresa privada'),
('PRIVATE_EQUITY', 'Private Equity', 'Private equity'),
('SCALE_UPS', 'Scale Ups', 'Empresas em escala');

-- Client.Category
INSERT INTO Client.Category (Code, Name, Description) VALUES
('AUDIT_CLIENT', 'Audit Client', 'Cliente de auditoria'),
('AUDIT_TARGET', 'Audit Target', 'Alvo de auditoria'),
('RELATIONSHIP_CLIENT', 'Relationship Client', 'Cliente de relacionamento');
```

## Migrações

### 1. Criar migração para as novas tabelas

```bash
# No projeto DataEntry.Infrastructure
dotnet ef migrations add AddClientDropdownTables
```

### 2. Aplicar migração

```bash
dotnet ef database update
```

## Ordem de Implementação

1. **Backend**:
   - Criar entidades
   - Criar DTOs
   - Criar interfaces de repositório
   - Implementar repositórios
   - Criar configurações do Entity Framework
   - Implementar serviços
   - Atualizar ClientService e ClientController
   - Criar e aplicar migração
   - Inserir dados iniciais

2. **Frontend**:
   - Atualizar tipos
   - Atualizar MenuSmartNet
   - Atualizar MenuPortal
   - Testar funcionalidade

## Benefícios da Implementação

1. **Flexibilidade**: Valores podem ser alterados sem recompilar o código
2. **Manutenibilidade**: Centralização dos dados de referência
3. **Auditoria**: Rastreamento de mudanças nos valores
4. **Internacionalização**: Suporte para múltiplos idiomas
5. **Validação**: Controle de integridade referencial
6. **Performance**: Cache de opções no frontend

## Considerações Futuras

1. **Cache**: Implementar cache Redis para as opções de dropdown
2. **Internacionalização**: Adicionar suporte para múltiplos idiomas
3. **Auditoria**: Implementar log de mudanças nos valores
4. **Validação**: Adicionar regras de negócio específicas
5. **API**: Criar endpoints CRUD para gerenciar os valores
6. **Interface**: Criar telas administrativas para gerenciar os dropdowns 