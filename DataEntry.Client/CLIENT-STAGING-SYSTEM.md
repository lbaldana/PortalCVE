# Sistema de Staging de Clientes - DataEntry.Client

## 📋 Visão Geral

O **Sistema de Staging de Clientes** é uma funcionalidade que integra com **ServiceNow** e **RPA** para gerenciar a criação e edição de clientes através de tickets com SLA de 72 horas. Este sistema automatiza o processo de aprovação e implementação de mudanças nos dados dos clientes.

### 🎯 Objetivos

- **Automação Completa**: Integração com ServiceNow e RPA para processamento automático
- **Controle de SLA**: Garantia de processamento dentro de 72 horas
- **Auditoria Completa**: Rastreabilidade de tickets e execução RPA
- **Workflow Estruturado**: Processo claro de criação → ticket → RPA → implementação
- **Histórico Preservado**: Manutenção do histórico completo de tickets e execuções
- **Performance Otimizada**: Consultas eficientes separando dados ativos de staging

## 🏗️ Arquitetura do Sistema

### **Estrutura de Tabelas**

```
Client.Client (Tabela Principal)
├── Dados aprovados e publicados
├── Apenas versão atual de cada cliente
└── Performance otimizada para consultas

Client.Staging (Tabela de Staging)
├── Cópia exata da estrutura ClientInfo
├── Campos de controle para ServiceNow/RPA
├── Dados aguardando processamento
└── Histórico de tickets e execuções

Client.PortalDataStatus (Reutilizada)
├── Status do workflow de ServiceNow
├── Cores e descrições dinâmicas
└── Controle de transições de estado
```

### **Relacionamentos**

```
Client.Staging (N:1) → Client.Client (via OriginalClientId)
Client.Staging (N:1) → Client.PortalDataStatus (via StatusId)
Client.Staging (N:1) → Identity.Users (via CreatedBy, etc.)
Client.Staging (N:1) → ServiceNow.Tickets (via ServiceNowTicketId)
Client.Staging (N:1) → RPA.Executions (via RPAExecutionId)
```

## 📊 Estrutura de Dados

### **1. Tabela Client.Staging**

