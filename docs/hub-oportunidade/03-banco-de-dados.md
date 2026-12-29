# Banco de dados

Versão: 16/11/2026

[[_TOC_]]

## 1. Schema HUB

O formulário grava no schema `HUB` do banco do portal (SQL Server). Não há migrations: os objetos são criados e alterados por
scripts aplicados à mão, em ordem (seção 6). Os scripts são compatíveis com o nível de compatibilidade **120** (não usam
`STRING_AGG`, `OPENJSON`, `TRIM`, `CREATE OR ALTER` nem `DROP IF EXISTS`) e rodam também no 150.

::: mermaid
graph TD
    O["HUB.HUBOpportunities (solicitação)"] --> S["HUB.HUBOpportunitySplit (splits)"]
    O --> T["HUB.HUBOpportunityTeamMember (Team Member)"]
    O --> C["HUB.HUBOpportunityComentario (comentários)"]
    O --> Q["HUB.HUBOpportunityPesquisaQsa (Pesquisa QSA)"]
    O --> A["HUB.HUBOpportunityAnexo (anexos)"]
    A --> AC["HUB.HUBOpportunityAnexoConteudo (arquivo)"]
    K["HUB.HUBOpportunityAnexoCategoria (tipos de anexo)"] --> A
    O --> N["HUB.HUBOpportunityAnexoNaoAplicavel (tipo marcado como não aplicável)"]
    K --> N
    L["HUB.ERSOpcoesEscolha (listas)"]
    SL["HUB.ServiceLineL3, L4, L5"]
    F["HUB.fn_GetOpportunitiesByUserAccess"] --> O
    F --> OSA["Opportunity.OpportunitySecurityAccess (outro módulo)"]
:::

| Tabela | Para que serve | Criada por |
|---|---|---|
| `HUB.HUBOpportunities` | A solicitação: uma linha por solicitação, com todos os campos das cinco abas. Colunas de negócio aceitam nulo (o rascunho salva incompleto) | 01 |
| `HUB.HUBOpportunitySplit` | Splits da solicitação (1..N), substituídas a cada salvar; `Ordem` é a posição na tela | 01 |
| `HUB.ERSOpcoesEscolha` | Opções de todas as listas suspensas, por `NomeInterno` | 01 |
| `HUB.ServiceLineL3`, `L4`, `L5` | Service Lines em cascata (L4 liga ao L3 pelo texto; L5 ao L4) | 01 |
| `HUB.HUBOpportunityAnexoCategoria` | Tipos de anexo por aba; só os com `Ativa = 1` aparecem | MUD-45 |
| `HUB.HUBOpportunityAnexo` | Metadados dos anexos; remoção lógica | MUD-45 |
| `HUB.HUBOpportunityAnexoConteudo` | Conteúdo do arquivo (armazenamento no banco) | MUD-93 |
| `HUB.HUBOpportunityComentario` | Comentários da solicitação (sem edição nem exclusão) | MUD-99 |
| `HUB.HUBOpportunityTeamMember` | Team Member da solicitação; membro ativo dá acesso | MUD-101 |
| `HUB.HUBOpportunityPesquisaQsa` | Pesquisa QSA do KYC-BCK (só o HUB inclui) | MUD-112 |
| `HUB.HUBOpportunityAnexoNaoAplicavel` | Tipos de anexo do KYC-BCK marcados pelo HUB como não aplicáveis | MUD-112 |
| `HUB.CargaUsuarioMUD116`, `HUB.CargaUsuarioMUD118` | Registro do que as cargas de usuários incluíram (usado só pelo rollback delas) | MUD-116, MUD-118 |
| `HUB.RetiradaPerfilMUD122` | Registro dos perfis retirados pelo script opcional `MUD-122` (usado pelo rollback dele); só existe se o opcional rodar | MUD-122 (opcional) |

Objetos fora do schema usados pelo HUB:

| Objeto | Uso |
|---|---|
| `Opportunity.OpportunitySecurityAccess` | Usuários por projeto (`ServiceProjectName`); base da regra "projeto em comum". O HUB só lê; o script 03 cria índices nela |
| `Identity.User`, `Identity.UserSystemProfile`, `Identity.SystemProfile` | Usuários e perfis (Administrador 1, Executivo 2, Central de Cadastro 3); as cargas 44 e 46 incluem usuários e perfis |
| `Identity.Permission`, `Identity.SystemProfilePermission` | URLs `frontend` e menu do portal por perfil; scripts 06, MUD-45, MUD-73, MUD-100, MUD-107 e MUD-117 |
| `Client.Client` | Cadastro de clientes; fonte do GUP (Descrição do Controlador ou o próprio nome quando o cliente é a controladora) |

Convenções: datas de auditoria em UTC (`CreatedDate`, `ModifiedDate`, `DataSubmissao`, `DataCriacao`); datas de negócio sem hora;
campos de lista e de Sim/Não gravam o **texto** da opção (`nvarchar`); listas de vários itens gravam JSON em `nvarchar(max)` com
restrição `CHECK` (vazio ou texto entre `[` e `]`); seleção múltipla simples grava os textos separados por `"; "`.

## 2. Dicionário de dados

Gerado a partir de `Scripts/HUB/01_schema_e_tabelas_HUB.sql`, dos scripts `Scripts/HUB/mudancas/MUD-*.sql`, do
[CATALOGO-OBJETOS.md](../../Scripts/HUB/CATALOGO-OBJETOS.md) e da planilha do dicionário de campos. "Script" é onde a coluna nasce:
`01` = script de criação (que já traz as colunas das mudanças até a `MUD-92`); `MUD-xx` = script de `Scripts/HUB/mudancas`. O
significado traz o rótulo da tela e a aba; "fora da tela" é coluna mantida no banco e no contrato, sem campo na tela.

### `HUB.ERSOpcoesEscolha`

Opções das listas da tela (NomeInterno = lista; OpcaoPai = opção do campo pai nas listas em cascata).

