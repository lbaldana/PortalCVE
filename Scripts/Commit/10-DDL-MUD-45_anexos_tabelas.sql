SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-45: estrutura mínima de anexos da solicitação (sem integração externa)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-45_anexos_tabelas.sql
-- Roda em ambiente que já tem o HUB (Scripts/HUB/01 aplicado). Idempotente: só cria o que não existe.
-- Nível de compatibilidade 120.
--
-- O que cria:
--   1. HUB.HUBOpportunityAnexoCategoria  categorias de anexo (nome, obrigatoriedade, ordem) por configuração.
--                                        A carga dos 5 tipos do BCK vem do MUD-32 (o bloco 5 só cria dados de teste em DEV).
--   2. HUB.HUBOpportunityAnexo           metadados dos arquivos vinculados à solicitação (N por solicitação).
--                                        O conteúdo do arquivo NÃO fica no banco.
--   3. Índices da listagem por solicitação e das pendências.
--   4. Permissões "frontend" das URLs novas do portal (/FormularioSolicitacaoAnexos/...), vinculadas aos
--      mesmos perfis que já abrem /FormularioSolicitacao/Obter/{id}. Os usuários precisam sair e entrar de novo.
--   5. (opcional, só DEV) duas categorias de TESTE com código neutro, desligado por padrão (@CarregarTeste = 0).
--   6. (opcional, só DEV) remoção dos dados de teste, desligada por padrão (@RemoverTeste = 0).
--
-- Situacao do anexo:
--   1 = EnvioPendente    registro reservado antes de guardar o arquivo; armazenamento ainda não confirmou
--   2 = Disponivel       armazenamento confirmou (IdArquivoExterno e/ou UrlArquivo preenchidos)
--   3 = RemocaoPendente  reservado para a integração real (apagar no armazenamento sem confirmação); não usado agora
--   4 = Removido         vínculo removido pela tela (exclusão lógica)
-- Provedor: quem guardou o arquivo. Nesta fase só 'Provisorio' (DEV: grava só metadados de teste, descarta o conteúdo).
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

-- Tabela de anexo criada por uma versão anterior, sem as colunas desta mudança: parar e avisar
IF OBJECT_ID(N'HUB.HUBOpportunityAnexo', N'U') IS NOT NULL
   AND (COL_LENGTH(N'HUB.HUBOpportunityAnexo', N'CategoriaId') IS NULL OR COL_LENGTH(N'HUB.HUBOpportunityAnexo', N'Provedor') IS NULL)
BEGIN
    RAISERROR(N'HUB.HUBOpportunityAnexo já existe numa versão diferente (sem CategoriaId/Provedor). Fale com o TL antes de seguir. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

-- ---------- 1. Categorias ----------
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunityAnexoCategoria]
    (
        [Id]           INT IDENTITY(1,1) NOT NULL,
        [Codigo]       NVARCHAR(50)  NOT NULL,
        [Nome]         NVARCHAR(200) NOT NULL,
        [Obrigatoria]  BIT NOT NULL CONSTRAINT [DF_HUBOpportunityAnexoCategoria_Obrigatoria] DEFAULT (0),
        [Ordem]        INT NOT NULL CONSTRAINT [DF_HUBOpportunityAnexoCategoria_Ordem] DEFAULT (0),
        [Ativa]        BIT NOT NULL CONSTRAINT [DF_HUBOpportunityAnexoCategoria_Ativa] DEFAULT (1),
        [Teste]        BIT NOT NULL CONSTRAINT [DF_HUBOpportunityAnexoCategoria_Teste] DEFAULT (0),
        [CreatedDate]  DATETIME2(3) NOT NULL CONSTRAINT [DF_HUBOpportunityAnexoCategoria_CreatedDate] DEFAULT (SYSUTCDATETIME()),
        [ModifiedDate] DATETIME2(3) NULL,
        CONSTRAINT [PK_HUBOpportunityAnexoCategoria] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [UQ_HUBOpportunityAnexoCategoria_Codigo] UNIQUE ([Codigo])
    );
    PRINT N'Criada HUB.HUBOpportunityAnexoCategoria.';