```sql
CREATE TABLE Client.Staging (
    -- Cópia exata dos campos da ClientInfo
    OrgID INT PRIMARY KEY IDENTITY(1,1), -- Novo ID para staging
    OrgName NVARCHAR(255) NULL,
    TaxID NVARCHAR(50) NOT NULL,
    GlobalID NVARCHAR(50) NULL,
    LocalID NVARCHAR(50) NULL,
    AccountGuid NVARCHAR(50) NULL,
    AccountGUP NVARCHAR(50) NULL,
    
    -- Tipo e Classificação
    CompanyTypeID TINYINT NOT NULL,
    CompanyTypeDesc NVARCHAR(255) NOT NULL,
    OrgTypeID TINYINT NOT NULL,
    CategoryID TINYINT NOT NULL,
    
    -- Endereço
    OrgAddress1 NVARCHAR(255) NULL,
    OrgAddress2 NVARCHAR(255) NULL,
    OrgAddress3 NVARCHAR(255) NULL,
    Street2 NVARCHAR(255) NULL,
    OrgAddressCity NVARCHAR(100) NULL,
    OrgAddressState NVARCHAR(50) NULL,
    OrgZipCode NVARCHAR(20) NULL,
    CountryID SMALLINT NOT NULL,
    
    -- Contato
    OrgPhoneAreaCode NVARCHAR(10) NULL,
    OrgPhoneNumber NVARCHAR(20) NULL,
    OrgFaxAreaCode NVARCHAR(10) NULL,
    OrgFaxNumber NVARCHAR(20) NULL,
    OrgWebSite NVARCHAR(255) NULL,
    
    -- Partner/Sócio
    PartnerUserID INT NOT NULL,
    PartnerUserName NVARCHAR(255) NOT NULL,
    PartnerUserPhoneExtension NVARCHAR(10) NULL,
    PartnerUserFunctionID SMALLINT NULL,
    
    -- Lead User
    LeadUserID INT NULL,
    LeadUserName NVARCHAR(255) NULL,
    LeadUserSurname NVARCHAR(255) NULL,
    LeadUserPhoneExtension NVARCHAR(10) NULL,
    LeadUserFunctionID SMALLINT NULL,
    LeadUserOfficeID SMALLINT NOT NULL,
    LeadUserOfficeDesc NVARCHAR(255) NOT NULL,
    LeadUserRegionID SMALLINT NOT NULL,
    LeadUserRegionDesc NVARCHAR(255) NOT NULL,
    
    -- Manager User
    ManagerUserID INT NULL,
    ManagerUserName NVARCHAR(255) NULL,
    ManagerUserSurname NVARCHAR(255) NULL,
    ManagerUserPhoneExtension NVARCHAR(10) NULL,
    ManagerUserFunctionID SMALLINT NULL,
    
    -- BDM User
    BDMUserID INT NULL,
    BDMUserName NVARCHAR(255) NULL,
    BDMUserPhoneExtension NVARCHAR(10) NULL,
    BDMUserFunctionID SMALLINT NULL,
    
    -- Account Planner
    AccountPlannerUserID INT NULL,
    AccountPlannerUserName NVARCHAR(255) NULL,
    AccountPlannerUserPhoneExtension NVARCHAR(10) NULL,
    AccountPlannerFunctionID SMALLINT NULL,
    
    -- Indústria e Setor
    PrimaryIndustryID SMALLINT NOT NULL,
    PrimaryIndustryDesc NVARCHAR(255) NOT NULL,
    PrimaryIndustryCode NVARCHAR(50) NOT NULL,
    PrimarySubIndustryID SMALLINT NOT NULL,
    PrimarySectorID SMALLINT NOT NULL,
    PrimarySectorDesc NVARCHAR(255) NOT NULL,
    
    -- Programa e Segmentação
    OrgClientProgramID SMALLINT NULL,
    OrgClientProgramDesc NVARCHAR(255) NULL,
    OrgSegmentID TINYINT NULL,
    OrgGlobalSegmentID TINYINT NULL,
    
    -- Identificadores Externos
    OrgRegNumber NVARCHAR(50) NULL,
    OrgOneSourceID NVARCHAR(50) NULL,
    DGMFId NVARCHAR(50) NULL,
    DunsNumber NVARCHAR(50) NULL,
    YcsGrupoEmprCod NVARCHAR(50) NULL,
    genID INT NULL,
    
    -- Classificações e Status
    OrgKeyAccountTypeID TINYINT NOT NULL,
    OrgMarketIndexStatusID TINYINT NOT NULL,
    OrgDISNo NVARCHAR(50) NULL,
    IndependenceDesignation NVARCHAR(255) NULL,
    GlobalEntityName NVARCHAR(255) NULL,
    OrgAbbreviationName NVARCHAR(100) NULL,
    
    -- Hierarquia
    OrgParentID INT NULL,
    UltimateParentOrgID INT NULL,
    OrgLevel TINYINT NOT NULL,
    OrgCode INT NULL,
    
    -- Flags e Indicadores
    OrgAmpliada BIT NULL,
    ExistsInDRMS BIT NOT NULL,
    LcspDRMS NVARCHAR(50) NULL,
    MemberFirm BIT NULL,
    OrgSituacaoDesc NVARCHAR(255) NULL,
    OrgSituacaoDateVerified DATETIME2 NULL,
    OrgIsAtiva BIT NULL,
    OrgIsInternalProject BIT NOT NULL,
    OrgIsInternational BIT NOT NULL,
    
    -- Private Client
    PrivateClientIndicator BIT NULL,
    PrivateClientCategoryID SMALLINT NULL,
    PrivateClientCategoryDesc NVARCHAR(255) NULL,
    
    -- Operações e Negócios
    BusinessOperations NVARCHAR(MAX) NULL,
    ClientYearEnd DATETIME2 NULL,
    
    -- Auditoria Original
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NOT NULL,
    LastModifiedUserID INT NULL,
    DataSincronizacao DATETIME2 NULL,
    
    -- Campos de Controle para ServiceNow/RPA
    OriginalClientId INT NULL, -- FK para Client.Client (NULL = novo cliente)
    StatusId INT NOT NULL, -- FK para PortalDataStatus
    CreatedBy INT NOT NULL, -- FK para Identity.Users
    StagingCreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    
    -- ServiceNow Integration
    ServiceNowTicketId NVARCHAR(50) NULL, -- ID do ticket no ServiceNow
    ServiceNowTicketNumber NVARCHAR(50) NULL, -- Número do ticket
    ServiceNowTicketUrl NVARCHAR(500) NULL, -- URL do ticket
    ServiceNowPriority NVARCHAR(20) NULL, -- Prioridade do ticket
    ServiceNowCategory NVARCHAR(100) NULL, -- Categoria do ticket
    ServiceNowAssignedTo NVARCHAR(100) NULL, -- Responsável pelo ticket
    
    -- RPA Integration
    RPAExecutionId NVARCHAR(50) NULL, -- ID da execução RPA
    RPAExecutionStatus NVARCHAR(20) NULL, -- Status da execução RPA
    RPAExecutionStartDate DATETIME2 NULL, -- Data de início da execução
    RPAExecutionEndDate DATETIME2 NULL, -- Data de fim da execução
    RPAExecutionLog NVARCHAR(MAX) NULL, -- Log da execução RPA
    
    -- SLA Control
    SLADueDate DATETIME2 NULL, -- Data limite do SLA (72 horas)
    SLAStatus NVARCHAR(20) NULL, -- ON_TIME, OVERDUE, COMPLETED
    SLAOverdueReason NVARCHAR(500) NULL, -- Motivo do atraso
    
    -- Processing Control
    ProcessingAttempts INT NOT NULL DEFAULT 0, -- Tentativas de processamento
    LastProcessingAttempt DATETIME2 NULL, -- Última tentativa
    ProcessingError NVARCHAR(1000) NULL, -- Erro do último processamento
    IsActive BIT NOT NULL DEFAULT 1,
    
    -- Constraints
    FOREIGN KEY (OriginalClientId) REFERENCES Client.Client(OrgID),
    FOREIGN KEY (StatusId) REFERENCES Client.PortalDataStatus(Id),
    FOREIGN KEY (CreatedBy) REFERENCES Identity.Users(Id),
    FOREIGN KEY (ModifiedBy) REFERENCES Identity.Users(Id),
    FOREIGN KEY (ApprovedBy) REFERENCES Identity.Users(Id),
    FOREIGN KEY (RejectedBy) REFERENCES Identity.Users(Id)
);
```

### **2. Status de Aprovação (PortalDataStatus)**

```sql
-- Novos status para Client Staging com ServiceNow (IDs 5-8)
INSERT INTO Client.PortalDataStatus (Id, Name, Description, Color, IsFinal, IsActive) VALUES
(5, 'Ticket Criado', 'Ticket criado no ServiceNow aguardando processamento', '#FF9800', false, true),
(6, 'Em Processamento', 'RPA em execução processando a criação do ticket', '#9C27B0', false, true),
(7, 'Processado com Sucesso', 'Cliente processado e publicado com sucesso', '#4CAF50', true, true),
(8, 'Erro no Processamento', 'Erro durante o processamento RPA', '#F44336', true, true);
```

### **3. Índices para Performance**