Colunas: 12.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | 01 | Chave (identidade) |
| `Lista` | nvarchar(100) | não | 01 | Origem da opção (dado; a tela não mostra) |
| `Campo` | nvarchar(200) | não | 01 | Nome do campo da lista |
| `NomeInterno` | nvarchar(200) | não | 01 | Nome da lista (chave usada pela tela e pela API) |
| `ColunaTabela` | nvarchar(200) | sim | 01 | Coluna da solicitação que recebe o valor |
| `TipoCampo` | nvarchar(30) | não | 01 | Tipo do campo na origem |
| `Obrigatorio` | bit | não | 01 | Informativo da origem |
| `ValorPadrao` | nvarchar(400) | sim | 01 | Informativo da origem |
| `PermitePreenchimento` | bit | não | 01 | Informativo da origem |
| `Ordem` | int | não | 01 | Posição na tela |
| `Opcao` | nvarchar(400) | não | 01 | Texto da opção (é o que fica gravado na solicitação) |
| `OpcaoPai` | nvarchar(400) | sim | 01 | Opção do campo pai (listas em cascata) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ERSOpcoesEscolha` | Id | 01 |
| Índice NONCLUSTERED | `IX_ERSOpcoesEscolha_NomeInterno` | NomeInterno,Opcao (inc),Ordem (inc) | 01 |

### `HUB.HUBOpportunities`

Solicitação de oportunidade (uma linha por solicitação; colunas de negócio aceitam NULL: o rascunho pode ser salvo incompleto, a obrigatoriedade é conferida no submit pela API).

Colunas: 211.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | 01 | Chave (identidade) |
| `TipoRequisicao` | nvarchar(255) | sim | 01 | Tipo de solicitação (Cabeçalho) |
| `TipoTarget` | nvarchar(255) | sim | 01 | Tipo Target: fora da tela |
| `NivelSuporte` | nvarchar(255) | sim | 01 | Nível de Suporte: fora da tela |
| `TipoDocumento` | nvarchar(255) | sim | 01 | Tipo de documento (Dados para Oportunidade > Dados Gerais) |
| `Documento` | nvarchar(50) | sim | 01 | Número do documento (Dados para Oportunidade > Dados Gerais) |
| `Cliente` | nvarchar(255) | sim | 01 | Nome do cliente (Dados para Oportunidade > Dados Gerais) |
| `GUP` | nvarchar(255) | sim | 01 | GUP (KYC-BCK) |
| `OutrasServiceLines` | nvarchar(255) | sim | 01 | Outra Service Lines?: fora da tela |
| `ServiceLinesAdicionais` | nvarchar(255) | sim | 01 | Service Lines Adicionais: fora da tela |
| `OutrasEmpresasEnvolvidas` | nvarchar(255) | sim | 01 | Outra empresa envolvida?: fora da tela |
| `TituloOportunidade` | nvarchar(255) | sim | 01 | Opportunity Name (Dados para Oportunidade > Basic Information) |
| `DescricaoOportunidade` | nvarchar(2000) | sim | 01 | Opportunity Description (Dados para Oportunidade > Basic Information) |
| `DescricaoOportunidadeIngles` | nvarchar(2000) | sim | 01 | Descrição da oportunidade em inglês (Independência & Conflitos) |
| `TipoEngagement` | nvarchar(255) | sim | 01 | Tipo de Engagement: fora da tela |
| `OrigemOportunidade` | nvarchar(255) | sim | 01 | Source of Opportunity (Dados para Oportunidade > Basic Information) |
| `NumeroApjnet` | bigint | sim | 01 | Número Smartnet: fora da tela |
| `ExpectedHours` | int | sim | 01 | Expected Hours: fora da tela |
| `ExpectedAmountBRL` | decimal(18,2) | sim | 01 | Total Global Opportunity Amount (Dados para Oportunidade > Basic Information) |
| `OpportunityStatus` | nvarchar(255) | sim | 01 | Status da oportunidade (integração) (Dados para Oportunidade > Dados Gerais) |
| `OpportunityCloseDate` | datetime2(3) | sim | 01 | Proposal Due Date (Dados para Oportunidade > Basic Information) |
| `ExpectedStartDate` | datetime2(3) | sim | 01 | Project Start Date (Dados para Oportunidade > Basic Information) |
| `ProjectedCloseDate` | datetime2(3) | sim | 01 | Project End Date (Dados para Oportunidade > Basic Information) |
| `EngagementCriado` | bit | sim | 01 | Engagement criado (Dados para Oportunidade > Dados Gerais) |
| `EngagementOrigem` | nvarchar(255) | sim | 01 | Engagement Origem: fora da tela |
| `OportunidadePredecessora` | nvarchar(255) | sim | 01 | Predecessor Opportunity (Dados para Oportunidade > Basic Information) |
| `OpportunityType` | nvarchar(255) | sim | 01 | Opportunity Type (Dados para Oportunidade > Basic Information) |
| `BillingArrangement` | nvarchar(255) | sim | 01 | Billing Arrangement (uma opção): fora da tela |
| `HaveraInteracaoEntidadeLocal` | nvarchar(255) | sim | 01 | Haverá interação com a entidade local?: fora da tela |
| `ServiceLineL3` | nvarchar(255) | sim | 01 | Service Line L3: fora da tela |
| `ServiceLineL4` | nvarchar(255) | sim | 01 | Service Line L4: fora da tela |
| `LocalClientServiceLevel` | nvarchar(255) | sim | 01 | Local Client Service Level: fora da tela |
| `DeloitteparaoFaturamento` | nvarchar(255) | sim | 01 | Deloitte para o Faturamento: fora da tela |
| `CidadedeEmissaodoFaturamento` | nvarchar(255) | sim | 01 | Cidade de Emissão do Faturamento: fora da tela |
| `ServiceClassifiedAsInnovation` | nvarchar(255) | sim | 01 | Is the Service classified as Innovation? (and Don't leverage or is leveraged on a Digital Asset?): fora da tela |
| `OfferClassifiedAsNonTraditionalBM` | nvarchar(255) | sim | 01 | Can this offer be classified as a Non-traditional Business Model?: fora da tela |
| `InvestorDevelopInnovationEngagement` | nvarchar(255) | sim | 01 | Will we invest or develop innovation in the engagement?: fora da tela |
| `Oralliance` | nvarchar(255) | sim | 01 | Is the project in any way related to ecosystem and/or alliance?: fora da tela |
| `StrategicGrowthOffering` | nvarchar(255) | sim | 01 | Strategic Growth Offering: fora da tela |
| `Operate` | nvarchar(255) | sim | 01 | Operate?: fora da tela |
| `PercentualOperate` | decimal(5,2) | sim | 01 | Percentual Operate: fora da tela |
| `OperateType` | nvarchar(255) | sim | 01 | Operate Type: fora da tela |
| `HonorariosContingentes` | nvarchar(255) | sim | 01 | Honorários contingentes?: fora da tela |
| `PDD` | nvarchar(255) | sim | 01 | P&DD?: fora da tela |
| `UtilizacaoTerceiros` | nvarchar(255) | sim | 01 | Utilização de Terceiros?: fora da tela |
| `RiscoCliente` | nvarchar(255) | sim | 01 | Risco do cliente (Risco-DRMS) |
| `RiscoTrabalho` | nvarchar(255) | sim | 01 | Risco do trabalho (Risco-DRMS) |
| `Riscofinal` | nvarchar(255) | sim | 01 | Risco Final (Risco-DRMS) |
| `AreaDetalhamentoDespesas` | nvarchar(2000) | sim | 01 | Área de detalhamento de despesas: fora da tela |
| `Socio` | nvarchar(255) | sim | 01 | Sócio: fora da tela |
| `GerenteOwner` | nvarchar(255) | sim | 01 | GerenteOwner: fora da tela |
| `Diretor` | nvarchar(255) | sim | 01 | Diretor: fora da tela |
| `GerenteSuplente` | nvarchar(255) | sim | 01 | Gerente Suplente: fora da tela |
| `SalesManager` | nvarchar(255) | sim | 01 | Sales Manager: fora da tela |
| `PercentualSalesManager` | decimal(5,2) | sim | 01 | Percentual Sales Manager: fora da tela |
| `SalesPartner` | nvarchar(255) | sim | 01 | Sales Partner: fora da tela |
| `PercentualSalesPartner` | decimal(5,2) | sim | 01 | Percentual Sales Partner: fora da tela |
| `PON` | nvarchar(255) | sim | 01 | PDN: fora da tela |
| `ResponsavelCelula` | nvarchar(255) | sim | 01 | Responsável Hub Riscos (Dados para Oportunidade > Dados Gerais) |
| `ResponsavelCSC` | nvarchar(255) | sim | 01 | Responsável Hub Finance (Dados para Oportunidade > Dados Gerais) |
| `PessoaNoCliente` | nvarchar(255) | sim | 01 | Pessoa no Cliente: fora da tela |
| `EmailContato` | nvarchar(255) | sim | 01 | E-mail para contato: fora da tela |
| `TelefoneContato` | nvarchar(255) | sim | 01 | Telefone para contato: fora da tela |
| `PosicaoEmpresa` | nvarchar(255) | sim | 01 | Posição na empresa: fora da tela |
| `FinalidadedoContato` | nvarchar(255) | sim | 01 | Finalidade do contato: fora da tela |
| `DataEnvioDraft` | datetime2(3) | sim | 01 | Data Envio Draft: fora da tela |
| `DataEnvioFinal` | datetime2(3) | sim | 01 | Data Envio Final: fora da tela |
| `DataAceite` | datetime2(3) | sim | 01 | Data Aceite: fora da tela |
| `LinkdoCLM` | nvarchar(1000) | sim | 01 | Link do CLM: fora da tela |
| `NumEnvioPAF` | bigint | sim | 01 | Número de envio da PAF (PAF-Engagement) |
| `GerenteOptouSolicitar` | bit | sim | 01 | Gerente optou por solicitar?: fora da tela |
| `DataInicio` | datetime2(3) | sim | 01 | Data da solicitação (KYC-BCK) |
| `DataFim` | datetime2(3) | sim | 01 | Data de conclusão do BCK (KYC-BCK) |
| `SolicitacaoBCK` | nvarchar(255) | sim | 01 | Número da solicitação BCK (KYC-BCK) |
| `AnalistaResponsavel` | nvarchar(255) | sim | 01 | Analista responsável (KYC-BCK) |
| `ReservadoTextoBCK` | nvarchar(max) | sim | 01 | Reservado para texto - BCK: fora da tela |
| `DataPesquisa` | datetime2(3) | sim | 01 | Data da pesquisa (Independência & Conflitos) |
| `DataEnvioSRM` | datetime2(3) | sim | 01 | Data de envio SRM (Independência & Conflitos) |
| `ReservadoTextoDESCSRM` | nvarchar(max) | sim | 01 | Reservado para texto - DESC/SRM (Independência & Conflitos) |
| `NumeroDCCs` | bigint | sim | 01 | Número DCCS (Independência & Conflitos) |
| `DataInicioDCCs` | datetime2(3) | sim | 01 | Data Início - DCCS (Independência & Conflitos) |
| `DataFimDCCs` | datetime2(3) | sim | 01 | Data Fim - DCCS (Independência & Conflitos) |
| `AnalistaDCCs` | nvarchar(255) | sim | 01 | Analista DCCS (Independência & Conflitos) |
| `ReservaTextoDCCs` | nvarchar(max) | sim | 01 | Reservado para texto - DCCS: fora da tela |
| `NumeroDMRs` | bigint | sim | 01 | Número DRMS (Risco-DRMS) |
| `DataInicioDRMs` | datetime2(3) | sim | 01 | Data de início DRMS (Risco-DRMS) |
| `DataFimDRMs` | datetime2(3) | sim | 01 | Data de conclusão do DRMS (Risco-DRMS) |
| `ReservadoTextoDRMs` | nvarchar(max) | sim | 01 | Reservado para texto - DRMS (Risco-DRMS) |
| `CidadeEmissaoFaturamento` | nvarchar(255) | sim | 01 | CidadeEmissaoFaturamento: fora da tela |
| `Deloitte_Para_Faturamento` | nvarchar(255) | sim | 01 | Deloitte_Para_Faturamento: fora da tela |
| `CriadoPorEmail` | nvarchar(255) | sim | 01 | E-mail de quem criou (vem do login) |
| `Business` | nvarchar(10) | sim | 01 | Business: fora da tela |
| `OpportunityLeaderNome` | nvarchar(255) | sim | 01 | Opportunity Leader: nome (Dados para Oportunidade > Basic Information) |
| `OpportunityLeaderEmail` | nvarchar(255) | sim | 01 | Opportunity Leader: e-mail |
| `DespesasTransferenciaHonorarios` | bit | sim | 01 | Pagará despesas através da transferência para honorários: fora da tela |
| `DespesasFaturamento` | bit | sim | 01 | Pagará despesas através do faturamento de despesas: fora da tela |
| `UtilizarDrmsExistente` | nvarchar(255) | sim | 01, MUD-24 | Será utilizado um DRMS existente? (Dados para Oportunidade > Dados Gerais) |
| `NumeroCaseDrms` | nvarchar(50) | sim | 01, MUD-24 | Número do DRMS (Dados para Oportunidade > Dados Gerais) |
| `JupiterOpportunityId` | nvarchar(50) | sim | 01, MUD-87 | Número da Oportunidade (Dados Gerais > Retorno da integração; até 23/11 "ID Oportunidade") |
| `Stage` | nvarchar(50) | sim | 01 | Stage (Dados para Oportunidade > Basic Information) |
| `Probability` | int | sim | 01 | Probability (%) (Dados para Oportunidade > Basic Information) |
| `PrimaryGeography` | nvarchar(100) | sim | 01 | Primary Geography (Dados para Oportunidade > Basic Information) |
| `EnglishAccountName` | nvarchar(255) | sim | 01 | English Account Name (Dados para Oportunidade > Basic Information) |
| `ContractingCurrency` | nvarchar(50) | sim | 01 | Contracting Currency (Dados para Oportunidade > Basic Information) |
| `ImoSgo` | nvarchar(255) | sim | 01 | IMO/SGO (Dados para Oportunidade > Basic Information) |
| `Recurring` | nvarchar(10) | sim | 01 | Recurring (Dados para Oportunidade > Basic Information) |
| `EligibleForRenewal` | nvarchar(10) | sim | 01 | Eligible for Renewal? (Dados para Oportunidade > Basic Information) |
| `ExpectedCloseDate` | date | sim | 01 | Expected Close Date (Dados para Oportunidade > Basic Information) |
| `GrossMargin` | decimal(5,2) | sim | 01 | Gross Margin (Dados para Oportunidade > Opportunity Details) |
| `AlternativeDeliveryModels` | nvarchar(500) | sim | 01 | Alternative Delivery Model(s) Used (Dados para Oportunidade > Opportunity Details) |
| `IsParentFrameworkAgreement` | nvarchar(50) | sim | 01 | Is this a Parent Framework Agreement? (Dados para Oportunidade > Opportunity Details) |
| `IsChildFrameworkAgreement` | nvarchar(50) | sim | 01 | Is this a Child Framework Agreement? (Dados para Oportunidade > Opportunity Details) |
| `OfficeLocation` | nvarchar(255) | sim | 01 | Office Location (Dados para Oportunidade > Opportunity Details) |
| `OpportunityGroupName` | nvarchar(255) | sim | 01 | Opportunity Group Name (Dados para Oportunidade > Opportunity Details) |
| `DeloitteLegalEntity` | nvarchar(255) | sim | 01 | Deloitte Legal Entity (Dados para Oportunidade > Opportunity Details) |
| `OralsAnticipated` | nvarchar(50) | sim | 01 | Orals Anticipated? (Dados para Oportunidade > Opportunity Details) |
| `RfpProcess` | nvarchar(50) | sim | 01 | Will there be a RFP Process? (Dados para Oportunidade > Opportunity Details) |
| `OpportunityStartDate` | date | sim | 01 | Opportunity Start Date (Dados para Oportunidade > Opportunity Details) |
| `EngagementIndustry` | nvarchar(255) | sim | 01 | Engagement Industry (Dados para Oportunidade > Opportunity Details) |
| `EngagementSector` | nvarchar(255) | sim | 01 | Engagement Sector (Dados para Oportunidade > Opportunity Details) |
| `TagAssignments` | nvarchar(500) | sim | 01 | Tags (Dados para Oportunidade > Related Details) |
| `G2GOverallRating` | nvarchar(50) | sim | 01 | Overall Rating (Dados para Oportunidade > Related Details) |
| `RelationshipsQ1` | nvarchar(50) | sim | 01 | Status (Dados para Oportunidade > Related Details) |
| `RelationshipsQ2` | nvarchar(10) | sim | 01 | Do we know how our client will make the decision? (Dados para Oportunidade > Related Details) |
| `RelationshipsQ3` | nvarchar(10) | sim | 01 | Do we know all the key influencers and decision makers, and their needs? (Dados para Oportunidade > Related Details) |
| `RelationshipsQ4` | nvarchar(10) | sim | 01 | Are decision makers working with us, helping to clarify their needs? (Dados para Oportunidade > Related Details) |
| `RelationshipsQ5` | nvarchar(1000) | sim | 01 | Commentary (Dados para Oportunidade > Related Details) |
| `RelationshipsQ6` | nvarchar(1000) | sim | 01 | Action Required to Get to Green (Dados para Oportunidade > Related Details) |
| `BrandQ1` | nvarchar(50) | sim | 01 | Status (Dados para Oportunidade > Related Details) |
| `BrandQ2` | nvarchar(10) | sim | 01 | For these services, does our client view Deloitte as a market leader? (Dados para Oportunidade > Related Details) |
| `BrandQ3` | nvarchar(10) | sim | 01 | Do we have any unaddressed issues with previous engagements at this client? (Dados para Oportunidade > Related Details) |
| `BrandQ4` | nvarchar(10) | sim | 01 | Have we lost engagements at this client without being provided feedback? (Dados para Oportunidade > Related Details) |
| `BrandQ5` | nvarchar(100) | sim | 01 | Is another firm an incumbent? (Dados para Oportunidade > Related Details) |
| `BrandQ6` | nvarchar(1000) | sim | 01 | Commentary (Dados para Oportunidade > Related Details) |
| `BrandQ7` | nvarchar(1000) | sim | 01 | Action Required to Get to Green (Dados para Oportunidade > Related Details) |
| `TeamQ1` | nvarchar(50) | sim | 01 | Status (Dados para Oportunidade > Related Details) |
| `TeamQ2` | nvarchar(10) | sim | 01 | Do our engagement leaders and key team leads have superior qualifications? (Dados para Oportunidade > Related Details) |
| `TeamQ3` | nvarchar(10) | sim | 01 | Does our team composition demonstrate Deloitte's commitment? (Dados para Oportunidade > Related Details) |
| `TeamQ4` | nvarchar(10) | sim | 01 | Are we responsive and timely to all pursuit process and client requests? (Dados para Oportunidade > Related Details) |
| `TeamQ5` | nvarchar(1000) | sim | 01 | Commentary (Dados para Oportunidade > Related Details) |
| `TeamQ6` | nvarchar(1000) | sim | 01 | Action Required to Get to Green (Dados para Oportunidade > Related Details) |
| `SolutionQ1` | nvarchar(50) | sim | 01 | Status (Dados para Oportunidade > Related Details) |
| `SolutionQ2` | nvarchar(10) | sim | 01 | Does our proposed solution (or approach) solve the client's problem? (Dados para Oportunidade > Related Details) |
| `SolutionQ3` | nvarchar(10) | sim | 01 | Does our proposed solution solve only the scope our client requested? (Dados para Oportunidade > Related Details) |
| `SolutionQ4` | nvarchar(50) | sim | 01 | Do we have all the capabilities required to design, build, implement? (Dados para Oportunidade > Related Details) |
| `SolutionQ5` | nvarchar(1000) | sim | 01 | Commentary (Dados para Oportunidade > Related Details) |
| `SolutionQ6` | nvarchar(1000) | sim | 01 | Action Required to Get to Green (Dados para Oportunidade > Related Details) |
| `PricingQ1` a `PricingQ7` | nvarchar(50), (10), (50), (10), (50), (1000), (1000) | sim | MUD-124 | Pricing: Status, 4 perguntas (2 com Not applicable or allowable), Commentary e Action Required (Related Details) |
| `OralsQ1` a `OralsQ6` | nvarchar(50), (10), (10), (10), (1000), (1000) | sim | MUD-124 | Orals: Status, 3 perguntas Yes/No, Commentary e Action Required (Related Details) |
| `DccsExistente` | nvarchar(3) | sim | MUD-123 | "DCCS existente?" (Sim ou Não), aba Independência |
| `GupInformada` | nvarchar(255) | sim | MUD-128 | "GUP correta (se divergente)", aba KYC-BCK: GUP que o Executivo ou a Central consideram correta quando a do cadastro está desatualizada; não altera o GUP |
| `ConfirmacaoEnvolvidosBck` | nvarchar(10) | sim | MUD-129 | Aba KYC-BCK, abaixo da Pesquisa QSA: "Confirma que foram inseridas todas as pessoas jurídicas e físicas que terão envolvimento na prestação do trabalho?" (caixa de marcar; Yes) |
| `CaseContinuanceDrms` | bit | sim | MUD-129 | Aba Risco-DRMS, abaixo dos status: "Case continuance?" (Sim/Não; Executivo, Central e Administrador desde 27/11) |
| `NumeroDrmsAnterior` | nvarchar(50) | sim | MUD-129 | Aba Risco-DRMS: número do DRMS anterior, com Case continuance? = Sim (Executivo, Central e Administrador desde 27/11) |
| `StatusSolicitacao` | int | não | 01 | Situação do registro (Cabeçalho) |
| `ModificadoPorEmail` | nvarchar(255) | sim | 01 | E-mail de quem alterou por último |
| `DataSubmissao` | datetime2(3) | sim | 01 | Data do submit (UTC) |
| `ExclusaoLogica` | bit | não | 01 | Exclusão lógica (1 = excluída; some de toda consulta) |
| `CreatedDate` | datetime2(3) | não | 01 | Data de criação (UTC) |
| `ModifiedDate` | datetime2(3) | sim | 01 | Data da última alteração (UTC); usada na conferência de versão |
| `StatusBck` | nvarchar(255) | sim | 01, MUD-85 | BCK (KYC-BCK) |
| `ClientesAdicionaisJson` | nvarchar(max) | sim | 01, MUD-75 | Clientes adicionais (KYC-BCK) |
| `PesquisasAdicionaisJson` | nvarchar(max) | sim | 01, MUD-75 | Pesquisas adicionais (pessoas físicas não constantes no QSA) (KYC-BCK) |
| `StatusDesc` | nvarchar(50) | sim | 01, MUD-87 | DESC (Independência & Conflitos) |
| `StatusSrm` | nvarchar(50) | sim | 01, MUD-87 | SRM (Independência & Conflitos) |
| `StatusDccs` | nvarchar(50) | sim | 01, MUD-87 | DCCS (Independência & Conflitos) |
| `StatusPmr` | nvarchar(50) | sim | 01, MUD-87 | PMR (Risco-DRMS) |
| `StatusDrms` | nvarchar(50) | sim | 01, MUD-87 | DRMS (Risco-DRMS) |
| `StatusProposta` | nvarchar(50) | sim | 01, MUD-87 | Proposta (PAF-Engagement) |
| `StatusPaf` | nvarchar(50) | sim | 01, MUD-87 | PAF (PAF-Engagement) |
| `StatusEngagement` | nvarchar(50) | sim | 01, MUD-87 | Engagement (PAF-Engagement) |
| `ResponsavelCelulaAlteradoPor` | nvarchar(255) | sim | 01, MUD-88 | Responsável Hub Riscos alterado por: fora da tela |
| `ResponsavelCelulaAlteradoEm` | datetime2(7) | sim | 01, MUD-88 | Responsável Hub Riscos alterado em: fora da tela |
| `ResponsavelCSCAlteradoPor` | nvarchar(255) | sim | 01, MUD-88 | Responsável Hub Finance alterado por: fora da tela |
| `ResponsavelCSCAlteradoEm` | datetime2(7) | sim | 01, MUD-88 | Responsável Hub Finance alterado em: fora da tela |
| `MotivoEncerramento` | nvarchar(255) | sim | 01, MUD-89 | Motivo do encerramento (Dados para Oportunidade > Basic Information) |
| `ComentarioEncerramento` | nvarchar(2000) | sim | 01, MUD-89 | Comentário do encerramento (Dados para Oportunidade > Basic Information) |
| `BillingArrangementJson` | nvarchar(max) | sim | 01, MUD-89 | Billing Arrangement (Dados para Oportunidade > Basic Information) |
| `ExpectedFrameworkAmount` | decimal(18,2) | sim | 01, MUD-90 | Expected Framework Amount (Dados para Oportunidade > Opportunity Details) |
| `FrameworkStartDate` | date | sim | 01, MUD-90 | Framework Duration Start Date (Dados para Oportunidade > Opportunity Details) |
| `FrameworkEndDate` | date | sim | 01, MUD-90 | Framework Duration End Date (Dados para Oportunidade > Opportunity Details) |
| `FrameworkParentOpportunity` | nvarchar(255) | sim | 01, MUD-90 | Framework Parent Opportunity (Dados para Oportunidade > Opportunity Details) |
| `RecurringAnos` | int | sim | 01, MUD-91 | Estimated Recurring Number of Years (Dados para Oportunidade > Basic Information) |
| `RecurringValoresJson` | nvarchar(max) | sim | 01, MUD-91 | Valor por ano: fora da tela |
| `Competidor` | nvarchar(255) | sim | 01, MUD-91 | Competidor (Dados para Oportunidade > Related Details) |
| `CondicoesIndependencia` | nvarchar(1500) | sim | MUD-95 | Condições da Independência (várias opções) (Independência & Conflitos) |
| `ClienteConstaDesc` | bit | sim | MUD-95 | Cliente consta no DESC? (Independência & Conflitos) |
| `NomeLcsp` | nvarchar(255) | sim | MUD-95 | Nome do LCSP (Independência & Conflitos) |
| `LinkSrm` | nvarchar(1000) | sim | MUD-95 | Link do SRM (Independência & Conflitos) |
| `AnalistaDrms` | nvarchar(255) | sim | MUD-96 | Analista DRMS: fora da tela |
| `NumeroEngagementCriado` | nvarchar(100) | sim | MUD-97 | Número do engagement criado (PAF-Engagement) |
| `ReembolsoDespesas` | nvarchar(100) | sim | MUD-97 | Reembolso das despesas (PAF-Engagement) |
| `ReservadoTextoOrcamento` | nvarchar(max) | sim | MUD-97 | Reservado para texto - Orçamento (PAF-Engagement) |
| `StatusCriacaoOportunidade` | nvarchar(50) | sim | MUD-98 | Status da criação da oportunidade (Cabeçalho) |
| `NumeroEngagementPai` | nvarchar(50) | sim | MUD-98 | Número do engagement pai (Dados para Oportunidade > Dados Gerais) |
| `NumeroEngagementAditivo` | nvarchar(50) | sim | MUD-98 | Número do engagement a ser aditivado (Dados para Oportunidade > Dados Gerais) |
| `OportunidadeJaCriada` | nvarchar(10) | sim | MUD-98 | A oportunidade já foi criada? (Dados para Oportunidade > Dados Gerais) |
| `ValorAnualRecorrente` | decimal(18,2) | sim | MUD-98 | Estimated Global Annual Fees (Dados para Oportunidade > Basic Information) |
| `ValidacaoDrmsHub` | nvarchar(20) | sim | MUD-102 | Validação do HUB (Dados para Oportunidade > Dados Gerais) |
| `StatusAtendimento` | nvarchar(50) | sim | MUD-105 | Status da solicitação (Cabeçalho) |
| `AnalistaAtendimentoNome` | nvarchar(255) | sim | MUD-106 | Responsável Hub: nome (cabeçalho; só o HUB grava) |
| `AnalistaAtendimentoEmail` | nvarchar(255) | sim | MUD-106 | Responsável Hub: e-mail (filtro da listagem) |
| `StatusTextoBck` | nvarchar(500) | sim | MUD-109 | Status (KYC-BCK): fora da tela |
| `AberturaNovoEngagement` | nvarchar(10) | sim | MUD-110 | Abertura de novo engagement? (Dados para Oportunidade > Dados Gerais) |
| `NumeroEngagementOrigem` | nvarchar(50) | sim | MUD-110 | Número do engagement de origem (Dados para Oportunidade > Dados Gerais) |
| `ClienteId` | int | sim | MUD-112 | Cadastro do cliente achado pela consulta do documento (fonte do GUP) |
| `StatusTextoIndependencia` | nvarchar(500) | sim | MUD-114 | Status (Independência): fora da tela |
| `StatusTextoRisco` | nvarchar(500) | sim | MUD-114 | Status (Risco-DRMS): fora da tela |
| `StatusTextoOrcamento` | nvarchar(500) | sim | MUD-114 | Status (PAF-Engagement): fora da tela |
| `DescricaoOportunidadePt` | nvarchar(2000) | sim | MUD-114 | Descrição da oportunidade em português (Independência & Conflitos) |
| `IdSrm` | nvarchar(100) | sim | MUD-114 | ID do SRM (Independência & Conflitos) |
| `AcaoASerTomada` | nvarchar(500) | sim | MUD-114 | Ação a ser tomada (Independência & Conflitos) |
| `LinkDccs` | nvarchar(1000) | sim | MUD-114 | Link do DCCS (Independência & Conflitos) |
| `ComentarioValidacaoDrms` | nvarchar(500) | sim | MUD-114 | Comentário da validação do DRMS (Dados para Oportunidade > Dados Gerais) |
| `AlliancePartner` | nvarchar(255) | sim | MUD-121 | Alliance Partner (Dados para Oportunidade > Basic Information) |
| `ReferralSourceCategory` | nvarchar(255) | sim | MUD-121 | Referral Source Category (Dados para Oportunidade > Basic Information) |
| `PrimaryReferralSource` | nvarchar(255) | sim | MUD-121 | Primary Referral Source (Dados para Oportunidade > Basic Information) |
| `PrimaryReferralSourceContact` | nvarchar(255) | sim | MUD-121 | Primary Referral Source Contact (Dados para Oportunidade > Basic Information) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunities` | Id | 01 |
| CHECK (4) | `CK_HUBOpportunities_*` | Colunas JSON: vazio ou texto entre `[` e `]` | 01, MUD-75, MUD-89, MUD-91 |
| Índice NONCLUSTERED | `IX_HUBOpportunities_AnalistaAtendimentoEmail` | AnalistaAtendimentoEmail | MUD-106 |
| Índice NONCLUSTERED | `IX_HUBOpportunities_CriadoPorEmail` | CriadoPorEmail,ExclusaoLogica (inc),StatusSolicitacao (inc) | 01 |
| Índice NONCLUSTERED | `IX_HUBOpportunities_Listagem` | ExclusaoLogica,CriadoPorEmail,StatusSolicitacao,ModifiedDate (inc),CreatedDate (inc) | 01 |

