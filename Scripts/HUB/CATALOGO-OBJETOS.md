# Catálogo de objetos do banco - formulário de solicitações

Todo objeto de banco do formulário, com o script que o cria ou altera. Gerado a partir dos scripts de `Scripts/HUB` e conferido num
banco de teste montado só com o pacote, na ordem única do `README.md` (nível de compatibilidade 120). Para o passo a passo da
aplicação, ver `PACOTE-HOMOLOGACAO.md`.

Legenda da coluna Script: `01` a `06` = scripts da raiz de `Scripts/HUB`; `MUD-xx` = `Scripts/HUB/mudancas`. Quando mais de um script
aparece, o primeiro cria e os demais só conferem (ou criam se faltar, num ambiente que já tinha parte do formulário).

## 1. Schema

| Schema | Script | Observação |
|---|---|---|
| `HUB` | 01 | Todos os objetos próprios do formulário ficam nele |

## 2. Tabelas

### 2.1 `HUB.ERSOpcoesEscolha`

Opções das listas da tela (NomeInterno = lista; OpcaoPai = opção do campo pai nas listas em cascata).

Colunas: 12.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | 01 |
| `Lista` | nvarchar(100) | não | - | 01 |
| `Campo` | nvarchar(200) | não | - | 01 |
| `NomeInterno` | nvarchar(200) | não | - | 01 |
| `ColunaTabela` | nvarchar(200) | sim | - | 01 |
| `TipoCampo` | nvarchar(30) | não | - | 01 |
| `Obrigatorio` | bit | não | ((0)) | 01 |
| `ValorPadrao` | nvarchar(400) | sim | - | 01 |
| `PermitePreenchimento` | bit | não | ((0)) | 01 |
| `Ordem` | int | não | - | 01 |
| `Opcao` | nvarchar(400) | não | - | 01 |
| `OpcaoPai` | nvarchar(400) | sim | - | 01 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ERSOpcoesEscolha` | Id | 01 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_ERSOpcoesEscolha_NomeInterno` | NONCLUSTERED | NomeInterno,Opcao (inc),Ordem (inc) | 01 |

### 2.2 `HUB.HUBOpportunities`

Solicitação de oportunidade (uma linha por solicitação; colunas de negócio aceitam NULL: o rascunho pode ser salvo incompleto, a obrigatoriedade é conferida no submit pela API).

