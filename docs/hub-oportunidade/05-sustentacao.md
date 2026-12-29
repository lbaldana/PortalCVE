# Sustentação

Versão: 16/11/2026

[[_TOC_]]

Guia para atender chamados do formulário. As consultas estão em `Scripts/HUB/sustentacao/` (parâmetros no topo de cada uma; todas
somente leitura, exceto o `06` e a `limpeza_dev_hub.sql`). O runbook original, com mais sintomas, continua em
[HUB-Oportunidade/sustentacao.md](../../HUB-Oportunidade/sustentacao.md), seção 8.

## 1. Antes de investigar

Peça ao usuário: número da solicitação, e-mail, perfil com que entrou no portal, o que fez e a mensagem exata. No navegador, F12 >
Network mostra cada chamada da tela (`Listar`, `Obter/<id>`, `SalvarRascunho`, `Submeter`, `Opcoes`...), com o status e a resposta.

| Status | Leitura rápida |
|---|---|
| 400 | Formato ou valor inválido; `errors` diz o campo |
| 401 | Sessão expirada (30 minutos sem uso) ou token inválido: sair e entrar |
| 403 | No portal: URL sem permissão no perfil. Na API: anexo do KYC-BCK por quem não é HUB ou Salvar número (Número da Oportunidade) por quem não é HUB (desde 23/11; o criador informa o número em Número da Oportunidade) |
| 404 | Solicitação não existe, foi excluída ou o usuário não tem acesso |
| 409 | Regra de estado: já submetida, Team Member Read-Only, ou a solicitação foi alterada por outra pessoa (F5 e refazer) |
| 422 | Pendência: obrigatórios ou listas no submit, regra do Finalizado; `errors` lista os campos |
| 502 | O portal não conseguiu falar com a API |

## 2. Problemas comuns

### 2.1 Aba ou sub-step "Não aplicável"

**Sintoma:** a aba aparece cinza com o selo "Não aplicável"; o Executivo não consegue editar; "Salvar e continuar" pula a aba; anexo
recusado com "A aba ... não se aplica a esta solicitação".

**Causa:** a matriz de aplicabilidade (`HUBEtapas.Aplicavel`), pelo tipo de solicitação, pela Abertura de novo engagement ou pelo DRMS
existente com a Validação do HUB vazia ou Aprovado. Os sub-steps 2 a 4 ficam Não aplicável com "A oportunidade já foi criada?" = Sim,
Client retention ou Reavaliação sem novo engagement. Regras completas: [01-visao-funcional.md](01-visao-funcional.md), seção 4.

**Como investigar:**
1. Respostas que decidem a matriz:

   ```sql
   SELECT TipoRequisicao, AberturaNovoEngagement, OportunidadeJaCriada, UtilizarDrmsExistente, ValidacaoDrmsHub, StatusSolicitacao
   FROM HUB.HUBOpportunities WHERE Id = @Id;
   ```

2. `08_etapa_e_status.sql` (`@Id`): situação de cada etapa, com a mesma regra da listagem.

**Solução:** é o comportamento esperado. Para reabrir: corrigir o tipo ou a resposta (no rascunho) ou, com DRMS existente, a Central
marca a Validação do HUB como Reprovado. A Central e o Administrador editam abas Não aplicável. O valor gravado nunca é apagado.

### 2.2 Pendência no step

**Sintoma:** o submit mostra "campos obrigatórios não preenchidos" e marca uma aba ou um sub-step, mas o usuário não acha o campo.

**Como investigar:**
1. F12 > `Submeter`: resposta 422 com `errors`; o `id` é o nome JSON do campo (`splits[0].campo` para split).
2. Campo de lista com "(valor anterior)": o valor gravado não está mais na lista; o rascunho salva, o submit recusa. Escolher uma
   opção da lista.
3. Campo escondido pela condição (por exemplo, valores do Recurring com Recurring = No): a tela não acusa número escondido e inválido,
   e a API apaga o valor ao gravar; se a pendência continuar, F5 e conferir o corpo enviado.
