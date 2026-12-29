# DataEntry.Client - Documentação

## Visão Geral

O **DataEntry.Client** é um **Bounded Context** responsável por gerenciar todos os dados relacionados aos clientes e suas informações do portal. Este contexto segue os princípios de **Domain-Driven Design (DDD)** e **Clean Architecture**.

## 🔄 Correções e Melhorias Recentes (Julho 2025)

### **Principais Correções Realizadas:**

#### **1. Remoção de Entidades Não Utilizadas**
- ✅ **ApprovalStatus.cs**: Removida entidade não utilizada
- ✅ **Executives.cs**: Removida entidade não utilizada
- ✅ **Todas as referências**: Limpeza completa de imports e dependências

#### **2. Correção de Duplicação FieldSystemMapping**
- ✅ **Problema Identificado**: Duas entidades `FieldSystemMapping` em contextos diferentes
- ✅ **Solução**: Mantida apenas no contexto **Sync** (correto)
- ✅ **Removido**: `DataEntry.Client/Domain/Entities/FieldSystemMapping.cs`
- ✅ **Removido**: `DataEntry.Infrastructure/Persistence/Configurations/Client/FieldSystemMappingConfiguration.cs`
- ✅ **Mantido**: Contexto Sync com configurações corretas

#### **3. Correção de Relacionamentos Sync**
- ✅ **SyncStatus.ClientID**: Relacionamento nullable com `ClientInfo.OrgID`
- ✅ **SyncHistory.ClientID**: Relacionamento nullable com `ClientInfo.OrgID`
- ✅ **SyncStatus.OpportunityID**: Preparado para futuro (comentado)
- ✅ **SyncHistory.OpportunityID**: Preparado para futuro (comentado)
- ✅ **Configurações**: Adicionadas nas classes específicas (não no DbContext)

#### **4. Correção de Seed Data**
- ✅ **Problema**: Duplicação de `Code` "01" na tabela `Identity.Area`
- ✅ **Solução**: Alterado segundo registro para `Code` "02"
- ✅ **Resultado**: Migração executada com sucesso

#### **5. Correção de Interface Implementation**
- ✅ **Problema**: `ClientService` não implementava métodos de `IGenericApplicationService`
- ✅ **Solução**: Herança de `GenericApplicationService<ClientInfoDto>`
- ✅ **Resultado**: Interface implementada corretamente

#### **6. Correção de Frontend Types**
- ✅ **Problema**: Import error `DropdownOptionsResponse`
- ✅ **Solução**: Renomeado para `DropdownOptions`
- ✅ **Alinhamento**: Types frontend alinhados com backend DTOs

#### **7. Correção de API Method Names**
- ✅ **Problema**: Nomes de métodos não alinhados entre frontend e backend
- ✅ **Solução**: Padronização de nomes de métodos
- ✅ **Resultado**: Comunicação API funcionando corretamente

#### **8. Exclusão de ClientStaging**
- ✅ **Problema**: `ClientStaging` incluído em migrações
- ✅ **Solução**: Comentado no `DataEntryDbContext`
- ✅ **Resultado**: Migração limpa sem entidades em desenvolvimento

#### **9. Atualização do Diagrama ER**
- ✅ **Problema**: Relacionamentos incorretos do `FieldSystemMapping`
- ✅ **Solução**: Removidos relacionamentos EF inexistentes
- ✅ **Documentação**: Notas explicativas atualizadas
- ✅ **Resultado**: Diagrama alinhado com implementação real

## Estrutura do Projeto

```
DataEntry.Client/
├── Application/
│   ├── DTOs/                    # Data Transfer Objects
│   ├── Interfaces/              # Interfaces de serviços da aplicação
│   └── Services/                # Serviços da aplicação
├── Domain/
│   ├── Entities/                # Entidades do domínio
│   ├── Enums/                   # Enumerações
│   ├── Extensions/              # Métodos de extensão
│   ├── Interfaces/
│   │   ├── Repositories/        # Interfaces dos repositórios
│   │   └── Services/            # Interfaces dos serviços de domínio
│   ├── Services/                # Serviços de domínio
│   └── ValueObjects/            # Objetos de valor
└── Mappings/                    # Profiles do AutoMapper
```

## 🔄 Contexto Sync - Estrutura Atualizada

### **Entidades do Contexto Sync:**

#### **1. SyncStatus**
**Propósito**: Status atual de sincronização por entidade e sistema.

**Campos Principais**:
- `SyncStatusID`: Chave primária
- `ClientID`: FK nullable para Client (quando aplicável)
- `OpportunityID`: FK nullable para Opportunity (futuro)
- `System`: Sistema de destino (DRMS, DCCS, DESC, BCK)
- `SyncStatusTypeID`: FK para tipo de status
- `LastSyncDate`: Data da última sincronização
- `ErrorMessage`: Mensagem de erro (se houver)
- `RetryCount`: Número de tentativas
- `CreatedDate`, `ModifiedDate`: Auditoria

