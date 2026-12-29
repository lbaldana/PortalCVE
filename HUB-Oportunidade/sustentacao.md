# HUB Oportunidade - guia de sustentação

Para quem vai atender chamados e manter a tela de solicitações de oportunidade sem ter participado do projeto. Consultas prontas
em `Scripts/HUB/sustentacao/` (somente leitura, exceto o `06` e a `limpeza_dev_hub.sql`). Publicação e configuração por ambiente: `publicacao-iis.md`.
Decisões funcionais e pendências de negócio: `README.md` desta pasta.

**Referência atual:** a documentação completa e atualizada do módulo está em `docs/hub-oportunidade/` (visão funcional, arquitetura,
banco, publicação, sustentação, histórico e testes). Este guia continua valendo para os procedimentos; onde os dois divergirem, vale
`docs/hub-oportunidade/` e o código.

## 1. Arquitetura em uma página

```
Navegador  ──GET/POST (JSON)──►  Portal MVC  ──HTTP + token do usuário──►  API  ──EF Core──►  SQL Server
tela /FormularioSolicitacao      FormularioSolicitacaoController           HUBOpportunityController     schema HUB
hub-form.js / hub-lista.js       (só repassa o JSON)                       HUBListasControllers         + Opportunity.OpportunitySecurityAccess
                                 CustomAuthorizeFilter (permissões)         handlers -> entidade         + Identity.* (permissões do portal)
```

- **Autenticação:** o usuário entra no portal pelo Azure AD. O portal pede um token da API em nome dele (seção `DownstreamApi`) e
  a API valida o token (seção `AzureAd`). O e-mail do usuário vem do token (`email`, `preferred_username` ou `upn`), nunca do corpo
  da requisição: é ele que vira `CriadoPorEmail` e que decide o que o usuário vê.
- **Por que só GET e POST:** o IIS com o módulo WebDAV bloqueia PUT e DELETE (erro 405). Por isso a tela e o portal usam só GET
  (leitura) e POST (gravação). A API aceita POST também em `update` e `delete`.
- **Debug x Release:** em Debug a API aceita chamadas sem login e um cabeçalho de teste com o e-mail do usuário. Servidor sempre em
  Release.

### Projetos e pastas do HUB

| Camada | Onde | O que faz |
|---|---|---|
| Tela | `DataEntry.Presentation.MVC/Views/FormularioSolicitacao/` (`Index` = lista, `Formulario` = nova/edição/detalhes), `wwwroot/js/hub/`, `wwwroot/css/hub/` | Monta o JSON a partir dos atributos `data-campo` de cada campo e chama o portal |
| Portal | `DataEntry.Presentation.MVC/Controllers/FormularioSolicitacaoController.cs` | Só repassa o JSON para a API com o token do usuário. Salvar sem `id` vira `create/draft`; com `id`, `update` |
| Permissões | `DataEntry.Presentation.MVC/Filters/CustomAuthorizeFilter.cs` | Bloqueia URL sem permissão (seção 4) |
| API | `DataEntry.Presentation.API/Controllers/HUB/` | Recebe e devolve; erros saem pelo `Common/DomainExceptionFilter.cs` |
| Casos de uso | `DataEntry.HUB/Features/Opportunity/` (criar, alterar, submeter, excluir, obter, listar), `Features/Listas/` | Orquestram: buscam, chamam a entidade, gravam |
| Formato | `OpportunityFieldsValidator.cs`, `OpportunitySplitFieldsValidator.cs` | Tamanho, e-mail, faixas (0 a 100, maior ou igual a 0). Falha = 400 |
| Regras | `DataEntry.Opportunity/Domain/Entities/HUB/HUBOpportunity.cs` e `HUBOpportunityRules.cs` | Quem pode alterar/excluir/submeter e os obrigatórios do submit. Falha = 409 ou 422 |
| Acesso e banco | `DataEntry.Infrastructure/Repositories/HUB/HUBOpportunityRepository.cs`, `Persistence/Configurations/HUB/` | Regra de quem vê o quê (seção 3) e mapeamento das tabelas |
| Banco | `Scripts/HUB/` | Pacote de criação, consultas de sustentação e diagnóstico |

## 2. Modelo de dados

