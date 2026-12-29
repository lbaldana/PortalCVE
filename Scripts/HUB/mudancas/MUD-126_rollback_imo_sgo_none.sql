SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-126 (rollback): IMO/SGO volta a ter a opção "one" no lugar de "None", na lista e nas solicitações.
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova.
-- Altera dados: o IMO/SGO "None" gravado volta a "one". Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL OR OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.ERSOpcoesEscolha ou HUB.HUBOpportunities. Nada foi alterado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'one' COLLATE Latin1_General_CS_AS)
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'None' COLLATE Latin1_General_CS_AS;
ELSE
    UPDATE [HUB].[ERSOpcoesEscolha] SET [Opcao] = N'one' WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'None' COLLATE Latin1_General_CS_AS;
PRINT N'MUD-126 (rollback): opção da lista trocada: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ImoSgo') IS NOT NULL
    EXEC (N'UPDATE [HUB].[HUBOpportunities] SET [ImoSgo] = N''one'' WHERE [ImoSgo] = N''None'' COLLATE Latin1_General_CS_AS; PRINT N''MUD-126 (rollback): solicitações com IMO/SGO "None" revertidas: '' + CAST(@@ROWCOUNT AS NVARCHAR(10));');
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
