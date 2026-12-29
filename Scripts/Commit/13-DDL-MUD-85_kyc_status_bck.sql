SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-85: "Status do BCK" na etapa KYC-BCK (HUB.HUBOpportunities)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-85_kyc_status_bck.sql
-- Coluna nova (NULL; o rascunho aceita vazio):
--   StatusBck NVARCHAR(255) NULL - texto da opção da lista StatusBck
-- Lista nova em HUB.ERSOpcoesEscolha: NomeInterno = StatusBck, opções Inicial (1), Hub (2), Gerente (3), Emissão (4),
-- Finalizado (5) e N/A (6). Rótulo da lista (coluna Campo): Status do BCK.
-- Idempotente: só cria o que não existe. Roda no DEV e em qualquer ambiente com o HUB (depois do 01 e do 04).
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
    RAISERROR(N'HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha não existe. Rode o Scripts/HUB/01 primeiro.', 16, 1);
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NOT NULL AND OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
BEGIN
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusBck') IS NULL
        ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusBck] NVARCHAR(255) NULL;

    -- Mesma origem (coluna Lista) das demais listas do HUB; sem nenhuma, N'HUB'.
    DECLARE @Lista NVARCHAR(100) = ISNULL((SELECT TOP 1 Lista FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno = N'TipoRequisicao'), N'HUB');

    INSERT INTO [HUB].[ERSOpcoesEscolha] (Lista, Campo, NomeInterno, ColunaTabela, TipoCampo, Obrigatorio, ValorPadrao, PermitePreenchimento, Ordem, Opcao)
    SELECT @Lista, N'Status do BCK', N'StatusBck', N'StatusBck', N'Picklist', 0, NULL, 0, v.Ordem, v.Opcao
    FROM (VALUES (1, N'Inicial'), (2, N'Hub'), (3, N'Gerente'), (4, N'Emissão'), (5, N'Finalizado'), (6, N'N/A')) v (Ordem, Opcao)
    WHERE NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] n WHERE n.NomeInterno = N'StatusBck' AND n.Opcao = v.Opcao);
    PRINT N'MUD-85: opções novas gravadas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

    COMMIT TRANSACTION;
    PRINT N'MUD-85: coluna e lista StatusBck conferidas.';
END
GO

-- Conferência 1: 1 linha, nvarchar, 255 caracteres, aceita NULL.
SELECT e.Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length / 2 AS Caracteres, c.is_nullable AS AceitaNulo,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN TYPE_NAME(c.user_type_id) = N'nvarchar' AND c.max_length = 510 AND c.is_nullable = 1 THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (N'StatusBck')) e (Coluna)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Coluna;

-- Conferência 2: as 6 opções na ordem (Situacao = ok quando a opção existe uma vez, com a ordem esperada).
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
SELECT e.Ordem AS OrdemEsperada, e.Opcao, MIN(o.Ordem) AS Ordem, COUNT(o.Id) AS Linhas,
       CASE WHEN COUNT(o.Id) = 0 THEN N'FALTA'
            WHEN COUNT(o.Id) = 1 AND MIN(o.Ordem) = e.Ordem THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1, N'Inicial'), (2, N'Hub'), (3, N'Gerente'), (4, N'Emissão'), (5, N'Finalizado'), (6, N'N/A')) e (Ordem, Opcao)
LEFT JOIN [HUB].[ERSOpcoesEscolha] o ON o.NomeInterno = N'StatusBck' AND o.Opcao = e.Opcao
GROUP BY e.Ordem, e.Opcao
ORDER BY e.Ordem;

-- Conferência 3: opções fora das 6 esperadas (deve sair 0).
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
SELECT COUNT(*) AS OpcoesForaDaLista
FROM [HUB].[ERSOpcoesEscolha]
WHERE NomeInterno = N'StatusBck'
  AND Opcao NOT IN (N'Inicial', N'Hub', N'Gerente', N'Emissão', N'Finalizado', N'N/A');
GO