| Tabela | Chave | Conteúdo |
|---|---|---|
| `HUB.HUBOpportunities` | `Id` (bigint, identidade) | A solicitação. Colunas de negócio aceitam nulo (rascunho incompleto). Controle: `StatusSolicitacao`, `ExclusaoLogica`, `CriadoPorEmail`, `ModificadoPorEmail`, `CreatedDate`, `ModifiedDate`, `DataSubmissao` (datas em UTC) |
| `HUB.HUBOpportunitySplit` | `Id`; `HUBOpportunityId` -> `HUBOpportunities.Id` (exclusão em cascata) | As splits (1..N), com `Ordem` = posição na tela |
| `HUB.ERSOpcoesEscolha` | `Id`; uma opção por `NomeInterno` + `Opcao` | Opções de todas as listas suspensas |
| `HUB.ServiceLineL3`, `L4`, `L5` | `Id` | Service Lines (Dados Gerais): L4 se liga ao L3 pelo texto; L5 ao L4 |
| `HUB.fn_GetOpportunitiesByUserAccess` | função | Regra de acesso por projeto (seção 3), usada para conferência |
| `Opportunity.OpportunitySecurityAccess` | de outro módulo | Usuários (e-mail e nome) por projeto (`ServiceProjectName`). O HUB só lê |
| `Identity.Permission`, `SystemProfilePermission`, `UserSystemProfile`, `User` | do portal | Permissões de URL e menu por perfil |
| `HUB.HUBOpportunityAnexo`, `HUB.HUBOpportunityAnexoCategoria` | `Id` | Anexos (metadados; `Situacao` 2 disponível, 4 removido, com `ExclusaoLogica`) e tipos de anexo; só os tipos ativos aparecem (BCK e QSA) |
| `HUB.HUBOpportunityAnexoConteudo` | `AnexoId` -> `HUBOpportunityAnexo.Id` (exclusão em cascata) | Conteúdo do arquivo (`VARBINARY(MAX)`), armazenamento provisório no banco (`MUD-93`) |

Todas as colunas, restrições, índices e cargas, com o script que cria cada uma: `Scripts/HUB/CATALOGO-OBJETOS.md`.

**Status (`StatusSolicitacao`):**

| Valor | Nome | Quem grava | Na tela |
|---|---|---|---|
| 1 | Rascunho | Tela (criar e salvar) | Editável e excluível |
| 2 | Submetida | Tela (submeter); grava `DataSubmissao` | Somente leitura |
| 3 | Em validação | Reservado para a integração com o sistema de destino | Somente leitura |
| 4 | Criada na integração | Reservado | Somente leitura |
| 5 | Concluída | Reservado | Somente leitura |
| 6 | Cancelada | Reservado | Somente leitura |
| 7 | Rejeitada | Reservado | Somente leitura |

Hoje nenhum código do HUB grava os status 3 a 7.

**Exclusão lógica:** excluir pela tela só vale para rascunho e grava `ExclusaoLogica = 1`. A solicitação some da lista e de
qualquer consulta (a API responde 404); nada é apagado. Para desfazer: `Scripts/HUB/sustentacao/06_restaurar_exclusao_logica.sql`.

**Splits substituídas a cada gravação:** salvar apaga as splits da solicitação e grava de novo as que vieram na tela. Os `Id` das
splits mudam a cada salvar; o que identifica a split é a `Ordem`.

**Listas (`ERSOpcoesEscolha`):** cada lista tem um `NomeInterno` (coluna "Lista (NomeInterno)" do dicionário). A tela grava na
coluna da solicitação o **texto** da opção (`Opcao`), não o `Id`. Listas em cascata usam `OpcaoPai` (texto da opção escolhida no
campo de cima):

| Campo (filho) | NomeInterno do filho | Depende de | NomeInterno do pai |
|---|---|---|---|
| Client Service Level 2 a 4 e Local Client Service Level (split) | `ClientServiceLevel2`, `3`, `4`, `LocalClientServiceLevel` | nível anterior | `ClientServiceLevel1` a `4` (taxonomia FY27, `MUD-03`) |
| Engagement Sector | `gCRM_Engagement_Sector__c` | Engagement Industry | `gCRM_Engagement_Industry__c` |

As opções são carregadas pelo `Scripts/HUB/04_listas_HUB.sql` (taxonomia FY27 pela `MUD-03`); Service Lines pelo `05_service_lines.sql`.
A coluna `Lista` guarda a origem da opção (dado, não aparece na tela).

## 3. Regras de negócio

**Quem vê o quê:** a Central de Cadastro e o Administrador (perfil escolhido no login e presente no cadastro) veem todas as solicitações
não excluídas; para medir o que um usuário deixava de ver: `sustentacao/14_visao_central_admin.sql`. Os demais perfis veem as solicitações
não excluídas que criaram, as criadas por pessoas dos mesmos projetos, aquelas de que são Responsável Hub e aquelas em que são
Team Member ativo (Read/Write edita como quem tem acesso; Read-Only só visualiza). "Mesmo
projeto" = o criador aparece, por e-mail, em `Opportunity.OpportunitySecurityAccess` num projeto em que o usuário aparece por e-mail
ou por nome. É a mesma regra da `HUB.fn_GetOpportunitiesByUserAccess`; a API aplica direto na consulta, em
`HUBOpportunityRepository` (lê os e-mails visíveis uma vez por requisição). Vale para lista, contadores, abrir, alterar, excluir e
submeter: fora da regra, a API responde 404. Para explicar um caso: `sustentacao/02_por_que_usuario_nao_ve.sql`.
O bloco 16 do `Scripts/HUB/tools/diagnostico_completo_hub.sql` confere se a regra da API e a função dão o mesmo resultado. Isso vale
para a regra da solicitação: a função não recebe o perfil, então para Central de Cadastro e Administrador (visão total) a API mostra mais.

**Só rascunho:** excluir e submeter exigem status 1 e não excluída (`PodeEditar` na resposta da API). Fora disso: 409.

