SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-86: conferência de nulidade das colunas do KYC-BCK e das colunas que saem da tela (HUB.HUBOpportunities)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-86_conferir_nulidade.sql
-- SOMENTE LEITURA: não altera estrutura nem dados.
--
-- Para cada coluna: se existe, tipo, se aceita NULL e quantas solicitações têm valor preenchido
-- (texto em branco não conta como preenchido).
--   - KYC-BCK: StatusBck (MUD-85), ClientesAdicionaisJson e PesquisasAdicionaisJson (MUD-75) e as 4 colunas reaproveitadas
--     (SolicitacaoBCK, AnalistaResponsavel, DataInicio, DataFim).
--   - 07/11: ID da integração, status das abas (MUD-87), auditoria dos responsáveis do HUB (MUD-88), Basic Information (MUD-89) e Framework (MUD-90).
--   - Saem da tela e do contrato: Business, os campos de Dados Gerais e do KYC antigo, TipoTarget e NivelSuporte.
--     As colunas continuam no banco; a tela deixa de gravar nelas.
-- Situacao: ok (aceita NULL), NÃO ACEITA NULO (avisar o TL antes de publicar) ou FALTA (coluna não existe; para
-- StatusBck rode a MUD-85, para as colunas Json rode a MUD-75 e para as de 07/11 a MUD-87 a MUD-90).
-- Nível de compatibilidade 120: sem STRING_AGG e sem funções JSON.
-- =====================================================================================
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunities não existe. Rode o Scripts/HUB/01 primeiro.', 16, 1);
    SET NOEXEC ON;
END
GO

DECLARE @Colunas TABLE (Ordem INT IDENTITY(1,1) PRIMARY KEY, Grupo NVARCHAR(50) NOT NULL, Coluna SYSNAME NOT NULL,
                        Existe BIT NULL, Tipo SYSNAME NULL, AceitaNulo BIT NULL, Preenchidas INT NULL);

INSERT INTO @Colunas (Grupo, Coluna) VALUES
    (N'KYC-BCK (novo)', N'StatusBck'),
    (N'KYC-BCK (novo)', N'ClientesAdicionaisJson'),
    (N'KYC-BCK (novo)', N'PesquisasAdicionaisJson'),
    (N'KYC-BCK (reaproveitado)', N'SolicitacaoBCK'),
    (N'KYC-BCK (reaproveitado)', N'AnalistaResponsavel'),
    (N'KYC-BCK (reaproveitado)', N'DataInicio'),
    (N'KYC-BCK (reaproveitado)', N'DataFim'),
    (N'07/11 (MUD-87)', N'JupiterOpportunityId'),
    (N'07/11 (MUD-87)', N'StatusDesc'),
    (N'07/11 (MUD-87)', N'StatusSrm'),
    (N'07/11 (MUD-87)', N'StatusDccs'),
    (N'07/11 (MUD-87)', N'StatusPmr'),
    (N'07/11 (MUD-87)', N'StatusDrms'),
    (N'07/11 (MUD-87)', N'StatusProposta'),
    (N'07/11 (MUD-87)', N'StatusPaf'),
    (N'07/11 (MUD-87)', N'StatusEngagement'),
    (N'07/11 (MUD-88)', N'ResponsavelCelulaAlteradoPor'),
    (N'07/11 (MUD-88)', N'ResponsavelCelulaAlteradoEm'),
    (N'07/11 (MUD-88)', N'ResponsavelCSCAlteradoPor'),
    (N'07/11 (MUD-88)', N'ResponsavelCSCAlteradoEm'),
    (N'07/11 (MUD-89)', N'MotivoEncerramento'),
    (N'07/11 (MUD-89)', N'ComentarioEncerramento'),
    (N'07/11 (MUD-89)', N'BillingArrangementJson'),
    (N'07/11 (MUD-89, coluna antiga lida como reserva)', N'BillingArrangement'),
    (N'07/11 (MUD-90)', N'ExpectedFrameworkAmount'),
    (N'07/11 (MUD-90)', N'FrameworkStartDate'),
    (N'07/11 (MUD-90)', N'FrameworkEndDate'),
    (N'07/11 (MUD-90)', N'FrameworkParentOpportunity'),
    (N'Solicitação', N'Business'),
    (N'Cliente', N'OutrasEmpresasEnvolvidas'),
    (N'Cliente', N'DescricaoOportunidadeIngles'),
    (N'Cliente', N'TipoEngagement'),
    (N'Cliente', N'NumeroApjnet'),
    (N'Cliente', N'ExpectedHours'),
    (N'Cliente', N'EngagementOrigem'),
    (N'Cliente', N'OportunidadePredecessora'),
    (N'Serviço e faturamento', N'HaveraInteracaoEntidadeLocal'),
    (N'Serviço e faturamento', N'ServiceLineL3'),
    (N'Serviço e faturamento', N'ServiceLineL4'),
    (N'Serviço e faturamento', N'LocalClientServiceLevel'),
    (N'Serviço e faturamento', N'DeloitteparaoFaturamento'),
    (N'Serviço e faturamento', N'CidadedeEmissaodoFaturamento'),
    (N'Serviço e faturamento', N'OutrasServiceLines'),
    (N'Serviço e faturamento', N'ServiceLinesAdicionais'),
    (N'Inovação e Operate', N'ServiceClassifiedAsInnovation'),
    (N'Inovação e Operate', N'OfferClassifiedAsNonTraditionalBM'),
    (N'Inovação e Operate', N'InvestorDevelopInnovationEngagement'),
    (N'Inovação e Operate', N'Oralliance'),
    (N'Inovação e Operate', N'StrategicGrowthOffering'),
    (N'Inovação e Operate', N'Operate'),
    (N'Inovação e Operate', N'PercentualOperate'),
    (N'Inovação e Operate', N'OperateType'),
    (N'Risco e despesas', N'HonorariosContingentes'),
    (N'Risco e despesas', N'PDD'),
    (N'Risco e despesas', N'UtilizacaoTerceiros'),
    (N'Risco e despesas', N'RiscoCliente'),
    (N'Risco e despesas', N'RiscoTrabalho'),
    (N'Risco e despesas', N'Riscofinal'),
    (N'Risco e despesas', N'DespesasTransferenciaHonorarios'),
    (N'Risco e despesas', N'DespesasFaturamento'),
    (N'Risco e despesas', N'AreaDetalhamentoDespesas'),
    (N'Pessoas', N'Socio'),
    (N'Pessoas', N'Diretor'),
    (N'Pessoas', N'PON'),
    (N'Contato', N'PessoaNoCliente'),
    (N'Contato', N'EmailContato'),
    (N'Contato', N'TelefoneContato'),
    (N'Contato', N'PosicaoEmpresa'),
    (N'Contato', N'FinalidadedoContato'),
    (N'KYC antigo', N'DataEnvioDraft'),
    (N'KYC antigo', N'DataEnvioFinal'),
    (N'KYC antigo', N'DataAceite'),
    (N'KYC antigo', N'LinkdoCLM'),
    (N'KYC antigo', N'NumEnvioPAF'),
    (N'KYC antigo', N'GerenteOptouSolicitar'),
    (N'Já fora da tela', N'TipoTarget'),
    (N'Já fora da tela', N'NivelSuporte');

