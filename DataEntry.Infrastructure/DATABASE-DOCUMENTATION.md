# DataEntry - Documentação do Banco de Dados

## Visão Geral

Esta documentação descreve a estrutura completa do banco de dados do sistema DataEntry, incluindo todas as tabelas, campos, relacionamentos, constraints e índices. O sistema segue os princípios de Domain-Driven Design (DDD) com bounded contexts bem definidos.

## Estrutura de Schemas

O banco de dados está organizado em schemas específicos para cada bounded context:

- **Client**: Entidades relacionadas aos clientes e dados do portal
- **Sync**: Entidades de sincronização e mapeamento de campos
- **Identity**: Usuários e áreas da organização
- **BCK**: Background Check e Know Your Client
- **Portal**: Dados específicos do portal DRMS
- **Opportunity**: Oportunidades de negócio (futuro)

## Tabelas por Schema

### Schema: Client

#### Tabela: Client (Entidade Principal)

**Descrição**: Tabela central que armazena todos os dados básicos do cliente e status de sincronização.

**Campos**:
- `OrgID` (int, PK): Identificador único do cliente
- `OrgName` (string): Nome da organização
- `EntityName` (string): Nome da entidade
- `TaxID` (string): CNPJ/CPF da organização
- `DocumentNumber` (string): Número do documento
- `OrgRegNumber` (string): Número de registro da organização
- `MemberFirmClientId` (int): ID do cliente na firma membro
- `PrimaryIndustry` (string): Indústria principal
- `Address` (string): Endereço completo
- `City` (string): Cidade
- `State` (string): Estado
- `PostalCode` (string): CEP
- `Status` (bool): Status ativo/inativo
- `DGMFId` (int): ID do DGMF
- `LocalID` (string): ID local
- `GlobalID` (string): ID global
- `ClientProgramID` (int, FK): Referência para programa do cliente
- `PrivateClientCategoryID` (int, FK): Referência para categoria de cliente privado
- `CountryID` (int, FK): Referência para país
- `OrganizationTypeID` (int, FK): Referência para tipo de organização
- `CategoryID` (int, FK): Referência para categoria
- `PortalDataID` (int, FK): Referência para dados do portal
- `BCKId` (int, FK): Referência para BCK
- `DRMSStatus` (string): Status de sincronização DRMS
- `DRMSLastSyncDate` (DateTime): Data da última sincronização DRMS
- `DRMSErrorMessage` (string): Mensagem de erro DRMS
- `DCCSStatus` (string): Status de sincronização DCCS
- `DCCSLastSyncDate` (DateTime): Data da última sincronização DCCS
- `DCCSErrorMessage` (string): Mensagem de erro DCCS
- `DESCStatus` (string): Status de sincronização DESC
- `DESCLastSyncDate` (DateTime): Data da última sincronização DESC
- `DESCErrorMessage` (string): Mensagem de erro DESC
- `BCKStatus` (string): Status de sincronização BCK
- `BCKLastSyncDate` (DateTime): Data da última sincronização BCK
- `BCKErrorMessage` (string): Mensagem de erro BCK
- `OverallSyncStatus` (string): Status geral de sincronização

**Índices**:
- PK: `OrgID`
- IX: `ClientProgramID`
- IX: `PrivateClientCategoryID`
- IX: `CountryID`
- IX: `OrganizationTypeID`
- IX: `CategoryID`
- IX: `PortalDataID`
- IX: `BCKId`
- IX: `OverallSyncStatus`
- IX: `Status, OverallSyncStatus`

#### Tabela: PortalData

**Descrição**: Dados específicos do portal DRMS relacionados ao cliente.