**Relacionamentos**:
- `ClientInfo` (N:1): Relacionamento nullable
- `Opportunity` (N:1): Relacionamento nullable (futuro)
- `SyncStatusTypes` (N:1): Tipo de status

#### **2. SyncHistory**
**Propósito**: Histórico completo de sincronização para auditoria.

**Campos Principais**:
- `SyncHistoryID`: Chave primária
- `ClientID`: FK nullable para Client (quando aplicável)
- `OpportunityID`: FK nullable para Opportunity (futuro)
- `System`: Sistema de destino
- `SyncStatusTypeID`: FK para tipo de status
- `SyncDate`: Data do evento
- `ErrorMessage`: Mensagem de erro (se houver)
- `RetryCount`: Número de tentativas
- `EventType`: Tipo do evento (CREATE, UPDATE, DELETE, ERROR)
- `Details`: Detalhes adicionais do evento
- `CreatedDate`: Auditoria

**Relacionamentos**:
- `ClientInfo` (N:1): Relacionamento nullable
- `Opportunity` (N:1): Relacionamento nullable (futuro)
- `SyncStatusTypes` (N:1): Tipo de status

#### **3. SyncStatusTypes**
**Propósito**: Tipos de status de sincronização disponíveis.

**Tipos Disponíveis**:
1. **PENDING** (Pendente) - Aguardando processamento
2. **PROCESSING** (Processando) - Sincronização em andamento
3. **SYNCED** (Sincronizado) - Concluído com sucesso
4. **ERROR** (Erro) - Erro durante sincronização
5. **CANCELLED** (Cancelado) - Sincronização cancelada
6. **RETRY** (Tentativa) - Nova tentativa

**Campos**:
- `SyncStatusTypeID`: Chave primária
- `Name`: Nome do status
- `Code`: Código único
- `Description`: Descrição detalhada
- `IsActive`: Status ativo/inativo
- `CreatedDate`, `ModifiedDate`: Auditoria

#### **4. FieldSystemMapping**
**Propósito**: Mapeamento flexível de campos por sistema de validação.

**Campos Principais**:
- `FieldMappingID`: Chave primária
- `TableName`: Nome da tabela (string - sem FK direta)
- `FieldName`: Nome do campo
- `System`: Sistema de destino
- `IsRequired`: Campo obrigatório
- `ValidationRules`: Regras de validação (JSON)
- `Description`: Descrição do mapeamento
- `IsActive`: Status ativo/inativo
- `CreatedDate`, `ModifiedDate`: Auditoria

**Características Especiais**:
- **Mapeamento Flexível**: Usa `TableName` como string
- **Sem FK Diretas**: Não tem relacionamentos EF diretos
- **Configuração Dinâmica**: Permite mapear qualquer tabela
- **Validação por Sistema**: Regras específicas por sistema

### **Configurações do Entity Framework:**

#### **SyncStatusConfiguration**
```csharp
// Relacionamento com Client
builder.HasOne<ClientInfo>()
    .WithMany()
    .HasForeignKey(x => x.ClientID)
    .OnDelete(DeleteBehavior.Restrict)
    .IsRequired(false);

// TODO: Relacionamento com Opportunity (futuro)
// builder.HasOne<Opportunity>()
//     .WithMany()
//     .HasForeignKey(x => x.OpportunityID)
//     .OnDelete(DeleteBehavior.Restrict)
//     .IsRequired(false);
```

#### **SyncHistoryConfiguration**
```csharp
// Relacionamento com Client
builder.HasOne<ClientInfo>()
    .WithMany()
    .HasForeignKey(x => x.ClientID)
    .OnDelete(DeleteBehavior.Restrict)
    .IsRequired(false);

// TODO: Relacionamento com Opportunity (futuro)
// builder.HasOne<Opportunity>()
//     .WithMany()
//     .HasForeignKey(x => x.OpportunityID)
//     .OnDelete(DeleteBehavior.Restrict)
//     .IsRequired(false);
```

### **Constraints e Índices:**

#### **Check Constraints**
```sql
-- SyncStatus: Garante que apenas uma entidade seja referenciada
CK_SyncStatus_SingleEntity: 
([ClientID] IS NOT NULL AND [OpportunityID] IS NULL) OR 
([ClientID] IS NULL AND [OpportunityID] IS NOT NULL)

-- SyncHistory: Mesma regra
CK_SyncHistory_SingleEntity: 
([ClientID] IS NOT NULL AND [OpportunityID] IS NULL) OR 
([ClientID] IS NULL AND [OpportunityID] IS NOT NULL)
```

#### **Índices Otimizados**
- **SyncStatus**: (ClientID, System), (OpportunityID, System), System, SyncStatusTypeID, LastSyncDate
- **SyncHistory**: (ClientID, System), (OpportunityID, System), System, SyncStatusTypeID, SyncDate, EventType, CreatedDate
- **FieldSystemMapping**: TableName, FieldName, System, IsActive, (TableName, System), (TableName, FieldName)
- **SyncStatusTypes**: Code (único), Name, IsActive, (Code, IsActive), (Name, IsActive)

