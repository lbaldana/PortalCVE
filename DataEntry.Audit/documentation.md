# DataEntry.Audit - Documentação

## Visão Geral

Este bounded context é responsável por **capturar e armazenar logs de auditoria** das operações realizadas no sistema DataEntry. Fornece rastreamento automático de mudanças em entidades específicas através de interceptação dos SaveChanges do Entity Framework.

## Arquitetura

### Domain Layer
- **Entities/**: `AuditEntry` - entidade principal que armazena os logs de auditoria
- **ValueObjects/**: Objetos de valor imutáveis relacionados à auditoria
- **Services/**: `AuditDomainService` - lógica de negócio para gerenciamento de auditoria
- **Interfaces/**: `IAuditDomainService`, `IAuditEntryRepository` - contratos e abstrações
- **Enums/**: `AuditableEntity`, `AuditAction` - enumerações type-safe

### Application Layer  
- **Services/**: Orquestração e casos de uso de auditoria
- **DTOs/**: Contratos de entrada/saída para auditoria
- **Interfaces/**: Contratos da camada de aplicação

## Entidades Principais

### AuditEntry
Entidade que armazena um log de auditoria com:
- **Id**: Identificador único do log
- **Action**: Tipo de ação (Create, Update, Delete)
- **EntityName**: Nome da entidade auditada
- **EntityId**: ID da entidade afetada
- **TableName**: Nome da tabela no banco
- **OldValues**: Valores anteriores (JSON)
- **NewValues**: Valores novos (JSON)
- **ChangedProperties**: Propriedades modificadas (JSON)
- **Timestamp**: Data/hora da operação
- **UserId**: ID do usuário (quando disponível)
- **UserName**: Nome do usuário (quando disponível)

## Funcionalidades Type-Safe

### AuditableEntity Enum
Enum que define quais entidades podem ser auditadas de forma type-safe:

```csharp
public enum AuditableEntity
{
    ClientInfo = 1,  // Informações de clientes
    User = 2,        // Usuários do sistema
    Category = 3,    // Categorias
    BCK = 4,         // Informações BCK
    Person = 5       // Pessoas
}
```

### Métodos Type-Safe vs String (compatibilidade)

```csharp
// ✅ RECOMENDADO - Type-safe
auditService.EnableAuditForEntity(AuditableEntity.User);
auditService.DisableAuditForEntity(AuditableEntity.Category);
bool isEnabled = auditService.IsAuditEnabled(AuditableEntity.ClientInfo);

// ⚠️  COMPATIBILIDADE - String (legacy)
auditService.EnableAuditForEntity("User");
auditService.DisableAuditForEntity("Category");
bool isEnabled = auditService.IsAuditEnabled("ClientInfo");
```

## Regras de Negócio

### Interceptação Automática
- **Intercepta TODOS** os `SaveChanges()` do Entity Framework
- **Audita APENAS** entidades explicitamente habilitadas
- **Evita recursão** ignorando mudanças nas próprias entidades de auditoria

### Configuração Dinâmica
- Entidades podem ser habilitadas/desabilitadas em runtime
- Configuração centralizada via enum type-safe
- Fallback para strings para compatibilidade com código legado

### Captura de Dados
- **Create**: Captura apenas valores novos
- **Update**: Captura valores antigos, novos e propriedades modificadas
- **Delete**: Captura apenas valores antigos

## Integração

### Dependências
- **DataEntry.Shared**: Funcionalidades compartilhadas (`IUnitOfWork`, `IRepository`)
- **DataEntry.Infrastructure**: Persistência e interceptor (`AuditSaveChangesInterceptor`)

### Configuração no Sistema
1. **Interceptor registrado** no `Program.cs`:
```csharp
builder.Services.AddDbContext<DataEntryDbContext>((serviceProvider, options) =>
{
    options.UseSqlServer(connectionString);
    options.AddInterceptors(new AuditSaveChangesInterceptor());
});
```

2. **Serviços registrados** no DI:
```csharp
builder.Services.AddScoped<IAuditDomainService, AuditDomainService>();
builder.Services.AddScoped<IAuditEntryRepository, AuditEntryRepository>();
```

## Configuração

### Adicionando Nova Entidade Auditável

1. **Adicionar no enum**:
```csharp
public enum AuditableEntity
{
    // ... existentes
    MinhaNovaEntidade = 6
}
```

2. **Habilitar a auditoria**:
```csharp
// No startup ou quando necessário
auditService.EnableAuditForEntity(AuditableEntity.MinhaNovaEntidade);
```

### Configuração Inicial
Por padrão, apenas `ClientInfo` está habilitada. Para habilitar outras:

```csharp
// No constructor do AuditDomainService ou via configuração
private readonly HashSet<AuditableEntity> _auditEnabledEntities = new()
{
    AuditableEntity.ClientInfo,
    AuditableEntity.User,       // Adicionar se necessário
    AuditableEntity.Category    // Adicionar se necessário
};
```

## Exemplos de Uso

### Habilitando Auditoria Type-Safe
```csharp
public class ClientController : ControllerBase
{
    private readonly IAuditDomainService _auditService;
    
    public ClientController(IAuditDomainService auditService)
    {
        _auditService = auditService;
        
        // Habilita auditoria type-safe
        _auditService.EnableAuditForEntity(AuditableEntity.User);
        _auditService.EnableAuditForEntity(AuditableEntity.Category);
    }
}
```

### Verificando Status de Auditoria
```csharp
// Type-safe
if (_auditService.IsAuditEnabled(AuditableEntity.ClientInfo))
{
    // Lógica específica quando auditoria está ativa
}

// Obtendo todas as entidades auditáveis
var allEntities = AuditableEntityExtensions.GetAll();
foreach (var entity in allEntities)
{
    Console.WriteLine($"{entity}: {_auditService.IsAuditEnabled(entity)}");
}
```

### Consulta de Logs de Auditoria
```csharp
// Através do repositório
var clientAudits = await _auditRepository.GetByEntityNameAsync("ClientInfo");
var recentAudits = await _auditRepository.GetByDateRangeAsync(DateTime.Today.AddDays(-7), DateTime.Now);
```

## Benefícios da Implementação

### Type-Safety
- ✅ **IntelliSense**: Autocompletar no IDE
- ✅ **Compile-time Safety**: Erros detectados em tempo de compilação  
- ✅ **Refatoração Segura**: Mudanças de nome propagadas automaticamente
- ✅ **Documentação**: Enum serve como documentação viva

### Performance
- ✅ **Interceptação Seletiva**: Só processa entidades habilitadas
- ✅ **Prevenção de Recursão**: Evita loops infinitos
- ✅ **Operações em Lote**: Salva múltiplos logs de uma vez

### Manutenibilidade
- ✅ **Configuração Centralizada**: Enum único para todas as entidades
- ✅ **Compatibilidade**: Suporte a strings para código legado
- ✅ **Extensibilidade**: Fácil adição de novas entidades auditáveis

---
**Criado em**: 29/07/2025 12:47  
**Atualizado em**: 29/01/2025 16:30  
**Versão**: 2.0.0 - Type-Safe Implementation