Colunas: 195.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | 01 |
| `TipoRequisicao` | nvarchar(255) | sim | - | 01 |
| `TipoTarget` | nvarchar(255) | sim | - | 01 |
| `NivelSuporte` | nvarchar(255) | sim | - | 01 |
| `TipoDocumento` | nvarchar(255) | sim | - | 01 |
| `Documento` | nvarchar(50) | sim | - | 01 |
| `Cliente` | nvarchar(255) | sim | - | 01 |
| `GUP` | nvarchar(255) | sim | - | 01 |
| `OutrasServiceLines` | nvarchar(255) | sim | - | 01 |
| `ServiceLinesAdicionais` | nvarchar(255) | sim | - | 01 |
| `OutrasEmpresasEnvolvidas` | nvarchar(255) | sim | - | 01 |
| `TituloOportunidade` | nvarchar(255) | sim | - | 01 |
| `DescricaoOportunidade` | nvarchar(2000) | sim | - | 01 |
| `DescricaoOportunidadeIngles` | nvarchar(2000) | sim | - | 01 |
| `TipoEngagement` | nvarchar(255) | sim | - | 01 |
| `OrigemOportunidade` | nvarchar(255) | sim | - | 01 |
| `NumeroApjnet` | bigint | sim | - | 01 |
| `ExpectedHours` | int | sim | - | 01 |
| `ExpectedAmountBRL` | decimal(18,2) | sim | - | 01 |
| `OpportunityStatus` | nvarchar(255) | sim | - | 01 |
| `OpportunityCloseDate` | datetime2(3) | sim | - | 01 |
| `ExpectedStartDate` | datetime2(3) | sim | - | 01 |
| `ProjectedCloseDate` | datetime2(3) | sim | - | 01 |
| `EngagementCriado` | bit | sim | - | 01 |
| `EngagementOrigem` | nvarchar(255) | sim | - | 01 |
| `OportunidadePredecessora` | nvarchar(255) | sim | - | 01 |
| `OpportunityType` | nvarchar(255) | sim | - | 01 |
| `BillingArrangement` | nvarchar(255) | sim | - | 01 |
| `HaveraInteracaoEntidadeLocal` | nvarchar(255) | sim | - | 01 |
| `ServiceLineL3` | nvarchar(255) | sim | - | 01 |
| `ServiceLineL4` | nvarchar(255) | sim | - | 01 |
| `LocalClientServiceLevel` | nvarchar(255) | sim | - | 01 |
| `DeloitteparaoFaturamento` | nvarchar(255) | sim | - | 01 |
| `CidadedeEmissaodoFaturamento` | nvarchar(255) | sim | - | 01 |
| `ServiceClassifiedAsInnovation` | nvarchar(255) | sim | - | 01 |
| `OfferClassifiedAsNonTraditionalBM` | nvarchar(255) | sim | - | 01 |
| `InvestorDevelopInnovationEngagement` | nvarchar(255) | sim | - | 01 |
| `Oralliance` | nvarchar(255) | sim | - | 01 |
| `StrategicGrowthOffering` | nvarchar(255) | sim | - | 01 |
| `Operate` | nvarchar(255) | sim | - | 01 |
| `PercentualOperate` | decimal(5,2) | sim | - | 01 |
| `OperateType` | nvarchar(255) | sim | - | 01 |
| `HonorariosContingentes` | nvarchar(255) | sim | - | 01 |
| `PDD` | nvarchar(255) | sim | - | 01 |
| `UtilizacaoTerceiros` | nvarchar(255) | sim | - | 01 |
| `RiscoCliente` | nvarchar(255) | sim | - | 01 |
| `RiscoTrabalho` | nvarchar(255) | sim | - | 01 |
| `Riscofinal` | nvarchar(255) | sim | - | 01 |
| `AreaDetalhamentoDespesas` | nvarchar(2000) | sim | - | 01 |
| `Socio` | nvarchar(255) | sim | - | 01 |
| `GerenteOwner` | nvarchar(255) | sim | - | 01 |
| `Diretor` | nvarchar(255) | sim | - | 01 |
| `GerenteSuplente` | nvarchar(255) | sim | - | 01 |
| `SalesManager` | nvarchar(255) | sim | - | 01 |
| `PercentualSalesManager` | decimal(5,2) | sim | - | 01 |
| `SalesPartner` | nvarchar(255) | sim | - | 01 |
| `PercentualSalesPartner` | decimal(5,2) | sim | - | 01 |
| `PON` | nvarchar(255) | sim | - | 01 |
| `ResponsavelCelula` | nvarchar(255) | sim | - | 01 |
| `ResponsavelCSC` | nvarchar(255) | sim | - | 01 |
| `PessoaNoCliente` | nvarchar(255) | sim | - | 01 |
| `EmailContato` | nvarchar(255) | sim | - | 01 |
| `TelefoneContato` | nvarchar(255) | sim | - | 01 |
| `PosicaoEmpresa` | nvarchar(255) | sim | - | 01 |
| `FinalidadedoContato` | nvarchar(255) | sim | - | 01 |
| `DataEnvioDraft` | datetime2(3) | sim | - | 01 |
| `DataEnvioFinal` | datetime2(3) | sim | - | 01 |
| `DataAceite` | datetime2(3) | sim | - | 01 |
| `LinkdoCLM` | nvarchar(1000) | sim | - | 01 |
| `NumEnvioPAF` | bigint | sim | - | 01 |
| `GerenteOptouSolicitar` | bit | sim | - | 01 |
| `DataInicio` | datetime2(3) | sim | - | 01 |
| `DataFim` | datetime2(3) | sim | - | 01 |
| `SolicitacaoBCK` | nvarchar(255) | sim | - | 01 |
| `AnalistaResponsavel` | nvarchar(255) | sim | - | 01 |
| `ReservadoTextoBCK` | nvarchar(max) | sim | - | 01 |
| `DataPesquisa` | datetime2(3) | sim | - | 01 |
| `DataEnvioSRM` | datetime2(3) | sim | - | 01 |
| `ReservadoTextoDESCSRM` | nvarchar(max) | sim | - | 01 |
| `NumeroDCCs` | bigint | sim | - | 01 |
| `DataInicioDCCs` | datetime2(3) | sim | - | 01 |
| `DataFimDCCs` | datetime2(3) | sim | - | 01 |
| `AnalistaDCCs` | nvarchar(255) | sim | - | 01 |
| `ReservaTextoDCCs` | nvarchar(max) | sim | - | 01 |
| `NumeroDMRs` | bigint | sim | - | 01 |
| `DataInicioDRMs` | datetime2(3) | sim | - | 01 |
| `DataFimDRMs` | datetime2(3) | sim | - | 01 |
| `ReservadoTextoDRMs` | nvarchar(max) | sim | - | 01 |
| `CidadeEmissaoFaturamento` | nvarchar(255) | sim | - | 01 |
| `Deloitte_Para_Faturamento` | nvarchar(255) | sim | - | 01 |
| `CriadoPorEmail` | nvarchar(255) | sim | - | 01 |
| `Business` | nvarchar(10) | sim | - | 01 |
| `OpportunityLeaderNome` | nvarchar(255) | sim | - | 01 |
| `OpportunityLeaderEmail` | nvarchar(255) | sim | - | 01 |
| `DespesasTransferenciaHonorarios` | bit | sim | - | 01 |
| `DespesasFaturamento` | bit | sim | - | 01 |
| `UtilizarDrmsExistente` | nvarchar(255) | sim | - | 01, MUD-24 |
| `NumeroCaseDrms` | nvarchar(50) | sim | - | 01, MUD-24 |
| `JupiterOpportunityId` | nvarchar(50) | sim | - | 01, MUD-87 |
| `Stage` | nvarchar(50) | sim | - | 01 |
| `Probability` | int | sim | - | 01 |
| `PrimaryGeography` | nvarchar(100) | sim | - | 01 |
| `EnglishAccountName` | nvarchar(255) | sim | - | 01 |
| `ContractingCurrency` | nvarchar(50) | sim | - | 01 |
| `ImoSgo` | nvarchar(255) | sim | - | 01 |
| `Recurring` | nvarchar(10) | sim | - | 01 |
| `EligibleForRenewal` | nvarchar(10) | sim | - | 01 |
| `ExpectedCloseDate` | date | sim | - | 01 |
| `GrossMargin` | decimal(5,2) | sim | - | 01 |
| `AlternativeDeliveryModels` | nvarchar(500) | sim | - | 01 |
| `IsParentFrameworkAgreement` | nvarchar(50) | sim | - | 01 |
| `IsChildFrameworkAgreement` | nvarchar(50) | sim | - | 01 |
| `OfficeLocation` | nvarchar(255) | sim | - | 01 |
| `OpportunityGroupName` | nvarchar(255) | sim | - | 01 |
| `DeloitteLegalEntity` | nvarchar(255) | sim | - | 01 |
| `OralsAnticipated` | nvarchar(50) | sim | - | 01 |
| `RfpProcess` | nvarchar(50) | sim | - | 01 |
| `OpportunityStartDate` | date | sim | - | 01 |
| `EngagementIndustry` | nvarchar(255) | sim | - | 01 |
| `EngagementSector` | nvarchar(255) | sim | - | 01 |
| `TagAssignments` | nvarchar(500) | sim | - | 01 |
| `G2GOverallRating` | nvarchar(50) | sim | - | 01 |
| `RelationshipsQ1` | nvarchar(50) | sim | - | 01 |
| `RelationshipsQ2` | nvarchar(10) | sim | - | 01 |
| `RelationshipsQ3` | nvarchar(10) | sim | - | 01 |
| `RelationshipsQ4` | nvarchar(10) | sim | - | 01 |
| `RelationshipsQ5` | nvarchar(1000) | sim | - | 01 |
| `RelationshipsQ6` | nvarchar(1000) | sim | - | 01 |
| `BrandQ1` | nvarchar(50) | sim | - | 01 |
| `BrandQ2` | nvarchar(10) | sim | - | 01 |
| `BrandQ3` | nvarchar(10) | sim | - | 01 |
| `BrandQ4` | nvarchar(10) | sim | - | 01 |
| `BrandQ5` | nvarchar(100) | sim | - | 01 |
| `BrandQ6` | nvarchar(1000) | sim | - | 01 |
| `BrandQ7` | nvarchar(1000) | sim | - | 01 |
| `TeamQ1` | nvarchar(50) | sim | - | 01 |
| `TeamQ2` | nvarchar(10) | sim | - | 01 |
| `TeamQ3` | nvarchar(10) | sim | - | 01 |
| `TeamQ4` | nvarchar(10) | sim | - | 01 |
| `TeamQ5` | nvarchar(1000) | sim | - | 01 |
| `TeamQ6` | nvarchar(1000) | sim | - | 01 |
| `SolutionQ1` | nvarchar(50) | sim | - | 01 |
| `SolutionQ2` | nvarchar(10) | sim | - | 01 |
| `SolutionQ3` | nvarchar(10) | sim | - | 01 |
| `SolutionQ4` | nvarchar(50) | sim | - | 01 |
| `SolutionQ5` | nvarchar(1000) | sim | - | 01 |
| `SolutionQ6` | nvarchar(1000) | sim | - | 01 |
| `StatusSolicitacao` | int | não | ((1)) | 01 |
| `ModificadoPorEmail` | nvarchar(255) | sim | - | 01 |
| `DataSubmissao` | datetime2(3) | sim | - | 01 |
| `ExclusaoLogica` | bit | não | ((0)) | 01 |
| `CreatedDate` | datetime2(3) | não | (sysutcdatetime()) | 01 |
| `ModifiedDate` | datetime2(3) | sim | - | 01 |
| `StatusBck` | nvarchar(255) | sim | - | 01, MUD-85 |
| `ClientesAdicionaisJson` | nvarchar(max) | sim | - | 01, MUD-75 |
| `PesquisasAdicionaisJson` | nvarchar(max) | sim | - | 01, MUD-75 |
| `StatusDesc` | nvarchar(50) | sim | - | 01, MUD-87 |
| `StatusSrm` | nvarchar(50) | sim | - | 01, MUD-87 |
| `StatusDccs` | nvarchar(50) | sim | - | 01, MUD-87 |
| `StatusPmr` | nvarchar(50) | sim | - | 01, MUD-87 |
| `StatusDrms` | nvarchar(50) | sim | - | 01, MUD-87 |
| `StatusProposta` | nvarchar(50) | sim | - | 01, MUD-87 |
| `StatusPaf` | nvarchar(50) | sim | - | 01, MUD-87 |
| `StatusEngagement` | nvarchar(50) | sim | - | 01, MUD-87 |
| `ResponsavelCelulaAlteradoPor` | nvarchar(255) | sim | - | 01, MUD-88 |
| `ResponsavelCelulaAlteradoEm` | datetime2(7) | sim | - | 01, MUD-88 |
| `ResponsavelCSCAlteradoPor` | nvarchar(255) | sim | - | 01, MUD-88 |
| `ResponsavelCSCAlteradoEm` | datetime2(7) | sim | - | 01, MUD-88 |
| `MotivoEncerramento` | nvarchar(255) | sim | - | 01, MUD-89 |
| `ComentarioEncerramento` | nvarchar(2000) | sim | - | 01, MUD-89 |
| `BillingArrangementJson` | nvarchar(max) | sim | - | 01, MUD-89 |
| `ExpectedFrameworkAmount` | decimal(18,2) | sim | - | 01, MUD-90 |
| `FrameworkStartDate` | date | sim | - | 01, MUD-90 |
| `FrameworkEndDate` | date | sim | - | 01, MUD-90 |
| `FrameworkParentOpportunity` | nvarchar(255) | sim | - | 01, MUD-90 |
| `RecurringAnos` | int | sim | - | 01, MUD-91 |
| `RecurringValoresJson` | nvarchar(max) | sim | - | 01, MUD-91 |
| `Competidor` | nvarchar(255) | sim | - | 01, MUD-91 |
| `CondicoesIndependencia` | nvarchar(1500) | sim | - | MUD-95 |
| `ClienteConstaDesc` | bit | sim | - | MUD-95 |
| `NomeLcsp` | nvarchar(255) | sim | - | MUD-95 |
| `LinkSrm` | nvarchar(1000) | sim | - | MUD-95 |
| `AnalistaDrms` | nvarchar(255) | sim | - | MUD-96 |
| `NumeroEngagementCriado` | nvarchar(100) | sim | - | MUD-97 |
| `ReembolsoDespesas` | nvarchar(100) | sim | - | MUD-97 |
| `ReservadoTextoOrcamento` | nvarchar(max) | sim | - | MUD-97 |
| `StatusCriacaoOportunidade` | nvarchar(50) | sim | - | MUD-98 |
| `NumeroEngagementPai` | nvarchar(50) | sim | - | MUD-98 |
| `NumeroEngagementAditivo` | nvarchar(50) | sim | - | MUD-98 |
| `OportunidadeJaCriada` | nvarchar(10) | sim | - | MUD-98 |
| `ValorAnualRecorrente` | decimal(18,2) | sim | - | MUD-98 |
| `ValidacaoDrmsHub` | nvarchar(20) | sim | - | MUD-102 |
| `StatusAtendimento` | nvarchar(50) | sim | - | MUD-105 |
| `AnalistaAtendimentoNome` | nvarchar(255) | sim | - | MUD-106 |
| `AnalistaAtendimentoEmail` | nvarchar(255) | sim | - | MUD-106 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunities` | Id | 01 |
| CHECK | `CK_HUBOpportunities_BillingArrangementJson` | ([BillingArrangementJson] IS NULL OR left([BillingArrangementJson],(1))=N'[' AND right([BillingArrangementJson],(1))=N']') | 01, MUD-89 |
| CHECK | `CK_HUBOpportunities_ClientesAdicionaisJson` | ([ClientesAdicionaisJson] IS NULL OR left([ClientesAdicionaisJson],(1))=N'[' AND right([ClientesAdicionaisJson],(1))=N']') | 01, MUD-75 |
| CHECK | `CK_HUBOpportunities_RecurringValoresJson` | ([RecurringValoresJson] IS NULL OR left([RecurringValoresJson],(1))=N'[' AND right([RecurringValoresJson],(1))=N']') | 01, MUD-91 |
| CHECK | `CK_HUBOpportunities_PesquisasAdicionaisJson` | ([PesquisasAdicionaisJson] IS NULL OR left([PesquisasAdicionaisJson],(1))=N'[' AND right([PesquisasAdicionaisJson],(1))=N']') | 01, MUD-75 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_HUBOpportunities_AnalistaAtendimentoEmail` | NONCLUSTERED | AnalistaAtendimentoEmail | MUD-106 |
| `IX_HUBOpportunities_CriadoPorEmail` | NONCLUSTERED | CriadoPorEmail,ExclusaoLogica (inc),StatusSolicitacao (inc) | 01 |
| `IX_HUBOpportunities_Listagem` | NONCLUSTERED | ExclusaoLogica,CriadoPorEmail,StatusSolicitacao,ModifiedDate (inc),CreatedDate (inc) | 01 |

