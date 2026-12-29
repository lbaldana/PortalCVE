SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-119 (rollback): retira só as 7 opções incluídas pela MUD-119. Sem opções, o campo IMO/SGO volta a texto livre.
-- O IMO/SGO gravado nas solicitações não muda. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] IN (N'one', N'None', N'GenAI - Inteligência Artificial Generativa', N'GRC - Governance, Risk & Compliance', N'IA - Inteligência Artificial', N'Operate', N'Reforma Tributária', N'Sustainability and Infrastructure');
GO

SET NOEXEC OFF;
GO
