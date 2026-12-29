SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-55: coleções 1..N dentro da split (HUB.HUBOpportunitySplit)
-- Cross Business Offering, External Subcontractor, Growth Platforms e Asset.
-- Cada coleção é uma lista JSON (array) gravada pela API em uma coluna NVARCHAR(MAX) NULL da split.
-- NULL = coleção vazia. A API grava a lista inteira junto com a split (o salvar substitui as splits).
-- Nível de compatibilidade 120: o script não usa funções JSON do SQL Server.
-- Idempotente: só cria o que não existe. Roda no DEV e em qualquer ambiente com o HUB (depois do 01).
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunitySplit', N'U') IS NULL
    RAISERROR(N'HUB.HUBOpportunitySplit não existe. Rode o Scripts/HUB/01 primeiro.', 16, 1);
GO

IF OBJECT_ID(N'HUB.HUBOpportunitySplit', N'U') IS NOT NULL
BEGIN
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'HUB.HUBOpportunitySplit', N'CrossBusinessOfferingJson') IS NULL
        ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [CrossBusinessOfferingJson] NVARCHAR(MAX) NULL;

    IF COL_LENGTH(N'HUB.HUBOpportunitySplit', N'ExternalSubcontractorJson') IS NULL
        ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [ExternalSubcontractorJson] NVARCHAR(MAX) NULL;

    IF COL_LENGTH(N'HUB.HUBOpportunitySplit', N'GrowthPlatformsJson') IS NULL
        ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [GrowthPlatformsJson] NVARCHAR(MAX) NULL;

    IF COL_LENGTH(N'HUB.HUBOpportunitySplit', N'AssetJson') IS NULL
        ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [AssetJson] NVARCHAR(MAX) NULL;

    -- Proteção simples (sem ISJSON no nível 120): quando preenchida, a coluna guarda uma lista JSON "[...]".
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_CrossBusinessOfferingJson')
        EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_CrossBusinessOfferingJson]
              CHECK ([CrossBusinessOfferingJson] IS NULL OR (LEFT([CrossBusinessOfferingJson], 1) = N''['' AND RIGHT([CrossBusinessOfferingJson], 1) = N'']''));');

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_ExternalSubcontractorJson')
        EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_ExternalSubcontractorJson]
              CHECK ([ExternalSubcontractorJson] IS NULL OR (LEFT([ExternalSubcontractorJson], 1) = N''['' AND RIGHT([ExternalSubcontractorJson], 1) = N'']''));');

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_GrowthPlatformsJson')
        EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_GrowthPlatformsJson]
              CHECK ([GrowthPlatformsJson] IS NULL OR (LEFT([GrowthPlatformsJson], 1) = N''['' AND RIGHT([GrowthPlatformsJson], 1) = N'']''));');

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_AssetJson')
        EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_AssetJson]
              CHECK ([AssetJson] IS NULL OR (LEFT([AssetJson], 1) = N''['' AND RIGHT([AssetJson], 1) = N'']''));');

    COMMIT TRANSACTION;
    PRINT N'MUD-55: colunas de coleções da split conferidas.';
END
GO

-- Conferência: 4 linhas, tipo nvarchar, max_length = -1 (MAX), aceita NULL, com a restrição.
SELECT c.name AS Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length AS Tamanho, c.is_nullable AS AceitaNulo,
       cc.name AS Restricao
FROM sys.columns c
LEFT JOIN sys.check_constraints cc ON cc.parent_object_id = c.object_id AND cc.name = N'CK_HUBOpportunitySplit_' + c.name
WHERE c.object_id = OBJECT_ID(N'HUB.HUBOpportunitySplit')
  AND c.name IN (N'CrossBusinessOfferingJson', N'ExternalSubcontractorJson', N'GrowthPlatformsJson', N'AssetJson')
ORDER BY c.column_id;
GO