**Depois do submit:** o Submeter fecha só a aba Dados para Oportunidade. Submetida e não excluída (`PodeEditarAbas`) continua editável em KYC-BCK, Independência, Riscos e Orçamento: campos, listas do KYC, anexos e status (status só pelo perfil HUB). A regra está no servidor (`HUBOpportunity.Alterar`): só os campos de `HUBCamposPosSubmit.cs`, gerado da coluna Aba do dicionário, são gravados; o que vier da aba Dados (inclusive splits e Basic Information) é ignorado, sem erro. Os Responsáveis Hub Riscos e Hub Finance estão na aba Dados, mas seguem a regra dos status: depois do submit, só o perfil HUB altera, com auditoria de quem e quando. Os status das quatro abas aparecem para todos e só o HUB edita. Na tela, o lápis da lista abre a edição com a aba Dados somente leitura; Detalhes é sempre somente leitura.

**Independência:** a marcação "Nenhuma das condições acima se aplica" é excludente (a API recusa junto com outra). Com outra condição marcada, o DCCS é obrigatório: a API só cobra o Número DCCS quando o HUB muda o status DCCS para Finalizado (422 no campo), para não travar o salvar nem o submit. 

**Riscos:** Risco Final é calculado pela API (o maior entre o do cliente e o do trabalho). Acima de Normal, o PMR é obrigatório: a API só cobra o anexo do tipo PMR quando o HUB muda o status PMR para Finalizado (422 no campo), para não travar o salvar nem o submit.

**Orçamento:** Número do engagement criado só o HUB grava (`HUBCamposRestritos`); para os demais perfis a API mantém o valor salvo, sem erro.

Anexos das abas: `hub-anexos-abas.js`, tipos com `Aba` diferente de KYC em `HUB.HUBOpportunityAnexoCategoria`.

**Obrigatórios do submit:** ficam em `HUBOpportunityRules.cs`, nas listas `Obrigatorios` (solicitação) e `ObrigatoriosSplit` (cada
split), montadas a partir da coluna "Obrigatório no submit" do dicionário. Além deles, o submit exige:
- Probability entre 0 e 100;
- pelo menos uma split;
- soma dos `SplitAmount` igual ao Total Global Opportunity Amount (`ExpectedAmountBRL`), quando todas as splits têm valor [VALIDAR].

Faltou algo: 422 com a lista de campos (`splits[0].campo` para campo de split); a tela marca cada campo, a aba e a sub-aba.
No rascunho nada é obrigatório. O Tipo da Requisição é exigido pela tela para liberar o formulário e pela API só no submit.

**Perfil HUB (Central de Cadastro e Administrador):** só ele grava o Status (texto) e o BCK do KYC-BCK, os 8 status das abas, o Número do engagement criado e os Responsáveis Hub Riscos e
Hub Finance. Os status Proposta, PAF e Engagement do Orçamento só aparecem na tela para ele (`data-visivel-perfil`); a API devolve o valor a todos. A regra está no servidor (`HUBCamposRestritos.cs`, aplicada em `HUBOpportunity.Alterar`): para outro perfil a API mantém o
valor salvo, sem erro (a tela manda o corpo inteiro). O perfil vem do cabeçalho `X-User-ProfileId` que o portal envia (perfil escolhido no
login) e só vale se o usuário tiver esse perfil em `Identity.UserSystemProfile` (`Common/HttpPerfilUsuario.cs`). Quando o HUB troca um
responsável, a API grava quem e quando (`ResponsavelCelulaAlteradoPor/Em`, `ResponsavelCSCAlteradoPor/Em`). A tela só reflete: desabilita
esses campos para os demais perfis. Conferir um usuário: `sustentacao/10_perfil_hub_do_usuario.sql`.

**Etapas e status das etapas (listagem):** etapa atual = primeira etapa aplicável (KYC-BCK, Independência, Riscos, Orçamento) com algum
status diferente de Finalizado e N/A; sem nenhum status: Dados para Oportunidade; DRMS existente = Sim pula KYC-BCK, Independência e
Riscos (`HUBEtapas.Codigo`, a mesma expressão no filtro e na coluna). A faixa da listagem (`statusEtapas` da API, calculado no servidor)
mostra cada etapa como Concluída (todos os status Finalizado ou N/A; Dados para Oportunidade: solicitação submetida), Em andamento (com o
status mais atrasado no detalhe), Não iniciado (nenhum status) ou Não aplicável (DRMS existente). Conferir uma solicitação:
`sustentacao/08_etapa_e_status.sql`.

**Número da Oportunidade:** coluna `JupiterOpportunityId`, gravada por rota própria (`POST api/v1/hub/opportunity/idIntegracao`; no portal, o
salvar com `somenteIdIntegracao: true`), pelo criador ou pelo HUB, em qualquer status exceto excluída. Até 50 caracteres, sem espaço
interno, único entre solicitações não excluídas (400 com o número da outra). O salvar do formulário não muda o ID. Busca pela caixa da
listagem. Conferir: `sustentacao/09_id_integracao.sql`. Engagement filho e Aditivo já gravados (Opportunity Type Expand desde 25/11):
`sustentacao/11_engagement_filho_aditivo.sql`.

