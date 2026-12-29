SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-126: IMO/SGO com a opção "None" no lugar de "one" (consolidado de testes da área, 23/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-126_imo_sgo_none.sql
-- Troca o texto da opção na lista IMO_SGO (criada pelo 47, MUD-119) e nas solicitações que gravaram "one". Depois dele, o 47 rodado de novo
-- não recria "one".
-- Altera dados: o IMO/SGO "one" gravado nas solicitações passa a "None" (mesma opção, texto corrigido).
-- Pré-requisitos: Scripts/HUB/01 e o 47.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-126_rollback_imo_sgo_none.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL OR OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.ERSOpcoesEscolha ou HUB.HUBOpportunities. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'None')
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'one';
ELSE
    UPDATE [HUB].[ERSOpcoesEscolha] SET [Opcao] = N'None' WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'one';
PRINT N'MUD-126: opção da lista trocada: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

IF COL_LENGTH(N'HUB.HUBOpportunities', N'ImoSgo') IS NOT NULL
    EXEC (N'UPDATE [HUB].[HUBOpportunities] SET [ImoSgo] = N''None'' WHERE [ImoSgo] = N''one'' COLLATE Latin1_General_CS_AS; PRINT N''MUD-126: solicitações com IMO/SGO "one" convertidas: '' + CAST(@@ROWCOUNT AS NVARCHAR(10));');

COMMIT TRANSACTION;
GO

-- Conferência: 1 linha ok.
SELECT N'IMO_SGO com None e sem one' AS Item,
       CASE WHEN EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'None' COLLATE Latin1_General_CS_AS)
             AND NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'one' COLLATE Latin1_General_CS_AS) THEN N'ok' ELSE N'FALTA' END AS Situacao;
GO

SET NOEXEC OFF;
GO