### 2.3 `HUB.HUBOpportunityAnexo`

Anexos da solicitação (metadados; remoção lógica).

Colunas: 17.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | MUD-45 |
| `HUBOpportunityId` | bigint | não | - | MUD-45 |
| `CategoriaId` | int | sim | - | MUD-45 |
| `Situacao` | tinyint | não | ((1)) | MUD-45 |
| `Provedor` | nvarchar(30) | não | - | MUD-45 |
| `NomeArquivoOriginal` | nvarchar(255) | não | - | MUD-45 |
| `ContentType` | nvarchar(255) | sim | - | MUD-45 |
| `TamanhoBytes` | bigint | sim | - | MUD-45 |
| `HashSha256` | varbinary(32) | sim | - | MUD-45 |
| `IdArquivoExterno` | nvarchar(400) | sim | - | MUD-45 |
| `UrlArquivo` | nvarchar(2000) | sim | - | MUD-45 |
| `MensagemErro` | nvarchar(1000) | sim | - | MUD-45 |
| `CriadoPorEmail` | nvarchar(255) | não | - | MUD-45 |
| `ModificadoPorEmail` | nvarchar(255) | sim | - | MUD-45 |
| `ExclusaoLogica` | bit | não | ((0)) | MUD-45 |
| `CreatedDate` | datetime2(3) | não | (sysutcdatetime()) | MUD-45 |
| `ModifiedDate` | datetime2(3) | sim | - | MUD-45 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityAnexo` | Id | MUD-45 |
| FOREIGN KEY | `FK_HUBOpportunityAnexo_HUBOpportunities` | -> HUB.HUBOpportunities (NO_ACTION) | MUD-45 |
| FOREIGN KEY | `FK_HUBOpportunityAnexo_Categoria` | -> HUB.HUBOpportunityAnexoCategoria (NO_ACTION) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Situacao` | ([Situacao]>=(1) AND [Situacao]<=(4)) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Provedor` | (len([Provedor])>(0)) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_TamanhoBytes` | ([TamanhoBytes] IS NULL OR [TamanhoBytes]>=(0)) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Disponivel` | ([Situacao]<>(2) OR [IdArquivoExterno] IS NOT NULL OR [UrlArquivo] IS NOT NULL) | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexo_Removido` | ([Situacao]<>(4) OR [ExclusaoLogica]=(1)) | MUD-45 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_HUBOpportunityAnexo_Opportunity` | NONCLUSTERED | HUBOpportunityId,ExclusaoLogica,Situacao (inc),CategoriaId (inc),NomeArquivoOriginal (inc),TamanhoBytes (inc),Provedor (inc),CriadoPorEmail (inc),CreatedDate (inc) | MUD-45 |
| `IX_HUBOpportunityAnexo_Pendentes` | NONCLUSTERED | Situacao,CreatedDate | MUD-45 |
| `UX_HUBOpportunityAnexo_IdArquivoExterno` | NONCLUSTERED UNIQUE | IdArquivoExterno | MUD-45 |

### 2.4 `HUB.HUBOpportunityAnexoCategoria`

Tipos de anexo (só os ativos aparecem na tela; nesta versão, BCK e QSA).

Colunas: 11.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | int | não (identidade) | - | MUD-45 |
| `Codigo` | nvarchar(50) | não | - | MUD-45 |
| `Nome` | nvarchar(200) | não | - | MUD-45 |
| `Obrigatoria` | bit | não | ((0)) | MUD-45 |
| `Ordem` | int | não | ((0)) | MUD-45 |
| `Ativa` | bit | não | ((1)) | MUD-45 |
| `Teste` | bit | não | ((0)) | MUD-45 |
| `CreatedDate` | datetime2(3) | não | (sysutcdatetime()) | MUD-45 |
| `ModifiedDate` | datetime2(3) | sim | - | MUD-45 |
| `Aba` | nvarchar(30) | sim | - | MUD-32 |
| `Responsavel` | nvarchar(100) | sim | - | MUD-32 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityAnexoCategoria` | Id | MUD-45 |
| UNIQUE | `UQ_HUBOpportunityAnexoCategoria_Codigo` | Codigo | MUD-45 |
| CHECK | `CK_HUBOpportunityAnexoCategoria_Aba` | ([Aba] IS NULL OR ([Aba]=N'ORCAMENTO' OR [Aba]=N'RISCO' OR [Aba]=N'INDEPENDENCIA' OR [Aba]=N'KYC')) | MUD-32 |

