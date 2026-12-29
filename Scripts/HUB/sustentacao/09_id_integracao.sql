SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 09: busca pelo ID da integração e IDs repetidos (SOMENTE LEITURA)
   Uso: informar @IdIntegracao (parte do ID; vazio lista só os repetidos) e rodar tudo (F5).
   O ID da integração fica na coluna JupiterOpportunityId. A API recusa um ID já usado em outra solicitação não excluída.
   Resultados: 1. solicitações com o ID informado; 2. IDs repetidos entre solicitações não excluídas (esperado: nenhuma linha).
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @IdIntegracao NVARCHAR(50) = N'';   -- <<< ID da integração (ou parte dele)

/* 1. Busca */
IF LTRIM(RTRIM(@IdIntegracao)) <> N''
    SELECT o.Id, o.JupiterOpportunityId AS IdIntegracao, o.TituloOportunidade AS Titulo, o.StatusSolicitacao, o.ExclusaoLogica,
           o.CriadoPorEmail, o.ModificadoPorEmail, o.ModifiedDate
    FROM [HUB].[HUBOpportunities] o
    WHERE o.JupiterOpportunityId LIKE N'%' + LTRIM(RTRIM(@IdIntegracao)) + N'%'
    ORDER BY o.Id;

/* 2. Repetidos (não excluídas) */
SELECT o.JupiterOpportunityId AS IdIntegracao, COUNT(*) AS Solicitacoes, MIN(o.Id) AS PrimeiroId, MAX(o.Id) AS UltimoId
FROM [HUB].[HUBOpportunities] o
WHERE o.ExclusaoLogica = 0 AND NULLIF(LTRIM(RTRIM(o.JupiterOpportunityId)), N'') IS NOT NULL
GROUP BY o.JupiterOpportunityId
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC, o.JupiterOpportunityId;
