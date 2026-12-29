SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-130: Status da solicitação "Pendente Engagement Team" (a Central devolve a solicitação ao Executivo)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-130_status_pendente_engagement_team.sql
-- Pré-requisitos: Scripts/HUB/01 e MUD-105 (lista StatusAtendimento).
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-130_rollback_status_pendente_engagement_team.sql.
-- Altera dados: não. Só acrescenta a opção no fim da lista (as demais ficam como estão). Rodar na mesma janela da liberação da API.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
   OR NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'StatusAtendimento')
BEGIN
    RAISERROR(N'Falta a lista StatusAtendimento (MUD-105). Rode antes os scripts anteriores do pacote. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

-- Mesmos dados de uma opção existente da lista; ordem depois da última
INSERT INTO [HUB].[ERSOpcoesEscolha] ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
SELECT TOP 1 m.[Lista], m.[Campo], m.[NomeInterno], m.[ColunaTabela], m.[TipoCampo], m.[Obrigatorio], m.[ValorPadrao], m.[PermitePreenchimento],
    (SELECT ISNULL(MAX(x.[Ordem]), 0) + 1 FROM [HUB].[ERSOpcoesEscolha] x WHERE x.[NomeInterno] = N'StatusAtendimento'), N'Pendente Engagement Team', NULL
FROM [HUB].[ERSOpcoesEscolha] m
WHERE m.[NomeInterno] = N'StatusAtendimento'
  AND NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] e WHERE e.[NomeInterno] = N'StatusAtendimento' AND e.[Opcao] = N'Pendente Engagement Team')
ORDER BY m.[Ordem], m.[Id];
PRINT N'MUD-130: opção incluída: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: a opção nova uma vez, depois das 5 do MUD-105.
SELECT [Ordem], [Opcao] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'StatusAtendimento' ORDER BY [Ordem], [Id];
SELECT CASE WHEN (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'StatusAtendimento' AND [Opcao] = N'Pendente Engagement Team') = 1
    THEN N'ok' ELSE N'FALTA' END AS PendenteEngagementTeam;
GO

SET NOEXEC OFF;
GO