**Campos**:
- `PortalDataID` (int, PK): Identificador único
- `ClientId` (int, FK): Referência para o cliente
- `AbbreviatedNames` (string): Nome(s) abreviado(s) da entidade
- `LocalLanguageName` (string): Nome no idioma local
- `EntityRole` (string): Papel da entidade
- `NumberOfEmployees` (int): Número de funcionários
- `HasHadOtherNamesInLastThreeYears` (bool): Teve outros nomes nos últimos 3 anos
- `OtherNames` (string): Outros nomes
- `IsPubliclyListedOrTraded` (string): É listada publicamente
- `IsGlobalController` (bool): É controladora global
- `ControllerDescription` (string): Descrição da controladora
- `ParentEntityID` (int, FK): Referência para entidade pai
- `OwnershipPercentage` (decimal): Porcentagem de propriedade
- `ExtendedOwnership` (string): Propriedade estendida
- `SwiftClientId` (int): ID do cliente Swift
- `Sector` (string): Setor
- `ClassificationDescription` (string): Descrição da classificação
- `SellTo` (string): Vende para
- `ResponsibleOffice` (string): Escritório responsável
- `AccessType` (string): Tipo de acesso
- `AccountType` (string): Tipo de conta
- `GupClientGroup` (string): Grupo de cliente GUP
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `PortalDataID`
- UQ: `ClientId` (único)
- IX: `ParentEntityID`
- IX: `CreatedDate`
- IX: `ModifiedDate`

#### Tabela: OrganizationType

**Descrição**: Tipos de organização disponíveis.

**Campos**:
- `Id` (int, PK): Identificador único
- `Name` (string): Nome do tipo
- `Code` (string): Código/sigla
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `Id`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

#### Tabela: Localization

**Descrição**: Países e regiões disponíveis.

**Campos**:
- `Id` (int, PK): Identificador único
- `Name` (string): Nome do país
- `IsoCode` (string): Código ISO
- `RegionCode` (string): Código da região
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `Id`
- UQ: `IsoCode`
- IX: `Name`
- IX: `RegionCode`
- IX: `IsActive`
- IX: `IsoCode, IsActive`
- IX: `Name, IsActive`

#### Tabela: Category

**Descrição**: Categorias de clientes.

**Campos**:
- `CategoryID` (int, PK): Identificador único
- `Name` (string): Nome da categoria
- `Code` (string): Código
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `CategoryID`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

#### Tabela: ClientProgram

**Descrição**: Programas de clientes.

**Campos**:
- `ClientProgramID` (int, PK): Identificador único
- `Name` (string): Nome do programa
- `Code` (string): Código
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `ClientProgramID`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

#### Tabela: PrivateClientCategory

**Descrição**: Categorias de clientes privados.

**Campos**:
- `PrivateClientCategoryID` (int, PK): Identificador único
- `Name` (string): Nome da categoria
- `Code` (string): Código
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `PrivateClientCategoryID`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

### Schema: BCK

#### Tabela: BCK

**Descrição**: Background Check - Know Your Client.

**Campos**:
- `BCKId` (int, PK): Identificador único
- `Business` (string): Descrição do negócio
- `BCKTypeId` (int, FK): Referência para tipo de BCK
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `BCKId`
- IX: `BCKTypeId`
- IX: `CreatedDate`
- IX: `ModifiedDate`

#### Tabela: BCKTypes

**Descrição**: Tipos de BCK disponíveis.

**Campos**:
- `BCKTypeId` (int, PK): Identificador único
- `Name` (string): Nome do tipo
- `Code` (string): Código
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `BCKTypeId`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

#### Tabela: BCKKeyPersonnel

**Descrição**: Pessoal chave do BCK.

**Campos**:
- `BCKKeyPersonnelID` (int, PK): Identificador único
- `BCKId` (int, FK): Referência para BCK
- `BCKPersonnelTypeId` (int, FK): Referência para tipo de pessoal
- `FirstName` (string): Primeiro nome
- `MiddleName` (string): Nome do meio
- `LastName` (string): Sobrenome
- `DocumentNumber` (string): Número do documento
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `BCKKeyPersonnelID`
- IX: `BCKId`
- IX: `BCKPersonnelTypeId`
- IX: `IsActive`
- IX: `BCKId, IsActive`
- IX: `CreatedDate`
- IX: `ModifiedDate`

