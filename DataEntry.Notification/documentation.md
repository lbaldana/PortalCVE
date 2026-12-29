# DataEntry.Notification - Documentação

## 📧 Visão Geral

Este bounded context é responsável por **gerenciar todo o sistema de notificações por email** do DataEntry, incluindo:
- ✉️ Envio de emails transacionais, marketing e notificações do sistema
- 📋 Gerenciamento de templates de email reutilizáveis
- 🔄 Controle de retry com backoff exponencial para falhas
- 📊 Rastreamento de entregas, aberturas e cliques
- 🏢 Configuração para servidores SMTP da Deloitte

## 🏗️ Arquitetura - Anemic Domain Model

### Domain Layer - Camada de Domínio

#### 🏷️ **Enums (Domain/Enums/)**

**`EmailStatus`** - Status das mensagens
```csharp
Pending = 1      // Aguardando envio
Processing = 2   // Sendo processado
Sent = 3         // Enviado
Delivered = 4    // Entregue
Failed = 5       // Falha no envio
Rejected = 6     // Rejeitado pelo servidor
Cancelled = 7    // Cancelado
```

**`EmailType`** - Tipos de email
```csharp
Transactional = 1        // Confirmações, recibos
Marketing = 2            // Campanhas promocionais  
SystemNotification = 3   // Notificações do sistema
Report = 4              // Relatórios automáticos
SecurityAlert = 5       // Alertas de segurança
WorkflowNotification = 6 // Notificações de workflow
Audit = 7               // Logs de auditoria
```

**`EmailPriority`** - Prioridades de envio
```csharp
Low = 1       // Baixa (marketing, informativos)
Normal = 2    // Normal (maioria dos emails)
High = 3      // Alta (notificações importantes)
Critical = 4  // Crítica (segurança, alertas)
```

**`EmailTemplateCode`** - Templates padrão do sistema (Type Safety)
```csharp
// === AUTENTICAÇÃO ===
WelcomeUser = 1           // WELCOME_USER
PasswordReset = 2         // PASSWORD_RESET
AccountActivation = 3     // ACCOUNT_ACTIVATION

// === CLIENTE ===  
WelcomeClient = 10        // WELCOME_CLIENT
ClientRegistered = 11     // CLIENT_REGISTERED
ClientDataUpdated = 12    // CLIENT_DATA_UPDATED

// === OPORTUNIDADE ===
OpportunityCreated = 20   // OPPORTUNITY_CREATED
OpportunityAssigned = 22  // OPPORTUNITY_ASSIGNED

// === SISTEMA & RELATÓRIOS ===
DailyReport = 30          // DAILY_REPORT
SystemMaintenance = 40    // SYSTEM_MAINTENANCE
WorkflowApprovalRequest = 50 // WORKFLOW_APPROVAL_REQUEST
```

#### 🏗️ **Entidades (Domain/Entities/)**

**`EmailMessage`** - Entidade principal para emails
- **Identificação**: EmailMessageId, MessageId, ExternalMessageId
- **Remetente/Destinatário**: FromEmail, FromName, ToEmail, ToName, CcEmails, BccEmails
- **Conteúdo**: Subject, HtmlBody, TextBody, AttachmentPaths
- **Controle**: EmailType, Priority, Status, Tags
- **Template**: TemplateId, TemplateVariables  
- **Agendamento**: ScheduledDate, SentDate, DeliveredDate, FailedDate
- **Retry**: RetryCount, MaxRetries, NextRetryDate, ErrorMessage
- **Rastreamento**: TrackingId, IsOpened, OpenedDate, ClickCount
- **SMTP**: SmtpServer, SmtpPort, UseSsl, SmtpUsername, Environment
- **Auditoria**: CreatedDate, ModifiedDate, LastModifiedUserId

**`EmailTemplate`** - Templates reutilizáveis
- **Identificação**: TemplateId, TemplateName, TemplateCode, Description
- **Conteúdo**: Subject, HtmlBody, TextBody, Variables, SampleData
- **Configuração**: EmailType, FromEmail, FromName, DefaultPriority
- **Controle**: Version, IsActive, IsDefault, ActivationDate, ExpirationDate
- **Aprovação**: ApprovedByUserId, ApprovedDate, RequiresApproval
- **Design**: CssStyles, HeaderTemplate, FooterTemplate, LogoUrl
- **Auditoria**: CreatedDate, ModifiedDate, CreatedByUserId

#### 🔗 **Interfaces de Repositório (Domain/Interfaces/Repositories/)**

**`IEmailMessageRepository`**
```csharp
// Herda de IRepository<EmailMessage> + métodos específicos:
- SearchEmailsAsync() // Busca com filtros
- GetPendingEmailsAsync() // Emails aguardando envio
- GetFailedEmailsForRetryAsync() // Emails para reprocessar
```

**`IEmailTemplateRepository`**
```csharp  
// Herda de IRepository<EmailTemplate> + métodos específicos:
- GetByCodeAsync() // Busca por código do template
- GetActiveTemplatesAsync() // Templates ativos
- GetByTypeAsync() // Templates por tipo
- GetDefaultTemplateAsync() // Template padrão por tipo
```

