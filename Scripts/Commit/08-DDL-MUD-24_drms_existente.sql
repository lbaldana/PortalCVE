SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-24: pergunta "Será utilizado um DRMS existente?" e "Número do DRMS" (HUB.HUBOpportunities)
-- Colunas novas (NULL; o rascunho aceita vazio):
--   UtilizarDrmsExistente NVARCHAR(255) NULL - texto da opção da lista UtilizarDrmsExistente (Sim / Não)
--   NumeroCaseDrms        NVARCHAR(50)  NULL - número do case, texto livre
-- Lista nova em HUB.ERSOpcoesEscolha: NomeInterno = UtilizarDrmsExistente, opções Sim (1) e Não (2).
-- Rótulo da lista (coluna Campo), do documento das áreas: Será utilizado um DRMS existente?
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

    IF COL_LENGTH(N'HUB.HUBOpportunities', N'UtilizarDrmsExistente') IS NULL
        ALTER TABLE [HUB].[HUBOpportunities] ADD [UtilizarDrmsExistente] NVARCHAR(255) NULL;

    IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroCaseDrms') IS NULL
        ALTER TABLE [HUB].[HUBOpportunities] ADD [NumeroCaseDrms] NVARCHAR(50) NULL;

    -- Mesma origem (coluna Lista) das demais listas do HUB; sem nenhuma, N'HUB'.
    DECLARE @Lista NVARCHAR(100) = ISNULL((SELECT TOP 1 Lista FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno = N'TipoRequisicao'), N'HUB');

    INSERT INTO [HUB].[ERSOpcoesEscolha] (Lista, Campo, NomeInterno, ColunaTabela, TipoCampo, Obrigatorio, ValorPadrao, PermitePreenchimento, Ordem, Opcao)
    SELECT @Lista, N'Será utilizado um DRMS existente?', N'UtilizarDrmsExistente', N'UtilizarDrmsExistente', N'Picklist', 0, NULL, 0, v.Ordem, v.Opcao
    FROM (VALUES (1, N'Sim'), (2, N'Não')) v (Ordem, Opcao)
    WHERE NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] n WHERE n.NomeInterno = N'UtilizarDrmsExistente' AND n.Opcao = v.Opcao);

    COMMIT TRANSACTION;
    PRINT N'MUD-24: colunas e lista UtilizarDrmsExistente conferidas.';
END
GO

-- Conferência 1: 2 linhas, nvarchar, 50 (NumeroCaseDrms) e 255 (UtilizarDrmsExistente) caracteres, aceitam NULL.
SELECT c.name AS Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length / 2 AS Caracteres, c.is_nullable AS AceitaNulo
FROM sys.columns c
WHERE c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name IN (N'UtilizarDrmsExistente', N'NumeroCaseDrms')
ORDER BY c.name;

-- Conferência 2: lista com 2 opções (Sim, Não), sem duplicata.
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
SELECT NomeInterno, COUNT(*) AS Opcoes, COUNT(DISTINCT Opcao) AS Distintas,
       CASE WHEN COUNT(*) = 2 AND COUNT(DISTINCT Opcao) = 2 THEN N'ok' ELSE N'DIVERGE' END AS Situacao
FROM [HUB].[ERSOpcoesEscolha]
WHERE NomeInterno = N'UtilizarDrmsExistente'
GROUP BY NomeInterno;
GO