#### Tabela: BCKPersonnelTypes

**Descrição**: Tipos de pessoal do BCK.

**Campos**:
- `BCKPersonnelTypeId` (int, PK): Identificador único
- `Name` (string): Nome do tipo
- `Code` (string): Código
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `BCKPersonnelTypeId`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

#### Tabela: BCKPersonnelContacts

**Descrição**: Contatos do pessoal do BCK.

**Campos**:
- `BCKPersonnelContactID` (int, PK): Identificador único
- `BCKKeyPersonnelID` (int, FK): Referência para pessoal chave
- `ContactsTypeID` (int, FK): Referência para tipo de contato
- `ContactValue` (string): Valor do contato
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `BCKPersonnelContactID`
- IX: `BCKKeyPersonnelID`
- IX: `ContactsTypeID`
- IX: `IsActive`
- IX: `BCKKeyPersonnelID, IsActive`
- IX: `CreatedDate`
- IX: `ModifiedDate`

### Schema: Portal

#### Tabela: PortalKeyPersonnel

**Descrição**: Pessoal chave do portal.

**Campos**:
- `PortalKeyPersonnelID` (int, PK): Identificador único
- `PortalDataID` (int, FK): Referência para dados do portal
- `PortalPersonnelTypeId` (int, FK): Referência para tipo de pessoal
- `UserID` (int, FK): Referência para usuário
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `PortalKeyPersonnelID`
- IX: `PortalDataID`
- IX: `PortalPersonnelTypeId`
- IX: `UserID`
- IX: `IsActive`
- IX: `PortalDataID, IsActive`
- IX: `CreatedDate`
- IX: `ModifiedDate`

#### Tabela: PortalPersonnelTypes

**Descrição**: Tipos de pessoal do portal.

**Campos**:
- `PortalPersonnelTypeId` (int, PK): Identificador único
- `Name` (string): Nome do tipo
- `Code` (string): Código
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `PortalPersonnelTypeId`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

#### Tabela: PortalPersonnelContacts

**Descrição**: Contatos do pessoal do portal.

**Campos**:
- `PortalPersonnelContactID` (int, PK): Identificador único
- `PortalKeyPersonnelID` (int, FK): Referência para pessoal chave
- `ContactsTypeID` (int, FK): Referência para tipo de contato
- `ContactValue` (string): Valor do contato
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `PortalPersonnelContactID`
- IX: `PortalKeyPersonnelID`
- IX: `ContactsTypeID`
- IX: `IsActive`
- IX: `PortalKeyPersonnelID, IsActive`
- IX: `CreatedDate`
- IX: `ModifiedDate`

#### Tabela: ContactsTypes

**Descrição**: Tipos de contato disponíveis.

**Campos**:
- `ContactsTypeID` (int, PK): Identificador único
- `Name` (string): Nome do tipo
- `Code` (string): Código
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `ContactsTypeID`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`

### Schema: Identity

#### Tabela: User

**Descrição**: Usuários internos da organização.

**Campos**:
- `UserID` (int, PK): Identificador único
- `UserSmartnetId` (string): ID do Smartnet
- `UserJupiterId` (string): ID do Jupiter
- `Email` (string): Email do usuário
- `Name` (string): Nome do usuário
- `AreaID` (int, FK): Referência para área
- `CreatedAt` (DateTime): Data de criação
- `LastLoginAt` (DateTime): Data do último login
- `IsActive` (bool): Status ativo/inativo

**Índices**:
- PK: `UserID`
- UQ: `Email`
- UQ: `UserSmartnetId`
- UQ: `UserJupiterId`
- IX: `AreaID`
- IX: `IsActive`
- IX: `AreaID, IsActive`
- IX: `CreatedAt`
- IX: `LastLoginAt`

#### Tabela: Area

**Descrição**: Áreas da organização.

**Campos**:
- `AreaID` (int, PK): Identificador único
- `Name` (string): Nome da área
- `Code` (string): Código da área
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `AreaID`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`
- IX: `CreatedDate`
- IX: `ModifiedDate`