4. Regras entre campos que costumam surpreender: Número do DRMS com DRMS existente = Sim; predecessora com Renew ou Expand; Alliance
   Partner com Alliance Partner Sourced; motivo e comentário com Stage Closed; Competidor com Closed Won ou Closed Lost; Asset e Growth
   Platforms com Yes na split; soma dos Split Amount igual ao total; membro Referred by com a tag GIP; dígito do CPF ou CNPJ.
5. No fluxo reduzido, os sub-steps 2 a 4 não são cobrados.

**Pendência ao finalizar** (só o HUB vê): marcar BCK, DCCS, DRMS ou Engagement como Finalizado cobra os campos e anexos da aba
(422 com a lista). Tabela em [01-visao-funcional.md](01-visao-funcional.md), seção 5.2.

### 2.3 GUP

**Regra:** o GUP é somente leitura e vem do cadastro de clientes (`Client.Client`), pelo cliente achado com o documento da solicitação
(`ClienteCadastro.GupAsync`):
- vale a Descrição do Controlador do cadastro;
- cliente que é a própria controladora e não tem descrição: o GUP é o nome do próprio cliente;
- cliente descartado não conta; documento com mais de um cadastro não escolhe nenhum;
- sem cadastro achado ou cadastro sem GUP: fica o GUP gravado;
- documento trocado: o GUP anterior é descartado;
- cadastro de clientes fora do ar não barra o salvar (aviso no log da API).

**Como investigar:** `SELECT TipoDocumento, Documento, Cliente, ClienteId, GUP FROM HUB.HUBOpportunities WHERE Id = @Id`; no
cadastro de clientes, o registro do mesmo documento (`Client.Client`, colunas `TaxID`, `ControllerDescription`, `IsGlobalController`
e `EntityName`). Para corrigir o GUP, corrigir o cadastro do cliente (o lápis ao lado do GUP, só para a Central desde 25/11, abre a edição do cliente) e
salvar a solicitação de novo.

### 2.4 Usuário não vê a solicitação ou não abre a tela

| Sintoma | Consulta | Causa provável | Solução |
|---|---|---|---|
| Não vê uma solicitação | `02_por_que_usuario_nao_ve.sql` (`@Email`, `@Id`): o veredito considera o criador, o Team Member ativo e os projetos em comum; Central ou Administrador: `14_visao_central_admin.sql` (`@Email`) | Excluída; não é o criador; sem projeto em comum com o criador; não é Team Member ativo; Central ou Administrador que entrou com outro perfil | Explicar a regra; incluir como Team Member; projeto: cadastro em `Opportunity.OpportunitySecurityAccess` (fora do HUB); excluída por engano: `06` |
| Não abre a tela, acesso negado ou menu sumiu | `03_acesso_do_usuario.sql` (`@Email`) | Perfil sem as URLs `/FormularioSolicitacao...`, usuário inativo, sessão antiga | Vincular as URLs ao perfil (scripts de permissão) ou dar o perfil ao usuário; sair e entrar |
| Erro só em comentários, anexos, Analistas ou Exportar | `03_acesso_do_usuario.sql` | Faltam as URLs das MUD-45, MUD-100 ou MUD-107 no perfil | Rodar o script de permissão que falta; sair e entrar |

A Central de Cadastro segue a mesma regra de acesso: não vê todas as solicitações.

### 2.5 Perfil

**Sintoma:** usuário da Central não consegue alterar status, Responsável Hub ou Validação do HUB; o campo aparece cinza; o valor
enviado "volta" ao salvar.

**Causa:** a API só considera HUB quem entrou no portal com o perfil Central de Cadastro (3) ou Administrador (1) **e** tem esse perfil
no cadastro (`HttpPerfilUsuario`). Quem tem os dois perfis e entrou como Executivo é tratado como Executivo; o valor de campo do HUB
enviado por perfil comum é descartado sem erro.

**Como investigar:** `10_perfil_hub_do_usuario.sql` (`@Email`). **Solução:** sair e entrar escolhendo o perfil HUB, ou dar o perfil ao
usuário e pedir novo login.

### 2.6 Carga de usuários