```sql
-- Índices principais para consultas eficientes
CREATE INDEX IX_Staging_StatusId ON Client.Staging(StatusId, IsActive);
CREATE INDEX IX_Staging_OriginalClientId ON Client.Staging(OriginalClientId);
CREATE INDEX IX_Staging_CreatedBy ON Client.Staging(CreatedBy);
CREATE INDEX IX_Staging_CreatedDate ON Client.Staging(StagingCreatedDate);
CREATE INDEX IX_Staging_TaxID ON Client.Staging(TaxID);
CREATE INDEX IX_Staging_OrgName ON Client.Staging(OrgName);

-- Índices para ServiceNow e RPA
CREATE INDEX IX_Staging_ServiceNowTicketId ON Client.Staging(ServiceNowTicketId);
CREATE INDEX IX_Staging_RPAExecutionId ON Client.Staging(RPAExecutionId);
CREATE INDEX IX_Staging_SLADueDate ON Client.Staging(SLADueDate, SLAStatus);
CREATE INDEX IX_Staging_ProcessingAttempts ON Client.Staging(ProcessingAttempts, LastProcessingAttempt);
```

## 🔄 Workflow de ServiceNow e RPA

### **Estados do Workflow**

```
Ticket Criado (ID: 5)
    ↓ (API/RPA cria ticket no ServiceNow)
Em Processamento (ID: 6)
    ↓ (RPA executa e processa)
Processado com Sucesso (ID: 7) ou Erro no Processamento (ID: 8)
```

### **Fluxo Detalhado**

#### **1. Criação de Novo Cliente**
```sql
-- Usuário cria novo cliente
INSERT INTO Client.Staging (
    OrgName, TaxID, CompanyTypeID, CompanyTypeDesc,
    -- ... todos os outros campos da ClientInfo
    StatusId, CreatedBy, StagingCreatedDate, SLADueDate
)
VALUES (
    'Empresa XYZ Ltda', '12345678901', 1, 'Sociedade Limitada',
    -- ... valores dos outros campos
    5, @UserId, GETDATE(), DATEADD(hour, 72, GETDATE()) -- SLA de 72 horas
);
```

#### **2. Criação do Ticket no ServiceNow**
```csharp
// API chama ServiceNow para criar ticket
public async Task<ServiceNowTicketResponse> CreateServiceNowTicketAsync(ClientStaging staging)
{
    var ticketData = new
    {
        short_description = $"Criar novo cliente: {staging.OrgName}",
        description = $"Dados do cliente:\nNome: {staging.OrgName}\nTaxID: {staging.TaxID}\n...",
        category = "Client Management",
        subcategory = "Client Creation",
        priority = "3", // Medium
        assignment_group = "Client Management Team",
        sla_due = staging.SLADueDate.ToString("yyyy-MM-dd HH:mm:ss")
    };
    
    var response = await _serviceNowClient.CreateTicketAsync(ticketData);
    
    // Atualizar staging com dados do ticket
    await UpdateStagingWithTicketAsync(staging.OrgID, response);
    
    return response;
}
```

#### **3. Atualização com Dados do Ticket**
```sql
-- Atualizar staging com dados do ServiceNow
UPDATE Client.Staging 
SET ServiceNowTicketId = @TicketId,
    ServiceNowTicketNumber = @TicketNumber,
    ServiceNowTicketUrl = @TicketUrl,
    ServiceNowPriority = @Priority,
    ServiceNowCategory = @Category,
    ServiceNowAssignedTo = @AssignedTo,
    StatusId = 5 -- Ticket Criado
WHERE OrgID = @StagingId;
```

#### **4. Trigger do RPA**
```csharp
// Webhook do ServiceNow dispara RPA
public async Task TriggerRPAAsync(string ticketId)
{
    var staging = await _stagingRepository.GetByServiceNowTicketIdAsync(ticketId);
    if (staging == null) return;
    
    // Atualizar status para "Em Processamento"
    staging.StatusId = 6; // Em Processamento
    staging.RPAExecutionStartDate = DateTime.UtcNow;
    staging.RPAExecutionStatus = "STARTED";
    
    await _stagingRepository.UpdateAsync(staging);
    
    // Chamar API do RPA
    var rpaRequest = new
    {
        execution_type = "CLIENT_PROCESSING",
        ticket_id = ticketId,
        client_data = staging,
        sla_due = staging.SLADueDate
    };
    
    var rpaResponse = await _rpaClient.StartExecutionAsync(rpaRequest);
    
    // Atualizar com ID da execução RPA
    staging.RPAExecutionId = rpaResponse.ExecutionId;
    await _stagingRepository.UpdateAsync(staging);
}
```

#### **5. Processamento RPA**
```csharp
// RPA processa e retorna resultado
public async Task ProcessRPAResultAsync(RPAExecutionResult result)
{
    var staging = await _stagingRepository.GetByRPAExecutionIdAsync(result.ExecutionId);
    if (staging == null) return;
    
    staging.RPAExecutionEndDate = DateTime.UtcNow;
    staging.RPAExecutionLog = result.ExecutionLog;
    
    if (result.Success)
    {
        // Sucesso - atualizar cliente na tabela principal
        staging.StatusId = 7; // Processado com Sucesso
        staging.SLAStatus = "COMPLETED";
        
        if (staging.OriginalClientId.HasValue)
        {
            // Edição - atualizar cliente existente
            await UpdateClientFromStagingAsync(staging);
        }
        else
        {
            // Novo cliente - inserir na tabela principal
            await CreateClientFromStagingAsync(staging);
        }
    }
    else
    {
        // Erro - marcar como erro
        staging.StatusId = 8; // Erro no Processamento
        staging.ProcessingError = result.ErrorMessage;
        staging.ProcessingAttempts += 1;
        
        // Verificar se deve tentar novamente
        if (staging.ProcessingAttempts < 3)
        {
            await ScheduleRetryAsync(staging);
        }
    }
    
    await _stagingRepository.UpdateAsync(staging);
}
```