UPDATE l
SET l.Existe = CASE WHEN c.column_id IS NULL THEN 0 ELSE 1 END,
    l.Tipo = TYPE_NAME(c.user_type_id),
    l.AceitaNulo = c.is_nullable
FROM @Colunas l
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = l.Coluna;

-- Contagem coluna a coluna (só as que existem).
DECLARE @i INT = 1, @Total INT = (SELECT COUNT(*) FROM @Colunas), @Coluna SYSNAME, @Tipo SYSNAME, @Sql NVARCHAR(MAX), @Qtd INT;
WHILE @i <= @Total
BEGIN
    SELECT @Coluna = Coluna, @Tipo = Tipo FROM @Colunas WHERE Ordem = @i AND Existe = 1;
    IF @@ROWCOUNT = 1
    BEGIN
        SET @Sql = N'SELECT @Qtd = COUNT(*) FROM [HUB].[HUBOpportunities] WHERE ' + QUOTENAME(@Coluna) + N' IS NOT NULL'
                 + CASE WHEN @Tipo IN (N'nvarchar', N'varchar', N'nchar', N'char')
                        THEN N' AND LTRIM(RTRIM(' + QUOTENAME(@Coluna) + N')) <> N''''' ELSE N'' END + N';';
        EXEC sys.sp_executesql @Sql, N'@Qtd INT OUTPUT', @Qtd = @Qtd OUTPUT;
        UPDATE @Colunas SET Preenchidas = @Qtd WHERE Ordem = @i;
    END
    SET @i = @i + 1;
END

-- Resultado 1: total de solicitações na tabela.
SELECT COUNT(*) AS SolicitacoesNaTabela FROM [HUB].[HUBOpportunities];

-- Resultado 2: uma linha por coluna.
SELECT Ordem, Grupo, Coluna, Tipo, AceitaNulo, Preenchidas,
       CASE WHEN Existe = 0 THEN N'FALTA'
            WHEN AceitaNulo = 1 THEN N'ok'
            ELSE N'NÃO ACEITA NULO' END AS Situacao
FROM @Colunas
ORDER BY Ordem;

-- Resultado 3: resumo (o esperado é NaoAceitaNulo = 0; Falta = 0 depois da MUD-85, da MUD-75 e da MUD-87 a MUD-90).
SELECT COUNT(*) AS Colunas,
       SUM(CASE WHEN Existe = 0 THEN 1 ELSE 0 END) AS Falta,
       SUM(CASE WHEN Existe = 1 AND AceitaNulo = 0 THEN 1 ELSE 0 END) AS NaoAceitaNulo,
       SUM(CASE WHEN Existe = 1 AND Preenchidas > 0 THEN 1 ELSE 0 END) AS ColunasComValor
FROM @Colunas;
GO

SET NOEXEC OFF;
GO
