SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-87: status das abas e ID da integração (HUB.HUBOpportunities)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-87_status_abas.sql
-- Colunas novas (NULL; o rascunho aceita vazio), texto da opção da lista de mesmo nome:
--   StatusDesc, StatusSrm, StatusDccs (Independência), StatusPmr, StatusDrms (Riscos),
--   StatusProposta, StatusPaf, StatusEngagement (Orçamento)   NVARCHAR(50) NULL
-- Listas novas em HUB.ERSOpcoesEscolha (NomeInterno = nome da coluna), na ordem do documento de telas.
-- JupiterOpportunityId NVARCHAR(50) NULL: já existe no DEV e no 01; criada aqui só se faltar.
-- StatusBck (MUD-85) não muda: a conferência 3 só confere as 6 opções.
-- Idempotente: só cria o que não existe. Roda no DEV e em qualquer ambiente com o HUB (depois do 01, do 04 e da MUD-85).
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha não existe. Rode o Scripts/HUB/01 primeiro. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

DECLARE @Opcoes TABLE (NomeInterno NVARCHAR(200) NOT NULL, Campo NVARCHAR(200) NOT NULL, Ordem INT NOT NULL, Opcao NVARCHAR(400) NOT NULL);
INSERT INTO @Opcoes (NomeInterno, Campo, Ordem, Opcao) VALUES
    (N'StatusDesc', N'Status DESC', 1, N'Inicial'), (N'StatusDesc', N'Status DESC', 2, N'Hub'), (N'StatusDesc', N'Status DESC', 3, N'Gerente'),
    (N'StatusDesc', N'Status DESC', 4, N'Emissão'), (N'StatusDesc', N'Status DESC', 5, N'Finalizado'), (N'StatusDesc', N'Status DESC', 6, N'N/A'),
    (N'StatusSrm', N'Status SRM', 1, N'Inicial'), (N'StatusSrm', N'Status SRM', 2, N'Hub'), (N'StatusSrm', N'Status SRM', 3, N'Gerente'),
    (N'StatusSrm', N'Status SRM', 4, N'LCSP'), (N'StatusSrm', N'Status SRM', 5, N'Finalizado'), (N'StatusSrm', N'Status SRM', 6, N'N/A'),
    (N'StatusDccs', N'Status DCCS', 1, N'Inicial'), (N'StatusDccs', N'Status DCCS', 2, N'Hub'), (N'StatusDccs', N'Status DCCS', 3, N'Gerente'),
    (N'StatusDccs', N'Status DCCS', 4, N'Emissão'), (N'StatusDccs', N'Status DCCS', 5, N'Rework'), (N'StatusDccs', N'Status DCCS', 6, N'Finalizado'),
    (N'StatusDccs', N'Status DCCS', 7, N'N/A'),
    (N'StatusPmr', N'Status PMR', 1, N'Inicial'), (N'StatusPmr', N'Status PMR', 2, N'Hub'), (N'StatusPmr', N'Status PMR', 3, N'Gerente'),
    (N'StatusPmr', N'Status PMR', 4, N'Emissão'), (N'StatusPmr', N'Status PMR', 5, N'Finalizado'), (N'StatusPmr', N'Status PMR', 6, N'N/A'),
    (N'StatusDrms', N'Status DRMS', 1, N'Inicial'), (N'StatusDrms', N'Status DRMS', 2, N'Hub'), (N'StatusDrms', N'Status DRMS', 3, N'Gerente'),
    (N'StatusDrms', N'Status DRMS', 4, N'Case Ativo'), (N'StatusDrms', N'Status DRMS', 5, N'Erro DRMS'), (N'StatusDrms', N'Status DRMS', 6, N'Draft proposta'),
    (N'StatusDrms', N'Status DRMS', 7, N'Draft PAF'), (N'StatusDrms', N'Status DRMS', 8, N'QRM'), (N'StatusDrms', N'Status DRMS', 9, N'Sócio'),
    (N'StatusDrms', N'Status DRMS', 10, N'Rework'), (N'StatusDrms', N'Status DRMS', 11, N'Finalizado'), (N'StatusDrms', N'Status DRMS', 12, N'N/A'),
    (N'StatusProposta', N'Status Proposta', 1, N'Inicial'), (N'StatusProposta', N'Status Proposta', 2, N'Hub'), (N'StatusProposta', N'Status Proposta', 3, N'Gerente'),
    (N'StatusProposta', N'Status Proposta', 4, N'Finalizado'), (N'StatusProposta', N'Status Proposta', 5, N'N/A'),
    (N'StatusPaf', N'Status PAF', 1, N'Inicial'), (N'StatusPaf', N'Status PAF', 2, N'Hub'), (N'StatusPaf', N'Status PAF', 3, N'Gerente'),
    (N'StatusPaf', N'Status PAF', 4, N'Sócio'), (N'StatusPaf', N'Status PAF', 5, N'Finalizado'), (N'StatusPaf', N'Status PAF', 6, N'N/A'),
    (N'StatusEngagement', N'Status Engagement', 1, N'Inicial'), (N'StatusEngagement', N'Status Engagement', 2, N'Hub'), (N'StatusEngagement', N'Status Engagement', 3, N'Gerente'),
    (N'StatusEngagement', N'Status Engagement', 4, N'Sócio'), (N'StatusEngagement', N'Status Engagement', 5, N'Finalizado'), (N'StatusEngagement', N'Status Engagement', 6, N'N/A');

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'JupiterOpportunityId') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [JupiterOpportunityId] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusDesc') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusDesc] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusSrm') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusSrm] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusDccs') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusDccs] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusPmr') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusPmr] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusDrms') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusDrms] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusProposta') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusProposta] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusPaf') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusPaf] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusEngagement') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusEngagement] NVARCHAR(50) NULL;

