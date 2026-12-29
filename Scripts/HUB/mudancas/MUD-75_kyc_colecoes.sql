SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-75: listas 1..N da etapa KYC (HUB.HUBOpportunities)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-75_kyc_colecoes.sql
--   ClientesAdicionaisJson   NVARCHAR(MAX) NULL - "Clientes adicionais": itens com Razão Social e CNPJ/NIF
--   PesquisasAdicionaisJson  NVARCHAR(MAX) NULL - "Pesquisas adicionais (pessoas físicas não constantes no QSA)":
--                                                 itens com Nome completo e Função
-- Cada coluna guarda uma lista JSON (array) gravada pela API. NULL = lista vazia. Mesmo padrão da MUD-55 (split).
-- Nível de compatibilidade 120: o script não usa funções JSON do SQL Server.
-- Idempotente: só cria o que não existe. Roda no DEV e em qualquer ambiente com o HUB (depois do 01).
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunities não existe. Rode o Scripts/HUB/01 primeiro. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'ClientesAdicionaisJson') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ClientesAdicionaisJson] NVARCHAR(MAX) NULL;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'PesquisasAdicionaisJson') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PesquisasAdicionaisJson] NVARCHAR(MAX) NULL;

COMMIT TRANSACTION;
GO

-- Proteção simples (sem ISJSON no nível 120): quando preenchida, a coluna guarda uma lista JSON "[...]".
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_ClientesAdicionaisJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_ClientesAdicionaisJson]
          CHECK ([ClientesAdicionaisJson] IS NULL OR (LEFT([ClientesAdicionaisJson], 1) = N''['' AND RIGHT([ClientesAdicionaisJson], 1) = N'']''));');

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_PesquisasAdicionaisJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_PesquisasAdicionaisJson]
          CHECK ([PesquisasAdicionaisJson] IS NULL OR (LEFT([PesquisasAdicionaisJson], 1) = N''['' AND RIGHT([PesquisasAdicionaisJson], 1) = N'']''));');
GO

PRINT N'MUD-75: colunas das listas da KYC conferidas.';
GO

-- Conferência: 2 linhas, nvarchar, max_length = -1 (MAX), aceita NULL, com a restrição.
SELECT c.name AS Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length AS Tamanho, c.is_nullable AS AceitaNulo,
       cc.name AS Restricao
FROM sys.columns c
LEFT JOIN sys.check_constraints cc ON cc.parent_object_id = c.object_id AND cc.name = N'CK_HUBOpportunities_' + c.name
WHERE c.object_id = OBJECT_ID(N'HUB.HUBOpportunities')
  AND c.name IN (N'ClientesAdicionaisJson', N'PesquisasAdicionaisJson')
ORDER BY c.column_id;
GO
SET NOEXEC OFF;
GO
