SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 05: saúde do módulo (SOMENTE LEITURA)
   Uso: ajustar @DiasRascunho se quiser e rodar tudo (F5). Resultados:
     1. Solicitações por status (com e sem exclusão lógica).
     2. Rascunhos parados há mais de @DiasRascunho dias (os 50 mais antigos).
     3. Inconsistências: splits sem solicitação, solicitações sem criador, status fora de 1 a 7. Vazio = ok.
     4. Índices esperados da lista de solicitações (FALTA = rodar 01 e 03 do pacote).
     5. Tamanho das tabelas do HUB e da tabela de acesso.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @DiasRascunho INT = 60;   -- <<< idade mínima (dias sem alteração) para listar um rascunho como parado

/* 1. Por status */
SELECT StatusSolicitacao,
       CASE StatusSolicitacao WHEN 1 THEN 'Rascunho' WHEN 2 THEN 'Submetida' WHEN 3 THEN N'Em validação'
            WHEN 4 THEN N'Criada na integração' WHEN 5 THEN N'Concluída' WHEN 6 THEN 'Cancelada' WHEN 7 THEN 'Rejeitada'
            ELSE 'Desconhecido' END AS Status,
       SUM(CASE WHEN ExclusaoLogica = 0 THEN 1 ELSE 0 END) AS Ativas,
       SUM(CASE WHEN ExclusaoLogica = 1 THEN 1 ELSE 0 END) AS Excluidas,
       MAX(ISNULL(ModifiedDate, CreatedDate)) AS UltimaAlteracaoUtc
FROM HUB.HUBOpportunities
GROUP BY StatusSolicitacao
ORDER BY StatusSolicitacao;

/* 2. Rascunhos parados */
SELECT TOP 50 Id, TituloOportunidade AS Titulo, CriadoPorEmail, CreatedDate AS CriadoEmUtc, ModifiedDate AS AlteradoEmUtc,
       DATEDIFF(DAY, ISNULL(ModifiedDate, CreatedDate), SYSUTCDATETIME()) AS DiasParado
FROM HUB.HUBOpportunities
WHERE StatusSolicitacao = 1 AND ExclusaoLogica = 0
  AND ISNULL(ModifiedDate, CreatedDate) < DATEADD(DAY, -@DiasRascunho, SYSUTCDATETIME())
ORDER BY ISNULL(ModifiedDate, CreatedDate);

/* 3. Inconsistências */
SELECT N'split sem solicitação' AS Problema, CAST(s.Id AS NVARCHAR(30)) AS Registro, CAST(s.HUBOpportunityId AS NVARCHAR(30)) AS Detalhe
FROM HUB.HUBOpportunitySplit s
WHERE NOT EXISTS (SELECT 1 FROM HUB.HUBOpportunities o WHERE o.Id = s.HUBOpportunityId)
UNION ALL
SELECT N'solicitação sem criador (ninguém vê na tela)', CAST(Id AS NVARCHAR(30)), ISNULL(TituloOportunidade, N'')
FROM HUB.HUBOpportunities WHERE CriadoPorEmail IS NULL OR LTRIM(RTRIM(CriadoPorEmail)) = N''
UNION ALL
SELECT 'status fora de 1 a 7', CAST(Id AS NVARCHAR(30)), CAST(StatusSolicitacao AS NVARCHAR(30))
FROM HUB.HUBOpportunities WHERE StatusSolicitacao NOT BETWEEN 1 AND 7
UNION ALL
SELECT N'submetida sem data de submissão', CAST(Id AS NVARCHAR(30)), ISNULL(TituloOportunidade, N'')
FROM HUB.HUBOpportunities WHERE StatusSolicitacao = 2 AND DataSubmissao IS NULL;

/* 4. Índices esperados */
SELECT e.Tabela, e.Chave, ISNULL(e.Incluida, '') AS Incluida,
       CASE WHEN OBJECT_ID(e.Tabela) IS NULL THEN N'tabela não existe'
            WHEN EXISTS (
            SELECT 1 FROM sys.indexes i
            JOIN sys.index_columns k ON k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal = 1
            JOIN sys.columns ck ON ck.object_id = k.object_id AND ck.column_id = k.column_id
            WHERE i.object_id = OBJECT_ID(e.Tabela) AND ck.name = e.Chave
              AND (e.Incluida IS NULL OR EXISTS (SELECT 1 FROM sys.index_columns x JOIN sys.columns cx ON cx.object_id = x.object_id AND cx.column_id = x.column_id
                                                 WHERE x.object_id = i.object_id AND x.index_id = i.index_id AND cx.name = e.Incluida)))
            THEN 'ok' ELSE 'FALTA' END AS Situacao
FROM (VALUES ('Opportunity.OpportunitySecurityAccess', 'UserEmail', 'ServiceProjectName'),
             ('Opportunity.OpportunitySecurityAccess', 'ServiceProjectName', 'UserEmail'),
             ('Opportunity.OpportunitySecurityAccess', 'UserName', NULL),
             ('HUB.HUBOpportunities', 'CriadoPorEmail', NULL),
             ('HUB.HUBOpportunities', 'ExclusaoLogica', NULL),
             ('HUB.HUBOpportunitySplit', 'HUBOpportunityId', NULL),
             ('HUB.ERSOpcoesEscolha', 'NomeInterno', NULL)) e (Tabela, Chave, Incluida);

/* 5. Tamanho das tabelas */
SELECT OBJECT_SCHEMA_NAME(p.object_id) + '.' + OBJECT_NAME(p.object_id) AS Tabela,
       SUM(CASE WHEN p.index_id IN (0, 1) THEN p.row_count ELSE 0 END) AS Linhas,
       SUM(p.reserved_page_count) * 8 / 1024 AS ReservadoMB
FROM sys.dm_db_partition_stats p
WHERE p.object_id IN (OBJECT_ID('HUB.HUBOpportunities'), OBJECT_ID('HUB.HUBOpportunitySplit'), OBJECT_ID('HUB.ERSOpcoesEscolha'),
                      OBJECT_ID('HUB.ServiceLineL3'), OBJECT_ID('HUB.ServiceLineL4'), OBJECT_ID('HUB.ServiceLineL5'),
                      OBJECT_ID('Opportunity.OpportunitySecurityAccess'))
GROUP BY p.object_id
ORDER BY Tabela;
