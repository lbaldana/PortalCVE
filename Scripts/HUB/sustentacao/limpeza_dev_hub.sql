SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Limpeza do DEV antes da homologação. **Altera dados** só com @Confirmar = 1.
   Padrão (@Confirmar = 0): só diagnóstico, nada é gravado.
   Com @Confirmar = 1, numa transação: guarda a cópia do que vai mudar em HUB.LimpezaDevSolicitacoes e HUB.LimpezaDevVinculos,
   aplica e confere. Qualquer erro desfaz tudo.
   O que muda (e nada além disto; nunca DROP, nunca DELETE de solicitação):
     1. Exclusão lógica (ExclusaoLogica = 1) só das solicitações da lista @Testes, e só das que têm criador e título
        (legado sem criador ou sem título não é teste e fica como está).
     2. Vínculos repetidos de perfil com as URLs do formulário (mesmo perfil e mesma permissão): fica o vínculo mais antigo.
     3. Vínculos de perfil das URLs antigas sem uso (lista @UrlsAntigas): a URL fica em Identity.Permission; só sai o vínculo.
   Só relatório: tabela HUB.HUBOpportunities_bkp_20261031, schema Discovery e solicitações ZZTESTE- fora da lista.
   Para desfazer a exclusão lógica: sustentacao/06_restaurar_exclusao_logica.sql (ou a cópia em HUB.LimpezaDevSolicitacoes).
   Compatível com o nível 120 e com o SSMS sem modo SQLCMD.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @Confirmar BIT = 0;   -- <<< 0 = só diagnóstico; 1 = grava (depois de conferir o diagnóstico)

DECLARE @Testes TABLE (Id BIGINT PRIMARY KEY);   -- <<< solicitações de teste confirmadas (inventário de 07/11)
INSERT INTO @Testes (Id) VALUES (489), (1886), (1887), (1888), (1889), (1890), (1891), (1892), (1893), (1894), (1895), (1896), (1897),
    (1898), (1899), (1900), (1901), (1902), (1903), (1904), (1905);

DECLARE @UrlsAntigas TABLE (Url NVARCHAR(450) PRIMARY KEY);   -- <<< URLs antigas sem uso no portal
INSERT INTO @UrlsAntigas (Url) VALUES (N'/FormularioSolicitacao/CreateDraft'), (N'/FormularioSolicitacao/FormularioSolicitacao'),
    (N'/FormularioSolicitacao/GetChoiceOptions'), (N'/FormularioSolicitacao/GetRequestTypes'), (N'/FormularioSolicitacao/GetServiceLine3'),
    (N'/FormularioSolicitacao/Save'), (N'/FormularioSolicitacao/SaveDraft'), (N'/FormularioSolicitacao/SubmitOpportunity');

/* ---------- Diagnóstico ---------- */
IF OBJECT_ID('tempdb..#Sol') IS NOT NULL DROP TABLE #Sol;
SELECT t.Id,
       CASE WHEN o.Id IS NULL THEN N'não existe'
            WHEN o.ExclusaoLogica = 1 THEN N'já excluída'
            WHEN o.CriadoPorEmail IS NULL OR LTRIM(RTRIM(ISNULL(o.TituloOportunidade, N''))) = N'' THEN N'legado (sem criador ou sem título): fica'
            ELSE N'será excluída (lógica)' END AS Acao,
       o.TituloOportunidade, o.CriadoPorEmail, o.StatusSolicitacao, o.ExclusaoLogica, o.ModificadoPorEmail, o.ModifiedDate
INTO #Sol
FROM @Testes t LEFT JOIN [HUB].[HUBOpportunities] o ON o.Id = t.Id;

IF OBJECT_ID('tempdb..#Vin') IS NOT NULL DROP TABLE #Vin;
SELECT sp.Id AS VinculoId, sp.SystemProfileId, sp.PermissionId, p.[Type], p.[Url], CAST(N'vínculo repetido' AS NVARCHAR(50)) AS Motivo
INTO #Vin
FROM [Identity].[SystemProfilePermission] sp
JOIN [Identity].[Permission] p ON p.Id = sp.PermissionId
WHERE p.[Url] LIKE N'/FormularioSolicitacao%'
  AND EXISTS (SELECT 1 FROM [Identity].[SystemProfilePermission] x
              WHERE x.SystemProfileId = sp.SystemProfileId AND x.PermissionId = sp.PermissionId AND x.Id < sp.Id);