#### **6. Atualização do Cliente**
```sql
-- Se é edição, atualizar cliente original
IF EXISTS (SELECT 1 FROM Client.Staging WHERE OrgID = @StagingId AND OriginalClientId IS NOT NULL)
BEGIN
    UPDATE Client.Client 
    SET OrgName = s.OrgName,
        TaxID = s.TaxID,
        CompanyTypeID = s.CompanyTypeID,
        CompanyTypeDesc = s.CompanyTypeDesc,
        -- ... todos os outros campos
        ModifiedDate = GETDATE(),
        LastModifiedUserID = s.CreatedBy
    FROM Client.Staging s
    WHERE s.OrgID = @StagingId 
    AND Client.OrgID = s.OriginalClientId;
END
ELSE
BEGIN
    -- Se é novo cliente, inserir na tabela principal
    INSERT INTO Client.Client (
        OrgName, TaxID, CompanyTypeID, CompanyTypeDesc,
        -- ... todos os outros campos
        CreatedDate, ModifiedDate, LastModifiedUserID
    )
    SELECT 
        OrgName, TaxID, CompanyTypeID, CompanyTypeDesc,
        -- ... todos os outros campos
        GETDATE(), GETDATE(), CreatedBy
    FROM Client.Staging 
    WHERE OrgID = @StagingId;
END
```

## 📈 Capacidades de Relatório

### **1. Relatórios de Processamento**

```sql
-- Clientes por status de processamento
SELECT 
    ps.Name as Status,
    ps.Color,
    COUNT(*) as Total,
    AVG(DATEDIFF(hour, s.StagingCreatedDate, s.RPAExecutionEndDate)) as AvgProcessingHours
FROM Client.Staging s
JOIN Client.PortalDataStatus ps ON s.StatusId = ps.Id
WHERE s.IsActive = 1
GROUP BY ps.Name, ps.Color
ORDER BY ps.Id;

-- Performance do RPA
SELECT 
    RPAExecutionStatus,
    COUNT(*) as TotalExecutions,
    AVG(DATEDIFF(minute, RPAExecutionStartDate, RPAExecutionEndDate)) as AvgExecutionTime,
    MIN(RPAExecutionStartDate) as FirstExecution,
    MAX(RPAExecutionStartDate) as LastExecution
FROM Client.Staging
WHERE RPAExecutionId IS NOT NULL
    AND RPAExecutionStartDate >= DATEADD(month, -6, GETDATE())
GROUP BY RPAExecutionStatus
ORDER BY TotalExecutions DESC;
```

### **2. Relatórios de SLA e Pendências**

```sql
-- Clientes por status de SLA
SELECT 
    s.OrgID,
    s.OrgName,
    s.TaxID,
    s.StagingCreatedDate,
    s.SLADueDate,
    s.SLAStatus,
    DATEDIFF(hour, s.StagingCreatedDate, GETDATE()) as HoursElapsed,
    DATEDIFF(hour, GETDATE(), s.SLADueDate) as HoursRemaining,
    u.UserName as CreatedBy,
    ps.Name as Status,
    ps.Color
FROM Client.Staging s
JOIN Client.PortalDataStatus ps ON s.StatusId = ps.Id
JOIN Identity.Users u ON s.CreatedBy = u.Id
WHERE s.StatusId IN (5, 6) -- Ticket Criado ou Em Processamento
    AND s.IsActive = 1
ORDER BY s.SLADueDate ASC;

-- Alertas de SLA vencido
SELECT 
    s.OrgID,
    s.OrgName,
    s.TaxID,
    s.StagingCreatedDate,
    s.SLADueDate,
    s.SLAStatus,
    DATEDIFF(hour, s.SLADueDate, GETDATE()) as HoursOverdue,
    s.ServiceNowTicketNumber,
    s.ServiceNowAssignedTo
FROM Client.Staging s
WHERE s.SLAStatus = 'OVERDUE'
    AND s.IsActive = 1
    AND s.SLADueDate < GETDATE()
ORDER BY s.SLADueDate ASC;
```

### **3. Relatórios de Auditoria e ServiceNow**

```sql
-- Histórico completo de um cliente
SELECT 
    s.OrgID,
    s.OrgName,
    s.TaxID,
    s.StatusId,
    ps.Name as Status,
    ps.Color,
    s.StagingCreatedDate,
    s.SLADueDate,
    s.SLAStatus,
    s.ServiceNowTicketNumber,
    s.ServiceNowTicketUrl,
    s.ServiceNowAssignedTo,
    s.RPAExecutionId,
    s.RPAExecutionStatus,
    s.RPAExecutionStartDate,
    s.RPAExecutionEndDate,
    s.ProcessingAttempts,
    s.ProcessingError,
    u.UserName as CreatedBy
FROM Client.Staging s
JOIN Client.PortalDataStatus ps ON s.StatusId = ps.Id
JOIN Identity.Users u ON s.CreatedBy = u.Id
WHERE s.OriginalClientId = @ClientId OR s.OrgID = @StagingId
ORDER BY s.StagingCreatedDate DESC;

-- Relatório de atividades por período
SELECT 
    DATEPART(day, s.StagingCreatedDate) as Day,
    DATEPART(month, s.StagingCreatedDate) as Month,
    DATEPART(year, s.StagingCreatedDate) as Year,
    ps.Name as Status,
    s.SLAStatus,
    COUNT(*) as Total
FROM Client.Staging s
JOIN Client.PortalDataStatus ps ON s.StatusId = ps.Id
WHERE s.StagingCreatedDate >= @StartDate
    AND s.StagingCreatedDate <= @EndDate
GROUP BY 
    DATEPART(day, s.StagingCreatedDate),
    DATEPART(month, s.StagingCreatedDate),
    DATEPART(year, s.StagingCreatedDate),
    ps.Name,
    s.SLAStatus
ORDER BY Year, Month, Day, ps.Name;
```