**Regras do servidor desta versão (Dados para Oportunidade e KYC-BCK):**
- pergunta "Será utilizado um DRMS existente?" obrigatória no submit; Sim exige o número; Não apaga o número;
- Stage: antes do primeiro salvar, só Identified, Contacted, Qualified e Request to Propose (400 no `stage`); depois, todos. Probability
  é a enviada (vazia sai do Stage, desde 23/11); Stage Closed exige motivo e comentário;
- Opportunity Type Renew ou Expand exige a oportunidade predecessora (422); New apaga o valor;
- documento: o tipo é reconhecido pelo começo do texto da opção ("CNPJ (Matriz)", "CPF (Pes.Fis.)", "NIF (IWRF)"); CPF e CNPJ com dígitos
  verificadores no submit (422 no `documento`); NIF livre;
- pessoas (Gerente Suplente, Sales Manager e Partner, Responsáveis do HUB): o valor que mudou precisa ser e-mail do cadastro de usuários
  (400); valor antigo igual ao salvo não é conferido; Opportunity Leader: só o formato de e-mail do valor que mudou;
- data de conclusão do BCK não pode ser antes da data da solicitação (400 no `dataFim`);
- datas, percentuais, Framework e split: ver os validators e `HUBOpportunityRules.Extras.cs`.

**Regras do servidor desta versão (complementos):**
- Recurring = Yes exige a quantidade de anos (1 a 10) e o valor de cada ano (`RecurringValoresJson`, lista JSON com um valor por ano,
  não negativo); Recurring diferente de Yes apaga os dois (`HUBOpportunity.AplicarRegrasDerivadas`, `HUBOpportunityRules.Extras.cs`);
- Competidor: texto até 255, obrigatório no submit com Stage Closed Won ou Closed Lost; outro Stage apaga o valor;
- split: Split Percentage é calculado pela API (Split Amount / Total Global Opportunity Amount x 100, 2 casas; sem total ou acima de
  999,99: vazio) e a tela só mostra; Access Type vazio grava `Default`; L3 de M&A com Access Type `Default` mostra aviso na tela;
- split: Are Assets Involved = Yes exige pelo menos um item em Asset e Includes Growth Platforms = Yes pelo menos um item em Growth
  Platforms (submit); No apaga os itens (`HUBOpportunityRules.Colecoes.cs`);
- cadastro de cliente: o botão abre a tela de cadastro que já existe (`/Client/Create`) com o documento; só aparece para quem tem essa
  permissão.

**Anexos (KYC-BCK, tipos ativos BCK e QSA, e abas Independência, Riscos e PAF-Engagement):** rotas `api/v1/hub/opportunity/anexos` (`configuracao`, `list`, `upload`, `download`,
`remove`; só GET e POST), no portal `/FormularioSolicitacaoAnexos/...`. PDF, JPG, PNG, Word ou PowerPoint até 10 MB (a tela do KYC-BCK ainda oferece só PDF, JPG e PNG), conferidos pela extensão e pelo
início do arquivo; só tipos com `Ativa = 1`. Mesma regra de acesso da solicitação (fora dela: 404). Enviar, listar, baixar e remover em qualquer status (o BCK
acontece depois do submit). Remover é lógico (`Situacao = 4`, `ExclusaoLogica = 1`, com quem e quando); o conteúdo continua no banco. Conferir os
anexos de uma solicitação: `SELECT ... FROM HUB.HUBOpportunityAnexo WHERE HUBOpportunityId = @Id`. Tipo que for desativado depois de
ter anexos: a API continua listando e baixando esses anexos, mas a tela mostra só os tipos ativos (para retirá-los, reativar o tipo ou
remover pela API). O nome do arquivo é gravado sem caminho, sem caracteres de controle e sem `" / \ : * ? < > |`.

**Mudar a obrigatoriedade de um campo:** alterar a coluna "Obrigatório no submit" no dicionário e incluir ou remover a linha
correspondente em `Obrigatorios` (ou `ObrigatoriosSplit`) no `HUBOpportunityRules.cs`, no mesmo formato das linhas que já existem
(nome da propriedade, rótulo da tela e o teste de preenchimento).

### Dados antigos (solicitações anteriores às regras novas)

- **Listas:** valor salvo fora da lista atual aparece como "(valor anterior)" em todo select, escolha e split, inclusive em cascata. O rascunho salva sem conferir; no submit a API recusa (422) com a mensagem do campo. Com a lista sem opções no ambiente, o valor preenchido não é conferido (fica no log da API); campo obrigatório continua exigido.
- **Status das abas:** valor fora das opções só é recusado quando muda (400); no submit, é cobrado de quem pode alterar (perfil HUB).
- **Datas:** a ordem de Expected Close, Project Start e End e das datas do BCK só é conferida no par que mudou; no submit, em todos.
- **Pessoas:** valor antigo igual ao salvo passa; só o valor que mudou é conferido.
- **Retorno da integração:** `OpportunityStatus` e, na split, `MemberFirm` e `SplitAmountUsd` não vêm da tela e são mantidos ao salvar. Na split, o valor segue a posição da linha; com linha removida, o retorno não é levado.
- **Complementos da tela:** falha em `hub-split-colecoes.js`, `hub-kyc-colecoes.js`, `hub-cliente.js` ou `hub-anexos.js` não interrompe o salvar: a tela avisa, registra no console e mantém o que já estava salvo.