END

COMMIT TRANSACTION;
GO

-- ---------- 2. Anexos ----------
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'HUB.HUBOpportunityAnexo', N'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunityAnexo]
    (
        [Id]                  BIGINT IDENTITY(1,1) NOT NULL,
        [HUBOpportunityId]    BIGINT NOT NULL,
        [CategoriaId]         INT NULL,
        [Situacao]            TINYINT NOT NULL CONSTRAINT [DF_HUBOpportunityAnexo_Situacao] DEFAULT (1),
        [Provedor]            NVARCHAR(30)   NOT NULL,
        [NomeArquivoOriginal] NVARCHAR(255)  NOT NULL,
        [ContentType]         NVARCHAR(255)  NULL,
        [TamanhoBytes]        BIGINT NULL,
        [HashSha256]          VARBINARY(32)  NULL,
        [IdArquivoExterno]    NVARCHAR(400)  NULL,
        [UrlArquivo]          NVARCHAR(2000) NULL,
        [MensagemErro]        NVARCHAR(1000) NULL,
        [CriadoPorEmail]      NVARCHAR(255)  NOT NULL,
        [ModificadoPorEmail]  NVARCHAR(255)  NULL,
        [ExclusaoLogica]      BIT NOT NULL CONSTRAINT [DF_HUBOpportunityAnexo_ExclusaoLogica] DEFAULT (0),
        [CreatedDate]         DATETIME2(3) NOT NULL CONSTRAINT [DF_HUBOpportunityAnexo_CreatedDate] DEFAULT (SYSUTCDATETIME()),
        [ModifiedDate]        DATETIME2(3) NULL,
        CONSTRAINT [PK_HUBOpportunityAnexo] PRIMARY KEY CLUSTERED ([Id]),
        -- Sem ON DELETE CASCADE (diferente da Split): a solicitação só tem exclusão lógica, e a referência
        -- de um arquivo guardado fora do banco não pode sumir junto com uma exclusão física.
        CONSTRAINT [FK_HUBOpportunityAnexo_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId])
            REFERENCES [HUB].[HUBOpportunities] ([Id]),
        CONSTRAINT [FK_HUBOpportunityAnexo_Categoria] FOREIGN KEY ([CategoriaId])
            REFERENCES [HUB].[HUBOpportunityAnexoCategoria] ([Id]),
        CONSTRAINT [CK_HUBOpportunityAnexo_Situacao] CHECK ([Situacao] BETWEEN 1 AND 4),
        CONSTRAINT [CK_HUBOpportunityAnexo_Provedor] CHECK (LEN([Provedor]) > 0),
        CONSTRAINT [CK_HUBOpportunityAnexo_TamanhoBytes] CHECK ([TamanhoBytes] IS NULL OR [TamanhoBytes] >= 0),
        CONSTRAINT [CK_HUBOpportunityAnexo_Disponivel] CHECK ([Situacao] <> 2 OR [IdArquivoExterno] IS NOT NULL OR [UrlArquivo] IS NOT NULL),
        CONSTRAINT [CK_HUBOpportunityAnexo_Removido] CHECK ([Situacao] <> 4 OR [ExclusaoLogica] = 1)
    );
    PRINT N'Criada HUB.HUBOpportunityAnexo.';
END

COMMIT TRANSACTION;
GO

-- ---------- 3. Índices ----------
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunityAnexo_Opportunity' AND object_id = OBJECT_ID(N'HUB.HUBOpportunityAnexo'))
    CREATE NONCLUSTERED INDEX [IX_HUBOpportunityAnexo_Opportunity]
        ON [HUB].[HUBOpportunityAnexo] ([HUBOpportunityId], [ExclusaoLogica])
        INCLUDE ([Situacao], [CategoriaId], [NomeArquivoOriginal], [TamanhoBytes], [Provedor], [CriadoPorEmail], [CreatedDate]);