## 🎯 Implementação no Código

### **1. Entidade ClientStaging**

```csharp
namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Entidade para staging de clientes (cópia da ClientInfo + campos de controle)
    /// </summary>
    public class ClientStaging
    {
        // Cópia exata dos campos da ClientInfo
        public int OrgID { get; set; }
        public string? OrgName { get; set; }
        public string TaxID { get; set; } = string.Empty;
        // ... todos os outros campos da ClientInfo
        
        // Campos de controle para ServiceNow/RPA
        public int? OriginalClientId { get; set; }
        public int StatusId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime StagingCreatedDate { get; set; }
        
        // ServiceNow Integration
        public string? ServiceNowTicketId { get; set; }
        public string? ServiceNowTicketNumber { get; set; }
        public string? ServiceNowTicketUrl { get; set; }
        public string? ServiceNowPriority { get; set; }
        public string? ServiceNowCategory { get; set; }
        public string? ServiceNowAssignedTo { get; set; }
        
        // RPA Integration
        public string? RPAExecutionId { get; set; }
        public string? RPAExecutionStatus { get; set; }
        public DateTime? RPAExecutionStartDate { get; set; }
        public DateTime? RPAExecutionEndDate { get; set; }
        public string? RPAExecutionLog { get; set; }
        
        // SLA Control
        public DateTime? SLADueDate { get; set; }
        public string? SLAStatus { get; set; }
        public string? SLAOverdueReason { get; set; }
        
        // Processing Control
        public int ProcessingAttempts { get; set; } = 0;
        public DateTime? LastProcessingAttempt { get; set; }
        public string? ProcessingError { get; set; }
        public bool IsActive { get; set; } = true;
        
        // Navegações
        public virtual ClientInfo? OriginalClient { get; set; }
        public virtual PortalDataStatus Status { get; set; } = null!;
        public virtual User CreatedByUser { get; set; } = null!;
    }
}
```

### **2. DTOs**

```csharp
namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para criação/edição de cliente em staging
    /// </summary>
    public class ClientStagingDto
    {
        // Campos da ClientInfo
        public string? OrgName { get; set; }
        public string TaxID { get; set; } = string.Empty;
        // ... todos os outros campos
        
        // Campos de controle
        public int? OriginalClientId { get; set; } // NULL = novo cliente
        public string? RejectionReason { get; set; }
    }
    
    /// <summary>
    /// DTO para resposta de staging
    /// </summary>
    public class ClientStagingResponseDto
    {
        public int OrgID { get; set; }
        public string? OrgName { get; set; }
        public string TaxID { get; set; } = string.Empty;
        // ... outros campos principais
        
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public DateTime StagingCreatedDate { get; set; }
        public string CreatedByUserName { get; set; } = string.Empty;
        public bool IsNewClient => OriginalClientId == null;
    }
    
    /// <summary>
    /// DTO para criação de ticket no ServiceNow
    /// </summary>
    public class ServiceNowTicketDto
    {
        public int StagingId { get; set; }
        public string Priority { get; set; } = "3"; // Medium
        public string Category { get; set; } = "Client Management";
        public string Subcategory { get; set; } = "Client Creation";
        public string AssignmentGroup { get; set; } = "Client Management Team";
    }
    
    /// <summary>
    /// DTO para resultado da execução RPA
    /// </summary>
    public class RPAExecutionResultDto
    {
        public string ExecutionId { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ExecutionLog { get; set; }
        public DateTime ExecutionStartDate { get; set; }
        public DateTime ExecutionEndDate { get; set; }
    }
}
```

### **3. Interfaces de Repositório**

```csharp
namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IClientStagingRepository : IGenericRepository<ClientStaging>
    {
        // Busca por status
        Task<IEnumerable<ClientStaging>> GetByStatusAsync(int statusId);
        Task<IEnumerable<ClientStaging>> GetPendingProcessingAsync();
        
        // Busca por ServiceNow e RPA
        Task<ClientStaging?> GetByServiceNowTicketIdAsync(string ticketId);
        Task<ClientStaging?> GetByRPAExecutionIdAsync(string executionId);
        Task<IEnumerable<ClientStaging>> GetOverdueSLAAsync();
        
        // Busca por cliente original
        Task<IEnumerable<ClientStaging>> GetByOriginalClientIdAsync(int originalClientId);
        
        // Busca por usuário
        Task<IEnumerable<ClientStaging>> GetByCreatedByAsync(int userId);
        
        // Busca avançada
        Task<(IEnumerable<ClientStaging> Staging, int TotalCount)> SearchStagingAsync(
            int? statusId = null,
            int? originalClientId = null,
            string? orgName = null,
            string? taxId = null,
            string? slaStatus = null,
            int page = 1,
            int pageSize = 50);
            
        // Verificações
        Task<bool> ExistsByTaxIdAsync(string taxId, int? excludeStagingId = null);
        Task<bool> HasPendingStagingAsync(int originalClientId);
    }
}
```

### **4. Serviços de Domínio**

