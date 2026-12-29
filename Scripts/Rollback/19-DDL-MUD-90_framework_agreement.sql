SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 19 (DDL-MUD-90_framework_agreement). Pacote único, ordem decrescente.
-- Rollback do 19: restaurar o backup feito antes do pacote. O script só cria o que falta e não guarda o que já existia, então desfazer por comando apagaria também o que veio antes dele. Este arquivo não altera nada.
-- =====================================================================================
SET NOCOUNT ON;
SELECT N'Rollback do 19: restaurar o backup feito antes do pacote. O script só cria o que falta e não guarda o que já existia, então desfazer por comando apagaria também o que veio antes dele. Este arquivo não altera nada.' AS Situacao;
GO