### Schema: Sync

#### Tabela: SyncStatus

**Descrição**: Status atual de sincronização por entidade e sistema.

**Campos**:
- `SyncStatusID` (int, PK): Identificador único
- `ClientID` (int, FK, nullable): Referência para cliente
- `OpportunityID` (int, FK, nullable): Referência para oportunidade (futuro)
- `System` (string): Sistema de destino
- `SyncStatusTypeID` (int, FK): Referência para tipo de status
- `LastSyncDate` (DateTime, nullable): Data da última sincronização
- `ErrorMessage` (string, nullable): Mensagem de erro
- `RetryCount` (int): Número de tentativas
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `SyncStatusID`
- IX: `ClientID, System` (filtered: ClientID IS NOT NULL)
- IX: `OpportunityID, System` (filtered: OpportunityID IS NOT NULL)
- IX: `System`
- IX: `SyncStatusTypeID`
- IX: `LastSyncDate`
- IX: `CreatedDate`
- IX: `ModifiedDate`

**Constraints**:
- CK_SyncStatus_SingleEntity: (ClientID IS NOT NULL AND OpportunityID IS NULL) OR (ClientID IS NULL AND OpportunityID IS NOT NULL)

#### Tabela: SyncHistory

**Descrição**: Histórico de sincronização para auditoria.

**Campos**:
- `SyncHistoryID` (int, PK): Identificador único
- `ClientID` (int, FK, nullable): Referência para cliente
- `OpportunityID` (int, FK, nullable): Referência para oportunidade (futuro)
- `System` (string): Sistema de destino
- `SyncStatusTypeID` (int, FK): Referência para tipo de status
- `SyncDate` (DateTime): Data do evento
- `ErrorMessage` (string, nullable): Mensagem de erro
- `RetryCount` (int): Número de tentativas
- `EventType` (string): Tipo do evento
- `Details` (string, nullable): Detalhes do evento
- `CreatedDate` (DateTime): Data de criação

**Índices**:
- PK: `SyncHistoryID`
- IX: `ClientID, System` (filtered: ClientID IS NOT NULL)
- IX: `OpportunityID, System` (filtered: OpportunityID IS NOT NULL)
- IX: `System`
- IX: `SyncStatusTypeID`
- IX: `SyncDate`
- IX: `EventType`
- IX: `CreatedDate`

**Constraints**:
- CK_SyncHistory_SingleEntity: (ClientID IS NOT NULL AND OpportunityID IS NULL) OR (ClientID IS NULL AND OpportunityID IS NOT NULL)

#### Tabela: SyncStatusTypes

**Descrição**: Tipos de status de sincronização.

**Campos**:
- `SyncStatusTypeID` (int, PK): Identificador único
- `Name` (string): Nome do status
- `Code` (string): Código único
- `Description` (string): Descrição
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `SyncStatusTypeID`
- UQ: `Code`
- IX: `Name`
- IX: `IsActive`
- IX: `Code, IsActive`
- IX: `Name, IsActive`
- IX: `CreatedDate`
- IX: `ModifiedDate`

#### Tabela: FieldSystemMapping

**Descrição**: Mapeamento flexível de campos por sistema de validação.

**Campos**:
- `FieldMappingID` (int, PK): Identificador único
- `TableName` (string): Nome da tabela
- `FieldName` (string): Nome do campo
- `System` (string): Sistema de destino
- `IsRequired` (bool): Campo obrigatório
- `ValidationRules` (string, nullable): Regras de validação (JSON)
- `Description` (string, nullable): Descrição do mapeamento
- `IsActive` (bool): Status ativo/inativo
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `FieldMappingID`
- IX: `TableName`
- IX: `FieldName`
- IX: `System`
- IX: `IsActive`
- IX: `TableName, System`
- IX: `TableName, FieldName`
- IX: `System, IsActive`
- IX: `TableName, System, IsActive`
- IX: `IsRequired, IsActive`
- IX: `CreatedDate`
- IX: `ModifiedDate`