## 4. Permissões do portal

- **Filtro:** o `CustomAuthorizeFilter` roda em toda requisição do portal.
  - Sem login: vai para a tela de login.
  - Com login: compara a URL com as permissões `frontend` dos perfis do usuário (tabela `Identity.Permission`). `{id}` no cadastro
    aceita qualquer número.
  - Sem permissão: acesso negado.
- **URLs:** a tela precisa de 15 URLs `/FormularioSolicitacao/...` (páginas e chamadas JSON, script 06), da
  `/FormularioSolicitacaoCliente/Consultar` (consulta de cliente, MUD-73) e das 5 `/FormularioSolicitacaoAnexos/...` (anexos, MUD-45).
  Rota nova no portal só funciona com a permissão cadastrada e o usuário saindo e entrando.
- **Rotas da API** (`api/v1/hub/opportunity`): `create/draft`, `create/submit`, `submit`, `update`, `delete`, `idIntegracao`, `get`,
  `list/byUserAccess` (com `statusEtapas`), `list/byUserAccess/resumo`, `choiceOptions/...`, `serviceLine3/...`, `serviceLine4/...`.
  Consulta de cliente: `api/client/validate-document`. Pessoas: `api/User/Search/{termo}`.
- **Menu:** o item é uma permissão `menu` com `Url = /FormularioSolicitacao` e uma `Key` numérica. Chave inteira = item de primeiro
  nível; chave decimal (ex.: `9.1`) = submenu do item `9`.
- **Perfis:** o vínculo é a tabela `Identity.SystemProfilePermission`. Os usuários ganham perfis em `Identity.UserSystemProfile`.
- **Sair e entrar:** as permissões e o menu são carregados **no login** e ficam na sessão. Qualquer mudança de perfil ou permissão
  só vale depois que o usuário sai e entra no portal. A sessão expira com 30 minutos sem uso; o formulário (nova, edição)
  mantém a sessão viva enquanto está aberto, a lista não.
- **Scripts:** a carga é o `Scripts/HUB/06_permissoes_menu_HUB.sql`. A consulta de um usuário é o
  `sustentacao/03_acesso_do_usuario.sql`.

## 5. Como mudar um campo

A fonte única é o `00-dicionario-campos.xlsx`: nome da coluna, propriedade C#, propriedade JSON, tipo, tamanho, controle de
tela, lista e obrigatoriedade. O nome é o mesmo em todas as camadas; o JSON é o mesmo nome em camelCase (`TituloOportunidade` ->
`tituloOportunidade`). A equipe de desenvolvimento mantém o processo de geração a partir do dicionário e refaz tudo de uma vez;
sem ele, o passo manual é este, nesta ordem:

| # | Onde | O que fazer (campo da solicitação) |
|---|---|---|
| 1 | Banco: novo script `Scripts/HUB/NN_descricao.sql` | `IF COL_LENGTH('HUB.HUBOpportunities', 'Campo') IS NULL ALTER TABLE ... ADD [Campo] <tipo> NULL;` (idempotente, UTF-8 com BOM). Para ambientes novos, incluir a coluna também no `01_schema_e_tabelas_HUB.sql` |
| 2 | `HUBOpportunity.cs` | Propriedade (`{ get; set; }`; `private set` se for só leitura) |
| 3 | `HUBOpportunityConfiguration.cs` | `HasMaxLength(n)` para texto, `HasPrecision(p, s)` para decimal, `HasColumnType("date")` para data |
| 4 | `OpportunityFields.cs` | Propriedade de entrada e a linha `o.Campo = Campo;` no `AplicarEm` |
| 5 | `OpportunityResponse.cs` | Propriedade de saída e a linha `Campo = o.Campo` no `From` |
| 6 | `OpportunityFieldsValidator.cs` | `MaximumLength(n)` igual ao tamanho da coluna; faixas para número e percentual |

Depois:
- **Tela:** em `Views/FormularioSolicitacao/Formulario.cshtml`, copiar um campo parecido e trocar `id`, rótulo e `data-campo`
  (= nome JSON). Para lista, `data-lista` = NomeInterno; para texto, `maxlength` = tamanho. O `hub-form.js` não muda: ele lê e
  grava todo elemento com `data-campo`.
- **Obrigatório:** seção 3.
- **Lista nova:** carregar as opções em `ERSOpcoesEscolha` com um script de MERGE no formato do `04_listas_HUB.sql`.
- **Dicionário:** atualizar a linha, para a próxima pessoa que mexer.

Regras:
- O mesmo tamanho na coluna, no validator, na configuração EF e no `maxlength`.
- Campo de lista é texto e precisa comportar a maior opção.
- Alterar o tipo de uma coluna existente só para aumentar.