### `HUB.HUBOpportunityAnexo`

Anexos da solicitação (metadados; remoção lógica).

Colunas: 17.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | MUD-45 | Chave (identidade) |
| `HUBOpportunityId` | bigint | não | MUD-45 | Solicitação (FK para HUB.HUBOpportunities.Id) |
| `CategoriaId` | int | sim | MUD-45 | Tipo de anexo (FK para HUB.HUBOpportunityAnexoCategoria.Id) |
| `Situacao` | tinyint | não | MUD-45 | Situação do anexo: 1 envio pendente, 2 disponível, 3 remoção pendente, 4 removido |
| `Provedor` | nvarchar(30) | não | MUD-45 | Onde o arquivo está (Banco) |
| `NomeArquivoOriginal` | nvarchar(255) | não | MUD-45 | Nome do arquivo, sem caminho |
| `ContentType` | nvarchar(255) | sim | MUD-45 | Tipo do conteúdo |
| `TamanhoBytes` | bigint | sim | MUD-45 | Tamanho em bytes |
| `HashSha256` | varbinary(32) | sim | MUD-45 | Hash SHA-256 do conteúdo |
| `IdArquivoExterno` | nvarchar(400) | sim | MUD-45 | Identificador do arquivo |
| `UrlArquivo` | nvarchar(2000) | sim | MUD-45 | Reservado para armazenamento externo (sem uso) |
| `MensagemErro` | nvarchar(1000) | sim | MUD-45 | Reservado para armazenamento externo (sem uso) |
| `CriadoPorEmail` | nvarchar(255) | não | MUD-45 | E-mail de quem criou (vem do login) |
| `ModificadoPorEmail` | nvarchar(255) | sim | MUD-45 | E-mail de quem alterou por último |
| `ExclusaoLogica` | bit | não | MUD-45 | Exclusão lógica (1 = excluída; some de toda consulta) |
| `CreatedDate` | datetime2(3) | não | MUD-45 | Data de criação (UTC) |
| `ModifiedDate` | datetime2(3) | sim | MUD-45 | Data da última alteração (UTC) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityAnexo` | Id | MUD-45 |
| FOREIGN KEY | `FK_HUBOpportunityAnexo_HUBOpportunities` | -> HUB.HUBOpportunities (NO_ACTION) | MUD-45 |
| FOREIGN KEY | `FK_HUBOpportunityAnexo_Categoria` | -> HUB.HUBOpportunityAnexoCategoria (NO_ACTION) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Situacao` | ([Situacao]>=(1) AND [Situacao]<=(4)) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Provedor` | (len([Provedor])>(0)) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_TamanhoBytes` | ([TamanhoBytes] IS NULL OR [TamanhoBytes]>=(0)) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Disponivel` | ([Situacao]<>(2) OR [IdArquivoExterno] IS NOT NULL OR [UrlArquivo] IS NOT NULL) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Removido` | ([Situacao]<>(4) OR [ExclusaoLogica]=(1)) | MUD-45 |
| Índice NONCLUSTERED | `IX_HUBOpportunityAnexo_Opportunity` | HUBOpportunityId,ExclusaoLogica,Situacao (inc),CategoriaId (inc),NomeArquivoOriginal (inc),TamanhoBytes (inc),Provedor (inc),CriadoPorEmail (inc),CreatedDate (inc) | MUD-45 |
| Índice NONCLUSTERED | `IX_HUBOpportunityAnexo_Pendentes` | Situacao,CreatedDate | MUD-45 |
| Índice NONCLUSTERED UNIQUE | `UX_HUBOpportunityAnexo_IdArquivoExterno` | IdArquivoExterno | MUD-45 |