### Schema: Opportunity (Futuro)

#### Tabela: Opportunity

**Descrição**: Oportunidades de negócio do cliente.

**Campos**:
- `OpportunityID` (int, PK): Identificador único
- `ClientID` (int, FK): Referência para cliente
- `OpportunityName` (string): Nome da oportunidade
- `Description` (string): Descrição
- `Value` (decimal): Valor da oportunidade
- `Currency` (string): Moeda
- `StartDate` (DateTime): Data de início
- `EndDate` (DateTime): Data de fim
- `ExpectedCloseDate` (DateTime): Data esperada de fechamento
- `Status` (string): Status da oportunidade
- `Probability` (decimal): Probabilidade
- `DRMSStatus` (string): Status de sincronização DRMS
- `DRMSLastSyncDate` (DateTime): Data da última sincronização DRMS
- `DRMSErrorMessage` (string): Mensagem de erro DRMS
- `DCCSStatus` (string): Status de sincronização DCCS
- `DCCSLastSyncDate` (DateTime): Data da última sincronização DCCS
- `DCCSErrorMessage` (string): Mensagem de erro DCCS
- `DESCStatus` (string): Status de sincronização DESC
- `DESCLastSyncDate` (DateTime): Data da última sincronização DESC
- `DESCErrorMessage` (string): Mensagem de erro DESC
- `BCKStatus` (string): Status de sincronização BCK
- `BCKLastSyncDate` (DateTime): Data da última sincronização BCK
- `BCKErrorMessage` (string): Mensagem de erro BCK
- `OverallSyncStatus` (string): Status geral de sincronização
- `CreatedDate` (DateTime): Data de criação
- `ModifiedDate` (DateTime): Data de modificação

**Índices**:
- PK: `OpportunityID`
- IX: `ClientID`
- IX: `Status`
- IX: `ExpectedCloseDate`
- IX: `OverallSyncStatus`
- IX: `ClientID, Status`
- IX: `CreatedDate`
- IX: `ModifiedDate`

## Relacionamentos

### Relacionamentos Principais

#### Client (Entidade Central)
- **Client → PortalData**: 1:0..1 (um cliente pode ter zero ou um conjunto de dados do portal)
- **Client → Category**: N:1 (muitos clientes para uma categoria)
- **Client → ClientProgram**: N:1 (muitos clientes para um programa)
- **Client → PrivateClientCategory**: N:1 (muitos clientes para uma categoria privada)
- **Client → Localization**: N:1 (muitos clientes para uma localização)
- **Client → OrganizationType**: N:1 (muitos clientes para um tipo de organização)
- **Client → BCK**: 1:1 (um cliente para um BCK)
- **Client → Opportunity**: 1:N (um cliente para muitas oportunidades)

#### PortalData
- **PortalData → Client**: N:1 (muitos dados do portal para um cliente)
- **PortalData → PortalKeyPersonnel**: 1:N (um conjunto de dados para muitos pessoais chave)

#### BCK
- **BCK → BCKTypes**: N:1 (muitos BCKs para um tipo)
- **BCK → BCKKeyPersonnel**: 1:N (um BCK para muitos pessoais chave)

#### BCKKeyPersonnel
- **BCKKeyPersonnel → BCKPersonnelTypes**: N:1 (muitos pessoais para um tipo)
- **BCKKeyPersonnel → BCKPersonnelContacts**: 1:N (um pessoal para muitos contatos)

#### PortalKeyPersonnel
- **PortalKeyPersonnel → PortalPersonnelTypes**: N:1 (muitos pessoais para um tipo)
- **PortalKeyPersonnel → User**: N:1 (muitos pessoais para um usuário)
- **PortalKeyPersonnel → PortalPersonnelContacts**: 1:N (um pessoal para muitos contatos)

