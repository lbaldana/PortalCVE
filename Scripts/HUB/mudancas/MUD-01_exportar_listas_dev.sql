SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - MUD-01: exportação das opções de lista que só existem no DEV. SOMENTE LEITURA: não altera nenhuma tabela.
   Rodar no banco do HUB no DEV com o resultado em grade (Ctrl+D). Em cada resultado, selecionar a coluna inteira,
   copiar e salvar em UTF-8 numa pasta FORA do repositório (as saídas têm textos do DEV; não fazer commit, ver MUD-39):
     resultado 1 (Linha) -> listas_hub.sql    (bloco LISTAS DO HUB do Scripts/HUB/04_listas_HUB.sql)
     resultado 2 (Linha) -> service_lines.sql (bloco SERVICE LINES do Scripts/HUB/05_service_lines.sql)
     resultado 3         -> contagem por lista e por nível de Service Line; guardar como evidência
                            (0 = nada no DEV; PON sem opções; UtilizarDrmsExistente com 0 antes do MUD-24).
   Entregar as três saídas ao TL.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Listas TABLE (NomeInterno NVARCHAR(200) PRIMARY KEY);
INSERT INTO @Listas VALUES (N'CidadedeEmissaodoFaturamento'), (N'DeloitteparaoFaturamento'), (N'HaveraInteracaoEntidadeLocal'), (N'HonorariosContingentes'), (N'InvestorDevelopInnovationEngagement'), (N'NivelSuporte'), (N'OfferClassifiedAsNonTraditionalBM'), (N'Operate'), (N'OperateType'), (N'Oralliance'), (N'OutrasEmpresasEnvolvidas'), (N'OutrasServiceLines'), (N'PDD'), (N'PON'), (N'RiscoCliente'), (N'RiscoTrabalho'), (N'Riscofinal'), (N'ServiceClassifiedAsInnovation'), (N'StrategicGrowthOffering'), (N'TipoDocumento'), (N'TipoEngagement'), (N'TipoRequisicao'), (N'TipoTarget'), (N'UtilizacaoTerceiros'), (N'UtilizarDrmsExistente');

/* 1. Listas do HUB (uma opção por NomeInterno + Opcao) */
;WITH o AS (
    SELECT e.*, ROW_NUMBER() OVER (PARTITION BY e.NomeInterno, e.Opcao ORDER BY e.Id) AS rn
    FROM [HUB].[ERSOpcoesEscolha] e JOIN @Listas l ON l.NomeInterno = e.NomeInterno)
SELECT N'INSERT INTO #Listas VALUES (' + CASE WHEN Lista IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(Lista, N'''', N'''''') + N'''' END + N', ' + CASE WHEN Campo IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(Campo, N'''', N'''''') + N'''' END + N', ' + CASE WHEN NomeInterno IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(NomeInterno, N'''', N'''''') + N'''' END + N', ' + CASE WHEN ColunaTabela IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(ColunaTabela, N'''', N'''''') + N'''' END + N', ' + CASE WHEN TipoCampo IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(TipoCampo, N'''', N'''''') + N'''' END + N', ' + CAST(CAST(Obrigatorio AS INT) AS NVARCHAR(1)) + N', ' + CASE WHEN ValorPadrao IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(ValorPadrao, N'''', N'''''') + N'''' END + N', ' + CAST(CAST(PermitePreenchimento AS INT) AS NVARCHAR(1)) + N', ' + CAST(Ordem AS NVARCHAR(10)) + N', ' + CASE WHEN Opcao IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(Opcao, N'''', N'''''') + N'''' END + N', ' + CASE WHEN OpcaoPai IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(OpcaoPai, N'''', N'''''') + N'''' END + N');' AS Linha
FROM o WHERE rn = 1
ORDER BY NomeInterno, Ordem, Opcao;

/* 2. Service Lines (sem texto vazio; uma linha por texto) */
SELECT Linha FROM (
    SELECT 1 AS Nivel, ServiceLineL3 AS K1, N'' AS K2, N'INSERT INTO #SL3 VALUES (' + CAST(SharePointId AS NVARCHAR(20)) + N', ' + CASE WHEN ServiceLineL3 IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(ServiceLineL3, N'''', N'''''') + N'''' END + N');' AS Linha
    FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY ServiceLineL3 ORDER BY Id) AS rn FROM [HUB].[ServiceLineL3] WHERE ServiceLineL3 IS NOT NULL) x WHERE rn = 1
    UNION ALL
    SELECT 2, ServiceLineL3, ServiceLineL4, N'INSERT INTO #SL4 VALUES (' + CAST(SharePointId AS NVARCHAR(20)) + N', ' + CASE WHEN ServiceLineL3 IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(ServiceLineL3, N'''', N'''''') + N'''' END + N', ' + CASE WHEN ServiceLineL4 IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(ServiceLineL4, N'''', N'''''') + N'''' END + N');'
    FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY ServiceLineL3, ServiceLineL4 ORDER BY Id) AS rn FROM [HUB].[ServiceLineL4]
          WHERE ServiceLineL3 IS NOT NULL AND ServiceLineL4 IS NOT NULL) x WHERE rn = 1
    UNION ALL
    SELECT 3, ServiceLineL4, ServiceLineL5, N'INSERT INTO #SL5 VALUES (' + CAST(SharePointId AS NVARCHAR(20)) + N', ' + CASE WHEN ServiceLineL4 IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(ServiceLineL4, N'''', N'''''') + N'''' END + N', ' + CASE WHEN ServiceLineL5 IS NULL THEN N'NULL' ELSE N'N''' + REPLACE(ServiceLineL5, N'''', N'''''') + N'''' END + N');'
    FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY ServiceLineL4, ServiceLineL5 ORDER BY Id) AS rn FROM [HUB].[ServiceLineL5]
          WHERE ServiceLineL4 IS NOT NULL AND ServiceLineL5 IS NOT NULL) x WHERE rn = 1
) y ORDER BY Nivel, K1, K2;

/* 3. Conferência */
SELECT l.NomeInterno AS Item, COUNT(DISTINCT e.Opcao) AS Quantidade
FROM @Listas l LEFT JOIN [HUB].[ERSOpcoesEscolha] e ON e.NomeInterno = l.NomeInterno GROUP BY l.NomeInterno
UNION ALL SELECT N'ServiceLineL3', COUNT(DISTINCT ServiceLineL3) FROM [HUB].[ServiceLineL3]
UNION ALL SELECT N'ServiceLineL4', COUNT(*) FROM (SELECT DISTINCT ServiceLineL3, ServiceLineL4 FROM [HUB].[ServiceLineL4] WHERE ServiceLineL3 IS NOT NULL AND ServiceLineL4 IS NOT NULL) x
UNION ALL SELECT N'ServiceLineL5', COUNT(*) FROM (SELECT DISTINCT ServiceLineL4, ServiceLineL5 FROM [HUB].[ServiceLineL5] WHERE ServiceLineL4 IS NOT NULL AND ServiceLineL5 IS NOT NULL) x
ORDER BY 1;