**Campo de split:** os mesmos 6 lugares, nas versões da split:
- `HUB.HUBOpportunitySplit`;
- `HUBOpportunitySplit.cs`;
- `HUBOpportunitySplitConfiguration.cs`;
- `OpportunitySplitFields.cs` (com a linha no `ParaEntidade`);
- `OpportunitySplitResponse.cs` (com a linha no `From`);
- `OpportunitySplitFieldsValidator.cs`.

Na tela, o campo fica no painel da split, com `data-campo="split.<nome JSON>"`.

**Campo de coleção da split** (lista de 0..N itens dentro da split, controle `colecao` no dicionário): a lista é gravada em
JSON numa coluna `NVARCHAR(MAX) NULL` da `HUB.HUBOpportunitySplit` (`NULL` = lista vazia). O processo de geração cria só a propriedade
`string?` na entidade e na configuração EF; o tipo da lista, a conversão e a validação ficam em arquivos `partial` novos, ligados
pelos ganchos dos arquivos gerados: `CompletarEntidade` (`OpportunitySplitFields`), `CompletarResposta`
(`OpportunitySplitResponse`), `RegrasExtras` (`OpportunitySplitFieldsValidator`) e `ValidarSplitExtra` (`HUBOpportunityRules`,
submit). Na tela, o painel da split tem o marcador `<section data-colecao="<nome JSON>">`, montado pelo
`hub-split-colecoes.js` com os eventos `hub:split-aberta` e `hub:split-salvando` do `hub-form.js`. Contrato:
`HUB-Oportunidade/mudancas/MUD-55_split_colecoes_contrato.md`.

**Conferir:**
1. Build da solução.
2. `testes/testar-api-hub.ps1` (API em Debug).
3. O campo no `testes/checklist-tela-campos.md`: preencher, salvar, F5, conferir que voltou.

## 6. Scripts, publicação e rollback

- **Ordem dos scripts:** `Scripts/HUB/README.md` (ordem única para ambiente vazio ou parcial e a ordem do DEV); passo a passo e rollback de
  cada script: `Scripts/HUB/PACOTE-HOMOLOGACAO.md`.
- **Inventário:** `sustentacao/07_inventario_ambiente_hub.sql` antes e depois de qualquer aplicação; comparar com
  `sustentacao/comparar_inventario.ps1` (Windows PowerShell 5.1) e o `inventario-esperado.txt`.
- **Publicação:** banco → API → portal (`publicacao-iis.md`); usuários saem e entram depois dos scripts de permissão.
- **Rollback da aplicação:** restaurar as pastas de backup dos sites e reciclar os pools. Banco: pasta `Scripts/Rollback` (mesmos nomes de
  `Scripts/Commit`), do último ao 26, com a API e o portal anteriores; de 25 a 01, o que só cria estrutura volta pelo backup, com o DBA
  (seção ROLLBACK do `Scripts/readme.txt`).

## 7. Logs e diagnóstico

**Logs da aplicação:** os dois sites gravam com log4net, a partir do nível INFO, na pasta `Logs` dentro da pasta do site no IIS.
Um arquivo por dia: `Logs\api-log-AAAAMMDD.xml` (API) e `Logs\mvc-log-AAAAMMDD.xml` (portal). A identidade do pool de aplicativos
(`IIS AppPool\<pool>`) precisa de permissão de escrita nessa pasta. O que aparece:
- **API:** criação, submissão e exclusão com o `Id` ("Solicitação HUB {Id} submetida"); todo 400/401/404/409/422 com a rota e a
  mensagem (nível Warning); erro inesperado como "Unhandled exception", com a pilha.
- **Portal:** "Falha ao chamar a API do HUB" com a rota, quando a API não responde (a tela recebe 502).

**Saída da aplicação (stdout)**, para quando o site nem sobe (502.5, 500.30):
1. No `web.config` do site: `stdoutLogEnabled="true"` e `stdoutLogFile=".\logs\stdout"`.
2. Criar a pasta `logs` com permissão de escrita para o pool.
3. Reciclar o pool e ler o arquivo.
4. Voltar para `false` depois (o arquivo cresce sem limite).

**Códigos da API** (o corpo traz `message`; 400 e 422 trazem `errors` com `id` = campo e `message`):

| Código | Significa | Onde olhar |
|---|---|---|
| 400 | Formato inválido (tamanho, e-mail, faixa, JSON) | `errors`: qual campo. Validators |
| 401 | Sem login ou token inválido | Sessão expirada; configuração `AzureAd` da API e `DownstreamApi:Scopes` do portal |
| 403 | (portal) URL sem permissão para o perfil | Seção 4; `sustentacao/03_acesso_do_usuario.sql` |
| 404 | Não existe, foi excluída ou o usuário não tem acesso | `sustentacao/02_por_que_usuario_nao_ve.sql` |
| 405 | Verbo bloqueado pelo IIS (WebDAV) | Seção 1: a tela do HUB só usa GET e POST |
| 409 | Regra de estado: excluir ou submeter algo que não é rascunho | Status da solicitação (`sustentacao/01_solicitacao_por_id.sql`) |
| 422 | Pendência para submeter (obrigatórios, splits, soma) | `errors`: campos que faltam. Seção 3 |
| 500 | Erro inesperado. Fora de Development o corpo traz `traceId` | Procurar no log da API, pelo horário, o "Unhandled exception" com a pilha; o `traceId` identifica a requisição |
| 502 | (portal) A API não respondeu | Log do portal ("Falha ao chamar a API do HUB"); site da API no ar; `DownstreamApi:BaseUrl` |