```csharp
namespace DataEntry.Client.Domain.Services
{
    public class ClientStagingDomainService : IClientStagingDomainService
    {
        private readonly IClientStagingRepository _stagingRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IUnitOfWork _unitOfWork;
        
        public ClientStagingDomainService(
            IClientStagingRepository stagingRepository,
            IClientRepository clientRepository,
            IUnitOfWork unitOfWork)
        {
            _stagingRepository = stagingRepository;
            _clientRepository = clientRepository;
            _unitOfWork = unitOfWork;
        }
        
        /// <summary>
        /// Cria novo staging de cliente
        /// </summary>
        public async Task<ClientStaging> CreateStagingAsync(ClientStaging staging)
        {
            // Validações
            await ValidateStagingDataAsync(staging);
            
            // Verificar se já existe staging pendente para o mesmo cliente
            if (staging.OriginalClientId.HasValue)
            {
                var hasPending = await _stagingRepository.HasPendingStagingAsync(staging.OriginalClientId.Value);
                if (hasPending)
                    throw new InvalidOperationException("Já existe um staging pendente para este cliente");
            }
            
            // Verificar se TaxID já existe (para novos clientes)
            if (!staging.OriginalClientId.HasValue)
            {
                var exists = await _stagingRepository.ExistsByTaxIdAsync(staging.TaxID);
                if (exists)
                    throw new InvalidOperationException("Já existe um cliente com este TaxID");
            }
            
            // Configurar SLA de 72 horas
            staging.SLADueDate = DateTime.UtcNow.AddHours(72);
            staging.SLAStatus = "ON_TIME";
            staging.StatusId = 5; // Ticket Criado
            
            await _stagingRepository.AddAsync(staging);
            await _unitOfWork.SaveChangesAsync();
            
            return staging;
        }
        
        /// <summary>
        /// Cria ticket no ServiceNow
        /// </summary>
        public async Task<ClientStaging> CreateServiceNowTicketAsync(int stagingId)
        {
            var staging = await _stagingRepository.GetByIdAsync(stagingId);
            if (staging == null)
                throw new InvalidOperationException($"Staging {stagingId} não encontrado");
                
            if (staging.StatusId != 5) // Ticket Criado
                throw new InvalidOperationException("Staging deve estar com status 'Ticket Criado'");
            
            // Chamar API do ServiceNow
            var ticketResponse = await _serviceNowService.CreateTicketAsync(staging);
            
            // Atualizar staging com dados do ticket
            staging.ServiceNowTicketId = ticketResponse.TicketId;
            staging.ServiceNowTicketNumber = ticketResponse.TicketNumber;
            staging.ServiceNowTicketUrl = ticketResponse.TicketUrl;
            staging.ServiceNowPriority = ticketResponse.Priority;
            staging.ServiceNowCategory = ticketResponse.Category;
            staging.ServiceNowAssignedTo = ticketResponse.AssignedTo;
            
            await _stagingRepository.UpdateAsync(staging);
            await _unitOfWork.SaveChangesAsync();
            
            return staging;
        }
        
        /// <summary>
        /// Processa resultado da execução RPA
        /// </summary>
        public async Task<ClientStaging> ProcessRPAResultAsync(RPAExecutionResultDto result)
        {
            var staging = await _stagingRepository.GetByRPAExecutionIdAsync(result.ExecutionId);
            if (staging == null)
                throw new InvalidOperationException($"Staging com RPA Execution ID {result.ExecutionId} não encontrado");
            
            // Atualizar dados da execução RPA
            staging.RPAExecutionEndDate = result.ExecutionEndDate;
            staging.RPAExecutionLog = result.ExecutionLog;
            staging.LastProcessingAttempt = DateTime.UtcNow;
            
            if (result.Success)
            {
                // Sucesso - atualizar cliente na tabela principal
                staging.StatusId = 7; // Processado com Sucesso
                staging.SLAStatus = "COMPLETED";
                
                if (staging.OriginalClientId.HasValue)
                {
                    // Edição - atualizar cliente existente
                    await UpdateClientFromStagingAsync(staging);
                }
                else
                {
                    // Novo cliente - inserir na tabela principal
                    await CreateClientFromStagingAsync(staging);
                }
            }
            else
            {
                // Erro - marcar como erro
                staging.StatusId = 8; // Erro no Processamento
                staging.ProcessingError = result.ErrorMessage;
                staging.ProcessingAttempts += 1;
                
                // Verificar se deve tentar novamente
                if (staging.ProcessingAttempts < 3)
                {
                    await ScheduleRetryAsync(staging);
                }
            }
            
            await _stagingRepository.UpdateAsync(staging);
            await _unitOfWork.SaveChangesAsync();
            
            return staging;
        }
        
        /// <summary>
        /// Agenda nova tentativa de processamento
        /// </summary>
        private async Task ScheduleRetryAsync(ClientStaging staging)
        {
            // Agendar nova tentativa em 1 hora
            staging.LastProcessingAttempt = DateTime.UtcNow;
            staging.StatusId = 5; // Voltar para "Ticket Criado"
            
            // Aqui você pode integrar com um sistema de agendamento
            // como Hangfire, Quartz.NET, ou Azure Functions
        }
        
        private async Task ValidateStagingDataAsync(ClientStaging staging)
        {
            if (string.IsNullOrWhiteSpace(staging.TaxID))
                throw new InvalidOperationException("TaxID é obrigatório");
                
            if (string.IsNullOrWhiteSpace(staging.OrgName))
                throw new InvalidOperationException("Nome da organização é obrigatório");
                
            // Outras validações específicas do domínio
        }
    }
}
```

## 🔌 Integração com Sistemas Externos

### **1. Cenários de Aprovação**

#### **Cenário A: Aprovação via Interface Web**
- Responsável acessa o sistema DataEntry
- Visualiza lista de clientes pendentes de aprovação
- Aprova/rejeita individualmente ou em lote
- Interface similar ao sistema de PortalData existente

#### **Cenário B: Aprovação via API Externa**
- Sistema CRM externo consome API do DataEntry
- Aprovação automática baseada em regras de negócio
- Webhook de notificação para sistemas externos
- Integração com workflow do CRM

#### **Cenário C: Aprovação Híbrida**
- Aprovação automática para casos simples
- Aprovação manual via interface para casos complexos
- Regras configuráveis por tipo de cliente