-- Mesma origem (coluna Lista) das demais listas do HUB; sem nenhuma, N'HUB'.
DECLARE @Lista NVARCHAR(100) = ISNULL((SELECT TOP 1 Lista FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno = N'TipoRequisicao'), N'HUB');

INSERT INTO [HUB].[ERSOpcoesEscolha] (Lista, Campo, NomeInterno, ColunaTabela, TipoCampo, Obrigatorio, ValorPadrao, PermitePreenchimento, Ordem, Opcao)
SELECT @Lista, v.Campo, v.NomeInterno, v.NomeInterno, N'Picklist', 0, NULL, 0, v.Ordem, v.Opcao
FROM @Opcoes v
WHERE NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] n WHERE n.NomeInterno = v.NomeInterno AND n.Opcao = v.Opcao);
PRINT N'MUD-87: opções novas gravadas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência 1: 9 linhas, nvarchar, 50 caracteres, aceita NULL (Situacao = ok).
SELECT e.Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length / 2 AS Caracteres, c.is_nullable AS AceitaNulo,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN TYPE_NAME(c.user_type_id) = N'nvarchar' AND c.max_length = 100 AND c.is_nullable = 1 THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1, N'JupiterOpportunityId'), (2, N'StatusDesc'), (3, N'StatusSrm'), (4, N'StatusDccs'), (5, N'StatusPmr'),
             (6, N'StatusDrms'), (7, N'StatusProposta'), (8, N'StatusPaf'), (9, N'StatusEngagement')) e (Ordem, Coluna)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Coluna
ORDER BY e.Ordem;