### 2.5 `HUB.HUBOpportunityAnexoConteudo`

Conteúdo dos arquivos anexados (armazenamento provisório no banco; um registro por anexo, apagado junto com ele).

Colunas: 3.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `AnexoId` | bigint | não | - | MUD-93 |
| `Conteudo` | varbinary(max) | não | - | MUD-93 |
| `CreatedDate` | datetime2(3) | não | (sysutcdatetime()) | MUD-93 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityAnexoConteudo` | AnexoId | MUD-93 |
| FOREIGN KEY | `FK_HUBOpportunityAnexoConteudo_Anexo` | -> HUB.HUBOpportunityAnexo (CASCADE) | MUD-93 |

### 2.6 `HUB.HUBOpportunityComentario`



Colunas: 6.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | MUD-99 |
| `HUBOpportunityId` | bigint | não | - | MUD-99 |
| `Comentario` | nvarchar(max) | não | - | MUD-99 |
| `CriadoPorEmail` | nvarchar(256) | não | - | MUD-99 |
| `CriadoPorNome` | nvarchar(256) | sim | - | MUD-99 |
| `DataCriacao` | datetime2(7) | não | (sysdatetime()) | MUD-99 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityComentario` | Id | MUD-99 |
| FOREIGN KEY | `FK_HUBOpportunityComentario_HUBOpportunities` | -> HUB.HUBOpportunities (NO_ACTION) | MUD-99 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_HUBOpportunityComentario_Solicitacao_Data` | NONCLUSTERED | HUBOpportunityId,DataCriacao | MUD-99 |

### 2.7 `HUB.HUBOpportunitySplit`

Splits da solicitação (1 a N por solicitação; apagadas junto com ela).

Colunas: 42.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | 01 |
| `HUBOpportunityId` | bigint | não | - | 01 |
| `Ordem` | int | não | - | 01 |
| `AreAssetsInvolved` | nvarchar(50) | sim | - | 01 |
| `IncludesGrowthPlatforms` | nvarchar(50) | sim | - | 01 |
| `SplitLeaderNome` | nvarchar(255) | sim | - | 01 |
| `SplitLeaderEmail` | nvarchar(255) | sim | - | 01 |
| `SplitManagerNome` | nvarchar(255) | sim | - | 01 |
| `SplitManagerEmail` | nvarchar(255) | sim | - | 01 |
| `MemberFirm` | nvarchar(100) | sim | - | 01 |
| `SplitAmount` | decimal(18,2) | sim | - | 01 |
| `SplitGeography` | nvarchar(100) | sim | - | 01 |
| `SplitAmountUsd` | decimal(18,2) | sim | - | 01 |
| `ClientServiceLevel1` | nvarchar(255) | sim | - | 01 |
| `SplitPercentage` | decimal(5,2) | sim | - | 01 |
| `ClientServiceLevel2` | nvarchar(255) | sim | - | 01 |
| `GlobalRegionalDeliveryCenter` | nvarchar(255) | sim | - | 01 |
| `ClientServiceLevel3` | nvarchar(255) | sim | - | 01 |
| `ClientServiceLevel4` | nvarchar(255) | sim | - | 01 |
| `LocalClientServiceLevel5` | nvarchar(255) | sim | - | 01 |
| `LocalClientServiceLevel6` | nvarchar(255) | sim | - | 01 |
| `LocalClientServiceLevel` | nvarchar(255) | sim | - | 01 |
| `LocalBusiness` | nvarchar(255) | sim | - | 01 |
| `ContractingEntity` | nvarchar(255) | sim | - | 01 |
| `OfficeLocation` | nvarchar(255) | sim | - | 01 |
| `AdvisePercent` | decimal(5,2) | sim | - | 01 |
| `AdviseAmount` | decimal(18,2) | sim | - | 01 |
| `ImplementPercent` | decimal(5,2) | sim | - | 01 |
| `ImplementAmount` | decimal(18,2) | sim | - | 01 |
| `OperatePercent` | decimal(5,2) | sim | - | 01 |
| `OperateAmount` | decimal(18,2) | sim | - | 01 |
| `NonRecurringAmount` | decimal(18,2) | sim | - | 01 |
| `RecurringAmountPerYear` | decimal(18,2) | sim | - | 01 |
| `RecurringAmount` | decimal(18,2) | sim | - | 01 |
| `ContingentAmount` | decimal(18,2) | sim | - | 01 |
| `CrossBusinessOfferingJson` | nvarchar(max) | sim | - | 01, MUD-55 |
| `ExternalSubcontractorJson` | nvarchar(max) | sim | - | 01, MUD-55 |
| `GrowthPlatformsJson` | nvarchar(max) | sim | - | 01, MUD-55 |
| `AssetJson` | nvarchar(max) | sim | - | 01, MUD-55 |
| `CreatedDate` | datetime2(3) | não | (sysutcdatetime()) | 01 |
| `ModifiedDate` | datetime2(3) | sim | - | 01 |
| `AccessType` | nvarchar(50) | sim | - | 01, MUD-92 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunitySplit` | Id | 01 |
| FOREIGN KEY | `FK_HUBOpportunitySplit_HUBOpportunities` | -> HUB.HUBOpportunities (CASCADE) | 01 |
| CHECK | `CK_HUBOpportunitySplit_CrossBusinessOfferingJson` | ([CrossBusinessOfferingJson] IS NULL OR left([CrossBusinessOfferingJson],(1))=N'[' AND right([CrossBusinessOfferingJson],(1))=N']') | 01, MUD-55 |
| CHECK | `CK_HUBOpportunitySplit_ExternalSubcontractorJson` | ([ExternalSubcontractorJson] IS NULL OR left([ExternalSubcontractorJson],(1))=N'[' AND right([ExternalSubcontractorJson],(1))=N']') | 01, MUD-55 |
| CHECK | `CK_HUBOpportunitySplit_GrowthPlatformsJson` | ([GrowthPlatformsJson] IS NULL OR left([GrowthPlatformsJson],(1))=N'[' AND right([GrowthPlatformsJson],(1))=N']') | 01, MUD-55 |
| CHECK | `CK_HUBOpportunitySplit_AssetJson` | ([AssetJson] IS NULL OR left([AssetJson],(1))=N'[' AND right([AssetJson],(1))=N']') | 01, MUD-55 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_HUBOpportunitySplit_Opportunity` | NONCLUSTERED | HUBOpportunityId,Ordem | 01 |

### 2.8 `HUB.HUBOpportunityTeamMember`



Colunas: 13.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | MUD-101 |
| `HUBOpportunityId` | bigint | não | - | MUD-101 |
| `UsuarioEmail` | nvarchar(256) | não | - | MUD-101 |
| `UsuarioNome` | nvarchar(256) | sim | - | MUD-101 |
| `PapelOportunidade` | nvarchar(100) | sim | - | MUD-101 |
| `ParticipacaoPercentual` | decimal(5,2) | sim | - | MUD-101 |
| `PapelSalesCredit` | nvarchar(100) | sim | - | MUD-101 |
| `SalesCreditPercentual` | decimal(5,2) | sim | - | MUD-101 |
| `AcessoOportunidade` | nvarchar(20) | sim | - | MUD-101 |
| `TeamAdmin` | bit | não | ((0)) | MUD-101 |
| `Ativo` | bit | não | ((1)) | MUD-101 |
| `CriadoPorEmail` | nvarchar(256) | não | - | MUD-101 |
| `DataCriacao` | datetime2(7) | não | (sysdatetime()) | MUD-101 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_HUBOpportunityTeamMember` | Id | MUD-101 |
| FOREIGN KEY | `FK_HUBOpportunityTeamMember_HUBOpportunities` | -> HUB.HUBOpportunities (CASCADE) | MUD-101 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_HUBOpportunityTeamMember_Solicitacao` | NONCLUSTERED | HUBOpportunityId | MUD-101 |

### 2.9 `HUB.ServiceLineL3`

Service Lines nível 3.

Colunas: 3.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | 01 |
| `SharePointId` | int | não | - | 01 |
| `ServiceLineL3` | nvarchar(255) | sim | - | 01 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ServiceLineL3` | Id | 01 |