### **Seed Data:**

#### **SyncStatusTypes**
```csharp
new SyncStatusTypes { SyncStatusTypeID = 1, Code = "PENDING", Name = "Pendente", Description = "Aguardando processamento de sincronização" },
new SyncStatusTypes { SyncStatusTypeID = 2, Code = "PROCESSING", Name = "Processando", Description = "Sincronização em andamento" },
new SyncStatusTypes { SyncStatusTypeID = 3, Code = "SYNCED", Name = "Sincronizado", Description = "Sincronização concluída com sucesso" },
new SyncStatusTypes { SyncStatusTypeID = 4, Code = "ERROR", Name = "Erro", Description = "Erro durante a sincronização" },
new SyncStatusTypes { SyncStatusTypeID = 5, Code = "CANCELLED", Name = "Cancelado", Description = "Sincronização cancelada" },
new SyncStatusTypes { SyncStatusTypeID = 6, Code = "RETRY", Name = "Tentativa", Description = "Nova tentativa de sincronização" }
```

### **Integração com DataEntryDbContext:**

```csharp
public class DataEntryDbContext : DbContext
{
    // Sync Domain
    public DbSet<SyncStatus> SyncStatus { get; set; }
    public DbSet<SyncHistory> SyncHistory { get; set; }
    public DbSet<SyncStatusTypes> SyncStatusTypes { get; set; }
    public DbSet<FieldSystemMapping> FieldSystemMapping { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas as configurações do assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataEntryDbContext).Assembly);
    }
}
```

## Entidades do Domínio

### 1. PortalData (Entidade Principal)

**Propósito**: Armazena os dados do portal relacionados a um cliente específico.

**Campos Principais**:
- `Id`: Identificador único
- `ClientId`: Referência para o cliente (FK)
- `AbbreviatedNames`: Nome(s) abreviado(s) da entidade
- `LocalizationId`: Referência para localização (FK)
- `OrganizationTypeId`: Referência para tipo de organização (FK)
- `PortalDataStatusId`: Referência para status dos dados (FK)
- `ControllerTypeId`: Referência para tipo de controladora (FK) [OPCIONAL]
- `HasHadOtherNamesInLastThreeYears`: Indica se teve outros nomes nos últimos 3 anos
- `IsPubliclyListedOrTraded`: Indica se é listada publicamente
- `ParentEntityName`: Nome da entidade pai
- `LocalLanguageName`: Nome no idioma local
- `OwnershipPercentage`: Porcentagem de propriedade (decimal)

**Relacionamentos**:
- `Client` (1:1): Navegação para ClientInfo
- `Localization` (N:1): Navegação para Localization
- `OrganizationType` (N:1): Navegação para OrganizationType
- `PortalDataStatus` (N:1): Navegação para PortalDataStatus
- `ControllerType` (N:1): Navegação para ControllerType [OPCIONAL]

### 2. PortalDataStatus (Entidade Auxiliar)

**Propósito**: Define os status possíveis para os dados do portal do cliente.