#### Identity
- **User → Area**: N:1 (muitos usuários para uma área)

#### Sync
- **SyncStatus → Client**: N:1 (muitos status para um cliente)
- **SyncStatus → Opportunity**: N:1 (muitos status para uma oportunidade)
- **SyncStatus → SyncStatusTypes**: N:1 (muitos status para um tipo)
- **SyncHistory → Client**: N:1 (muitos históricos para um cliente)
- **SyncHistory → Opportunity**: N:1 (muitos históricos para uma oportunidade)
- **SyncHistory → SyncStatusTypes**: N:1 (muitos históricos para um tipo)

### Relacionamentos de Contatos
- **PortalPersonnelContacts → ContactsTypes**: N:1 (muitos contatos para um tipo)
- **BCKPersonnelContacts → ContactsTypes**: N:1 (muitos contatos para um tipo)

## Constraints e Regras de Negócio

### Check Constraints

#### SyncStatus e SyncHistory
```sql
-- Garante que apenas uma entidade seja referenciada
CK_SyncStatus_SingleEntity: 
([ClientID] IS NOT NULL AND [OpportunityID] IS NULL) OR 
([ClientID] IS NULL AND [OpportunityID] IS NOT NULL)

CK_SyncHistory_SingleEntity: 
([ClientID] IS NOT NULL AND [OpportunityID] IS NULL) OR 
([ClientID] IS NULL AND [OpportunityID] IS NOT NULL)
```

### Unique Constraints
- **Client.PortalDataID**: Garante que um cliente tenha apenas um conjunto de dados do portal
- **OrganizationType.Code**: Código único para tipo de organização
- **Localization.IsoCode**: Código ISO único para localização
- **Category.Code**: Código único para categoria
- **ClientProgram.Code**: Código único para programa de cliente
- **PrivateClientCategory.Code**: Código único para categoria privada
- **BCKTypes.Code**: Código único para tipo de BCK
- **BCKPersonnelTypes.Code**: Código único para tipo de pessoal BCK
- **PortalPersonnelTypes.Code**: Código único para tipo de pessoal portal
- **ContactsTypes.Code**: Código único para tipo de contato
- **User.Email**: Email único para usuário
- **User.UserSmartnetId**: ID Smartnet único
- **User.UserJupiterId**: ID Jupiter único
- **Area.Code**: Código único para área
- **SyncStatusTypes.Code**: Código único para tipo de status

### Foreign Key Constraints
Todas as FKs possuem `ON DELETE RESTRICT` para garantir integridade referencial, exceto:
- **Client → PortalData**: `ON DELETE CASCADE` (se cliente for removido, dados do portal também são removidos)

## Seed Data

### SyncStatusTypes
```sql
INSERT INTO [Sync].[SyncStatusTypes] VALUES
(1, 'Pendente', 'PENDING', 'Aguardando processamento de sincronização', 1, '2025-01-01', '2025-01-01'),
(2, 'Processando', 'PROCESSING', 'Sincronização em andamento', 1, '2025-01-01', '2025-01-01'),
(3, 'Sincronizado', 'SYNCED', 'Sincronização concluída com sucesso', 1, '2025-01-01', '2025-01-01'),
(4, 'Erro', 'ERROR', 'Erro durante a sincronização', 1, '2025-01-01', '2025-01-01'),
(5, 'Cancelado', 'CANCELLED', 'Sincronização cancelada', 1, '2025-01-01', '2025-01-01'),
(6, 'Tentativa', 'RETRY', 'Nova tentativa de sincronização', 1, '2025-01-01', '2025-01-01');
```