### 2.10 `HUB.ServiceLineL4`

Service Lines nível 4 (filhas do L3).

Colunas: 4.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | 01 |
| `SharePointId` | int | não | - | 01 |
| `ServiceLineL3` | nvarchar(255) | sim | - | 01 |
| `ServiceLineL4` | nvarchar(255) | sim | - | 01 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ServiceLineL4` | Id | 01 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_ServiceLineL4_ServiceLineL3` | NONCLUSTERED | ServiceLineL3 | 01 |

### 2.11 `HUB.ServiceLineL5`

Service Lines nível 5 (filhas do L4).

Colunas: 4.

| Coluna | Tipo | Aceita NULL | Padrão | Script |
|---|---|---|---|---|
| `Id` | bigint | não (identidade) | - | 01 |
| `SharePointId` | int | não | - | 01 |
| `ServiceLineL4` | nvarchar(255) | sim | - | 01 |
| `ServiceLineL5` | nvarchar(255) | sim | - | 01 |

| Restrição | Nome | Definição | Script |
|---|---|---|---|
| PRIMARY KEY | `PK_ServiceLineL5` | Id | 01 |

| Índice | Tipo | Colunas | Script |
|---|---|---|---|
| `IX_ServiceLineL5_ServiceLineL4` | NONCLUSTERED | ServiceLineL4 | 01 |

## 3. Funções, procedures e views

| Objeto | Tipo | Assinatura e retorno | Depende de | Script |
|---|---|---|---|---|
| `HUB.fn_GetOpportunitiesByUserAccess` | inline table valued function | `(@Usuario nvarchar)` retorna tabela com os Ids das solicitações que o usuário pode ver (criador por projeto em comum; Team Member ativo desde a MUD-108; Responsável Hub e o próprio criador desde a MUD-125) | HUB.HUBOpportunities, HUB.HUBOpportunityTeamMember, Opportunity.OpportunitySecurityAccess | 02, MUD-108, MUD-125 |

Procedures e views: **nenhuma** no schema `HUB`.

## 4. Objetos fora do schema HUB alterados pelo pacote