### `HUB.HUBOpportunityAnexoCategoria`

Tipos de anexo (só os ativos aparecem na tela; nesta versão, BCK e QSA).

Colunas: 11.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | int | não | MUD-45 | Chave (identidade) |
| `Codigo` | nvarchar(50) | não | MUD-45 | Código do tipo |
| `Nome` | nvarchar(200) | não | MUD-45 | Nome exibido |
| `Obrigatoria` | bit | não | MUD-45 | Informativo (a cobrança é feita pela API no Finalizado) |
| `Ordem` | int | não | MUD-45 | Posição na tela |
| `Ativa` | bit | não | MUD-45 | 1 = tipo oferecido na tela |
| `Teste` | bit | não | MUD-45 | Uso interno do script |
| `CreatedDate` | datetime2(3) | não | MUD-45 | Data de criação (UTC) |
| `ModifiedDate` | datetime2(3) | sim | MUD-45 | Data da última alteração (UTC) |
| `Aba` | nvarchar(30) | sim | MUD-32 | Aba do tipo (vazio ou KYC, INDEPENDENCIA, RISCO, ORCAMENTO) |
| `Responsavel` | nvarchar(100) | sim | MUD-32 | Quem envia (informativo) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityAnexoCategoria` | Id | MUD-45 |
| UNIQUE | `UQ_HUBOpportunityAnexoCategoria_Codigo` | Codigo | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexoCategoria_Aba` | ([Aba] IS NULL OR ([Aba]=N'ORCAMENTO' OR [Aba]=N'RISCO' OR [Aba]=N'INDEPENDENCIA' OR [Aba]=N'KYC')) | MUD-32 |