INSERT INTO #Vin (VinculoId, SystemProfileId, PermissionId, [Type], [Url], Motivo)
SELECT sp.Id, sp.SystemProfileId, sp.PermissionId, p.[Type], p.[Url], N'URL antiga sem uso'
FROM [Identity].[SystemProfilePermission] sp
JOIN [Identity].[Permission] p ON p.Id = sp.PermissionId
WHERE p.[Type] = N'frontend' AND p.[Url] IN (SELECT Url FROM @UrlsAntigas)
  AND NOT EXISTS (SELECT 1 FROM #Vin v WHERE v.VinculoId = sp.Id);

SELECT N'1. Solicitações da lista' AS Bloco, Id, Acao, TituloOportunidade, CriadoPorEmail, StatusSolicitacao FROM #Sol ORDER BY Id;
SELECT N'2. Vínculos de perfil que saem' AS Bloco, VinculoId, SystemProfileId, PermissionId, [Url], Motivo FROM #Vin ORDER BY [Url], SystemProfileId, VinculoId;
SELECT N'3. Só relatório' AS Bloco, Item, Valor FROM (
    SELECT N'HUB.HUBOpportunities_bkp_20261031 (fica)' AS Item,
           CASE WHEN OBJECT_ID(N'HUB.HUBOpportunities_bkp_20261031') IS NULL THEN N'não existe' ELSE N'existe' END AS Valor
    UNION ALL
    SELECT N'schema Discovery (fica)', CAST((SELECT COUNT(*) FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id WHERE s.name = N'Discovery') AS NVARCHAR(10)) + N' objeto(s)'
    UNION ALL
    SELECT N'solicitações ZZTESTE- não excluídas fora da lista (acrescentar o Id em @Testes para retirar)',
           CAST((SELECT COUNT(*) FROM [HUB].[HUBOpportunities] o WHERE o.ExclusaoLogica = 0 AND o.TituloOportunidade LIKE N'ZZTESTE-%'
                 AND NOT EXISTS (SELECT 1 FROM @Testes t WHERE t.Id = o.Id)) AS NVARCHAR(10))
) r;

IF @Confirmar = 0
BEGIN
    SELECT N'Diagnóstico apenas: nada foi gravado. Confira os blocos 1 e 2 e rode de novo com @Confirmar = 1.' AS Resultado;
    RETURN;
END

/* ---------- Gravação (transação) ---------- */
DECLARE @Agora DATETIME2(3) = SYSUTCDATETIME(), @Quem NVARCHAR(255) = N'limpeza-dev';
BEGIN TRANSACTION;

IF OBJECT_ID(N'HUB.LimpezaDevSolicitacoes', N'U') IS NULL
    CREATE TABLE [HUB].[LimpezaDevSolicitacoes] ([Id] BIGINT NOT NULL, [ExclusaoLogicaAntes] BIT NOT NULL, [ModificadoPorEmailAntes] NVARCHAR(MAX) NULL,
                                                 [ModifiedDateAntes] DATETIME2 NULL, [DataLimpeza] DATETIME2(3) NOT NULL);
IF OBJECT_ID(N'HUB.LimpezaDevVinculos', N'U') IS NULL
    CREATE TABLE [HUB].[LimpezaDevVinculos] ([VinculoId] INT NOT NULL, [SystemProfileId] INT NOT NULL, [PermissionId] INT NOT NULL,
                                             [Url] NVARCHAR(1000) NULL, [Motivo] NVARCHAR(50) NOT NULL, [DataLimpeza] DATETIME2(3) NOT NULL);

INSERT INTO [HUB].[LimpezaDevSolicitacoes] (Id, ExclusaoLogicaAntes, ModificadoPorEmailAntes, ModifiedDateAntes, DataLimpeza)
SELECT Id, ExclusaoLogica, ModificadoPorEmail, ModifiedDate, @Agora FROM #Sol WHERE Acao = N'será excluída (lógica)';
INSERT INTO [HUB].[LimpezaDevVinculos] (VinculoId, SystemProfileId, PermissionId, [Url], Motivo, DataLimpeza)
SELECT VinculoId, SystemProfileId, PermissionId, [Url], Motivo, @Agora FROM #Vin;

UPDATE o SET o.ExclusaoLogica = 1, o.ModificadoPorEmail = @Quem, o.ModifiedDate = @Agora
FROM [HUB].[HUBOpportunities] o JOIN #Sol s ON s.Id = o.Id
WHERE s.Acao = N'será excluída (lógica)';
DECLARE @Solicitacoes INT = @@ROWCOUNT;

DELETE sp FROM [Identity].[SystemProfilePermission] sp JOIN #Vin v ON v.VinculoId = sp.Id;
DECLARE @Vinculos INT = @@ROWCOUNT;

/* conferência antes de confirmar: o que mudou bate com o diagnóstico */
IF @Solicitacoes <> (SELECT COUNT(*) FROM #Sol WHERE Acao = N'será excluída (lógica)') OR @Vinculos <> (SELECT COUNT(*) FROM #Vin)
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR(N'Conferência falhou: quantidade alterada diferente do diagnóstico. Nada foi gravado.', 16, 1);
    RETURN;
END
COMMIT TRANSACTION;

SELECT N'Gravado' AS Resultado, @Solicitacoes AS SolicitacoesExcluidasLogicamente, @Vinculos AS VinculosRetirados,
       N'cópia em HUB.LimpezaDevSolicitacoes e HUB.LimpezaDevVinculos' AS Copia;
SELECT N'Conferência' AS Bloco, s.Id, o.ExclusaoLogica FROM #Sol s JOIN [HUB].[HUBOpportunities] o ON o.Id = s.Id ORDER BY s.Id;

-- ---------- Para devolver vínculos retirados (só se necessário): tirar os dois hífens das 5 linhas abaixo e informar a data ----------
-- DECLARE @DataLimpeza DATETIME2(3) = '2026-11-08T00:00:00.000';   -- <<< DataLimpeza da cópia em HUB.LimpezaDevVinculos
-- INSERT INTO [Identity].[SystemProfilePermission] (SystemProfileId, PermissionId)
-- SELECT DISTINCT v.SystemProfileId, v.PermissionId FROM [HUB].[LimpezaDevVinculos] v
-- WHERE v.DataLimpeza = @DataLimpeza
--   AND NOT EXISTS (SELECT 1 FROM [Identity].[SystemProfilePermission] x WHERE x.SystemProfileId = v.SystemProfileId AND x.PermissionId = v.PermissionId);