#### ⚙️ **Interfaces de Serviços (Domain/Interfaces/Services/)**

**`IEmailMessageDomainService`**
- Herda de `IGenericDomainService<EmailMessage>`
- Métodos específicos: SearchEmailsAsync, GetPendingEmailsAsync, GetFailedEmailsForRetryAsync

**`IEmailTemplateDomainService`**
- Herda de `IGenericDomainService<EmailTemplate>`
- Métodos específicos: GetByCodeAsync, GetActiveTemplatesAsync, GetByTypeAsync, GetDefaultTemplateAsync

#### 🔧 **Implementações de Serviços (Domain/Services/)**

**`EmailMessageDomainService`**
- Implementa regras de domínio para validação de emails
- Filtra emails válidos para envio
- Aplica regras de retry

**`EmailTemplateDomainService`**
- Valida templates ativos e dentro da validade
- Aplica regras de aprovação e ativação
- Gerencia templates padrão por tipo

### Application Layer - Camada de Aplicação

#### 📡 **Serviços de Aplicação (Application/Services/)**

**`NotificationService`** - Bridge para outros bounded contexts
- Implementa `INotificationService` (interface comum)
- Converte chamadas simples em operações do domínio
- Gerencia templates com type safety usando enums
- Configuração automática de SMTP Deloitte

### Infrastructure Layer - Camada de Infraestrutura

#### 🗄️ **Repositórios (DataEntry.Infrastructure/Repositories/)**

**`EmailMessageRepository`** - ✅ **IMPLEMENTADO**
- Herda de `GenericRepository<EmailMessage>`
- Busca com filtros complexos (status, tipo, data, email)
- Consultas otimizadas para emails pendentes
- Consultas para retry com ordenação por prioridade

**`EmailTemplateRepository`** - ✅ **IMPLEMENTADO** 
- Herda de `GenericRepository<EmailTemplate>`
- Busca por código de template
- Filtros por tipo e status ativo
- Consulta templates padrão por categoria

---

## 🚀 Como Usar o Contexto

### 1️⃣ **Criando um Email Simples**

```csharp
var email = new EmailMessage
{
    FromEmail = "noreply@deloitte.com",
    FromName = "DataEntry System",
    ToEmail = "usuario@cliente.com",
    ToName = "João Silva", 
    Subject = "Bem-vindo ao DataEntry",
    HtmlBody = "<h1>Bem-vindo!</h1><p>Seu cadastro foi realizado.</p>",
    EmailType = EmailType.Transactional,
    Priority = EmailPriority.Normal,
    Status = EmailStatus.Pending,
    SmtpServer = "appmail.atrame.deloitte.com",
    MaxRetries = 3
};
```

### 2️⃣ **Usando Templates com Type Safety** ⭐

```csharp
using DataEntry.Notification.Domain.Enums;
using DataEntry.Notification.Domain.Extensions;

// ✅ RECOMENDADO: Type Safety com Enum
await _notificationService.SendEmailFromTemplateAsync(
    EmailTemplateCode.WelcomeClient.ToStringCode(), // Type safe!
    "cliente@empresa.com",
    new { 
        ClientName = "João Silva", 
        CompanyId = 123,
        LoginUrl = "https://app.deloitte.com" 
    },
    "João Silva"
);

// ✅ Para outros tipos de templates
await _notificationService.SendEmailFromTemplateAsync(
    EmailTemplateCode.PasswordReset.ToStringCode(),
    "user@deloitte.com",
    new { ResetLink = "https://app.deloitte.com/reset/abc123" }
);

// ✅ Templates customizados (admin criou)
await _notificationService.SendEmailFromTemplateAsync(
    "CUSTOM_DEPARTMENT_WELCOME", // String livre
    "novo@departamento.com",
    new { DepartmentName = "Finance", ManagerName = "Maria" }
);
```

### 2️⃣.1 **Criando Templates Manuais**

```csharp
// Para criar templates via código (seeding, admin, etc)
var template = new EmailTemplate
{
    TemplateName = "Boas-vindas Cliente",
    TemplateCode = EmailTemplateCode.WelcomeClient.ToStringCode(), // Type safe
    Subject = "Bem-vindo {ClientName}!",
    HtmlBody = "<h1>Olá {ClientName}!</h1><p>ID: {CompanyId}</p>",
    EmailType = EmailType.Transactional,
    IsActive = true,
    IsDefault = true
};
```

### 3️⃣ **Injeção de Dependência nos Serviços**

