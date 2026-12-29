SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-115 (rollback): retira só as 22 opções incluídas pela MUD-115. Sem opções, o campo Tags volta a texto livre.
-- As Tags gravadas nas solicitações não mudam. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'Tags' AND [Opcao] IN (N'BR-Innovation', N'CFO-Program', N'CIO Program', N'Cross Border', N'D-Influencers', N'Deloitte Private / BMC', N'Dot Hub', N'Expansão comercial', N'GIP', N'IT Forum', N'LAP', N'LBP', N'LCSP', N'Monitor Deloitte 2026', N'Portais de Notícias (Anuncios e Reportagens)', N'Public Bid', N'RFP', N'RFP Embraer', N'Sales Navigator', N'Senior Growth advisor', N'Smart Solution Center BR', N'Tax White Space');
GO

SET NOEXEC OFF;
GO