**Status Disponíveis**:
1. **Pendente** (#FFA500) - Cadastro aguardando revisão
2. **Revisão** (#2196F3) - Cadastro em processo de revisão
3. **Aceito** (#4CAF50) - Cadastro aceito e aprovado [FINAL]
4. **Recusado** (#F44336) - Cadastro recusado [FINAL]

**Campos**:
- `Name`: Nome do status
- `Description`: Descrição detalhada
- `Color`: Cor para exibição (hex)
- `IsFinal`: Indica se é um status final
- `IsActive`: Indica se está ativo

### 3. OrganizationType (Entidade Auxiliar)

**Propósito**: Define os tipos de organização disponíveis.

**Tipos Disponíveis**:
1. **Sociedade Limitada** (LTDA)
2. **Sociedade Anônima** (SA)
3. **Microempreendedor Individual** (MEI)
4. **Empresa Individual** (EI)
5. **Cooperativa** (COOP)
6. **Associação** (ASSOC)
7. **Fundação** (FUND)
8. **Outros** (OTHER)

**Campos**:
- `Name`: Nome do tipo de organização
- `Code`: Código/sigla
- `Description`: Descrição detalhada
- `IsActive`: Indica se está ativo

### 4. Localization (Entidade Auxiliar)

**Propósito**: Define as localizações/países disponíveis.

**Regiões e Países**:

**América do Sul**:
- Brasil (BRA), Argentina (ARG), Chile (CHL), Colômbia (COL)
- Peru (PER), Uruguai (URY), Paraguai (PRY)

**América do Norte**:
- México (MEX), Estados Unidos (USA), Canadá (CAN)

**Europa**:
- Portugal (PRT), Espanha (ESP)

**Outros**:
- Outros (OTH)

**Campos**:
- `Name`: Nome do país/localização
- `IsoCode`: Código ISO do país
- `RegionCode`: Código da região
- `IsActive`: Indica se está ativo

### 5. ControllerType (Entidade Auxiliar)

**Propósito**: Define os tipos de controladora disponíveis para as entidades.

**Tipos Disponíveis**:
1. **Controladora Global** (GLOBAL) - Entidade que exerce controle global
2. **Parte da Controladora** (PART) - Entidade que faz parte de uma estrutura controladora maior

**Campos**:
- `Name`: Nome do tipo de controladora
- `Code`: Código/sigla
- `Description`: Descrição detalhada
- `IsActive`: Indica se está ativo
- `CreatedDate`: Data de criação
- `ModifiedDate`: Data de modificação

## Repositórios

### IPortalDataRepository

Interface que define operações específicas para PortalData:

```csharp
// Buscar por cliente
Task<PortalData?> GetByClientIdAsync(int clientId);
Task<PortalData?> GetByClientIdWithRelationsAsync(int clientId);

// Verificações
Task<bool> ExistsByClientIdAsync(int clientId);

// Filtros
Task<IEnumerable<PortalData>> GetByStatusAsync(int statusId);
Task<IEnumerable<PortalData>> GetByOrganizationTypeAsync(int organizationTypeID);
Task<IEnumerable<PortalData>> GetByLocalizationAsync(int localizationId);
Task<IEnumerable<PortalData>> GetByControllerTypeAsync(int controllerTypeId);

// Busca avançada
Task<(IEnumerable<PortalData> PortalData, int TotalCount)> SearchPortalDataAsync(
    int? statusId = null,
    int? organizationTypeID = null,
    int? localizationId = null,
    int page = 1,
    int pageSize = 50);
```

## Extensões Utilitárias

### PortalDataExtensions

Métodos de extensão para facilitar o uso de PortalData:

```csharp
// Status
var statusDesc = portalData.GetStatusDescription();
// Resultado: "Pendente - Cadastro aguardando revisão"

var isFinalized = portalData.IsProcessFinalized();
// Resultado: true/false

var color = portalData.GetStatusColor();
// Resultado: "#FFA500"

// Localização
var fullLocation = portalData.GetFullLocation();
// Resultado: "Brasil (América do Sul)"

// Tipo de Organização
var orgType = portalData.GetOrganizationTypeWithCode();
// Resultado: "Sociedade Limitada (LTDA)"

// Validações
var isComplete = portalData.HasRequiredDataComplete();
// Resultado: true/false
```

### ControllerTypeExtensions

Métodos de extensão para facilitar o uso de ControllerType:

```csharp
// Descrições
var fullDesc = controllerType.GetFullDescription();
// Resultado: "Entidade que exerce controle global sobre outras entidades"

var nameWithCode = controllerType.GetNameWithCode();
// Resultado: "Controladora Global (GLOBAL)"

// Verificações
var isGlobal = controllerType.IsGlobalController();
// Resultado: true/false

var isPart = controllerType.IsPartOfController();
// Resultado: true/false

// Conversões Frontend
var frontendValue = controllerType.GetFrontendValue();
// Resultado: "controladora-global"

var code = ControllerTypeExtensions.GetCodeFromFrontendValue("controladora-global");
// Resultado: "GLOBAL"
```

## Configurações do Entity Framework

### Relacionamentos

```
ClientInfo (1) ←→ (0..1) PortalData
PortalData (N) ←→ (1) PortalDataStatus
PortalData (N) ←→ (1) OrganizationType
PortalData (N) ←→ (1) Localization
PortalData (N) ←→ (0..1) ControllerType [OPCIONAL]
```

### Índices

- **PortalData.ClientId**: Único (um cliente = um PortalData)
- **PortalData.PortalDataStatusId**: Performance
- **PortalData.OrganizationTypeId**: Performance
- **PortalData.LocalizationId**: Performance
- **PortalData.ControllerTypeId**: Performance
- **ControllerType.Code**: Único
- **ControllerType.Name**: Performance
- **Índice Composto**: (ClientId, PortalDataStatusId)

### Seed Data

Todas as entidades auxiliares possuem dados iniciais (seed data) configurados automaticamente:
- **4 status** predefinidos (Pendente, Revisão, Aceito, Recusado)
- **8 tipos de organização** (LTDA, SA, MEI, EI, COOP, ASSOC, FUND, OTHER)
- **13 localizações/países** (América do Sul, América do Norte, Europa)
- **2 tipos de controladora** (Global, Parte da Controladora)

## Exemplos de Uso

### 1. Criando Dados do Portal

```csharp
var portalData = new PortalData
{
    ClientId = 123,
    AbbreviatedNames = "ACME LTDA",
    LocalizationId = 1, // Brasil
    OrganizationTypeId = 1, // Sociedade Limitada
    PortalDataStatusId = 1, // Pendente
    ControllerTypeId = 1, // Controladora Global (opcional)
    HasHadOtherNamesInLastThreeYears = true,
    IsPubliclyListedOrTraded = false,
    ParentEntityName = "ACME Holdings",
    LocalLanguageName = "ACME Sociedade Limitada",
    OwnershipPercentage = 100.00m // Decimal
};
```

### 2. Consultando com Relacionamentos

```csharp
// Buscar dados completos
var portalData = await portalDataRepository.GetByClientIdWithRelationsAsync(clientId);

// Verificar se dados existem
var exists = await portalDataRepository.ExistsByClientIdAsync(clientId);

// Buscar por status
var pendingData = await portalDataRepository.GetByStatusAsync(1); // Pendente
```

### 3. Usando Extensões

```csharp
// Exibir informações formatadas
var status = portalData.GetStatusDescription();
var location = portalData.GetFullLocation();
var organization = portalData.GetOrganizationTypeWithCode();

// Validações
if (portalData.HasRequiredDataComplete())
{
    // Todos os dados obrigatórios estão preenchidos
}

if (portalData.IsProcessFinalized())
{
    // Processo foi finalizado (Aceito ou Recusado)
}
```

## Background Services

### PortalDataSyncBackgroundService

**Propósito**: Serviço de background que executa diariamente para criar registros vazios de `PortalData` para clientes que ainda não possuem dados do portal.

**Configuração**:
```json
{
  "PortalDataSync": {
    "ExecutionTime": "02:00:00",
    "RetryIntervalMinutes": 30,
    "MaxRetryAttempts": 3,
    "DefaultLocalizationId": 1,
    "DefaultOrganizationTypeId": 1,
    "DefaultPortalDataStatusId": 1
  }
}
```

**Funcionalidades**:
- **Execução Automática**: Roda diariamente no horário configurado (padrão 2:00 AM)
- **Criação Inteligente**: Cria apenas para clientes sem dados do portal
- **Status Inicial**: Todos os registros começam como "Pendente" 
- **Valores Padrão**: Usa configurações padrão para campos obrigatórios
- **Logging Completo**: Log detalhado de todas as operações
- **Retry Logic**: Tentativas automáticas em caso de falha
- **Endpoint Manual**: `/api/portal-data-sync/execute` para execução manual

**Benefícios**:
- **Preparação para Notificações**: Futuros emails automáticos para completar dados
- **Consistência**: Garante que todos os clientes tenham registros base
- **Performance**: Evita criação sob demanda durante navegação do usuário

## Regras de Negócio

### 1. Relacionamento Cliente-PortalData
- **1:1**: Um cliente pode ter apenas um conjunto de dados do portal
- **Cascade Delete**: Se o cliente for removido, os dados do portal também são removidos
- **Criação Automática**: Background service cria registros vazios diariamente

### 2. Workflow de Status Dinâmico

**Estados e Transições**:
1. **🟠 Pendente** → Estado inicial (criado pelo background service)
2. **🔵 Revisão** → Após usuário salvar dados (transição automática)  
3. **🟢 Aceito** → Status final positivo (aprovado por admin)
4. **🔴 Recusado** → Status final negativo (rejeitado por admin)

**Regras de Edição**:
- **✅ Pode Editar**: Status "Pendente", "Aceito" ou "Recusado"
- **❌ Não Pode Editar**: Status "Revisão" (dados aguardando aprovação)
- **Transição Automática**: Qualquer salvamento muda status para "Revisão"

**Cores Dinâmicas**:
- Todas as cores são obtidas do banco (`PortalDataStatus.Color`)
- Interface se adapta automaticamente a mudanças de cor no banco
- Suporte a cores hexadecimais com conversão para RGBA

### 3. Validações Avançadas

**Dados Obrigatórios**:
- `AbbreviatedNames`, `LocalizationId`, `OrganizationTypeId`
- `HasHadOtherNamesInLastThreeYears`, `IsPubliclyListedOrTraded`

**Validações de Campo**:
- **Porcentagem**: 0 ≤ valor ≤ 100, suporte a decimais (0.01 step)
- **Dropdowns**: Validação de IDs válidos em tempo real
- **Radio Buttons**: Valores 'sim'/'nao' para consistência

**Relacionamentos**: Todas as FKs devem referenciar registros ativos

## Integração com Frontend

### Página ClientDetails.tsx

**Funcionalidades Principais**:
- **Stepper Dinâmico**: Mostra progresso do workflow com cores do banco
- **Controle de Edição**: Botão "Editar Dados" aparece/desaparece baseado no status
- **Feedback Visual**: Alertas de sucesso, loading states, mensagens informativas
- **Validações em Tempo Real**: Campos são validados durante digitação

**Stepper Visual**:
```typescript
const steps = [
  { label: 'Pendente', statusId: 1 },
  { label: 'Revisão', statusId: 2 },
  { label: 'Aceito/Recusado', statusId: [3, 4] }
];

// Cores dinâmicas do banco
const getStatusColor = (statusId: number): string => {
  const status = dropdownOptions?.statusOptions.find(s => s.id === statusId);
  return status?.color || '#CCCCCC';
};
```

**Estados dos Botões**:
- **"Editar Dados"**: Visível para status Pendente/Aceito/Recusado
- **"Salvar"**: Com loading spinner durante salvamento
- **"Cancelar"**: Restaura dados originais e sai da edição
- **Alerta Informativo**: "Dados em revisão" quando não pode editar

### Componente MenuPortal.tsx

**Sinalização Visual do Status**:
- **Borda Colorida**: 4px lateral na cor do status atual
- **Background Translúcido**: Fundo colorido sutil no header
- **Chip de Status**: Badge elegante com nome do status
- **Hover Effects**: Transições suaves de cor

**Interface Atualizada**:
```typescript
interface PortalDataDto {
  id: number;
  clientId: number;
  abbreviatedNames?: string;
  localizationId: number;
  localizationName?: string;
  organizationTypeID: number;
  organizationTypeName?: string;
  portalDataStatusId: number;
  portalDataStatusName?: string;
  portalDataStatusColor?: string; // Cor dinâmica do banco
  hasHadOtherNamesInLastThreeYears?: boolean;
  isPubliclyListedOrTraded?: boolean;
  controllerTypeId?: number;
  controllerTypeName?: string;
  parentEntityName?: string;
  localLanguageName?: string;
  ownershipPercentage?: number; // Decimal com validação 0-100
}
```

**Campo de Porcentagem Inteligente**:
- **Modo Leitura**: Exibe "45.5%" (com símbolo)
- **Modo Edição**: Campo numérico "45.5" (sem símbolo)
- **Validação**: 0 ≤ valor ≤ 100, step 0.01
- **Helper Text**: "Digite um valor entre 0 e 100"

### Componente MenuSmartNet.tsx

**Dados Read-Only**:
- Todos os campos são `readonly` (dados do sistema legado)
- Convertidos de dropdowns para `TextField` para evitar erros de valor
- Exibição de dados como texto simples sem validação

### Validações Frontend

**Dropdown Validation**:
```typescript
const isValidDropdownId = (value: any, options: any[]): boolean => {
  if (!value || !options) return false;
  const numericValue = parseInt(value, 10);
  return !isNaN(numericValue) && options.some(option => option.id === numericValue);
};
```

**Data Sanitization**:
```typescript
const sanitizedData = {
  ...data,
  localizacao: isValidDropdownValue(data.localizacao, dropdownOptions?.localizations || []) 
    ? data.localizacao : '',
  tipoOrganizacao: isValidDropdownValue(data.tipoOrganizacao, dropdownOptions?.organizationTypes || []) 
    ? data.tipoOrganizacao : '',
  entidadeControladoraGlobal: isValidDropdownValue(data.entidadeControladoraGlobal, dropdownOptions?.controllerTypes || []) 
    ? data.entidadeControladoraGlobal : ''
};
```

### API Endpoints

**Novos Endpoints**:
```typescript
// Salvar dados do portal
POST /api/client/{id}/portal-data
{
  abbreviatedNames?: string;
  localizationId?: number;
  organizationTypeID?: number;
  // ... outros campos
}

// Executar sync manual
POST /api/portal-data-sync/execute

// Obter status do sync
GET /api/portal-data-sync/status
```

## Considerações de Performance

### 1. Índices de Banco de Dados
- **FK Indexes**: Todas as FKs possuem índices para otimizar JOINs
- **Unique Index**: ClientId único para garantir integridade 1:1
- **Composite Index**: (ClientId, PortalDataStatusId) para consultas de status
- **Status Index**: PortalDataStatusId para filtragem por status
- **Performance Indexes**: OrganizationTypeId, LocalizationId, ControllerTypeId

### 2. Estratégias de Loading
- **Lazy Loading**: Navigation properties `virtual` por padrão
- **Eager Loading**: `GetByClientIdWithRelationsAsync()` para dados completos
- **Selective Loading**: Include() apenas relacionamentos necessários
- **Projection**: DTOs para reduzir transferência de dados

### 3. Cache e Otimizações
- **Seed Data**: Dados auxiliares pré-carregados via migrations
- **Dropdown Cache**: Options carregadas uma vez por sessão frontend
- **Status Colors**: Cores dos status cacheadas no frontend
- **Background Processing**: Criação de registros fora do horário de pico

### 4. Frontend Performance
- **Component Memoization**: React.memo para evitar re-renders
- **State Management**: Estado local otimizado com useState
- **API Calls**: Debounce em validações, batch operations
- **Visual Feedback**: Loading states para melhor UX

### 5. Background Service Optimization
- **Batch Operations**: Criação em lote de múltiplos registros
- **Scheduled Execution**: Execução às 2:00 AM (baixo tráfego)
- **Error Handling**: Retry logic com backoff exponencial
- **Resource Management**: Dispose adequado de contextos e recursos

## Futuras Expansões

### 1. Auditoria
- Campos de auditoria já implementados (CreatedDate, ModifiedDate, LastModifiedUserId)
- Pronto para implementar rastreamento de mudanças

### 2. Versionamento
- Estrutura permite adicionar versionamento de dados do portal
- Histórico de alterações pode ser implementado facilmente

### 3. Validações Avançadas
- Extensões permitem adicionar validações de negócio complexas
- Rules engine pode ser implementado usando o padrão Strategy

## Diagrama Entidade-Relacionamento

![Diagrama ER - DataEntry.Client](der-client.png)

O diagrama entidade-relacionamento completo mostra todas as entidades do contexto Client:

- **ClientInfo**: Entidade principal com 82 campos completos (OrgID, OrgName, TaxID, GlobalID, LocalID, endereços, contatos, usuários, indústria, hierarquia, flags, auditoria, etc.)
- **PortalData**: Dados específicos do portal relacionados ao cliente  
- **PortalDataStatus**: Status do processo (Pendente, Revisão, Aceito, Recusado)
- **OrganizationType**: Tipos de organização (LTDA, SA, MEI, EI, etc.)
- **Localization**: Países e regiões (América do Sul, Norte, Europa)
- **ControllerType**: Tipos de controladora (Global, Parte da Controladora)

### Detalhes dos Relacionamentos:

- **ClientInfo ↔ PortalData**: Relacionamento 1:0..1 (um cliente pode ter zero ou um conjunto de dados do portal)
- **PortalData → PortalDataStatus**: Relacionamento N:1 obrigatório (muitos dados do portal para um status)
- **PortalData → OrganizationType**: Relacionamento N:1 obrigatório (muitos dados do portal para um tipo de organização)
- **PortalData → Localization**: Relacionamento N:1 obrigatório (muitos dados do portal para uma localização)
- **PortalData → ControllerType**: Relacionamento N:0..1 **opcional** (muitos dados do portal para zero ou um tipo de controladora)

### Dados de Referência (Seed Data):

**PortalDataStatus:**
1. 🟠 Pendente (#FFA500)
2. 🔵 Revisão (#2196F3)  
3. 🟢 Aceito (#4CAF50) [FINAL]
4. 🔴 Recusado (#F44336) [FINAL]

**OrganizationType:**
1. Sociedade Limitada (LTDA)
2. Sociedade Anônima (SA)
3. Microempreendedor Individual (MEI)
4. Empresa Individual (EI)
5. Cooperativa (COOP)
6. Associação (ASSOC)
7. Fundação (FUND)
8. Outros (OTHER)

**ControllerType:**
1. Controladora Global (GLOBAL)
2. Parte da Controladora (PART)

**Localization (por região):**
- **América do Sul**: Brasil, Argentina, Chile, Colômbia, Peru, Uruguai, Paraguai
- **América do Norte**: México, Estados Unidos, Canadá  
- **Europa**: Portugal, Espanha
- **Outros**: Outros países

## 🔧 Correções de Arquitetura e Serviços

### **ClientService - Correção de Interface Implementation**

#### **Problema Identificado:**
```csharp
// ANTES: ClientService não implementava métodos de IGenericApplicationService
public class ClientService : IClientService
{
    // Faltavam métodos: GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync
}
```

#### **Solução Implementada:**
```csharp
// DEPOIS: Herança de GenericApplicationService
public class ClientService : GenericApplicationService<ClientInfoDto>, IClientService
{
    // Agora herda todos os métodos genéricos automaticamente
    // GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync
    
    // Métodos específicos mantidos
    public async Task<ClientSearchResponseDto> SearchClientsAsync(ClientSearchRequestDto request)
    {
        // Implementação específica
    }
    
    public async Task<PortalDataDto?> GetPortalDataByClientIdAsync(int clientId)
    {
        // Implementação específica
    }
    
    public async Task<PortalDataDto> SavePortalDataAsync(int clientId, SavePortalDataDto dto)
    {
        // Implementação específica
    }
}
```

### **Frontend Types - Correção de Imports**

#### **Problema Identificado:**
```typescript
// ANTES: Import error
import { DropdownOptionsResponse } from '../types/clientTypes';
// Error: Cannot find module '../types/clientTypes' or its corresponding type declarations
```

#### **Solução Implementada:**
```typescript
// DEPOIS: Type correto
import { DropdownOptions } from '../types/clientTypes';

interface DropdownOptions {
  statusOptions: Array<{ id: number; name: string; color: string }>;
  localizations: Array<{ id: number; name: string }>;
  organizationTypes: Array<{ id: number; name: string }>;
  controllerTypes: Array<{ id: number; name: string }>;
}
```

### **API Method Names - Padronização**

#### **Problema Identificado:**
```typescript
// ANTES: Nomes não alinhados
const response = await clientService.getDropdownOptions(); // Frontend
public async Task<DropdownOptions> GetDropdownOptionsAsync() // Backend
```

#### **Solução Implementada:**
```typescript
// DEPOIS: Nomes padronizados
const response = await clientService.getDropdownOptionsAsync(); // Frontend
public async Task<DropdownOptions> GetDropdownOptionsAsync() // Backend
```

### **ClientDetails.tsx - Correção de Types**

#### **Problema Identificado:**
```typescript
// ANTES: Type mismatch
interface CurrentPortalData {
  abbreviatedNames?: string;
  localizationId: number;
  // ... outros campos
}

// Uso incorreto
const [currentPortalData, setCurrentPortalData] = useState<CurrentPortalData | null>(null);
```

#### **Solução Implementada:**
```typescript
// DEPOIS: Type correto
interface PortalDataDto {
  id: number;
  clientId: number;
  abbreviatedNames?: string;
  localizationId: number;
  localizationName?: string;
  organizationTypeID: number;
  organizationTypeName?: string;
  portalDataStatusId: number;
  portalDataStatusName?: string;
  portalDataStatusColor?: string;
  hasHadOtherNamesInLastThreeYears?: boolean;
  isPubliclyListedOrTraded?: boolean;
  controllerTypeId?: number;
  controllerTypeName?: string;
  parentEntityName?: string;
  localLanguageName?: string;
  ownershipPercentage?: number;
}

// Uso correto
const [currentPortalData, setCurrentPortalData] = useState<PortalDataDto | null>(null);
```

### **DataEntryDbContext - Exclusão de ClientStaging**

#### **Problema Identificado:**
```csharp
// ANTES: ClientStaging incluído em migrações
public DbSet<ClientStaging> ClientStaging { get; set; }
// Causava problemas na migração
```

#### **Solução Implementada:**
```csharp
// DEPOIS: Comentado para desenvolvimento futuro
//public DbSet<ClientStaging> ClientStaging { get; set; }
// TODO: Re-incluir quando entidade estiver pronta
```

### **Seed Data - Correção de Duplicação**

#### **Problema Identificado:**
```sql
-- ANTES: Duplicação de Code "01" na tabela Identity.Area
INSERT INTO [Identity].[Area] ([AreaID], [Name], [Code], [Description], [IsActive], [CreatedDate], [ModifiedDate]) VALUES
(1, N'Área 1', N'01', N'Descrição da Área 1', 1, '2025-01-01T00:00:00.0000000Z', '2025-01-01T00:00:00.0000000Z'),
(2, N'Área 2', N'01', N'Descrição da Área 2', 1, '2025-01-01T00:00:00.0000000Z', '2025-01-01T00:00:00.0000000Z')
-- ERRO: Violação de índice único IX_Area_Code_Unique
```

#### **Solução Implementada:**
```sql
-- DEPOIS: Code único para cada registro
INSERT INTO [Identity].[Area] ([AreaID], [Name], [Code], [Description], [IsActive], [CreatedDate], [ModifiedDate]) VALUES
(1, N'Área 1', N'01', N'Descrição da Área 1', 1, '2025-01-01T00:00:00.0000000Z', '2025-01-01T00:00:00.0000000Z'),
(2, N'Área 2', N'02', N'Descrição da Área 2', 1, '2025-01-01T00:00:00.0000000Z', '2025-01-01T00:00:00.0000000Z')
-- SUCESSO: Migração executada sem erros
```

### **Diagrama ER - Correção de Relacionamentos**

#### **Problema Identificado:**
```plantuml
' ANTES: Relacionamentos incorretos do FieldSystemMapping
FieldSystemMapping }o--|| Client : "N:1"
FieldSystemMapping }o--|| PortalData : "N:1"
FieldSystemMapping }o--|| BCK : "N:1"
FieldSystemMapping }o--|| Opportunity : "N:1"
```

#### **Solução Implementada:**
```plantuml
' DEPOIS: Removidos relacionamentos EF inexistentes
' FieldSystemMapping usa TableName como string (sem FK diretas)
note bottom of FieldSystemMapping : **MAPEAMENTO FLEXÍVEL**\nConfiguração dinâmica:\n• Mapeia campos por sistema\n• Usa TableName como string\n• Regras de validação\n• Campos obrigatórios\n• **Sem FK diretas**
```

## 📋 Resumo das Correções

### **✅ Problemas Resolvidos:**
1. **Entidades Não Utilizadas**: ApprovalStatus e Executives removidas
2. **Duplicação FieldSystemMapping**: Mantida apenas no contexto Sync
3. **Relacionamentos Sync**: FK nullable configuradas corretamente
4. **Seed Data Duplicado**: Code único para Identity.Area
5. **Interface Implementation**: ClientService herda GenericApplicationService
6. **Frontend Types**: Imports e types corrigidos
7. **API Method Names**: Padronização entre frontend e backend
8. **ClientStaging**: Excluído de migrações temporariamente
9. **Diagrama ER**: Relacionamentos alinhados com implementação

### **🚀 Benefícios Alcançados:**
- **Migração Limpa**: Sem erros de constraint ou duplicação
- **Arquitetura Consistente**: Padrões aplicados uniformemente
- **Types Seguros**: Frontend e backend alinhados
- **Documentação Atualizada**: Diagrama ER correto
- **Preparado para Futuro**: Estrutura para Opportunity
- **Código Limpo**: Sem entidades ou referências órfãs

### **🔮 Próximos Passos:**
1. **Implementar Opportunity**: Contexto completo
2. **Re-incluir ClientStaging**: Quando entidade estiver pronta
3. **Testes de Integração**: Validar todas as correções
4. **Performance**: Otimizar consultas com novos índices
5. **Monitoramento**: Implementar logs para Sync 