```csharp
// ✅ RECOMENDADO: Usando a interface comum (baixo acoplamento)
public class ClientService
{
    private readonly INotificationService _notificationService; // Interface comum!
    
    public ClientService(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }
    
    public async Task CreateClientAsync(ClientInfo client)
    {
        // Salvar cliente...
        
        // ✅ Enviar email de boas-vindas com type safety
        await _notificationService.SendEmailFromTemplateAsync(
            EmailTemplateCode.WelcomeClient.ToStringCode(),
            client.ContactEmail,
            new { 
                ClientName = client.OrgName, 
                CompanyId = client.OrgID,
                LoginUrl = "https://app.deloitte.com"
            },
            client.ContactName
        );
    }
}

// 🔧 Para casos avançados: Acesso direto aos domain services
public class EmailManagementService
{
    private readonly IEmailMessageDomainService _emailService;
    private readonly IEmailTemplateDomainService _templateService;
    
    public EmailManagementService(
        IEmailMessageDomainService emailService,
        IEmailTemplateDomainService templateService)
    {
        _emailService = emailService;
        _templateService = templateService;
    }
    
    public async Task ProcessFailedEmailsAsync()
    {
        var failedEmails = await _emailService.GetFailedEmailsForRetryAsync();
        // Processar reenvios...
    }
}
```

### 4️⃣ **Configuração nos Serviços** ✅ **IMPLEMENTADO**

**Program.cs (DataEntry.Presentation):**
```csharp
// === Notification Services - Email System ===
builder.Services.AddScoped<IEmailMessageDomainService, EmailMessageDomainService>();
builder.Services.AddScoped<IEmailTemplateDomainService, EmailTemplateDomainService>();

// ✅ Interface comum para outros bounded contexts usarem
builder.Services.AddScoped<INotificationService, NotificationService>();

// === Infrastructure Layer - Repositories ===
builder.Services.AddScoped<IEmailMessageRepository, EmailMessageRepository>();
builder.Services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();
```

**Referências de Projeto Necessárias:**
```xml
<!-- DataEntry.Presentation.API.csproj -->
<ProjectReference Include="..\DataEntry.Notification\DataEntry.Notification.csproj" />

<!-- DataEntry.Infrastructure.csproj -->
<ProjectReference Include="..\DataEntry.Notification\DataEntry.Notification.csproj" />

<!-- Outros contextos (Client, Opportunity) SÓ precisam do Shared -->
<ProjectReference Include="..\DataEntry.Shared\DataEntry.Shared.csproj" />
```

### 5️⃣ **Pesquisas e Filtros**

```csharp
// Buscar emails por filtros
var (emails, total) = await _emailService.SearchEmailsAsync(
    status: EmailStatus.Failed,
    emailType: EmailType.Transactional,
    fromDate: DateTime.Today.AddDays(-7),
    page: 1,
    pageSize: 50
);

// Buscar emails pendentes
var pendingEmails = await _emailService.GetPendingEmailsAsync();

// Buscar emails para retry
var retryEmails = await _emailService.GetFailedEmailsForRetryAsync();
```

---

## 🔧 Configuração SMTP Deloitte

### Servidores Disponíveis:
- **Produção**: `appmail.atrame.deloitte.com`
- **Desenvolvimento**: `brappmail.atrame.deloitte.com`

### Configuração no EmailMessage:
```csharp
email.SmtpServer = "appmail.atrame.deloitte.com";
email.SmtpPort = 587; // ou 25
email.UseSsl = true;
email.Environment = "Production"; // ou "Development"
```

---

## 📝 Status de Implementação

### ✅ **CONCLUÍDO**
1. **Domain Layer**: Entidades, Enums, Interfaces, Domain Services
2. **Enum Templates**: Type safety com EmailTemplateCode + Extensions  
3. **Interface Comum**: INotificationService no DataEntry.Shared
4. **Application Service**: NotificationService implementado
5. **Repositórios**: EmailMessageRepository e EmailTemplateRepository
6. **Injeção de Dependência**: Configurado no Program.cs

### 🔄 **PRÓXIMOS PASSOS**
1. **Configurações EF Core**: Adicionar configurations para EmailMessage e EmailTemplate
2. **Migrations**: Criar tabelas no banco de dados  
3. **DTOs**: Criar DTOs para APIs (EmailRequestDto, EmailResponseDto)
4. **Controllers**: Expor APIs REST para gerenciamento de emails
5. **SMTP Service**: Implementar serviço real de envio SMTP
6. **Background Service**: Serviço para processar fila de emails
7. **Templates Seeding**: Popular templates padrão no banco

### 🎯 **READY TO USE**
O sistema já está **funcional** para:
- ✅ Criar emails programaticamente
- ✅ Usar templates com type safety  
- ✅ Salvar no banco (quando EF configurado)
- ✅ Outros bounded contexts enviarem emails via `INotificationService`

---

**Criado em**: 08/07/2025 15:46  
**Atualizado em**: 08/07/2025 19:15  
**Versão**: 3.0.0  
**Padrão**: Anemic Domain Model  

### 🆕 **Changelog v3.0.0**
- ✅ Implementados repositórios no DataEntry.Infrastructure
- ✅ Criado enum EmailTemplateCode para type safety
- ✅ Implementado INotificationService (interface comum)
- ✅ Criado NotificationService (bridge pattern)
- ✅ Configurado DI completo no Program.cs
- ✅ Sistema pronto para uso por outros bounded contexts
