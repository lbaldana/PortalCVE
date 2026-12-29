SET NOEXEC OFF;
GO
/* =====================================================================================
   MUD-03 (reversão) - Remove a taxonomia de serviços FY27 de HUB.ERSOpcoesEscolha
   - Apaga somente as opções gravadas pela carga: Lista = N'Taxonomia FY27' nos NomeInterno ClientServiceLevel1 a 4
     e LocalClientServiceLevel. Opção de outra origem nesses NomeInterno não é apagada (aparece em "OUTRA ORIGEM").
   - As listas gCRM_* não são tocadas (a carga também não as altera): voltam a ser as únicas listas de
     Client Service Level 1 a 3 assim que o portal estiver na versão anterior à MUD-04.
   - ORDEM: primeiro o portal volta para a versão em que a split usa as listas gCRM_* (CSL1 a CSL3) e texto
     (CSL4 e Local CSL); depois este script. Ao contrário, os selects da split ficam vazios.
   - Não existe tabela de cópia: a carga só grava em NomeInterno sem opção de outra origem, então apagar
     Lista = N'Taxonomia FY27' devolve a tabela ao estado anterior à carga.
   - @ApagarCopiaAntiga = 1 apaga HUB.ERSOpcoesEscolha_bkp_taxonomia, se existir (cópia criada por versão de
     teste anterior da carga; não é usada por esta entrega).
   - Idempotente: a segunda execução não apaga nada. Nível de compatibilidade 120. Rodar com o resultado em grade.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.ERSOpcoesEscolha não existe neste banco.', 16, 1);
    SET NOEXEC ON;
END
GO

DECLARE @ApagarCopiaAntiga BIT = 0;
DECLARE @Lista NVARCHAR(100) = N'Taxonomia FY27';
DECLARE @Nomes TABLE (NomeInterno NVARCHAR(200) PRIMARY KEY);
INSERT INTO @Nomes VALUES (N'ClientServiceLevel1'), (N'ClientServiceLevel2'), (N'ClientServiceLevel3'),
                          (N'ClientServiceLevel4'), (N'LocalClientServiceLevel');

DECLARE @OutrasAntes INT, @AssinaturaOutrasAntes INT;
SELECT @OutrasAntes = COUNT(*), @AssinaturaOutrasAntes = CHECKSUM_AGG(BINARY_CHECKSUM(Id, Lista, Campo, NomeInterno, ColunaTabela, TipoCampo, Ordem, Opcao))
FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno NOT IN (SELECT NomeInterno FROM @Nomes);

SELECT N'ANTES' AS Momento, n.NomeInterno,
       SUM(CASE WHEN o.Lista = @Lista THEN 1 ELSE 0 END) AS DaCarga,
       SUM(CASE WHEN o.Id IS NOT NULL AND ISNULL(o.Lista, N'') <> @Lista THEN 1 ELSE 0 END) AS OutraOrigem
FROM @Nomes n LEFT JOIN [HUB].[ERSOpcoesEscolha] o ON o.NomeInterno = n.NomeInterno
GROUP BY n.NomeInterno ORDER BY n.NomeInterno;

DECLARE @Apagadas TABLE (NomeInterno NVARCHAR(200));
BEGIN TRAN;
DELETE o
OUTPUT deleted.NomeInterno INTO @Apagadas
FROM [HUB].[ERSOpcoesEscolha] o
WHERE o.NomeInterno IN (SELECT NomeInterno FROM @Nomes) AND o.Lista = @Lista;
COMMIT;

SELECT N'APAGADO' AS Momento, NomeInterno, COUNT(*) AS Opcoes FROM @Apagadas GROUP BY NomeInterno ORDER BY NomeInterno;

SELECT N'OUTRA ORIGEM' AS Situacao, o.NomeInterno, o.Lista, o.Opcao
FROM [HUB].[ERSOpcoesEscolha] o
WHERE o.NomeInterno IN (SELECT NomeInterno FROM @Nomes)
ORDER BY o.NomeInterno, o.Opcao;

DECLARE @OutrasDepois INT, @AssinaturaOutrasDepois INT;
SELECT @OutrasDepois = COUNT(*), @AssinaturaOutrasDepois = CHECKSUM_AGG(BINARY_CHECKSUM(Id, Lista, Campo, NomeInterno, ColunaTabela, TipoCampo, Ordem, Opcao))
FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno NOT IN (SELECT NomeInterno FROM @Nomes);

SELECT N'DEPOIS' AS Momento,
       (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno IN (SELECT NomeInterno FROM @Nomes) AND Lista = @Lista) AS DaCargaRestantes,
       (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] WHERE NomeInterno IN (N'gCRM_Client_Service_L1__c', N'gCRM_Function_Level_2__c', N'gCRM_Function_Level_3__c')) AS OpcoesGcrmCsl,
       @OutrasAntes AS OutrasListasAntes, @OutrasDepois AS OutrasListasDepois,
       CASE WHEN @OutrasAntes = @OutrasDepois AND ISNULL(@AssinaturaOutrasAntes, 0) = ISNULL(@AssinaturaOutrasDepois, 0)
            THEN N'ok (outras listas não alteradas)' ELSE N'CONFERIR' END AS Situacao;

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha_bkp_taxonomia', N'U') IS NOT NULL
BEGIN
    IF @ApagarCopiaAntiga = 1
    BEGIN
        DROP TABLE [HUB].[ERSOpcoesEscolha_bkp_taxonomia];
        SELECT N'COPIA ANTIGA' AS Situacao, N'HUB.ERSOpcoesEscolha_bkp_taxonomia apagada' AS Detalhe;
    END
    ELSE
        SELECT N'COPIA ANTIGA' AS Situacao, N'HUB.ERSOpcoesEscolha_bkp_taxonomia existe e não é usada; rodar de novo com @ApagarCopiaAntiga = 1' AS Detalhe;
END
GO
SET NOEXEC OFF;
GO