| Objeto | O que o pacote faz | Script |
|---|---|---|
| `Opportunity.OpportunitySecurityAccess` | Índices para a busca por usuário e projeto (só cria se não houver um equivalente): `IX_OpportunitySecurityAccess_UserEmail_Projeto` (UserEmail, inclui ServiceProjectName), `IX_OpportunitySecurityAccess_Projeto_UserEmail` (ServiceProjectName, inclui UserEmail), `IX_OpportunitySecurityAccess_UserName` (UserName). Tabela grande: rodar fora do horário | 03 |
| `Identity.Permission` | 20 linha(s): `/FormularioSolicitacao`, `/FormularioSolicitacao (menu)`, `/FormularioSolicitacao/Analistas`, `/FormularioSolicitacao/BuscarPessoas`, `/FormularioSolicitacao/Detalhes/{id}`, `/FormularioSolicitacao/Editar/{id}`, `/FormularioSolicitacao/Excluir/{id}`, `/FormularioSolicitacao/Exportar`, `/FormularioSolicitacao/Index`, `/FormularioSolicitacao/Listar`, `/FormularioSolicitacao/Novo`, `/FormularioSolicitacao/Obter/{id}`, `/FormularioSolicitacao/Opcoes`, `/FormularioSolicitacao/Resumo`, `/FormularioSolicitacao/SalvarRascunho`, `/FormularioSolicitacao/ServiceLines3`, `/FormularioSolicitacao/ServiceLines4`, `/FormularioSolicitacao/Submeter`, `/FormularioSolicitacaoComentarios/Incluir/{id}`, `/FormularioSolicitacaoComentarios/Listar/{id}` | 06 |
| `Identity.Permission` | 5 linha(s): `/FormularioSolicitacaoAnexos/Baixar/{id}`, `/FormularioSolicitacaoAnexos/Configuracao`, `/FormularioSolicitacaoAnexos/Enviar/{id}`, `/FormularioSolicitacaoAnexos/Listar/{id}`, `/FormularioSolicitacaoAnexos/Remover/{id}` | MUD-45 |
| `Identity.Permission` | 1 linha(s): `/FormularioSolicitacaoCliente/Consultar` | MUD-73 |
| `Identity.SystemProfilePermission` | Vínculo de cada URL e do menu com os perfis de `@Perfis` (06) e com os perfis que já abrem o formulário (MUD-45, MUD-73) | 06, MUD-45, MUD-73 |
| Perfis (`Identity.SystemProfile`) | Nenhuma alteração: só leitura dos perfis existentes | - |

## 5. Cargas de dados

| Tabela | Conteúdo | Quantidade | Origem | Script | Idempotência |
|---|---|---|---|---|---|
| `HUB.ERSOpcoesEscolha` | Listas da integração e questionário Get to Green: 43 listas | 2577 opções | extração da integração | 04 | MERGE por lista e opção (MUD-03: por lista, opção e pai); só insere ou atualiza o que mudou |
| `HUB.ERSOpcoesEscolha` | Business, status das abas e DRMS existente: 13 listas | 77 opções | decisão do projeto | 04 (e MUD-24, MUD-85, MUD-87) | MERGE por lista e opção (MUD-03: por lista, opção e pai); só insere ou atualiza o que mudou |
| `HUB.ERSOpcoesEscolha` | Listas do HUB (Dados Gerais e Tipo da Requisição): 27 listas | 100 opções | exportação da MUD-01 no DEV (07/11) | 04 | MERGE por lista e opção (MUD-03: por lista, opção e pai); só insere ou atualiza o que mudou |
| `HUB.ERSOpcoesEscolha` | Taxonomia FY27 da split (cascata): 5 listas | 893 opções | planilha da taxonomia FY27 | MUD-03 | MERGE por lista e opção (MUD-03: por lista, opção e pai); só insere ou atualiza o que mudou |
| `HUB.ServiceLineL3`/`L4`/`L5` | Service Lines em cascata | L3 8, L4 25, L5 243 | exportação da MUD-01 no DEV (07/11) | 05 | MERGE pelo texto |
| `HUB.HUBOpportunityAnexoCategoria` | Tipos de anexo: `BCK_BCKS` BCK (ativa 1); `BCK_SRM_APROVADO` SRM Aprovado (ativa 0); `BCK_QSA_EMPRESAS` QSA (ativa 1); `BCK_RESULTADO_DCCS` Resultado DCCS (ativa 0); `BCK_ACOES_DCCS` Ações DCCS (ativa 0); `IND_DESC_PESQUISA` DESC - Pesquisa (ativa 1); `IND_SRM_APROVADO` SRM aprovado (ativa 1); `IND_DCCS_RESULTADO` DCCS - Resultado (ativa 1); `IND_DCCS_ACOES` DCCS - Ações (ativa 1); `RSC_PMR` PMR (se aplicável) (ativa 1); `RSC_PROPOSTA_DRAFT` Proposta draft (ativa 1); `RSC_PAF_DRAFT` PAF draft (aplicável apenas SR&T e T&T) (ativa 1); `RSC_MEMORANDO` Memorando (aplicável Auditoria) (ativa 1); `RSC_DRMS_APROVADO` DRMS aprovado (ativa 1); `ORC_PROPOSTA_FINAL` Proposta Final (ativa 1); `ORC_ACEITE_CLIENTE` Aceite do cliente (ativa 1) | 16 | decisão do projeto | MUD-32 (cria), MUD-84 (só BCK e QSA ativos) | insere o que falta; MUD-84 só troca `Ativa` |

Quantidade por lista (banco de teste depois do pacote):