### `HUB.HUBOpportunityAnexoConteudo`

Conteúdo dos arquivos anexados (armazenamento provisório no banco; um registro por anexo, apagado junto com ele).

Colunas: 3.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `AnexoId` | bigint | não | MUD-93 | Anexo (FK para HUB.HUBOpportunityAnexo.Id) |
| `Conteudo` | varbinary(max) | não | MUD-93 | Conteúdo do arquivo |
| `CreatedDate` | datetime2(3) | não | MUD-93 | Data de criação (UTC) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityAnexoConteudo` | AnexoId | MUD-93 |
| FOREIGN KEY | `FK_HUBOpportunityAnexoConteudo_Anexo` | -> HUB.HUBOpportunityAnexo (CASCADE) | MUD-93 |

### `HUB.HUBOpportunityComentario`

Colunas: 6.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | MUD-99 | Chave (identidade) |
| `HUBOpportunityId` | bigint | não | MUD-99 | Solicitação (FK para HUB.HUBOpportunities.Id) |
| `Comentario` | nvarchar(max) | não | MUD-99 | Texto do comentário (até 4000) |
| `CriadoPorEmail` | nvarchar(256) | não | MUD-99 | E-mail de quem criou (vem do login) |
| `CriadoPorNome` | nvarchar(256) | sim | MUD-99 | Nome de quem comentou |
| `DataCriacao` | datetime2(7) | não | MUD-99 | Data de criação (UTC) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityComentario` | Id | MUD-99 |
| FOREIGN KEY | `FK_HUBOpportunityComentario_HUBOpportunities` | -> HUB.HUBOpportunities (NO_ACTION) | MUD-99 |
| Índice NONCLUSTERED | `IX_HUBOpportunityComentario_Solicitacao_Data` | HUBOpportunityId,DataCriacao | MUD-99 |

### `HUB.HUBOpportunitySplit`

Splits da solicitação (1 a N por solicitação; apagadas junto com ela).

Colunas: 42.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | 01 | Chave (identidade) |
| `HUBOpportunityId` | bigint | não | 01 | Solicitação (FK para HUB.HUBOpportunities.Id) |
| `Ordem` | int | não | 01 | Posição na tela |
| `AreAssetsInvolved` | nvarchar(50) | sim | 01 | Are Assets Involved? (Dados para Oportunidade > Split Information) |
| `IncludesGrowthPlatforms` | nvarchar(50) | sim | 01 | Includes Growth Platforms (Alliance/TR)? (Dados para Oportunidade > Split Information) |
| `SplitLeaderNome` | nvarchar(255) | sim | 01 | Split Leader: nome |
| `SplitLeaderEmail` | nvarchar(255) | sim | 01 | Split Leader: e-mail |
| `SplitManagerNome` | nvarchar(255) | sim | 01 | Split Manager: nome |
| `SplitManagerEmail` | nvarchar(255) | sim | 01 | Split Manager: e-mail |
| `MemberFirm` | nvarchar(100) | sim | 01 | Member Firm (Dados para Oportunidade > Split Information) |
| `SplitAmount` | decimal(18,2) | sim | 01 | Split Amount (Dados para Oportunidade > Split Information) |
| `SplitGeography` | nvarchar(100) | sim | 01 | Split Geography (Dados para Oportunidade > Split Information) |
| `SplitAmountUsd` | decimal(18,2) | sim | 01 | Split Amount (USD) (Dados para Oportunidade > Split Information) |
| `ClientServiceLevel1` | nvarchar(255) | sim | 01 | Client Service Level 1 (Dados para Oportunidade > Split Information) |
| `SplitPercentage` | decimal(5,2) | sim | 01 | Split Percentage (Dados para Oportunidade > Split Information) |
| `ClientServiceLevel2` | nvarchar(255) | sim | 01 | Client Service Level 2 (Dados para Oportunidade > Split Information) |
| `GlobalRegionalDeliveryCenter` | nvarchar(255) | sim | 01 | Global or Regional Delivery Center (Dados para Oportunidade > Split Information) |
| `ClientServiceLevel3` | nvarchar(255) | sim | 01 | Client Service Level 3 (Dados para Oportunidade > Split Information) |
| `ClientServiceLevel4` | nvarchar(255) | sim | 01 | Client Service Level 4 (Dados para Oportunidade > Split Information) |
| `LocalClientServiceLevel5` | nvarchar(255) | sim | 01 | Local Client Service Level 5: fora da tela |
| `LocalClientServiceLevel6` | nvarchar(255) | sim | 01 | Local Client Service Level 6: fora da tela |
| `LocalClientServiceLevel` | nvarchar(255) | sim | 01 | Local Client Service Level (Dados para Oportunidade > Split Information) |
| `LocalBusiness` | nvarchar(255) | sim | 01 | Local Business (Dados para Oportunidade > Split Information) |
| `ContractingEntity` | nvarchar(255) | sim | 01 | Contracting Entity (Dados para Oportunidade > Split Information) |
| `OfficeLocation` | nvarchar(255) | sim | 01 | Office Location (Dados para Oportunidade > Split Information) |
| `AdvisePercent` | decimal(5,2) | sim | 01 | Advise % (Dados para Oportunidade > Split Information) |
| `AdviseAmount` | decimal(18,2) | sim | 01 | Advise Amount (Dados para Oportunidade > Split Information) |
| `ImplementPercent` | decimal(5,2) | sim | 01 | Implement % (Dados para Oportunidade > Split Information) |
| `ImplementAmount` | decimal(18,2) | sim | 01 | Implement Amount (Dados para Oportunidade > Split Information) |
| `OperatePercent` | decimal(5,2) | sim | 01 | Operate % (Dados para Oportunidade > Split Information) |
| `OperateAmount` | decimal(18,2) | sim | 01 | Operate Amount (Dados para Oportunidade > Split Information) |
| `NonRecurringAmount` | decimal(18,2) | sim | 01 | Non Recurring Amount (Dados para Oportunidade > Split Information) |
| `RecurringAmountPerYear` | decimal(18,2) | sim | 01 | Recurring Amount Per Year (Dados para Oportunidade > Split Information) |
| `RecurringAmount` | decimal(18,2) | sim | 01 | Recurring Amount (Dados para Oportunidade > Split Information) |
| `ContingentAmount` | decimal(18,2) | sim | 01 | Contingent Amount (Dados para Oportunidade > Split Information) |
| `CrossBusinessOfferingJson` | nvarchar(max) | sim | 01, MUD-55 | Cross Business Offering (Dados para Oportunidade > Split Information) |
| `ExternalSubcontractorJson` | nvarchar(max) | sim | 01, MUD-55 | External Subcontractor (Dados para Oportunidade > Split Information) |
| `GrowthPlatformsJson` | nvarchar(max) | sim | 01, MUD-55 | Growth Platforms (Dados para Oportunidade > Split Information) |
| `AssetJson` | nvarchar(max) | sim | 01, MUD-55 | Asset (Dados para Oportunidade > Split Information) |
| `CreatedDate` | datetime2(3) | não | 01 | Data de criação (UTC) |
| `ModifiedDate` | datetime2(3) | sim | 01 | Data da última alteração (UTC) |
| `AccessType` | nvarchar(50) | sim | 01, MUD-92 | Access Type (Dados para Oportunidade > Split Information) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunitySplit` | Id | 01 |
| FOREIGN KEY | `FK_HUBOpportunitySplit_HUBOpportunities` | -> HUB.HUBOpportunities (CASCADE) | 01 |
| CHECK (4) | `CK_HUBOpportunitySplit_*` | Colunas JSON: vazio ou texto entre `[` e `]` | 01, MUD-55 |
| Índice NONCLUSTERED | `IX_HUBOpportunitySplit_Opportunity` | HUBOpportunityId,Ordem | 01 |

### `HUB.HUBOpportunityTeamMember`

Colunas: 13.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | MUD-101 | Chave (identidade) |
| `HUBOpportunityId` | bigint | não | MUD-101 | Solicitação (FK para HUB.HUBOpportunities.Id) |
| `UsuarioEmail` | nvarchar(256) | não | MUD-101 | E-mail do membro |
| `UsuarioNome` | nvarchar(256) | sim | MUD-101 | Nome do membro |
| `PapelOportunidade` | nvarchar(100) | sim | MUD-101 | Papel na oportunidade (lista TeamMemberPapelOportunidade) |
| `ParticipacaoPercentual` | decimal(5,2) | sim | MUD-101 | Participação (%) |
| `PapelSalesCredit` | nvarchar(100) | sim | MUD-101 | Papel de sales credit (lista TeamMemberPapelSalesCredit) |
| `SalesCreditPercentual` | decimal(5,2) | sim | MUD-101 | Sales credit (%) |
| `AcessoOportunidade` | nvarchar(20) | sim | MUD-101 | Acesso: Read-Only ou Read/Write |
| `TeamAdmin` | bit | não | MUD-101 | Team Admin |
| `Ativo` | bit | não | MUD-101 | 1 = membro ativo (dá acesso à solicitação) |
| `CriadoPorEmail` | nvarchar(256) | não | MUD-101 | E-mail de quem criou (vem do login) |
| `DataCriacao` | datetime2(7) | não | MUD-101 | Data de criação (UTC) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityTeamMember` | Id | MUD-101 |
| FOREIGN KEY | `FK_HUBOpportunityTeamMember_HUBOpportunities` | -> HUB.HUBOpportunities (CASCADE) | MUD-101 |
| Índice NONCLUSTERED | `IX_HUBOpportunityTeamMember_Solicitacao` | HUBOpportunityId | MUD-101 |

