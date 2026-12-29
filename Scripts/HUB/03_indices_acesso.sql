SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Pacote de banco para ambiente sem o HUB
   03 - Índices em Opportunity.OpportunitySecurityAccess para a lista de solicitações (acesso por projeto).
        Idempotente: cada índice só é criado se a tabela existir e se não houver um equivalente (mesma primeira
        coluna da chave e, quando pedida, a coluna incluída).
   - A tabela costuma ser grande (centenas de milhares de linhas): rodar fora do horário de uso.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'Opportunity.OpportunitySecurityAccess', 'U') IS NULL
    PRINT N'Opportunity.OpportunitySecurityAccess não existe neste banco: nenhum índice criado.';
ELSE
BEGIN
    DECLARE @Indices TABLE (Ordem INT, Nome SYSNAME, Chave SYSNAME, Incluida SYSNAME NULL);
    INSERT INTO @Indices VALUES
        (1, N'IX_OpportunitySecurityAccess_UserEmail_Projeto', N'UserEmail', N'ServiceProjectName'),
        (2, N'IX_OpportunitySecurityAccess_Projeto_UserEmail', N'ServiceProjectName', N'UserEmail'),
        (3, N'IX_OpportunitySecurityAccess_UserName', N'UserName', NULL);

    DECLARE @Ordem INT = 1, @Nome SYSNAME, @Chave SYSNAME, @Incluida SYSNAME, @sql NVARCHAR(MAX);
    WHILE @Ordem <= 3
    BEGIN
        SELECT @Nome = Nome, @Chave = Chave, @Incluida = Incluida FROM @Indices WHERE Ordem = @Ordem;
        IF NOT EXISTS (
            SELECT 1
            FROM sys.indexes i
            JOIN sys.index_columns k ON k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal = 1
            JOIN sys.columns ck ON ck.object_id = k.object_id AND ck.column_id = k.column_id
            WHERE i.object_id = OBJECT_ID(N'Opportunity.OpportunitySecurityAccess') AND ck.name = @Chave
              AND (@Incluida IS NULL OR EXISTS (
                    SELECT 1 FROM sys.index_columns x
                    JOIN sys.columns cx ON cx.object_id = x.object_id AND cx.column_id = x.column_id
                    WHERE x.object_id = i.object_id AND x.index_id = i.index_id AND cx.name = @Incluida)))
        BEGIN
            SET @sql = N'CREATE NONCLUSTERED INDEX ' + QUOTENAME(@Nome) + N' ON [Opportunity].[OpportunitySecurityAccess] (' + QUOTENAME(@Chave) + N')'
                     + ISNULL(N' INCLUDE (' + QUOTENAME(@Incluida) + N')', N'') + N';';
            EXEC sp_executesql @sql;
            PRINT N'Índice criado: ' + @Nome;
        END
        SET @Ordem = @Ordem + 1;
    END
END
GO

/* Conferência: índices da tabela de acesso */
SELECT i.name AS Indice,
       STUFF((SELECT N', ' + c.name FROM sys.index_columns k JOIN sys.columns c ON c.object_id = k.object_id AND c.column_id = k.column_id
              WHERE k.object_id = i.object_id AND k.index_id = i.index_id AND k.is_included_column = 0 ORDER BY k.key_ordinal FOR XML PATH('')), 1, 2, N'') AS Chave,
       STUFF((SELECT N', ' + c.name FROM sys.index_columns k JOIN sys.columns c ON c.object_id = k.object_id AND c.column_id = k.column_id
              WHERE k.object_id = i.object_id AND k.index_id = i.index_id AND k.is_included_column = 1 FOR XML PATH('')), 1, 2, N'') AS Incluidas
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID(N'Opportunity.OpportunitySecurityAccess') AND i.index_id > 0
ORDER BY i.name;
GO
