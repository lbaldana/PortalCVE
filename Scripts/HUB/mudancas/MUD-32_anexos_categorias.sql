SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-32: tipos de documento da seção "Documentos e Evidências" do BCK
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-32_anexos_categorias.sql
-- Pré-requisito: Scripts/HUB/mudancas/MUD-45_anexos_tabelas.sql (cria HUB.HUBOpportunityAnexoCategoria).
--
-- O que faz:
--   1. Acrescenta à tabela de tipos:
--        Aba          NVARCHAR(30)  NULL - etapa da tela onde o tipo aparece (nesta entrega, só KYC = BCK)
--        Responsavel  NVARCHAR(100) NULL - texto informativo exibido na tabela da tela; não é regra de permissão
--   2. Carrega os 5 tipos do BCK, na ordem da tela, ativos e não obrigatórios.
--      Para retirar um tipo: Ativa = 0 (sem mudar código). Tipos já existentes NÃO são sobrescritos.
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunityAnexoCategoria não existe. Rode o Scripts/HUB/mudancas/MUD-45_anexos_tabelas.sql primeiro. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

-- ---------- 1. Colunas ----------
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunityAnexoCategoria', N'Aba') IS NULL
    ALTER TABLE [HUB].[HUBOpportunityAnexoCategoria] ADD [Aba] NVARCHAR(30) NULL;

IF COL_LENGTH(N'HUB.HUBOpportunityAnexoCategoria', N'Responsavel') IS NULL
    ALTER TABLE [HUB].[HUBOpportunityAnexoCategoria] ADD [Responsavel] NVARCHAR(100) NULL;

COMMIT TRANSACTION;
GO

-- A restrição é criada em lote separado: a coluna precisa existir na compilação.
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunityAnexoCategoria_Aba')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunityAnexoCategoria] ADD CONSTRAINT [CK_HUBOpportunityAnexoCategoria_Aba]
          CHECK ([Aba] IS NULL OR [Aba] IN (N''KYC'', N''INDEPENDENCIA'', N''RISCO'', N''ORCAMENTO''));');
GO

-- ---------- 2. Tipos do BCK ----------
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Tipos TABLE (Codigo NVARCHAR(50), Nome NVARCHAR(200), Responsavel NVARCHAR(100), Ordem INT);
INSERT INTO @Tipos (Codigo, Nome, Responsavel, Ordem) VALUES
    (N'BCK_SRM_APROVADO',    N'SRM Aprovado',    N'Gerente',                10),
    (N'BCK_RESULTADO_DCCS',  N'Resultado DCCS',  N'Time Suporte',           20),
    (N'BCK_ACOES_DCCS',      N'Ações DCCS',      N'Gerente',                30),
    (N'BCK_BCKS',            N'BCKs',            N'Time de Suporte ou API', 40),
    (N'BCK_QSA_EMPRESAS',    N'QSA empresas',    N'Time de Suporte ou API', 50);

INSERT INTO [HUB].[HUBOpportunityAnexoCategoria] ([Codigo], [Nome], [Obrigatoria], [Ordem], [Ativa], [Teste], [Aba], [Responsavel])
SELECT t.Codigo, t.Nome, 0, t.Ordem, 1, 0, N'KYC', t.Responsavel
FROM @Tipos t
WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexoCategoria] x WHERE x.Codigo = t.Codigo);
PRINT N'MUD-32: tipos novos gravados: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- ---------- Conferência ----------
-- 1: os 5 tipos do BCK (Situacao = ok quando nome, responsável, ordem e aba batem).
SELECT e.Codigo, c.Nome, c.Responsavel, c.Aba, c.Obrigatoria, c.Ordem, c.Ativa, c.Teste,
       CASE WHEN c.Id IS NULL THEN N'FALTA'
            WHEN c.Nome = e.Nome AND ISNULL(c.Responsavel, N'') = e.Responsavel AND c.Ordem = e.Ordem AND ISNULL(c.Aba, N'') = N'KYC' THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (N'BCK_SRM_APROVADO', N'SRM Aprovado', N'Gerente', 10),
             (N'BCK_RESULTADO_DCCS', N'Resultado DCCS', N'Time Suporte', 20),
             (N'BCK_ACOES_DCCS', N'Ações DCCS', N'Gerente', 30),
             (N'BCK_BCKS', N'BCKs', N'Time de Suporte ou API', 40),
             (N'BCK_QSA_EMPRESAS', N'QSA empresas', N'Time de Suporte ou API', 50)
     ) e (Codigo, Nome, Responsavel, Ordem)
LEFT JOIN [HUB].[HUBOpportunityAnexoCategoria] c ON c.Codigo = e.Codigo
ORDER BY e.Ordem;

-- 2: tipos de teste ainda presentes (devem ser removidos pelo bloco 6 da MUD-45 antes da homologação).
SELECT COUNT(*) AS TiposDeTeste FROM [HUB].[HUBOpportunityAnexoCategoria] WHERE [Teste] = 1;
GO

PRINT N'MUD-32 concluído.';
GO
SET NOEXEC OFF;
GO