-- Pendências (envio ou remoção sem confirmação do armazenamento), para a reconciliação da integração real
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunityAnexo_Pendentes' AND object_id = OBJECT_ID(N'HUB.HUBOpportunityAnexo'))
    CREATE NONCLUSTERED INDEX [IX_HUBOpportunityAnexo_Pendentes]
        ON [HUB].[HUBOpportunityAnexo] ([Situacao], [CreatedDate])
        WHERE [Situacao] IN (1, 3);

-- Um arquivo do armazenamento só pode estar vinculado a um registro
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_HUBOpportunityAnexo_IdArquivoExterno' AND object_id = OBJECT_ID(N'HUB.HUBOpportunityAnexo'))
    CREATE UNIQUE NONCLUSTERED INDEX [UX_HUBOpportunityAnexo_IdArquivoExterno]
        ON [HUB].[HUBOpportunityAnexo] ([IdArquivoExterno])
        WHERE [IdArquivoExterno] IS NOT NULL;

COMMIT TRANSACTION;
GO

-- ---------- 4. Permissões das URLs novas do portal ----------
-- Vincula aos perfis que já têm /FormularioSolicitacao/Obter/{id} (Scripts/HUB/06). Sem a tabela de permissões, só avisa.
IF OBJECT_ID(N'Identity.Permission', N'U') IS NULL OR OBJECT_ID(N'Identity.SystemProfilePermission', N'U') IS NULL
    PRINT N'Identity.Permission não encontrada: permissões das URLs de anexo NÃO gravadas.';
ELSE
BEGIN
    DECLARE @Urls TABLE (Url NVARCHAR(450) PRIMARY KEY, Descricao NVARCHAR(200));
    INSERT INTO @Urls (Url, Descricao) VALUES
        (N'/FormularioSolicitacaoAnexos/Configuracao',    N'HUB - Anexos: configuração (JSON)'),
        (N'/FormularioSolicitacaoAnexos/Listar/{id}',     N'HUB - Anexos: listar (JSON)'),
        (N'/FormularioSolicitacaoAnexos/Enviar/{id}',     N'HUB - Anexos: enviar (JSON)'),
        (N'/FormularioSolicitacaoAnexos/Baixar/{id}',     N'HUB - Anexos: baixar'),
        (N'/FormularioSolicitacaoAnexos/Remover/{id}',    N'HUB - Anexos: remover vínculo (JSON)');

    DECLARE @Perfis TABLE (SystemProfileId INT PRIMARY KEY);
    INSERT INTO @Perfis (SystemProfileId)
    SELECT DISTINCT sp.SystemProfileId
    FROM [Identity].[SystemProfilePermission] sp
    JOIN [Identity].[Permission] p ON p.Id = sp.PermissionId
    WHERE p.[Type] = N'frontend' AND p.[Url] = N'/FormularioSolicitacao/Obter/{id}';

    IF NOT EXISTS (SELECT 1 FROM @Perfis)
        PRINT N'Nenhum perfil com /FormularioSolicitacao/Obter/{id}: rode o Scripts/HUB/06 antes. Permissões de anexo NÃO gravadas.';
    ELSE
    BEGIN
        SET XACT_ABORT ON;
        BEGIN TRANSACTION;

        INSERT INTO [Identity].[Permission] ([Type], [Key], [Url], [Description])
        SELECT N'frontend', N'Page', u.Url, u.Descricao
        FROM @Urls u
        WHERE NOT EXISTS (SELECT 1 FROM [Identity].[Permission] p WHERE p.[Type] = N'frontend' AND p.[Url] = u.Url);
        PRINT N'Permissões novas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        INSERT INTO [Identity].[SystemProfilePermission] ([SystemProfileId], [PermissionId])
        SELECT pf.SystemProfileId, p.Id
        FROM [Identity].[Permission] p
        CROSS JOIN @Perfis pf
        WHERE p.[Type] = N'frontend' AND p.[Url] IN (SELECT Url FROM @Urls)
          AND NOT EXISTS (SELECT 1 FROM [Identity].[SystemProfilePermission] sp
                          WHERE sp.SystemProfileId = pf.SystemProfileId AND sp.PermissionId = p.Id);
        PRINT N'Vínculos novos com perfis: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        COMMIT TRANSACTION;
    END
END
GO

