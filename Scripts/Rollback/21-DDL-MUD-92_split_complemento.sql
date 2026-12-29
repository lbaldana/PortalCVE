SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 21 (DDL-MUD-92_split_complemento). Pacote único, ordem decrescente.
-- Rollback do 21: restaurar o backup feito antes do pacote. O script só cria o que falta e não guarda o que já existia, então desfazer por comando apagaria também o que veio antes dele. Este arquivo não altera nada.
-- =====================================================================================
SET NOCOUNT ON;
SELECT N'Rollback do 21: restaurar o backup feito antes do pacote. O script só cria o que falta e não guarda o que já existia, então desfazer por comando apagaria também o que veio antes dele. Este arquivo não altera nada.' AS Situacao;
GO