-- Conferência 2: uma linha por lista nova; Situacao = ok quando todas as opções existem uma vez, na ordem, e nada sobra.
DECLARE @Esperado TABLE (NomeInterno NVARCHAR(200) NOT NULL, Ordem INT NOT NULL, Opcao NVARCHAR(400) NOT NULL);
INSERT INTO @Esperado VALUES
    (N'StatusDesc', 1, N'Inicial'), (N'StatusDesc', 2, N'Hub'), (N'StatusDesc', 3, N'Gerente'), (N'StatusDesc', 4, N'Emissão'), (N'StatusDesc', 5, N'Finalizado'), (N'StatusDesc', 6, N'N/A'),
    (N'StatusSrm', 1, N'Inicial'), (N'StatusSrm', 2, N'Hub'), (N'StatusSrm', 3, N'Gerente'), (N'StatusSrm', 4, N'LCSP'), (N'StatusSrm', 5, N'Finalizado'), (N'StatusSrm', 6, N'N/A'),
    (N'StatusDccs', 1, N'Inicial'), (N'StatusDccs', 2, N'Hub'), (N'StatusDccs', 3, N'Gerente'), (N'StatusDccs', 4, N'Emissão'), (N'StatusDccs', 5, N'Rework'), (N'StatusDccs', 6, N'Finalizado'), (N'StatusDccs', 7, N'N/A'),
    (N'StatusPmr', 1, N'Inicial'), (N'StatusPmr', 2, N'Hub'), (N'StatusPmr', 3, N'Gerente'), (N'StatusPmr', 4, N'Emissão'), (N'StatusPmr', 5, N'Finalizado'), (N'StatusPmr', 6, N'N/A'),
    (N'StatusDrms', 1, N'Inicial'), (N'StatusDrms', 2, N'Hub'), (N'StatusDrms', 3, N'Gerente'), (N'StatusDrms', 4, N'Case Ativo'), (N'StatusDrms', 5, N'Erro DRMS'), (N'StatusDrms', 6, N'Draft proposta'),
    (N'StatusDrms', 7, N'Draft PAF'), (N'StatusDrms', 8, N'QRM'), (N'StatusDrms', 9, N'Sócio'), (N'StatusDrms', 10, N'Rework'), (N'StatusDrms', 11, N'Finalizado'), (N'StatusDrms', 12, N'N/A'),
    (N'StatusProposta', 1, N'Inicial'), (N'StatusProposta', 2, N'Hub'), (N'StatusProposta', 3, N'Gerente'), (N'StatusProposta', 4, N'Finalizado'), (N'StatusProposta', 5, N'N/A'),
    (N'StatusPaf', 1, N'Inicial'), (N'StatusPaf', 2, N'Hub'), (N'StatusPaf', 3, N'Gerente'), (N'StatusPaf', 4, N'Sócio'), (N'StatusPaf', 5, N'Finalizado'), (N'StatusPaf', 6, N'N/A'),
    (N'StatusEngagement', 1, N'Inicial'), (N'StatusEngagement', 2, N'Hub'), (N'StatusEngagement', 3, N'Gerente'), (N'StatusEngagement', 4, N'Sócio'), (N'StatusEngagement', 5, N'Finalizado'), (N'StatusEngagement', 6, N'N/A'),
    (N'StatusBck', 1, N'Inicial'), (N'StatusBck', 2, N'Hub'), (N'StatusBck', 3, N'Gerente'), (N'StatusBck', 4, N'Emissão'), (N'StatusBck', 5, N'Finalizado'), (N'StatusBck', 6, N'N/A');

SELECT e.NomeInterno,
       COUNT(*) AS OpcoesEsperadas,
       SUM(CASE WHEN x.Linhas = 1 AND x.Ordem = e.Ordem THEN 1 ELSE 0 END) AS OpcoesOk,
       (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] o WHERE o.NomeInterno = e.NomeInterno
          AND NOT EXISTS (SELECT 1 FROM @Esperado s WHERE s.NomeInterno = o.NomeInterno AND s.Opcao = o.Opcao)) AS OpcoesSobrando,
       CASE WHEN SUM(CASE WHEN x.Linhas = 1 AND x.Ordem = e.Ordem THEN 1 ELSE 0 END) = COUNT(*)
             AND NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] o WHERE o.NomeInterno = e.NomeInterno
                               AND NOT EXISTS (SELECT 1 FROM @Esperado s WHERE s.NomeInterno = o.NomeInterno AND s.Opcao = o.Opcao))
            THEN N'ok' ELSE N'DIVERGE' END AS Situacao
FROM @Esperado e
OUTER APPLY (SELECT COUNT(*) AS Linhas, MIN(o.Ordem) AS Ordem FROM [HUB].[ERSOpcoesEscolha] o
             WHERE o.NomeInterno = e.NomeInterno AND o.Opcao = e.Opcao) x
GROUP BY e.NomeInterno
ORDER BY MIN(CASE e.NomeInterno WHEN N'StatusBck' THEN 0 WHEN N'StatusDesc' THEN 1 WHEN N'StatusSrm' THEN 2 WHEN N'StatusDccs' THEN 3
                               WHEN N'StatusPmr' THEN 4 WHEN N'StatusDrms' THEN 5 WHEN N'StatusProposta' THEN 6 WHEN N'StatusPaf' THEN 7 ELSE 8 END);

-- Conferência 3: ID da integração repetido entre solicitações não excluídas (só leitura; deve sair 0 linhas).
-- A API recusa ID repetido daqui em diante; linhas aqui são dados antigos para o TL decidir.
SELECT JupiterOpportunityId, COUNT(*) AS Solicitacoes, MIN(Id) AS PrimeiroId, MAX(Id) AS UltimoId
FROM [HUB].[HUBOpportunities]
WHERE ExclusaoLogica = 0 AND JupiterOpportunityId IS NOT NULL AND LTRIM(RTRIM(JupiterOpportunityId)) <> N''
GROUP BY JupiterOpportunityId
HAVING COUNT(*) > 1;
GO

SET NOEXEC OFF;
GO