No navegador, F12 > Network mostra cada chamada da tela (`Listar`, `Obter/<id>`, `SalvarRascunho`, `Submeter`, `Opcoes`...), com
o status e a resposta.

## 8. Runbook de chamados

Scripts em `Scripts/HUB/sustentacao/` (preencher os parâmetros no topo). "Diagnóstico" = `Scripts/HUB/tools/diagnostico_completo_hub.sql`.

| Sintoma | Consulta | Causa provável | Solução |
|---|---|---|---|
| Usuário não vê uma solicitação | `02_por_que_usuario_nao_ve.sql` (`@Email`, `@Id`); Central ou Administrador: `14_visao_central_admin.sql` (`@Email`) | Excluída; usuário fora dos projetos do criador; criador sem projeto na tabela de acesso; Central ou Administrador que entrou com outro perfil | Excluída por engano: `06`. Projeto: cadastro na tabela de acesso por projeto (fora do HUB). Central ou Administrador: sair e entrar escolhendo esse perfil. Explicar a regra (seção 3) |
| Não consegue abrir a tela / acesso negado | `03_acesso_do_usuario.sql` (`@Email`) | Usuário sem perfil, perfil sem alguma das 15 URLs, usuário inativo, sessão antiga | Vincular o perfil (`06_permissoes_menu_HUB.sql` com `@Perfis` do perfil) ou dar o perfil ao usuário; usuário sai e entra |
| Menu duplicado ou sumiu | `03_acesso_do_usuario.sql` (bloco 3 lista os itens de menu da tela no perfil); diagnóstico, blocos 11 e 12 | Item extra da mesma tela (`/HUB/Index` da tela antiga, outra URL do formulário): o portal mostra todos como um só item de topo, "Hub - Solicitação", ao lado de Oportunidades (desde 25/11); chave de menu repetida; perfil sem o menu | Menu duplicado no topo: conferir se o portal publicado é o desta versão; perfil sem o menu: rodar o `06`; usuário sai e entra |
| Campo com o aviso "Lista sem opções no ambiente" (F12 mostra a lista) | Contagem por `NomeInterno` em `HUB.ERSOpcoesEscolha`; taxonomia: 4/16/45/118/710 | Lista sem carga no banco. Taxonomia: rodar a `MUD-03` em uma janela nova do SSMS e ler a última grade (`GRAVOU` ou `NÃO GRAVOU: <motivo>`) |
| Select com "(valor anterior)" | Valor salvo que não está na lista atual | Esperado: o valor continua salvo no rascunho; no submit, a API recusa com a mensagem do campo. Escolher uma opção da lista |
| "Salvar e continuar" avisa que não há próxima etapa | Com DRMS existente = Sim, KYC-BCK, Independência e Riscos ficam não aplicáveis; em submetida, última aba | Esperado: dados salvos; no rascunho, usar Submeter |
| Campo da aba Dados não muda depois do submit | `01_solicitacao_por_id.sql` (`PodeEditarAbas` = sim) | Esperado: a aba fecha no Submeter e a API ignora o que vier dela | Explicar a regra; correção de dado só por script aprovado |
| Lista suspensa vazia | `04_listas.sql` (`@NomeInterno` do campo); F12: `Opcoes?nomeInterno=` | Lista sem opções no banco; cascata sem pai escolhido ou opção sem `OpcaoPai`; erro na chamada | Carregar a lista (`04_listas_HUB.sql`); para cascata, escolher o campo de cima; `PON` é vazia por definição |
| Campo não salva / volta vazio | `01_solicitacao_por_id.sql`; F12: `SalvarRascunho` (corpo enviado) e `Obter` | Campo sem `data-campo` ou com nome diferente do JSON; propriedade faltando num dos 6 lugares (seção 5); valor maior que a coluna (400) | Corrigir o nome ou o lugar que falta; valor longo: o validator recusa com 400 no campo |
| Erro ao submeter | Mensagem na tela; F12: `Submeter` (422 com `errors`); `01_solicitacao_por_id.sql` (soma das splits) | Obrigatórios vazios (inclui a pergunta do DRMS e a predecessora com Renew/Expand); documento com dígito errado; sem split; soma das splits diferente do total; já submetida (409) | Preencher o que a tela marcou; acertar valores das splits; submetida não volta a rascunho |
| Campo do HUB desabilitado (Status do BCK, responsáveis do HUB) | `10_perfil_hub_do_usuario.sql` (`@Email`) | Usuário sem perfil Central de Cadastro ou Administrador; entrou no portal com outro perfil | Dar o perfil ao usuário ou entrar escolhendo o perfil HUB. A API ignora o valor enviado por outro perfil (não é erro) |
| Número da Oportunidade recusado | Mensagem no campo; `09_id_integracao.sql` (`@IdIntegracao`) | ID já usado em outra solicitação não excluída; espaço no meio; mais de 50 caracteres; Salvar número por quem não é HUB (403, desde 23/11; o criador usa Número da Oportunidade no rascunho) | Corrigir o ID; se a outra solicitação estiver errada, o criador dela (ou o HUB) apaga o ID lá |
| Etapa atual ou faixa errada | `08_etapa_e_status.sql` (`@Id`) | Status das abas gravados diferente do esperado; DRMS existente = Sim (pula três etapas); vazio conta como pendente | Explicar a regra (seção 3); o HUB corrige o status da aba |
| Stage não aparece na lista | - | Solicitação nova: antes do primeiro salvar só até Request to Propose | Salvar o rascunho e escolher o Stage depois |
| Anexo não envia ou não aparece | Mensagem no campo; F12: `FormularioSolicitacaoAnexos/...` | Tipo de arquivo ou tamanho fora do permitido; tipo de anexo inativo; usuário sem acesso à solicitação | Ver a regra dos anexos na seção 3 |
| Sem permissão depois do script | `03_acesso_do_usuario.sql` | Sessão antiga (as permissões são lidas no login) | Usuário sai e entra no portal |
| Lista lenta ou erro 500 intermitente | `05_saude_do_modulo.sql` (índices e tamanhos); log da API (timeout) | Índices da tabela de acesso ou de `CriadoPorEmail` faltando; tabela de acesso muito grande | Rodar `03_indices_acesso.sql` (fora do horário) e o `01`; conferir blocos 15 e 16 do diagnóstico |
| Erro 405 | F12: qual chamada e verbo | PUT ou DELETE bloqueado pelo WebDAV do IIS | A tela do HUB só usa GET e POST; se for outra tela do portal, é anterior a esta entrega |
| Sessão expirada | Mensagem "Sessão expirada ou sem permissão" | 30 minutos sem uso; pool reciclado; permissão retirada | Sair e entrar no portal. O que não foi salvo se perde: orientar a salvar rascunho |
| Solicitação excluída por engano | `01_solicitacao_por_id.sql` (`ExclusaoLogica = 1`) | Exclusão pela tela (só rascunho) | `06_restaurar_exclusao_logica.sql`: rodar com `@Confirmar = 0`, conferir e rodar com `1`. Registrar o chamado |