| Lista (NomeInterno) | Opções | Origem |
|---|---|---|
| `Bid_Type__c` | 3 | Integracao |
| `Business` | 4 | ERS |
| `CidadedeEmissaodoFaturamento` | 14 | ERS |
| `ClientServiceLevel1` | 4 | Taxonomia FY27 |
| `ClientServiceLevel2` | 16 | Taxonomia FY27 |
| `ClientServiceLevel3` | 45 | Taxonomia FY27 |
| `ClientServiceLevel4` | 118 | Taxonomia FY27 |
| `CurrencyIsoCode` | 156 | Integracao |
| `DeloitteparaoFaturamento` | 8 | ERS |
| `ForecastCategory` | 6 | Integracao |
| `ForecastCategoryName` | 5 | Integracao |
| `G2G_Incumbent` | 3 | Integracao |
| `G2G_Status` | 4 | Integracao |
| `G2G_YesNoNA` | 3 | Integracao |
| `gCRM_Access_Type__c` | 4 | Integracao |
| `gCRM_Additional_Closed_Reasons__c` | 28 | Integracao |
| `gCRM_Are_Assets_Involved__c` | 2 | Integracao |
| `gCRM_Are_Orals_Anticipated__c` | 2 | Integracao |
| `gCRM_Are_There_Opportunity_Alliances__c` | 2 | Integracao |
| `gCRM_Attributable_To_TPP_Pref_Provider__c` | 2 | Integracao |
| `gCRM_Billing_Arrangement__c` | 9 | Integracao |
| `gCRM_Brand_Rating__c` | 3 | Integracao |
| `gCRM_Client_Service_L1__c` | 5 | Integracao |
| `gCRM_Country__c` | 252 | Integracao |
| `gCRM_Data_Admin_Group__c` | 60 | Integracao |
| `gCRM_Engagement_Industry__c` | 7 | Integracao |
| `gCRM_Engagement_Sector__c` | 21 | Integracao |
| `gCRM_Function_Level_1__c` | 5 | Integracao |
| `gCRM_Function_Level_2__c` | 25 | Integracao |
| `gCRM_Function_Level_3__c` | 66 | Integracao |
| `gCRM_Industry__c` | 7 | Integracao |
| `gCRM_Is_FastTrack_Opportunity__c` | 2 | Integracao |
| `gCRM_Is_this_a_Child_Framework_Agreement__c` | 2 | Integracao |
| `gCRM_Is_this_a_Parent_Framework_Agreemen__c` | 2 | Integracao |
| `gCRM_Office_Location__c` | 1679 | Integracao |
| `gCRM_Orals_Rating__c` | 3 | Integracao |
| `gCRM_Pricing_Rating__c` | 3 | Integracao |
| `gCRM_Primary_Categorisation__c` | 13 | Integracao |
| `gCRM_Primary_Cluster__c` | 107 | Integracao |
| `gCRM_Reason_for_Won_Lost_Abandoned__c` | 29 | Integracao |
| `gCRM_Referral_Source_Category__c` | 8 | Integracao |
| `gCRM_Renewal_Status__c` | 5 | Integracao |
| `gCRM_Solution_Rating__c` | 3 | Integracao |
| `gCRM_Source_of_Opportunity__c` | 7 | Integracao |
| `gCRM_Team_Rating__c` | 3 | Integracao |
| `gCRM_Will_There_Be_An_RFP_Process__c` | 2 | Integracao |
| `Green_Dot_US__c` | 5 | Integracao |
| `HaveraInteracaoEntidadeLocal` | 2 | ERS |
| `HonorariosContingentes` | 2 | ERS |
| `InvestorDevelopInnovationEngagement` | 2 | ERS |
| `LeadSource` | 11 | Integracao |
| `LocalClientServiceLevel` | 710 | Taxonomia FY27 |
| `NivelSuporte` | 2 | ERS |
| `OfferClassifiedAsNonTraditionalBM` | 2 | ERS |
| `Operate` | 2 | ERS |
| `OperateType` | 2 | ERS |
| `OportunidadeJaCriada` | 2 | ERS |
| `Oralliance` | 2 | ERS |
| `OutrasEmpresasEnvolvidas` | 2 | ERS |
| `OutrasServiceLines` | 2 | ERS |
| `PDD` | 2 | ERS |
| `RiscoCliente` | 3 | ERS |
| `RiscoFinal` | 3 | ERS |
| `RiscoTrabalho` | 3 | ERS |
| `ServiceClassifiedAsInnovation` | 2 | ERS |
| `StageName` | 10 | Integracao |
| `StatusAtendimento` | 6 (a 6ª, "Pendente Engagement Team", da MUD-130) | ERS |
| `StatusBck` | 6 | ERS |
| `StatusCriacaoOportunidade` | 6 | ERS |
| `StatusDccs` | 7 | ERS |
| `StatusDesc` | 6 | ERS |
| `StatusDrms` | 12 | ERS |
| `StatusEngagement` | 6 | ERS |
| `StatusPaf` | 6 | ERS |
| `StatusPmr` | 6 | ERS |
| `StatusProposta` | 5 | ERS |
| `StatusSrm` | 6 | ERS |
| `StrategicGrowthOffering` | 6 | ERS |
| `TeamMemberPapelOportunidade` | 10 | ERS |
| `TeamMemberPapelSalesCredit` | 4 | ERS |
| `TipoDocumento` | 3 | ERS |
| `TipoEngagement` | 3 | ERS |
| `TipoRequisicao` | 6 | ERS |
| `TipoTarget` | 6 | ERS |
| `Type` | 3 | Integracao |
| `UtilizacaoTerceiros` | 2 | ERS |
| `UtilizarDrmsExistente` | 2 | ERS |
| `ValidacaoDrmsHub` | 3 | ERS |

## 6. O que existe no DEV e não faz parte do pacote (não levar)

| Objeto | Situação |
|---|---|
| `HUB.HUBOpportunities_bkp_20261031` | Cópia de segurança de 31/10 no DEV. Fora do pacote; a limpeza do DEV só a relata |
| Schema `Discovery` (tabelas `ERS`, `ERSOpcoesEscolha`, `Profissionais`, `Comentarios`, `ServiceLineL3`/`L4`/`L5`) | Objetos de outro trabalho no DEV. Fora do pacote |
| 31 listas antigas em `HUB.ERSOpcoesEscolha` (ex.: `DESCStatus`, `SRMStatus`, `DCCSStatus`, `DRMSStatus`, `PropostaStatus`, `EngagementStatus`, `BCKStatus`, `Billing_Arrangement`, `Opportunity_Type`) | Nomes diferentes das listas da tela; ficam como estão no DEV e não vão para outro ambiente |
| URLs antigas `/FormularioSolicitacao/CreateDraft`, `/FormularioSolicitacao/FormularioSolicitacao`, `GetChoiceOptions`, `GetRequestTypes`, `GetServiceLine3`, `Save`, `SaveDraft`, `SubmitOpportunity` | Sem uso no portal. A limpeza do DEV retira o vínculo com os perfis (a URL fica) |
| Índices `IX_OpportunitySecurityAccess`, `_1`, `_2`, `_3` | Do ambiente (não são do formulário); o 03 os reaproveita quando equivalentes |
| Tabelas `HUB.HUBOpportunities` e `HUB.ServiceLineL3`/`L4`/`L5` com `NVARCHAR(MAX)` e datas `DATETIME2(7)` | Estrutura criada antes do pacote; diferenças listadas em `sustentacao/diferencas-explicadas.txt` |
| `HUB.LimpezaDevSolicitacoes`, `HUB.LimpezaDevVinculos` | Criadas só no DEV pela `sustentacao/limpeza_dev_hub.sql` com `@Confirmar = 1` (cópia do que a limpeza mudou). Não vão para outro ambiente; explicadas em `diferencas-explicadas.txt` |

## 7. Conferência

`sustentacao/07_inventario_ambiente_hub.sql` lista tudo o que está acima (resumo por script, objetos, colunas, restrições, índices, listas,
URLs). Compare com `sustentacao/inventario-esperado.txt` usando `sustentacao/comparar_inventario.ps1`.

## Objetos das mudanças MUD-109 a MUD-130