### **2. Endpoints de API**

```csharp
// Controller para integração externa
[ApiController]
[Route("api/[controller]")]
public class ClientStagingController : ControllerBase
{
    // GET: api/client-staging/pending
    [HttpGet("pending")]
    public async Task<ActionResult<IEnumerable<ClientStagingResponseDto>>> GetPendingStaging()
    
    // GET: api/client-staging/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ClientStagingResponseDto>> GetStagingById(int id)
    
    // POST: api/client-staging/approve
    [HttpPost("approve")]
    public async Task<ActionResult> ApproveStaging([FromBody] ClientStagingApprovalDto approval)
    
    // POST: api/client-staging/reject
    [HttpPost("reject")]
    public async Task<ActionResult> RejectStaging([FromBody] ClientStagingApprovalDto rejection)
    
    // POST: api/client-staging/batch-approve
    [HttpPost("batch-approve")]
    public async Task<ActionResult> BatchApproveStaging([FromBody] BatchApprovalDto batchApproval)
    
    // POST: api/client-staging/webhook
    [HttpPost("webhook")]
    public async Task<ActionResult> WebhookNotification([FromBody] WebhookDto webhook)
}
```

### **3. Workflow de Integração com CRM**

```csharp
// Serviço de integração com CRM
public class CRMIntegrationService
{
    // 1. Cliente criado/editado no DataEntry
    public async Task<ClientStaging> CreateStagingFromCRMAsync(CRMClientDto crmClient)
    {
        var staging = new ClientStaging
        {
            // Mapear dados do CRM
            OrgName = crmClient.CompanyName,
            TaxID = crmClient.TaxNumber,
            // ... outros campos
            StatusId = 5, // Aguardando Aprovação
            CreatedBy = crmClient.CreatedByUserId
        };
        
        await _stagingService.CreateStagingAsync(staging);
        
        // Notificar CRM sobre criação
        await NotifyCRMAsync("staging_created", staging.OrgID);
        
        return staging;
    }
    
    // 2. CRM consulta pendências
    public async Task<IEnumerable<ClientStagingResponseDto>> GetPendingForCRMAsync()
    {
        return await _stagingService.GetPendingStagingAsync();
    }
    
    // 3. CRM aprova automaticamente
    public async Task ApproveFromCRMAsync(int stagingId, string crmUserId, string approvalReason)
    {
        var staging = await _stagingService.ApproveStagingAsync(stagingId, crmUserId);
        
        // Notificar CRM sobre aprovação
        await NotifyCRMAsync("staging_approved", staging.OrgID, new
        {
            ApprovedBy = crmUserId,
            ApprovedDate = staging.ApprovedDate,
            Reason = approvalReason
        });
        
        // Se aprovado, sincronizar com outros sistemas
        if (staging.StatusId == 7) // Aprovado
        {
            await SyncApprovedClientAsync(staging);
        }
    }
    
    // 4. Sincronização após aprovação
    private async Task SyncApprovedClientAsync(ClientStaging staging)
    {
        if (staging.OriginalClientId.HasValue)
        {
            // Cliente editado - atualizar sistemas externos
            var updatedClient = await _clientService.GetByIdAsync(staging.OriginalClientId.Value);
            await SyncWithExternalSystemsAsync(updatedClient, "updated");
        }
        else
        {
            // Novo cliente - criar em sistemas externos
            var newClient = await _clientService.GetByTaxIdAsync(staging.TaxID);
            await SyncWithExternalSystemsAsync(newClient, "created");
        }
    }
}
```

### **4. Configuração de Integração**

```json
{
  "ServiceNowIntegration": {
    "Enabled": true,
    "InstanceUrl": "#{ServiceNowIntegration.InstanceUrl}#",
    "Username": "#{ServiceNowIntegration.Username}#",
    "Password": "#{ServiceNowIntegration.Password}#",
    "ClientId": "#{ServiceNowIntegration.ClientId}#",
    "ClientSecret": "#{ServiceNowIntegration.ClientSecret}#",
    "DefaultAssignmentGroup": "Client Management Team",
    "DefaultCategory": "Client Management",
    "DefaultSubcategory": "Client Creation",
    "DefaultPriority": "3"
  },
  "RPAIntegration": {
    "Enabled": true,
    "ApiUrl": "#{RPAIntegration.ApiUrl}#",
    "ApiKey": "#{RPAIntegration.ApiKey}#",
    "MaxRetryAttempts": 3,
    "RetryIntervalMinutes": 60,
    "ExecutionTimeoutMinutes": 30
  },
  "SLASettings": {
    "DefaultSLAHours": 72,
    "OverdueNotificationEnabled": true,
    "OverdueNotificationEmail": "admin@company.com",
    "EscalationEnabled": true,
    "EscalationHours": 48
  },
  "NotificationSettings": {
    "EmailNotifications": true,
    "SlackNotifications": false,
    "WebhookNotifications": true,
    "ServiceNowNotifications": true
  }
}
```

### **5. Regras de Aprovação Automática**

```csharp
public class AutoApprovalService
{
    public async Task<bool> ShouldAutoApproveAsync(ClientStaging staging)
    {
        // Regra 1: Cliente com receita < 1M
        if (staging.AnnualRevenue < 1000000)
            return true;
            
        // Regra 2: Tipo de empresa permitido
        var allowedTypes = new[] { "LTDA", "SA" };
        if (allowedTypes.Contains(staging.CompanyTypeDesc))
            return true;
            
        // Regra 3: Campos obrigatórios preenchidos
        if (HasRequiredFields(staging))
            return true;
            
        // Regra 4: Não é cliente de alto risco
        if (!IsHighRiskClient(staging))
            return true;
            
        return false;
    }
    
    public async Task ProcessAutoApprovalAsync(ClientStaging staging)
    {
        if (await ShouldAutoApproveAsync(staging))
        {
            await _stagingService.ApproveStagingAsync(
                staging.OrgID, 
                "AUTO_APPROVAL_SYSTEM"
            );
            
            // Notificar sobre aprovação automática
            await NotifyAutoApprovalAsync(staging);
        }
    }
}
```