Os scripts 44 (`MUD-116`) e 46 (`MUD-118`) incluem os usuários pedidos que ainda não existem (pelo e-mail, em minúsculas) e os perfis
que faltam. Não alteram nem apagam usuário ou perfil existente. O que incluíram fica em `HUB.CargaUsuarioMUD116` e
`HUB.CargaUsuarioMUD118`.

| Sintoma | Causa | Solução |
|---|---|---|
| Usuário da carga não entra | Não saiu e entrou depois da carga | Novo login |
| Grade do script com `Inativos` maior que 0 | Usuário já existia desativado (a carga não reativa) | Avisar o líder técnico; reativação é decisão fora do HUB |
| Usuário ficou sem um perfil esperado | Perfil não estava na lista da carga | Conferir com `03_acesso_do_usuario.sql`; incluir por script novo aditivo |
| Rollback não retirou um usuário | Usuário com outro vínculo (por exemplo, aceite de política) | Esperado: o rollback mantém e mostra na grade final |
| Pessoa recebeu a Central de Cadastro pela carga do script 44 e não deveria | Lista do time do HUB mudou depois da carga | Script opcional `Scripts/HUB/opcional/OPCIONAL-MUD-122_...`, só com aprovação do líder técnico; retira só a Central e grava em `HUB.RetiradaPerfilMUD122`; tem rollback |

As cargas nunca retiram acesso. Retirada de perfil vai sempre em script opcional, fora do pacote.

### 2.7 Anexos

| Sintoma | Causa | Solução |
|---|---|---|
| "Envie um arquivo PDF, JPG, PNG, Word (.doc, .docx), PowerPoint (.ppt, .pptx) ou Excel (.xls, .xlsx)." | Extensão fora da lista ou conteúdo que não bate com a extensão (arquivo renomeado) | Enviar o arquivo no formato real |
| "Envie a PAF draft em Excel com macros (.xlsm)." | PAF draft em outro formato (desde 23/11 só .xlsm) | Enviar o .xlsm |
| "O arquivo passa de 15 MB" | Limite da API e do portal | Reduzir o arquivo |
| 404.13 ou 413 no upload de arquivo menor que 15 MB | Limite do IIS (`maxAllowedContentLength`) abaixo de 16777216 | Time de publicação ajusta o IIS (readme dos sites) |
| 403 "Somente o HUB envia e remove os anexos do KYC-BCK" | BCK e QSA são só do HUB | Esperado |
| 400 "A aba ... não se aplica" | Aba Não aplicável para quem não é HUB | Ver 2.1 |
| 409 somente leitura | Team Member Read-Only | Esperado |
| Área de anexo não aparece | Solicitação nova ainda não salva, ou tipo com `Ativa = 0` | Salvar o rascunho; conferir `HUB.HUBOpportunityAnexoCategoria` |
| KYC-BCK não aceita Word | A tela do KYC-BCK (`hub-anexos.js`, mantido pelo time) oferece só PDF, JPG e PNG; a API aceita os demais | Limitação conhecida da tela |

Anexos de uma solicitação: `SELECT Id, CategoriaId, NomeArquivoOriginal, TamanhoBytes, Situacao, ExclusaoLogica, CriadoPorEmail,
CreatedDate FROM HUB.HUBOpportunityAnexo WHERE HUBOpportunityId = @Id`. Remover é lógico (`Situacao = 4`); o conteúdo continua no banco.

### 2.8 Etapa atual errada

**Como investigar:** `08_etapa_e_status.sql` (`@Id`) calcula a etapa e a situação de cada etapa com a mesma regra da listagem.
Causas comuns:
- status vazio conta como pendente: a etapa para na primeira aba aplicável com status vazio;
- uma aba só conclui com **todos** os status dela em Finalizado ou N/A (Independência: DESC, SRM e DCCS; Riscos: PMR e DRMS;
  PAF-Engagement: Proposta, PAF e Engagement);
- DRMS existente sem a Validação do HUB: a etapa fica em "Riscos: Aguardando a validação do HUB";
- tipo gravado com maiúsculas diferentes da lista (por exemplo "Client Retention") segue o fluxo completo.

**Solução:** o HUB corrige o status da aba ou a validação. Etapa não se grava: é calculada a cada consulta.

### 2.9 "Esta solicitação foi alterada por outra pessoa"

