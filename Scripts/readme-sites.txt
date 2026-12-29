HUB CORPORATIVO - PACOTE DE SITES: FORMULÁRIO DE SOLICITAÇÕES COMPLETO (banco 01 a 57, até os ajustes da validação de 25/11)
Pastas: API (site da API) e APP (portal). Readme cumulativo: vale para DEV, QA/HML e PRODUÇÃO.

ORDEM DE EXECUÇÃO
1. Executar antes os scripts de banco, conforme o readme.txt da pasta Scripts (DEV: só o 57; QA/HML: só o 57, o 56 e o 57 ou do 53 ao 57,
   conforme a grade 3 da conferência; ambiente sem o formulário: 01 a 57). A API desta versão lê colunas criadas por eles (as últimas, as do
   56): sem o 56, a API dá erro ao abrir qualquer solicitação. O 57 só acrescenta uma opção de lista: rodar na mesma janela desta publicação.
2. Fazer backup das pastas atuais dos sites API e APP, com data no nome.
3. API: parar o pool, copiar o conteúdo da pasta API sobre o site, iniciar o pool. Confirmar que a API responde.
4. APP: parar o pool, copiar o conteúdo da pasta APP sobre o site, iniciar o pool. Confirmar que o login abre.
5. A API vem sempre antes do portal.
6. Manter web.config, appsettings e log4net.config do servidor. Este pacote não leva esses arquivos nem .pdb, e nenhuma pasta do site deve
   ser apagada antes da cópia.
7. Só quando o 48 fizer parte desta publicação (ambiente que ainda não tinha o 48): logo depois dos sites, rodar de novo o script
   48-DML-MUD-120_validacao_hub_drms.sql (não muda nada se ninguém gravou a Validação do DRMS entre o script e a publicação).
   Esperado: AindaVinculado 0 e AindaPendente 0.
8. Os usuários saem e entram no portal (o formulário fica no item de topo "Hub - Solicitação", ao lado de Oportunidades; o menu Relatórios
   só aparece para o Administrador).

CONFIGURAÇÃO
Nenhuma chave nova.

LIMITE DE UPLOAD (anexos até 15 MB desde 17/11)
- O upload de um arquivo de 15 MB chega ao servidor como uma requisição de até 16 MB (medido: um .xlsx de 14 MB gera 14.680.270 bytes).
  O portal e a API aceitam requisições de upload de até 16.777.216 bytes.
- Conferir no IIS do portal (APP) e da API: se o web.config do servidor ou o IIS tiver requestFiltering > requestLimits
  maxAllowedContentLength MENOR que 16777216, ajustar para 16777216 (ou mais). Sem essa configuração vale o padrão do IIS (30000000), que basta.
- maxRequestLength (httpRuntime) não se aplica a estes sites. Este pacote não leva web.config: o ajuste, se precisar, é do time de publicação.

TESTE RÁPIDO DEPOIS DA PUBLICAÇÃO
- Item de topo "Hub - Solicitação" (ao lado de Oportunidades) abre a lista de solicitações; Oportunidades sem "Solicitação"; o menu Relatórios
  não aparece para o Executivo nem para a Central.
- Anexar um .xlsx de 14 MB no Proposta draft (aba Risco-DRMS, grupo do PAF) e baixar: o arquivo abre íntegro. Erro 404.13 ou 413: ver LIMITE DE UPLOAD.
- PAF draft aceita só Excel com macros (.xlsm). Aba Risco-DRMS com o anexo "Calculadora de risco (aplicável T&T)".
- IMO/SGO com a opção None. Aba KYC-BCK com o campo "GUP correta (se divergente)" e a confirmação das pessoas envolvidas abaixo da Pesquisa QSA.
- Aba Risco-DRMS com "Case continuance?" abaixo dos status (a Central edita). Ícone "i" ao lado do Tipo de solicitação.
- Engagement filho e Aditivo: Opportunity Type Expand e travado no rascunho.
- Aba Independência: pergunta "DCCS existente?" antes da Descrição da oportunidade. Related Details: Get to Green com Pricing e Orals.
- Nova solicitação: o Tipo de solicitação libera o formulário; salvar rascunho e reabrir.
- Uma solicitação com "Será utilizado um DRMS existente?" = Sim mostra "Validação do HUB" ao lado do Número do DRMS.
- F12: Console sem erro em vermelho e Network sem resposta 500.

ROLLBACK DOS SITES
1. Parar os pools do portal e da API.
2. Restaurar as pastas do backup do passo 2.
3. Se o banco também voltar: pasta Scripts/Rollback, o 57 (DEV e QA/HML; do 57 ao 56 ou ao 53 se os pacotes de 25/11 ou de 24/11 também
   saírem) ou do 57 ao 01 (PRODUÇÃO), conforme o readme.txt de lá.
4. Iniciar o pool da API e depois o do portal.
5. Os usuários saem e entram no portal.