### **6. Webhooks e Notificações**

```csharp
// Webhook para notificar sistemas externos
public class WebhookService
{
    public async Task NotifyExternalSystemsAsync(string eventType, object data)
    {
        var webhookUrl = _configuration["CRMIntegration:WebhookUrl"];
        
        var payload = new
        {
            Event = eventType,
            Timestamp = DateTime.UtcNow,
            Data = data
        };
        
        await _httpClient.PostAsJsonAsync(webhookUrl, payload);
    }
}

// Eventos disponíveis
public static class StagingEvents
{
    public const string StagingCreated = "staging_created";
    public const string StagingSubmitted = "staging_submitted";
    public const string StagingApproved = "staging_approved";
    public const string StagingRejected = "staging_rejected";
    public const string ClientPublished = "client_published";
}
```

## 🎨 Integração com Frontend

### **1. Páginas Necessárias**

- **ClientStagingList.tsx**: Lista de clientes em staging
- **ClientStagingForm.tsx**: Formulário de criação/edição
- **ClientStagingDetails.tsx**: Detalhes e aprovação/rejeição
- **ClientStagingApproval.tsx**: Interface de aprovação em lote

### **2. Componentes de Status**

```typescript
// Reutilizar o stepper existente com novos status
const stagingSteps = [
    { label: 'Aguardando Aprovação', statusId: 5, color: '#FF9800' },
    { label: 'Em Revisão', statusId: 6, color: '#9C27B0' },
    { label: 'Aprovado/Rejeitado', statusId: [7, 8], color: ['#4CAF50', '#F44336'] }
];
```

### **3. Workflow Visual**

```typescript
// Estados dos botões baseados no status
const getActionButtons = (staging: ClientStagingResponseDto) => {
    switch (staging.statusId) {
        case 5: // Aguardando Aprovação
            return [
                <Button onClick={() => submitForReview(staging.orgID)}>
                    Submeter para Revisão
                </Button>
            ];
        case 6: // Em Revisão
            return [
                <Button color="success" onClick={() => approve(staging.orgID)}>
                    Aprovar
                </Button>,
                <Button color="error" onClick={() => reject(staging.orgID)}>
                    Rejeitar
                </Button>
            ];
        default:
            return [];
    }
};
```

### **4. Integração com Sistemas Externos**

```typescript
// Hook para integração com CRM
const useCRMIntegration = () => {
    const [pendingStaging, setPendingStaging] = useState<ClientStagingResponseDto[]>([]);
    
    // Consultar pendências do CRM
    const fetchPendingFromCRM = async () => {
        const response = await fetch('/api/client-staging/pending');
        const data = await response.json();
        setPendingStaging(data);
    };
    
    // Aprovar via CRM
    const approveFromCRM = async (stagingId: number, reason: string) => {
        await fetch('/api/client-staging/approve', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ stagingId, reason })
        });
    };
    
    return { pendingStaging, fetchPendingFromCRM, approveFromCRM };
};
```

## 🔧 Configuração e Deploy

### **1. Migration SQL**

```sql
-- Criar tabela Staging
-- Adicionar novos status
-- Criar índices
-- Inserir dados iniciais
```

### **2. Configuração no appsettings.json**

```json
{
  "ClientStaging": {
    "AutoArchiveDays": 90,
    "MaxPendingPerUser": 10,
    "RequireApprovalForNewClients": true,
    "RequireApprovalForEdits": true,
    "NotificationEmails": ["admin@company.com"]
  }
}
```

### **3. Background Services**

```csharp
// Serviço para arquivar stagings antigos
public class ClientStagingArchiveService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Arquivar stagings aprovados/rejeitados com mais de 90 dias
            await ArchiveOldStagingsAsync();
            
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}
```

## 📊 Métricas e Monitoramento

### **1. KPIs Principais**

- **Tempo médio de aprovação**: Meta < 48 horas
- **Taxa de rejeição**: Meta < 20%
- **Clientes pendentes**: Alertar se > 50
- **Performance de aprovadores**: Tempo médio por aprovador

### **2. Alertas Automáticos**

- Clientes pendentes há mais de 7 dias
- Taxa de rejeição acima de 30%
- Aprovadores inativos há mais de 5 dias úteis

### **3. Dashboards**

- **Dashboard de Aprovação**: Status atual, pendências, performance
- **Relatório de Auditoria**: Histórico completo de mudanças
- **Métricas de Qualidade**: Taxa de aprovação, tempo médio

## 🚀 Benefícios da Implementação

### **Controle de Qualidade**
- Validação antes da publicação
- Revisão por especialistas
- Redução de erros nos dados

### **Auditoria Completa**
- Histórico de todas as mudanças
- Rastreabilidade de aprovadores
- Compliance com regulamentações

### **Performance Otimizada**
- Tabela principal sempre rápida
- Consultas separadas por contexto
- Índices otimizados

### **Escalabilidade**
- Suporta crescimento da base
- Workflow flexível
- Fácil extensão para outros domínios

### **Relatórios Avançados**
- Métricas de performance
- Análise de qualidade
- Relatórios de compliance

### **Integração com Sistemas Externos**
- APIs para integração com CRM
- Aprovação automática baseada em regras
- Webhooks para notificações em tempo real
- Sincronização com sistemas ERP/contábil

---

**Esta documentação deve ser atualizada conforme a implementação avança e novos requisitos são identificados.** 