Depois do submit, a API recusa (409) o salvar de uma tela carregada antes da última gravação de outra pessoa
(`HUBOpportunity.ConferirVersaoLida`). Desde 26/11, também no rascunho quando quem salva é a Central ou o Administrador (devolução ao
Engagement Team: a Central e o Executivo salvam o mesmo rascunho em sequência). Atualizar a página (F5) e refazer a alteração.

### 2.10 Solicitação excluída por engano

`06_restaurar_exclusao_logica.sql`: rodar com `@Confirmar = 0`, conferir e rodar com `@Confirmar = 1` (em transação). Só rascunho é
excluído pela tela. Submetida não volta a rascunho pela aplicação.

## 3. Consultas de sustentação

| Script | Quando usar |
|---|---|
| `01_solicitacao_por_id.sql` | Qualquer chamado sobre uma solicitação: situação, tipo, criador, datas, splits, soma e quem pode ver pelo criador, pelos projetos e como Team Member ativo |
| `02_por_que_usuario_nao_ve.sql` | Usuário não vê uma solicitação (excluída, criador, Team Member ativo, projetos em comum) |
| `03_acesso_do_usuario.sql` | Usuário não abre a tela ou uma função: perfis, URLs que faltam, menu e permissões repetidas |
| `04_listas.sql` | Lista vazia, opção que falta, cascata sem pai |
| `05_saude_do_modulo.sql` | Rotina ou lentidão: contagens por status, rascunhos parados, inconsistências, índices e tamanho das tabelas |
| `06_restaurar_exclusao_logica.sql` | **Altera dados.** Desfazer a exclusão lógica de uma solicitação |
| `07_inventario_ambiente_hub.sql` | Antes e depois de qualquer aplicação de scripts; para saber o que o ambiente tem |
| `08_etapa_e_status.sql` | Etapa atual ou faixa da listagem diferente do esperado |
| `09_id_integracao.sql` | Número da Oportunidade recusado ou repetido; busca pelo ID |
| `10_perfil_hub_do_usuario.sql` | Usuário da Central sem os campos do HUB |
| `11_engagement_filho_aditivo.sql` | Engagement filho ou Aditivo sem Expand, ou com "já foi criada?" = Sim (regra de 25/11) |
| `12_status_pendente_engagement_team.sql` | Opções do Status da solicitação (6, "Pendente Engagement Team" por último), solicitações devolvidas ao Engagement Team e DCCS com o cliente no DESC e "DCCS existente?" = Não, por condição e status do DCCS (regra de 26/11) |
| `13_perfis_e_menu_do_usuario.sql` | Usuário que vê "Administração" na barra com o selo Executivo: perfis da conta, menu e páginas de Administração de cada perfil (a barra mostra o menu do perfil escolhido no login; a página confere a permissão do perfil ativo) |
| `limpeza_dev_hub.sql` | **Altera dados, só DEV.** Exclusão lógica das solicitações de teste listadas; diagnóstico por padrão, grava com `@Confirmar = 1` |
| `tools/diagnostico_completo_hub.sql` | Diagnóstico completo de um usuário (`@Email`): acesso, perfis e URLs |

## 4. Logs

- Os dois sites gravam com log4net, a partir de INFO, na pasta `Logs` do site no IIS: `Logs\api-log-AAAAMMDD.xml` (API) e
  `Logs\mvc-log-AAAAMMDD.xml` (portal). A identidade do pool precisa de permissão de escrita.
- **API:** criação, submissão e exclusão com o Id ("Solicitação HUB {Id} submetida"); todo 400, 401, 403, 404, 409 e 422 com a rota e
  a mensagem (Warning, pelo `DomainExceptionFilter`); anexos enviados e removidos; lista sem opções no ambiente no submit; cadastro de
  clientes indisponível; erro inesperado como "Unhandled exception", com a pilha.
- **Portal:** "Falha ao chamar a API do HUB" com a rota, quando a API não responde (a tela recebe 502).
- Site que não sobe (502.5, 500.30): ligar o `stdoutLogEnabled` no `web.config`, reciclar, ler e desligar
  ([sustentacao.md](../../HUB-Oportunidade/sustentacao.md), seção 7).