### OrganizationType
```sql
INSERT INTO [Client].[OrganizationType] VALUES
(1, 'Sociedade Limitada', 'LTDA', 'Sociedade Limitada', 1, '2025-01-01', '2025-01-01'),
(2, 'Sociedade Anônima', 'SA', 'Sociedade Anônima', 1, '2025-01-01', '2025-01-01'),
(3, 'Microempreendedor Individual', 'MEI', 'Microempreendedor Individual', 1, '2025-01-01', '2025-01-01'),
(4, 'Empresa Individual', 'EI', 'Empresa Individual', 1, '2025-01-01', '2025-01-01'),
(5, 'Cooperativa', 'COOP', 'Cooperativa', 1, '2025-01-01', '2025-01-01'),
(6, 'Associação', 'ASSOC', 'Associação', 1, '2025-01-01', '2025-01-01'),
(7, 'Fundação', 'FUND', 'Fundação', 1, '2025-01-01', '2025-01-01'),
(8, 'Outros', 'OTHER', 'Outros tipos de organização', 1, '2025-01-01', '2025-01-01');
```

### Localization
```sql
INSERT INTO [Client].[Localization] VALUES
-- América do Sul
(1, 'Brasil', 'BRA', 'SOUTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(2, 'Argentina', 'ARG', 'SOUTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(3, 'Chile', 'CHL', 'SOUTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(4, 'Colômbia', 'COL', 'SOUTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(5, 'Peru', 'PER', 'SOUTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(6, 'Uruguai', 'URY', 'SOUTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(7, 'Paraguai', 'PRY', 'SOUTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
-- América do Norte
(8, 'México', 'MEX', 'NORTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(9, 'Estados Unidos', 'USA', 'NORTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
(10, 'Canadá', 'CAN', 'NORTH_AMERICA', 1, '2025-01-01', '2025-01-01'),
-- Europa
(11, 'Portugal', 'PRT', 'EUROPE', 1, '2025-01-01', '2025-01-01'),
(12, 'Espanha', 'ESP', 'EUROPE', 1, '2025-01-01', '2025-01-01'),
-- Outros
(13, 'Outros', 'OTH', 'OTHER', 1, '2025-01-01', '2025-01-01');
```

### Identity.Area
```sql
INSERT INTO [Identity].[Area] VALUES
(1, 'Área 1', '01', 'Descrição da Área 1', 1, '2025-01-01', '2025-01-01'),
(2, 'Área 2', '02', 'Descrição da Área 2', 1, '2025-01-01', '2025-01-01');
```

## Considerações de Performance

### Índices Estratégicos
- **Índices compostos** para consultas frequentes (ClientID + System, Status + OverallSyncStatus)
- **Índices filtrados** para campos nullable (ClientID IS NOT NULL)
- **Índices de auditoria** para CreatedDate e ModifiedDate
- **Índices de status** para IsActive em todas as tabelas de referência

### Otimizações de Consulta
- **Lazy Loading** para navigation properties
- **Eager Loading** para consultas específicas com Include()
- **Projection** para DTOs reduzindo transferência de dados
- **Pagination** para listagens grandes

### Monitoramento
- **Query Store** habilitado para análise de performance
- **Índices ausentes** monitorados via DMVs
- **Estatísticas** atualizadas automaticamente
- **Fragmentation** monitorada e corrigida periodicamente

## Manutenção e Backup

### Backup Strategy
- **Full Backup**: Diário às 2:00 AM
- **Differential Backup**: A cada 4 horas
- **Transaction Log Backup**: A cada 15 minutos
- **Retention**: 30 dias para full, 7 dias para differential, 24 horas para log

### Manutenção
- **Reindex**: Semanal para tabelas com alta fragmentação
- **Update Statistics**: Diário para tabelas com alta atividade
- **Consistency Check**: Semanal (DBCC CHECKDB)
- **Log Cleanup**: Diário para manter espaço em disco

## Segurança

### Permissões
- **Schema-level permissions** para bounded contexts
- **Row-level security** para dados sensíveis
- **Encryption** para dados pessoais (PII)
- **Audit** habilitado para operações críticas

### Acesso
- **Application Pool**: Acesso limitado apenas às tabelas necessárias
- **Read-only users**: Para relatórios e consultas
- **Service accounts**: Permissões específicas por contexto
- **Admin access**: Restrito e auditado 