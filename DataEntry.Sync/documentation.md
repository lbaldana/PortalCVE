# DataEntry.Sync - Contexto de Sincronização

## 📋 Visão Geral

O contexto `DataEntry.Sync` é responsável por gerenciar o status e histórico de sincronização entre diferentes sistemas (DRMS, DCCS, DESC, BCK) e entidades (Client, Opportunity).

## 🏗️ Arquitetura

### **Hierarquia de Status:**
```
Client (Pai) ←→ PortalData (Filho) - Herda status
     ↓              ↓
Status próprio   Sem status próprio

Client (Pai) ←→ BCK (Filho) - Herda status
     ↓              ↓  
Status próprio   Sem status próprio

Opportunity (Independente)
     ↓
Status próprio por sistema
```

## 📊 Entidades

### **1. SyncStatus**
Status atual de sincronização por entidade e sistema.

**Campos:**
- `SyncStatusID` (PK)
- `ClientID?` (nullable) - FK para Client ou Opportunity
- `OpportunityID?` (nullable) - FK para Client ou Opportunity
- `System` - DRMS, DCCS, DESC, BCK
- `SyncStatusTypeID` - FK para tipo de status
- `LastSyncDate` - Data da última sincronização
- `ErrorMessage` - Mensagem de erro (se houver)
- `RetryCount` - Contador de tentativas
- `CreatedDate`, `ModifiedDate` - Auditoria

### **2. SyncHistory**
Histórico completo de sincronização para auditoria e tracking.

**Campos:**
- `SyncHistoryID` (PK)
- `ClientID?` (nullable) - FK para Client ou Opportunity
- `OpportunityID?` (nullable) - FK para Client ou Opportunity
- `System` - DRMS, DCCS, DESC, BCK
- `SyncStatusTypeID` - FK para tipo de status
- `SyncDate` - Data do evento
- `ErrorMessage` - Mensagem de erro (se houver)
- `RetryCount` - Contador de tentativas
- `EventType` - Tipo do evento (SyncStarted, SyncCompleted, etc.)
- `Details` - Detalhes do evento
- `CreatedDate` - Auditoria

## 🔄 Enums

### **SyncEventType**
- `SyncStarted` - Sincronização iniciada
- `SyncCompleted` - Sincronização concluída com sucesso
- `SyncError` - Erro durante sincronização
- `SyncRetry` - Tentativa de retry
- `SyncCancelled` - Sincronização cancelada
- `FieldValidation` - Validação de campos
- `StatusUpdate` - Atualização de status

## 🛠️ Serviços

### **ISyncStatusDomainService**
- `UpdateOrCreateClientStatusAsync()` - Atualiza/cria status para cliente
- `UpdateOrCreateOpportunityStatusAsync()` - Atualiza/cria status para oportunidade
- `MarkAsSuccessfulAsync()` - Marca como bem-sucedido
- `MarkAsErrorAsync()` - Marca como erro
- `IncrementRetryCountAsync()` - Incrementa contador de tentativas
- `GetClientOverallStatusAsync()` - Obtém status geral do cliente
- `GetOpportunityOverallStatusAsync()` - Obtém status geral da oportunidade

### **ISyncHistoryDomainService**
- `LogClientEventAsync()` - Registra evento para cliente
- `LogOpportunityEventAsync()` - Registra evento para oportunidade
- `LogSyncStartedAsync()` - Registra início de sincronização
- `LogSyncCompletedAsync()` - Registra sincronização concluída
- `LogSyncErrorAsync()` - Registra erro de sincronização
- `LogSyncRetryAsync()` - Registra tentativa de retry
- `GetClientSummaryAsync()` - Obtém histórico resumido do cliente
- `GetOpportunitySummaryAsync()` - Obtém histórico resumido da oportunidade

## 📚 Repositórios