## 5. Erros conhecidos e limitações

| Item | Detalhe |
|---|---|
| Anexos do KYC-BCK na tela | Desde 17/11 a tela do KYC-BCK aceita a mesma lista das abas (PDF, imagens, Word, PowerPoint e Excel até 15 MB) |
| Sem histórico de alterações | O rastro é `CriadoPorEmail`, `ModificadoPorEmail`, as datas, a auditoria dos Responsáveis Hub e o log da API |
| Situações 3 a 7 | Reservadas para a integração com o sistema de destino; nenhum código as grava |
| Arquivos no banco | Anexos ficam em `HUB.HUBOpportunityAnexoConteudo`; remover é lógico, então o banco cresce a cada envio |
| Exportação | Até 20.000 linhas por vez |
| Swagger | A API publica o Swagger em todos os ambientes |
| Busca de pessoas | Select2 por CDN, em versão de pré-lançamento, como no restante do portal |
| Sessão | Expira com 30 minutos sem uso; o que não foi salvo se perde |
| Status da solicitação | Informativo: Suspensa, Cancelada, Concluída ou Pendente Engagement Team não travam nem liberam a edição; só a Central e o Administrador mudam o status |
| Lista `PON` | Sem origem definida; vazia |
| Rascunhos antigos | Não expiram; `05_saude_do_modulo.sql` lista os parados |

## 6. Perguntas frequentes

**Por que o Executivo não altera a aba 1 depois do submit?** O submit fecha a aba Dados para Oportunidade para quem não é HUB; a API
ignora o que vier dela. A Central altera, com os mesmos obrigatórios do submit.

**A Central consegue editar uma aba Não aplicável?** Sim. Só quem não é HUB fica em somente leitura.

**Por que o valor que o Executivo digitou num campo do HUB sumiu?** Campos do HUB enviados por outro perfil são descartados e o valor
salvo fica, sem erro. A tela já mostra esses campos desabilitados.

**Por que a solicitação não aparece para a Central?** Desde 05/12 a Central de Cadastro e o Administrador veem todas as solicitações
não excluídas, desde que tenham entrado no portal com esse perfil e o tenham no cadastro. Se a pessoa tem mais de um perfil e entrou como
Executivo, vale a regra da solicitação (criador, projeto em comum, Responsável Hub ou Team Member ativo): sair e entrar escolhendo
Central de Cadastro. Para medir: `14_visao_central_admin.sql` (`@Email`).

**O Team Member Read-Only pode comentar?** Sim. Ele vê e comenta, mas não salva, não submete, não exclui e não mexe em anexos.

**Posso excluir uma submetida?** Não. Só rascunho é excluído, e a exclusão é lógica.

**Por que a etapa não avança depois de Finalizado?** A aba só conclui com todos os status dela em Finalizado ou N/A. Ver 2.8.

**Por que a lista mostra "(valor anterior)"?** O valor gravado saiu da lista atual. O rascunho salva; o submit pede uma opção da lista.

**A permissão nova não funcionou.** As permissões são lidas no login: sair e entrar.

## 7. Divergências conhecidas na documentação antiga

Vale o código e este conjunto de documentos. Pontos em que os documentos antigos estão desatualizados:

| Documento | Divergência |
|---|---|
| `HUB-Oportunidade/sustentacao.md` | A etapa atual não cita a Validação do HUB nem as exceções de Aditivo e Engagement filho (ver as seções 5 e 12 do [01-visao-funcional.md](01-visao-funcional.md)) |
| `HUB-Oportunidade/sustentacao.md` | Lista de URLs e de rotas sem comentários, Analistas, Exportar, anexos e comentários da API (ver a seção 7 do [02-arquitetura.md](02-arquitetura.md)) |
| `Scripts/HUB/CATALOGO-OBJETOS.md` | As seções antigas (até a MUD-108) atribuem ao 06 URLs que vêm da MUD-100 e da MUD-107, e à MUD-32 tipos de anexo que vêm das MUD-95 a MUD-97; a seção "Objetos das mudanças MUD-109 a MUD-122" registra a correção |