Saúde geral (rotina ou antes de abrir um chamado com o time de desenvolvimento): `05_saude_do_modulo.sql` e o diagnóstico.

## 9. Limitações, Backlog, pendências e débitos técnicos

**Fora desta versão (Backlog):** integração com sistemas externos (envio do ID, matriz de Stage e obrigatórios por Stage, validação do número do DRMS, atualizar conta e
cadastrar cliente sem sair do formulário, TAG GIP, lista de competidores, SGO múltiplo); GIP em Dados Gerais (pendente com a área);
sanitização das colunas sem uso.

**Pendências de negócio [VALIDAR]** (detalhe no `README.md`):
- fonte das listas CSL2/CSL3 (hoje Business Level 2/3), CSL4, Local CSL5-6, Global or Regional Delivery Center, IMO/SGO, Deloitte
  Legal Entity e Contracting Entity;
- regras entre campos fora da fase 1;
- textos dos avisos de terceiros e de honorários contingentes;
- rótulo "Número Smartnet";
- regras de soma (Split % = 100; Advise + Implement + Operate = 100);
- campos da aba Orçamento (PAF) e Tag Assignments;
- textos das listas do Get to Green;
- permanência de Tipo Target, Nível de Suporte e Finalidade do contato;
- rótulo "Responsável Centro de Serviços";
- lista `PON` sem origem.

**Débitos técnicos:**
- **Histórico:** sem histórico de alterações. A auditoria automática da solução não cobre as tabelas do HUB; o rastro é
  `CriadoPorEmail`, `ModificadoPorEmail`, as datas e o log da API.
- **Status 3 a 7:** reservados e sem uso até a integração com o sistema de destino.
- **Service Line L5:** existe na API e no banco, sem uso na tela.
- **Listas do HUB e Service Lines:** em ambiente novo, as opções vêm da exportação do DEV, que precisa ser feita antes da carga do
  `04` e do `05`.
- **Swagger:** a API publica o Swagger em todos os ambientes.
- **Busca de pessoas:** o Select2 vem por CDN, em versão de pré-lançamento (4.1.0-rc.0), como no restante do portal.
- **`[Authorize]` no portal:** o controller do portal não tem `[Authorize]` explícito; a proteção é o filtro global de permissões.
- **Testes:** sem testes automatizados de unidade da entidade e das regras; a conferência é o roteiro `testar-api-hub.ps1` e o
  checklist da tela.
- **Rascunhos antigos:** não são expirados automaticamente (`05_saude_do_modulo.sql` lista os parados).
- **Arquivos dos anexos no banco:** armazenamento provisório em `HUB.HUBOpportunityAnexoConteudo` até haver armazenamento de arquivos
  definido; remover é lógico, então o banco cresce com cada envio (10 MB no máximo por arquivo).