### **ISyncStatusRepository**
- `GetByClientAndSystemAsync()` - Busca por cliente e sistema
- `GetByOpportunityAndSystemAsync()` - Busca por oportunidade e sistema
- `GetByClientAsync()` - Busca todos os status de um cliente
- `GetByOpportunityAsync()` - Busca todos os status de uma oportunidade
- `GetBySystemAsync()` - Busca por sistema
- `GetWithErrorsAsync()` - Busca status com erro
- `GetPendingAsync()` - Busca status pendentes

### **ISyncHistoryRepository**
- `GetByClientAsync()` - Busca histórico por cliente
- `GetByOpportunityAsync()` - Busca histórico por oportunidade
- `GetByClientAndSystemAsync()` - Busca histórico por cliente e sistema
- `GetByOpportunityAndSystemAsync()` - Busca histórico por oportunidade e sistema
- `GetBySystemAsync()` - Busca histórico por sistema
- `GetByEventTypeAsync()` - Busca histórico por tipo de evento
- `GetByDateRangeAsync()` - Busca histórico por período
- `GetWithErrorsAsync()` - Busca histórico com erro

## 🔧 Configurações

### **SyncStatusConfiguration**
- Tabela: `sync.SyncStatus`
- Índices otimizados para busca por entidade e sistema
- Constraint para garantir que apenas um ID seja preenchido
- Query filter para status ativos

### **SyncHistoryConfiguration**
- Tabela: `sync.SyncHistory`
- Índices otimizados para busca e auditoria
- Constraint para garantir que apenas um ID seja preenchido
- Query filter para status ativos

## 🎯 Casos de Uso

### **1. Tracking de Status por Cliente**
```csharp
// Atualizar status de sincronização DRMS do cliente
await syncStatusService.UpdateOrCreateClientStatusAsync(clientId, "DRMS", statusTypeId, errorMessage);

// Obter status geral do cliente
var overallStatus = await syncStatusService.GetClientOverallStatusAsync(clientId);
```

### **2. Tracking de Status por Oportunidade**
```csharp
// Atualizar status de sincronização DCCS da oportunidade
await syncStatusService.UpdateOrCreateOpportunityStatusAsync(opportunityId, "DCCS", statusTypeId, errorMessage);

// Obter status geral da oportunidade
var overallStatus = await syncStatusService.GetOpportunityOverallStatusAsync(opportunityId);
```

### **3. Auditoria de Sincronização**
```csharp
// Registrar início de sincronização
await syncHistoryService.LogSyncStartedAsync(clientId, "DRMS");

// Registrar conclusão com sucesso
await syncHistoryService.LogSyncCompletedAsync(clientId, "DRMS");

// Registrar erro
await syncHistoryService.LogSyncErrorAsync(clientId, "DRMS", "Erro de conexão");

// Obter histórico resumido
var history = await syncHistoryService.GetClientSummaryAsync(clientId, 10);
```

### **4. Hierarquia de Status**
- **Client**: Status próprio por sistema (DRMS, DCCS, DESC, BCK)
- **PortalData**: Herda status do Client (se Client.DRMSStatus = ERROR, PortalData também está ERROR)
- **BCK**: Herda status do Client
- **Opportunity**: Status próprio por sistema

## 🔍 Consultas Comuns

### **Status com Erro**
```sql
SELECT * FROM sync.SyncStatus 
WHERE ErrorMessage IS NOT NULL 
ORDER BY ModifiedDate DESC
```

### **Histórico de Cliente**
```sql
SELECT * FROM sync.SyncHistory 
WHERE ClientID = @clientId 
ORDER BY CreatedDate DESC
```

### **Status Pendentes**
```sql
SELECT * FROM sync.SyncStatus 
WHERE SyncStatusTypeID = 1 -- Pending
ORDER BY CreatedDate ASC
```

## 📈 Benefícios

1. **Tracking Granular**: Status específico por entidade e sistema
2. **Auditoria Completa**: Histórico detalhado de todos os eventos
3. **Hierarquia Clara**: PortalData e BCK herdam status do Client
4. **Performance Otimizada**: Índices específicos para consultas comuns
5. **Flexibilidade**: Suporte a diferentes tipos de eventos e status
6. **Debugging**: Detalhes completos para análise de problemas