-- ---------- 5. Carga das categorias ----------
-- Os 5 tipos do BCK (Obrigatoria = 0) são carregados pelo MUD-32_anexos_categorias.sql,
-- que roda depois deste script. Este bloco só cria categorias de teste em DEV.
-- Sem o MUD-32 a tabela fica vazia fora do DEV, e a seção de anexos mostra "nenhuma categoria configurada".
--
-- Só DEV, para teste da tela e da API: mude @CarregarTeste para 1. Cria 2 categorias neutras marcadas como teste
-- (Teste = 1), uma delas obrigatória, para exercitar a regra de obrigatoriedade (que NÃO bloqueia a submissão).
DECLARE @CarregarTeste BIT = 0;

IF @CarregarTeste = 1
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    INSERT INTO [HUB].[HUBOpportunityAnexoCategoria] ([Codigo], [Nome], [Obrigatoria], [Ordem], [Ativa], [Teste])
    SELECT v.Codigo, v.Nome, v.Obrigatoria, v.Ordem, 1, 1
    FROM (VALUES (N'TESTE_01', N'[TESTE] Categoria 1 - remover antes da homologação', CAST(0 AS BIT), 1),
                 (N'TESTE_02', N'[TESTE] Categoria 2 (obrigatória) - remover antes da homologação', CAST(1 AS BIT), 2)) v (Codigo, Nome, Obrigatoria, Ordem)
    WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexoCategoria] c WHERE c.Codigo = v.Codigo);
    PRINT N'Categorias de teste gravadas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

    COMMIT TRANSACTION;
END
GO

-- ---------- 6. Remoção dos dados de teste (só DEV) ----------
-- Mude @RemoverTeste para 1. Apaga fisicamente os anexos do armazenamento provisório (só metadados de teste,
-- não há arquivo guardado) e as categorias com Teste = 1 que não tenham mais anexos.
DECLARE @RemoverTeste BIT = 0;

IF @RemoverTeste = 1
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    DELETE FROM [HUB].[HUBOpportunityAnexo] WHERE [Provedor] = N'Provisorio';
    PRINT N'Anexos de teste (provisório) apagados: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

    DELETE c FROM [HUB].[HUBOpportunityAnexoCategoria] c
    WHERE c.[Teste] = 1
      AND NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexo] a WHERE a.CategoriaId = c.Id);
    PRINT N'Categorias de teste apagadas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

    COMMIT TRANSACTION;
END
GO

-- ---------- Conferência ----------
SELECT t.name AS Tabela, c.column_id, c.name AS Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length, c.is_nullable
FROM sys.columns c JOIN sys.tables t ON t.object_id = c.object_id
WHERE c.object_id IN (OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria'), OBJECT_ID(N'HUB.HUBOpportunityAnexo'))
ORDER BY t.name, c.column_id;

SELECT OBJECT_NAME(i.object_id) AS Tabela, i.name AS Indice, i.type_desc, i.is_unique, i.has_filter, i.filter_definition
FROM sys.indexes i
WHERE i.object_id IN (OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria'), OBJECT_ID(N'HUB.HUBOpportunityAnexo')) AND i.name IS NOT NULL
ORDER BY Tabela, Indice;

SELECT [Id], [Codigo], [Nome], [Obrigatoria], [Ordem], [Ativa], [Teste] FROM [HUB].[HUBOpportunityAnexoCategoria] ORDER BY [Ordem], [Id];

IF OBJECT_ID(N'Identity.Permission', N'U') IS NOT NULL
    SELECT p.[Url], COUNT(sp.SystemProfileId) AS Perfis
    FROM [Identity].[Permission] p
    LEFT JOIN [Identity].[SystemProfilePermission] sp ON sp.PermissionId = p.Id
    WHERE p.[Type] = N'frontend' AND p.[Url] LIKE N'/FormularioSolicitacaoAnexos/%'
    GROUP BY p.[Url] ORDER BY p.[Url];
GO

PRINT N'MUD-45 concluído. Se as permissões foram gravadas, os usuários precisam sair e entrar no portal.';
GO
SET NOEXEC OFF;
GO
