SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 06: desfazer a exclusão lógica de uma solicitação (ALTERA DADOS)
   Uso:
     1. Informar @Id e rodar com @Confirmar = 0: mostra a solicitação e o que vai mudar, sem gravar nada.
     2. Conferir e rodar de novo com @Confirmar = 1: grava, em transação, e mostra antes e depois.
   A solicitação volta como rascunho visível na lista (só rascunhos podem ser excluídos pela tela).
   @ResponsavelEmail (opcional) fica em ModificadoPorEmail; ModifiedDate recebe a hora atual (UTC).
   Esta alteração é feita direto no banco: registrar o chamado e o motivo.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @Id               BIGINT        = 0;      -- <<< Id da solicitação
DECLARE @Confirmar        BIT           = 0;      -- <<< 0 = só mostra; 1 = grava
DECLARE @ResponsavelEmail NVARCHAR(255) = NULL;   -- <<< opcional: e-mail de quem pediu a restauração

IF NOT EXISTS (SELECT 1 FROM HUB.HUBOpportunities WHERE Id = @Id)
BEGIN
    SELECT N'Solicitação não encontrada. Nada foi alterado.' AS Resultado, @Id AS Id;
    RETURN;
END

SELECT 'antes' AS Momento, Id, TituloOportunidade AS Titulo, StatusSolicitacao, ExclusaoLogica, CriadoPorEmail,
       ModificadoPorEmail, ModifiedDate AS AlteradaEmUtc
FROM HUB.HUBOpportunities WHERE Id = @Id;

IF (SELECT ExclusaoLogica FROM HUB.HUBOpportunities WHERE Id = @Id) = 0
BEGIN
    SELECT N'A solicitação não está excluída. Nada foi alterado.' AS Resultado;
    RETURN;
END

IF @Confirmar <> 1
BEGIN
    SELECT N'Simulação: ExclusaoLogica passaria de 1 para 0. Para gravar, rodar de novo com @Confirmar = 1.' AS Resultado;
    RETURN;
END

BEGIN TRAN;
UPDATE HUB.HUBOpportunities
   SET ExclusaoLogica = 0,
       ModifiedDate = SYSUTCDATETIME(),
       ModificadoPorEmail = ISNULL(@ResponsavelEmail, ModificadoPorEmail)
 WHERE Id = @Id AND ExclusaoLogica = 1;

IF @@ROWCOUNT <> 1
BEGIN
    ROLLBACK;
    SELECT N'Nenhuma linha alterada (a solicitação mudou durante a execução). Nada foi gravado.' AS Resultado;
    RETURN;
END
COMMIT;

SELECT 'depois' AS Momento, Id, TituloOportunidade AS Titulo, StatusSolicitacao, ExclusaoLogica, CriadoPorEmail,
       ModificadoPorEmail, ModifiedDate AS AlteradaEmUtc
FROM HUB.HUBOpportunities WHERE Id = @Id;
SELECT N'Restaurada. O usuário vê a solicitação na lista ao atualizar a página.' AS Resultado;