### `HUB.ServiceLineL3`

Service Lines nível 3.

Colunas: 3.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | 01 | Chave (identidade) |
| `SharePointId` | int | não | 01 | Identificador da origem (exportação) |
| `ServiceLineL3` | nvarchar(255) | sim | 01 | Service Line L3 |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ServiceLineL3` | Id | 01 |

### `HUB.ServiceLineL4`

Service Lines nível 4 (filhas do L3).

Colunas: 4.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | 01 | Chave (identidade) |
| `SharePointId` | int | não | 01 | Identificador da origem (exportação) |
| `ServiceLineL3` | nvarchar(255) | sim | 01 | Service Line L3 |
| `ServiceLineL4` | nvarchar(255) | sim | 01 | Service Line L4 |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ServiceLineL4` | Id | 01 |
| Índice NONCLUSTERED | `IX_ServiceLineL4_ServiceLineL3` | ServiceLineL3 | 01 |

### `HUB.ServiceLineL5`

Service Lines nível 5 (filhas do L4).

Colunas: 4.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | 01 | Chave (identidade) |
| `SharePointId` | int | não | 01 | Identificador da origem (exportação) |
| `ServiceLineL4` | nvarchar(255) | sim | 01 | Service Line L4 |
| `ServiceLineL5` | nvarchar(255) | sim | 01 | Service Line L5 |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ServiceLineL5` | Id | 01 |
| Índice NONCLUSTERED | `IX_ServiceLineL5_ServiceLineL4` | ServiceLineL4 | 01 |

### `HUB.HUBOpportunityPesquisaQsa`

Colunas: 8.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `Id` | bigint | não | MUD-112 | Chave (identidade) |
| `HUBOpportunityId` | bigint | não | MUD-112 | Solicitação (FK para HUB.HUBOpportunities.Id) |
| `NomeCompleto` | nvarchar(255) | não | MUD-112 | Nome completo do pesquisado |
| `Funcao` | nvarchar(255) | não | MUD-112 | Função do pesquisado |
| `Cpf` | varchar(11) | não | MUD-112 | CPF (só dígitos; mascarado na API para quem não é HUB) |
| `Ordem` | int | não | MUD-112 | Posição na tela |
| `CriadoPorEmail` | nvarchar(256) | não | MUD-112 | E-mail de quem criou (vem do login) |
| `DataCriacao` | datetime2 | não | MUD-112 | Data de criação (UTC) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityPesquisaQsa` | Id | MUD-112 |
| FOREIGN KEY | `FK_HUBOpportunityPesquisaQsa_HUBOpportunities` | HUBOpportunityId -> HUB.HUBOpportunities (CASCADE) | MUD-112 |

### `HUB.HUBOpportunityAnexoNaoAplicavel`

Colunas: 4.

| Coluna | Tipo | Nulo | Script | Significado |
|---|---|---|---|---|
| `HUBOpportunityId` | bigint | não | MUD-112 | Solicitação (FK para HUB.HUBOpportunities.Id) |
| `CategoriaId` | int | não | MUD-112 | Tipo de anexo (FK para HUB.HUBOpportunityAnexoCategoria.Id) |
| `MarcadoPorEmail` | nvarchar(256) | não | MUD-112 | E-mail de quem marcou |
| `DataMarcacao` | datetime2 | não | MUD-112 | Data da marcação (UTC) |

