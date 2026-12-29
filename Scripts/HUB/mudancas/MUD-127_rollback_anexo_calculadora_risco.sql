SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-127 (rollback): retira o tipo de anexo "Calculadora de risco" quando não há anexo gravado nele.
-- Com anexo gravado, o tipo é mantido e listado (nenhum arquivo é apagado).
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NOT NULL AND OBJECT_ID(N'HUB.HUBOpportunityAnexo', N'U') IS NOT NULL
BEGIN
    BEGIN TRANSACTION;
    DELETE c FROM [HUB].[HUBOpportunityAnexoCategoria] c
    WHERE c.[Codigo] = N'RSC_CALCULADORA_RISCO'
      AND NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexo] a WHERE a.[CategoriaId] = c.[Id]);
    COMMIT TRANSACTION;
    SELECT c.[Codigo], N'mantido: há anexo gravado' AS Situacao FROM [HUB].[HUBOpportunityAnexoCategoria] c WHERE c.[Codigo] = N'RSC_CALCULADORA_RISCO';
END
GO

SET NOEXEC OFF;
GO
