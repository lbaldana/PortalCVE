SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 16 (DDL-MUD-87_status_abas). Pacote único, ordem decrescente.
-- Rollback do 16: restaurar o backup feito antes do pacote. O script só cria o que falta e não guarda o que já existia, então desfazer por comando apagaria também o que veio antes dele. Este arquivo não altera nada.
-- =====================================================================================
SET NOCOUNT ON;
SELECT N'Rollback do 16: restaurar o backup feito antes do pacote. O script só cria o que falta e não guarda o que já existia, então desfazer por comando apagaria também o que veio antes dele. Este arquivo não altera nada.' AS Situacao;
GO