| Restrição ou índice | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityAnexoNaoAplicavel` | HUBOpportunityId, CategoriaId | MUD-112 |
| FOREIGN KEY | `FK_HUBOpportunityAnexoNaoAplicavel_HUBOpportunities` | HUBOpportunityId -> HUB.HUBOpportunities (CASCADE) | MUD-112 |
| FOREIGN KEY | `FK_HUBOpportunityAnexoNaoAplicavel_Categoria` | CategoriaId -> HUB.HUBOpportunityAnexoCategoria (NO_ACTION) | MUD-112 |

### `HUB.CargaUsuarioMUD116` e `HUB.CargaUsuarioMUD118`

Criadas pelas cargas de usuários (scripts 44 e 46). Colunas: `Id` (int, identidade), `Tipo` (`USUARIO` ou `PERFIL`), `UserId`,
`UserSystemProfileId` (nulo para usuário) e `DataCarga`. O rollback de cada carga retira só o que está registrado nela.

## 3. Listas (`HUB.ERSOpcoesEscolha`)

Cada lista tem um `NomeInterno` (o mesmo da coluna "Lista (NomeInterno)" do dicionário e do atributo `data-lista` da tela). A tela
grava o texto da opção (`Opcao`). Listas em cascata usam `OpcaoPai` (texto da opção do campo pai). A coluna `Lista` guarda a origem da
opção e não aparece na tela.

| Grupo | Listas | Script |
|---|---|---|
| Integração (Stage, Source of Opportunity, Country, Currency, Office Location, Engagement Industry e Sector, Billing Arrangement, Framework, Access Type, motivos de encerramento, Referral Source Category e outras `gCRM_*`) | 43 listas, cerca de 2.577 opções | 04 |
| Get to Green (`G2G_Status`, `G2G_Incumbent`) | Incluídas no grupo acima | 04 |
| Business, status das abas e DRMS existente | 13 listas | 04, MUD-24, MUD-85, MUD-87 |
| Listas do HUB (Dados Gerais) | 27 listas | 04 |
| Taxonomia da split (Client Service Level 1 a 4 e Local Client Service Level, em cascata) | 5 listas: 4, 16, 45, 118 e 710 opções | MUD-03 |
| `TipoRequisicao` (6), `StatusCriacaoOportunidade` (6), `OportunidadeJaCriada` (2) | Dados da solicitação | MUD-98 |
| `TeamMemberPapelOportunidade` (10), `TeamMemberPapelSalesCredit` (4) | Team Member | MUD-101, MUD-104 |
| `ValidacaoDrmsHub` (Aprovado, Reprovado) | Validação do HUB | MUD-102, MUD-111, MUD-120 |
| `StatusAtendimento` (6) | Status da solicitação; a 6ª, Pendente Engagement Team, da MUD-130 | MUD-105, MUD-130 |
| `AberturaNovoEngagement` (2) | Reavaliação do DRMS | MUD-110 |
| `AnalistaResponsavelBck` | Analista do BCK | MUD-112 |
| `Tags` (22) | Related Details | MUD-103, MUD-115 |
| `IMO_SGO` (7) | Basic Information | MUD-103, MUD-119 |
| `PON` | Sem origem definida: fica vazia | 04 |

Valores das listas do formulário: [01-visao-funcional.md](01-visao-funcional.md), seção "Listas". Conferir uma lista:
`Scripts/HUB/sustentacao/04_listas.sql`; conferir todas: `Scripts/HUB/mudancas/MUD-40_conferencia_listas.sql`.

## 4. Função de acesso

`HUB.fn_GetOpportunitiesByUserAccess(@Usuario)` (inline table-valued function, script 02, alterada pela `MUD-108`) devolve os Ids das
solicitações que o usuário pode ver: as que ele criou, as criadas por usuários dos mesmos projetos em
`Opportunity.OpportunitySecurityAccess` (o usuário casa por e-mail ou por nome) e aquelas em que ele é Team Member ativo.

A função não recebe o perfil: a Central de Cadastro e o Administrador veem todas as solicitações não excluídas na API (05/12), e a
função continua com a regra dos demais perfis.

A API **não chama** a função: aplica a mesma regra direto na consulta (`HUBOpportunityRepository.ComAcessoAsync`), lendo os e-mails
dos projetos uma vez por requisição. A função serve para conferência no banco (`tools/diagnostico_completo_hub.sql` e o inventário
`sustentacao/07_inventario_ambiente_hub.sql` a usam). As consultas `sustentacao/01` e `02` repetem a regra do criador e dos projetos,
sem o Team Member.

## 5. Índices e chaves estrangeiras

Índices e restrições de cada tabela estão no dicionário (seção 2). Os principais:

| Objeto | Para quê | Script |
|---|---|---|
| `IX_HUBOpportunities_CriadoPorEmail`, `IX_HUBOpportunities_Listagem` | Regra de acesso e listagem | 01 |
| `IX_HUBOpportunities_AnalistaAtendimentoEmail` | Filtro por Responsável Hub | MUD-106 |
| `IX_ERSOpcoesEscolha_NomeInterno` | Opções de uma lista | 01 |
| `IX_OpportunitySecurityAccess_UserEmail_Projeto`, `IX_OpportunitySecurityAccess_Projeto_UserEmail`, `IX_OpportunitySecurityAccess_UserName` (em `Opportunity.OpportunitySecurityAccess`) | Busca por usuário e projeto; só cria se não houver equivalente. Tabela grande: rodar fora do horário | 03 |
| FKs das tabelas filhas para `HUB.HUBOpportunities` | Splits, Team Member, Pesquisa QSA e anexos não aplicáveis com exclusão em cascata; anexos e comentários sem cascata | 01, MUD-45, MUD-99, MUD-101, MUD-112 |
| `FK_HUBOpportunityAnexoConteudo_Anexo` | Conteúdo apagado junto com o anexo | MUD-93 |

A solicitação nunca é apagada pela aplicação (exclusão lógica), então as cascatas só agem em limpeza manual de banco.

## 6. Scripts

### 6.1 Organização

| Pasta | Conteúdo |
|---|---|
| `Scripts/HUB/` | Criação: `01_schema_e_tabelas_HUB.sql` a `06_permissoes_menu_HUB.sql`. [README.md](../../Scripts/HUB/README.md) com a ordem única, [CATALOGO-OBJETOS.md](../../Scripts/HUB/CATALOGO-OBJETOS.md) e [PACOTE-HOMOLOGACAO.md](../../Scripts/HUB/PACOTE-HOMOLOGACAO.md) |
| `Scripts/HUB/mudancas/` | Mudanças `MUD-xx_descricao.sql`, cada uma com o rollback `MUD-xx_rollback_descricao.sql` a partir da `MUD-98`, e as conferências somente leitura (`MUD-01`, `MUD-06`, `MUD-40`, `MUD-86`) |
| `Scripts/HUB/sustentacao/` | Consultas de sustentação `01` a `10`, inventário (`07`, `comparar_inventario.ps1`, `inventario-esperado.txt`, `diferencas-explicadas.txt`) e `limpeza_dev_hub.sql` |
| `Scripts/HUB/opcional/` | Scripts que só rodam com aprovação do líder técnico, fora da sequência numerada e do pacote GMUD, cada um com rollback de mesmo nome (seção 6.4) |
| `Scripts/HUB/tools/` | `diagnostico_completo_hub.sql` (diagnóstico por usuário) |
| `Scripts/Commit/`, `Scripts/Rollback/` | Pacote de implantação: cópias byte a byte dos scripts, com o número da ordem e o tipo no nome (`NN-DDL-MUD-xx_nome.sql` ou `NN-DML-...`). Commit e Rollback têm os mesmos nomes |
| `Scripts/readme.txt`, `Scripts/readme-sites.txt` | Roteiros do pacote de banco e de sites |

### 6.2 Regras dos scripts

- **Idempotentes:** cada um confere antes de agir (`IF COL_LENGTH(...) IS NULL`, `IF OBJECT_ID(...) IS NULL`, `MERGE` que só grava o que
  mudou). Rodar de novo não muda nada. A `MUD-102` e a `MUD-111` têm guarda: rodadas depois da `MUD-120`, não desfazem a conversão.
- **Um por vez, cada um numa janela nova do SSMS** (estado de sessão como `NOEXEC` ou transação aberta atrapalha o seguinte), sem modo
  SQLCMD. Erro: parar e não seguir.
- **Pré-requisito conferido:** o script que depende de outro para com `RAISERROR` e `SET NOEXEC ON` se o anterior não foi aplicado.
- **Transação** nos que alteram dados; contagem antes e depois na grade.
- **Conferência no fim:** cada script termina com uma grade (`ok`, contagens) descrita na coluna "Esperado" abaixo.
- **Rollback de mesmo nome**, rodado em ordem decrescente e só com a API e o portal da versão anterior.
- **Arquivos:** UTF-8 com BOM, CRLF, literais acentuados com `N'...'`.
- **Não apagam nem renomeiam** coluna ou tabela existente.

### 6.3 Ordem e conteúdo (01 a 56)

Ordem única para ambiente vazio ou parcial (`Scripts/HUB/README.md`). Os números 26 a 56 são os do pacote `Scripts/Commit`.
"DDL" cria ou altera estrutura; "DML" grava dados. Todos são idempotentes.

| Nº | Script | Tipo | O que faz | Altera dados existentes | Rollback | Esperado |
|---|---|---|---|---|---|---|
| 01 | `01_schema_e_tabelas_HUB.sql` | DDL | Schema `HUB`; tabelas da solicitação, splits, listas e Service Lines com as colunas das mudanças até a MUD-92 | Não | Backup | 6 tabelas com a quantidade de colunas |
| 02 | `02_funcao_acesso_HUB.sql` | DDL | Função `HUB.fn_GetOpportunitiesByUserAccess` | Não | Backup | Função presente |
| 03 | `03_indices_acesso.sql` | DDL | Índices em `Opportunity.OpportunitySecurityAccess` (fora do horário) | Não | Backup | Índices com `UserEmail`, `ServiceProjectName` e `UserName` |
| 04 | `04_listas_HUB.sql` | DML | Opções das listas (integração, Get to Green, HUB, Business, status das abas, DRMS existente) | Grava a origem neutra das listas da integração | Backup | Nenhuma lista vazia, exceto `PON` |
| 05 | `05_service_lines.sql` | DML | Service Lines L3 (8), L4 (25) e L5 (243) | Não | Backup | `SemPai` = 0 |
| 06 | `06_permissoes_menu_HUB.sql` | DML | URLs `/FormularioSolicitacao`, menu e vínculo com `@Perfis` (ajustar `@MenuKey` e `@Perfis`) | Não | Backup | URLs e menu em cada perfil |
| 07 | `MUD-55_split_colecoes.sql` | DDL | 4 colunas JSON das coleções da split | Não | Backup | 4 linhas com `AceitaNulo` = 1 |
| 08 | `MUD-24_drms_existente.sql` | DDL e DML | Colunas e lista do DRMS existente | Não | Backup | 2 colunas e 2 opções |
| 09 | `MUD-73_permissao_consulta_cliente.sql` | DML | URL `/FormularioSolicitacaoCliente/Consultar` | Não | Backup | URL vinculada |
| 10 | `MUD-45_anexos_tabelas.sql` | DDL e DML | Tabelas de anexos e URLs `/FormularioSolicitacaoAnexos/...` | Não | Backup | Tabelas e URLs `ok` |
| 11 | `MUD-32_anexos_categorias.sql` | DDL e DML | Colunas `Aba` e `Responsavel` e 5 tipos de anexo do KYC-BCK | Não | Backup | 5 linhas `ok` (depois do 12, BCK e QSA mostram `DIVERGE`: esperado) |
| 12 | `MUD-84_anexos_somente_bck_qsa.sql` | DML | Só BCK e QSA ativos no KYC-BCK | Troca `Ativa` | Backup | 5 linhas `ok` |
| 13 | `MUD-85_kyc_status_bck.sql` | DDL e DML | Coluna e lista `StatusBck` | Não | Backup | 6 opções |
| 14 | `MUD-75_kyc_colecoes.sql` | DDL | 2 colunas JSON do KYC-BCK | Não | Backup | 2 linhas `ok` |
| 15 | `MUD-03_carga_taxonomia_fy27.sql` | DML | Taxonomia da split em cascata | Não | `MUD-03_rollback_taxonomia_fy27.sql` (só por decisão do TL) | `GRAVOU`; 4/16/45/118/710 |
| 16 | `MUD-87_status_abas.sql` | DDL e DML | 8 colunas e listas dos status das abas; ID Oportunidade | Não | Backup | Conferências 1 e 2 `ok` |
| 17 | `MUD-88_auditoria_responsaveis_hub.sql` | DDL | Auditoria dos Responsáveis Hub | Não | Backup | 4 linhas `ok` |
| 18 | `MUD-89_basic_information.sql` | DDL e DML | Motivo e comentário do encerramento; Billing Arrangement múltiplo | Não | Backup | 3 linhas `ok` |
| 19 | `MUD-90_framework_agreement.sql` | DDL | Colunas do Framework Agreement | Não | Backup | 4 linhas `ok` |
| 20 | `MUD-91_basic_information_complemento.sql` | DDL | Recurring (anos e valores) e Competidor | Não | Backup | 4 linhas `ok` |
| 21 | `MUD-92_split_complemento.sql` | DDL | Access Type na split | Não | Backup | 2 linhas `ok` |
| 22 | `MUD-93_anexos_conteudo.sql` | DDL | Tabela do conteúdo dos anexos | Não | Backup | 3 linhas `ok` |
| 23 | `MUD-95_independencia.sql` | DDL e DML | Aba Independência: 4 colunas e 4 tipos de anexo | Não | Backup | 8 linhas `ok` |
| 24 | `MUD-96_riscos.sql` | DDL e DML | Aba Riscos: Analista DRMS e 5 tipos de anexo | Não | Backup | 11 linhas `ok` |
| 25 | `MUD-97_orcamento.sql` | DDL e DML | Aba Orçamento: 3 colunas e 2 tipos de anexo | Não | Backup | 6 linhas `ok` |
| 26 | `26-DDL-MUD-98_dados_solicitacao.sql` | DDL | 5 colunas da solicitação; listas `TipoRequisicao`, `StatusCriacaoOportunidade` e `OportunidadeJaCriada` | Sim: Status da criação = Inicial nas não excluídas; opções antigas do tipo saem da lista | Mesmo nome | 5 `ok`; listas 6, 6 e 2; `SemStatus` = 0 |
| 27 | `27-DDL-MUD-99_comentarios.sql` | DDL | Tabela de comentários | Não | Mesmo nome (apaga os comentários) | 3 `ok` |
| 28 | `28-DML-MUD-100_permissoes_rotas_novas.sql` | DML | URLs de comentários | Não | Mesmo nome | 3 URLs com o mesmo número de perfis |
| 29 | `29-DDL-MUD-101_team_member.sql` | DDL | Tabela de Team Member e 2 listas de papéis | Não | Mesmo nome (apaga os membros) | 2 `ok`; listas 10 e 3 |
| 30 | `30-DDL-MUD-102_validacao_drms.sql` | DDL | Coluna e lista da validação do DRMS | Não | Mesmo nome | 1 `ok`; lista com 3 opções (com guarda depois do 48) |
| 31 | `31-DML-MUD-103_listas_sgo_tags.sql` | DML | Prepara as listas `IMO_SGO` e `Tags` (sem opções) | Não | Mesmo nome | 0 e 0 |
| 32 | `32-DML-MUD-104_team_member_sales_credit.sql` | DML | Sales credit: None, Originator, Lead, Primary | Não | Mesmo nome | 4 opções na ordem |
| 33 | `33-DDL-MUD-105_status_solicitacao.sql` | DDL | Coluna e lista do Status da solicitação | Sim: submetidas = Aguardando atendimento | Mesmo nome | 5 opções; `SemStatus` = 0 |
| 34 | `34-DDL-MUD-106_analista_responsavel.sql` | DDL | Colunas e índice do Responsável Hub | Não | Mesmo nome | 3 `ok` |
| 35 | `35-DML-MUD-107_permissoes_listagem.sql` | DML | URLs `/FormularioSolicitacao/Analistas` e `/Exportar` | Não | Mesmo nome | 3 URLs com o mesmo número de perfis |
| 36 | `36-DDL-MUD-108_acesso_team_member.sql` | DDL | Função de acesso com o Team Member ativo | Não | Mesmo nome (devolve a função do 02) | 1 `ok` |
| 37 | `37-DDL-MUD-109_kyc_status_texto.sql` | DDL | Coluna do status em texto do KYC-BCK | Não | Mesmo nome | 1 `ok` |
| 38 | `38-DDL-MUD-110_reavaliacao_drms.sql` | DDL | Colunas e lista da Reavaliação do DRMS | Não | Mesmo nome | 2 `ok`; lista com 2 |
| 39 | `39-DML-MUD-111_vinculo_drms.sql` | DML | Aprovado passa a Vinculado (com guarda depois do 48) | Sim | Mesmo nome | `AindaAprovado` = 0 |
| 40 | `40-DDL-MUD-112_kyc_qsa_gup.sql` | DDL | `ClienteId`, tabelas da Pesquisa QSA e do anexo não aplicável, lista do Analista do BCK | Não | Mesmo nome | 4 `ok` |
| 41 | `41-DML-MUD-113_suplente_team_member.sql` | DML | Gerente Suplente vira Team Member Read/Write | Sim: inclui membros marcados | Mesmo nome | `PerdeuAcesso` = 0 |
| 42 | `42-DDL-MUD-114_campos_rodada_12_11.sql` | DDL | 8 colunas (status em texto, descrição em português, ID do SRM, Ação a ser tomada, Link do DCCS, comentário da validação) | Não | Mesmo nome | 8 `ok` |
| 43 | `43-DML-MUD-115_lista_tags.sql` | DML | Lista `Tags` com 22 opções | Não | Mesmo nome | `Tags` = 22 |
| 44 | `44-DML-MUD-116_carga_usuarios.sql` | DML | Carga de usuários: 6 só Executivo e 23 Central de Cadastro + Executivo; só inclui o que falta | Sim: usuários e perfis | Mesmo nome (retira só o registrado) | `Usuarios` 29, `Inativos` 0, `Executivo` 29, `Central` 23 |
| 45 | `45-DML-MUD-117_menu_hub_solicitacao.sql` | DML | Menu passa a "Hub - Solicitação" | Sim: texto do menu | Mesmo nome | 1 linha com `Hub - Solicitação` |
| 46 | `46-DML-MUD-118_carga_usuarios.sql` | DML | Carga de usuários: 23 Central de Cadastro + Executivo, 2 também Administrador, 1 Executivo; só inclui o que falta | Sim: usuários e perfis | Mesmo nome (retira só o registrado) | `Usuarios` 24, `Inativos` 0, `Executivo` 24, `Central` 23, `Administrador` 2 |
| 47 | `47-DML-MUD-119_lista_imo_sgo.sql` | DML | Lista `IMO_SGO` com 7 opções | Não | Mesmo nome | `IMO_SGO` = 7 |
| 48 | `48-DML-MUD-120_validacao_hub_drms.sql` | DML | Validação do HUB: lista Aprovado e Reprovado | Sim: Vinculado passa a Aprovado; Pendente fica vazio | Mesmo nome | `AindaVinculado` 0; `AindaPendente` 0 |
| 49 | `49-DDL-MUD-121_campos_source_opportunity.sql` | DDL | Alliance Partner e 3 campos de Referral | Não | Mesmo nome | 4 `ok` |
| 50 | `50-DDL-MUD-123_dccs_existente.sql` | DDL | Coluna `DccsExistente` (nvarchar(3), Sim ou Não) e lista `DccsExistente` | Não | Mesmo nome | 2 `ok` |
| 51 | `51-DDL-MUD-124_get_to_green_pricing_orals.sql` | DDL | 13 colunas do Get to Green: `PricingQ1` a `PricingQ7` e `OralsQ1` a `OralsQ6` | Não | Mesmo nome | 13 `ok` |
| 52 | `52-DDL-MUD-125_acesso_responsavel_hub.sql` | DDL | `HUB.fn_GetOpportunitiesByUserAccess` acrescenta o Responsável Hub (`AnalistaAtendimentoEmail`) e o criador sem projeto em comum (regra idêntica à da API) | Não | Mesmo nome (volta à função da MUD-108; antes do rollback do 36) | 1 `ok` |
| 53 | `53-DML-MUD-126_imo_sgo_none.sql` | DML | Lista `IMO_SGO`: "one" passa a "None"; depois dele o 47 não recria "one" | Sim: IMO/SGO "one" gravado passa a "None" | Mesmo nome ("None" volta a "one") | 1 `ok` |
| 54 | `54-DML-MUD-127_anexo_calculadora_risco.sql` | DML | Tipo de anexo `RSC_CALCULADORA_RISCO` (Calculadora de risco, aba RISCO, opcional) | Não | Mesmo nome (mantém o tipo se houver anexo) | 1 `ok` |
| 55 | `55-DDL-MUD-128_gup_informada.sql` | DDL | Coluna `GupInformada` e recompilação da função de acesso; antes da API | Não | Mesmo nome (a GUP informada se perde; a grade lista o que se perde) | 1 `ok` |
| 56 | `56-DDL-MUD-129_confirmacao_kyc_case_continuance.sql` | DDL | Colunas `ConfirmacaoEnvolvidosBck`, `CaseContinuanceDrms` e `NumeroDrmsAnterior` e recompilação da função de acesso; antes da API | Não | Mesmo nome (as respostas se perdem; as grades listam o que se perde) | 3 `ok` |
| 57 | `57-DML-MUD-130_status_pendente_engagement_team.sql` | DML | Opção "Pendente Engagement Team" no fim da lista `StatusAtendimento` (só acrescenta); na mesma janela da API | Não | Mesmo nome (retira a opção só sem uso; com uso, mantém e lista as solicitações) | 6 opções, a nova por último; 1 `ok` |

Usuários saem e entram no portal depois dos scripts que mexem em permissão ou menu: 06, 09, 10, 28, 35, 45 e as cargas 44 e 46.

No pacote `Scripts/Commit` e `Scripts/Rollback`, o nome de cada arquivo começa pelo número da ordem e pelo tipo (por exemplo
`26-DDL-MUD-98_dados_solicitacao.sql`). O pacote é único e traz de 01 a 56: cada arquivo de `Scripts/Commit` é cópia exata do original
em `Scripts/HUB` ou `Scripts/HUB/mudancas`, e cada um tem o rollback de mesmo nome em `Scripts/Rollback`. De 01 a 25, os scripts que só
criam estrutura (01, 07, 08, 10, 11, 13, 14 e 16 a 21) voltam pelo backup do banco: o rollback deles só mostra esse aviso e não altera
nada, porque o script só cria o que falta e não guarda o que já existia. O DEV tem de 01 a 55 (24/11) e executa só o 56; QA/HML tem de 01 a 55 (só o 56) ou de 01 a 52 (de 53 a 56), conforme a grade 3 da
conferência; um ambiente sem o formulário executa de 01 a 56. A conferência única `Scripts/conferencia-pacote-hub.sql` (somente leitura) roda antes e depois e diz o
trecho a rodar.

### 6.4 Opcionais

Fora da ordem acima e fora de `Scripts/Commit` e `Scripts/Rollback`. Só rodam com aprovação do líder técnico
([Scripts/HUB/README.md](../../Scripts/HUB/README.md), seção "Opcionais").

| Script | O que faz | Altera dados | Rollback |
|---|---|---|---|
| `opcional/OPCIONAL-MUD-122_retirar_central_fora_planilha_15_11.sql` | Retira o perfil Central de Cadastro de quem o recebeu pela carga do script 44 e não está na lista do time do HUB usada pela carga do script 46. O perfil Executivo fica. Grava o retirado em `HUB.RetiradaPerfilMUD122` | Sim: perfis | `opcional/OPCIONAL-MUD-122_rollback_retirar_central_fora_planilha_15_11.sql` devolve o perfil |

### 6.5 Conferências somente leitura

| Script | Para que serve |
|---|---|
| `sustentacao/07_inventario_ambiente_hub.sql` | Inventário do ambiente (objetos, colunas, restrições, índices, listas, URLs e situação `OK`/`FALTA` por script); rodar antes e depois de cada aplicação |
| `sustentacao/comparar_inventario.ps1` | Compara dois inventários ou um inventário com `inventario-esperado.txt`; diferenças explicadas em `diferencas-explicadas.txt`; código de saída = diferenças não explicadas |
| `mudancas/MUD-40_conferencia_listas.sql` | Listas da tela |
| `mudancas/MUD-06_impacto_solicitacoes.sql` | Solicitações com valor fora das listas atuais |
| `mudancas/MUD-86_conferir_nulidade.sql` | Colunas das mudanças existem e aceitam nulo |
| `mudancas/MUD-01_exportar_listas_dev.sql` | Exporta listas e Service Lines de um ambiente |
| `tools/diagnostico_completo_hub.sql` | Diagnóstico por usuário (`@Email`) |