Esta seção completa o catálogo com os objetos criados depois da MUD-108. Todas as colunas são acrescentadas em `HUB.HUBOpportunities`, aceitam
NULL, não têm valor padrão e só são criadas se faltarem. O dicionário de dados completo, com o significado de cada coluna, está em
`docs/hub-oportunidade/03-banco-de-dados.md`.

### Colunas em `HUB.HUBOpportunities`

| Coluna | Tipo | Script |
|---|---|---|
| `StatusTextoBck` | nvarchar(500) | MUD-109 |
| `AberturaNovoEngagement` | nvarchar(10) | MUD-110 |
| `NumeroEngagementOrigem` | nvarchar(50) | MUD-110 |
| `ClienteId` | int | MUD-112 |
| `StatusTextoIndependencia` | nvarchar(500) | MUD-114 |
| `StatusTextoRisco` | nvarchar(500) | MUD-114 |
| `StatusTextoOrcamento` | nvarchar(500) | MUD-114 |
| `DescricaoOportunidadePt` | nvarchar(2000) | MUD-114 |
| `IdSrm` | nvarchar(100) | MUD-114 |
| `AcaoASerTomada` | nvarchar(500) | MUD-114 |
| `LinkDccs` | nvarchar(1000) | MUD-114 |
| `ComentarioValidacaoDrms` | nvarchar(500) | MUD-114 |
| `AlliancePartner` | nvarchar(255) | MUD-121 |
| `ReferralSourceCategory` | nvarchar(255) | MUD-121 |
| `PrimaryReferralSource` | nvarchar(255) | MUD-121 |
| `PrimaryReferralSourceContact` | nvarchar(255) | MUD-121 |
| `DccsExistente` | nvarchar(3) | MUD-123 |
| `PricingQ1` | nvarchar(50) | MUD-124 |
| `PricingQ2` | nvarchar(10) | MUD-124 |
| `PricingQ3` | nvarchar(50) | MUD-124 |
| `PricingQ4` | nvarchar(10) | MUD-124 |
| `PricingQ5` | nvarchar(50) | MUD-124 |
| `PricingQ6` | nvarchar(1000) | MUD-124 |
| `PricingQ7` | nvarchar(1000) | MUD-124 |
| `OralsQ1` | nvarchar(50) | MUD-124 |
| `OralsQ2` | nvarchar(10) | MUD-124 |
| `OralsQ3` | nvarchar(10) | MUD-124 |
| `OralsQ4` | nvarchar(10) | MUD-124 |
| `OralsQ5` | nvarchar(1000) | MUD-124 |
| `OralsQ6` | nvarchar(1000) | MUD-124 |
| `GupInformada` | nvarchar(255) | MUD-128 |
| `ConfirmacaoEnvolvidosBck` | nvarchar(10) | MUD-129 |
| `CaseContinuanceDrms` | bit | MUD-129 |
| `NumeroDrmsAnterior` | nvarchar(50) | MUD-129 |

### Tabelas

| Tabela | Colunas | Restrições | Script |
|---|---|---|---|
| `HUB.HUBOpportunityPesquisaQsa` | `Id` bigint identidade, `HUBOpportunityId` bigint, `NomeCompleto` nvarchar(255), `Funcao` nvarchar(255), `Cpf` varchar(11), `Ordem` int, `CriadoPorEmail` nvarchar(256), `DataCriacao` datetime2 (padrão `SYSUTCDATETIME()`); todas NOT NULL | `PK_HUBOpportunityPesquisaQsa` (Id); `FK_HUBOpportunityPesquisaQsa_HUBOpportunities` com exclusão em cascata | MUD-112 |
| `HUB.HUBOpportunityAnexoNaoAplicavel` | `HUBOpportunityId` bigint, `CategoriaId` int, `MarcadoPorEmail` nvarchar(256), `DataMarcacao` datetime2 (padrão `SYSUTCDATETIME()`); todas NOT NULL | `PK_HUBOpportunityAnexoNaoAplicavel` (HUBOpportunityId, CategoriaId); FK para `HUBOpportunities` (cascata) e para `HUBOpportunityAnexoCategoria` | MUD-112 |
| `HUB.CargaUsuarioMUD116` | `Id` int identidade, `Tipo` nvarchar(10) (USUARIO ou PERFIL), `UserId` int, `UserSystemProfileId` int NULL, `DataCarga` datetime2 | `PK_CargaUsuarioMUD116`. Registro do que a carga do 44 incluiu; o rollback do 44 a apaga | MUD-116 |
| `HUB.CargaUsuarioMUD118` | Igual à `CargaUsuarioMUD116` | Registro do que a carga do 46 incluiu; o rollback do 46 a apaga | MUD-118 |
| `HUB.RetiradaPerfilMUD122` | `Id` int identidade, `UserId` int, `SystemProfileId` int, `Email` nvarchar(255), `CargaMUD116Id` int NULL, `DataRetirada` datetime2 | `PK_RetiradaPerfilMUD122`. Só existe se o script opcional rodou; o rollback dele a apaga | MUD-122 (opcional) |

### Listas e permissões

| Objeto | Conteúdo | Script |
|---|---|---|
| Lista `AberturaNovoEngagement` | Sim, Não | MUD-110 |
| Lista `ValidacaoDrmsHub` | Pendente, Aprovado e Reprovado (MUD-102); Aprovado vira Vinculado (MUD-111); fica Aprovado e Reprovado (MUD-120) | MUD-102, MUD-111, MUD-120 |
| Lista `AnalistaResponsavelBck` | 1 opção | MUD-112 |
| Lista `Tags` | 22 opções | MUD-115 |
| Lista `IMO_SGO` | 7 opções; a primeira passa de "one" a "None" (MUD-126, que converte também o valor gravado) | MUD-119, MUD-126 |
| Lista `DccsExistente` | Sim, Não | MUD-123 |
| Lista `StatusAtendimento` | Acrescenta "Pendente Engagement Team" no fim (6 opções) | MUD-130 |
| Tipo de anexo `RSC_CALCULADORA_RISCO` | "Calculadora de risco (aplicável T&T)", aba RISCO, opcional | MUD-127 |
| Menu `/FormularioSolicitacao` | Descrição "Hub - Solicitação" | MUD-117 |
| Usuários e perfis (`Identity.User`, `Identity.UserSystemProfile`) | Incluídos só quando faltam | MUD-116, MUD-118 |

### Correções de atribuição

- As URLs `/FormularioSolicitacaoComentarios/...` vêm da MUD-100, e `/FormularioSolicitacao/Analistas` e `/FormularioSolicitacao/Exportar`
  vêm da MUD-107 (não do 06).
- Os tipos de anexo `IND_*`, `RSC_*` e `ORC_*` vêm das MUD-95, MUD-96 e MUD-97; a MUD-32 cria só os 5 tipos do KYC-BCK.
