# Arquitetura

Versão: 16/11/2026

[[_TOC_]]

## 1. Visão geral

::: mermaid
graph LR
    N["Navegador: Formulario.cshtml, Index.cshtml e wwwroot/js/hub"] -->|GET e POST JSON| M["Portal MVC: FormularioSolicitacao*Controller"]
    M -->|HTTP com token do usuário e cabeçalhos X-User-*| A["API: Controllers/HUB"]
    A -->|MediatR| H["Casos de uso: DataEntry.HUB/Features"]
    H --> D["Domínio: HUBOpportunity, HUBEtapas e regras"]
    H --> R["Repositórios: Infrastructure/Repositories/HUB"]
    R -->|EF Core| S["SQL Server: schema HUB"]
:::

- O navegador só usa **GET e POST**: o IIS do portal e da API tem o WebDAV, que bloqueia PUT e DELETE (405). A API aceita POST também
  em `update` e `delete`.
- O portal não tem regra de negócio do HUB: cada ação do `FormularioSolicitacaoController` repassa o JSON para a API e devolve a
  resposta como veio (`EncaminharAsync`).
- A API recebe, valida o formato (FluentValidation no pipeline do MediatR), chama o caso de uso, que aplica as regras do domínio e grava
  com o EF Core.

## 2. Projetos da solução

São 13 projetos `.csproj` versionados, todos .NET 8. "Compila" significa os 13 com `dotnet restore --ignore-failed-sources` e
`dotnet build --no-restore`.

| Projeto | Camada | Papel no HUB |
|---|---|---|
| `DataEntry.Presentation.MVC` | Portal | Telas Razor do formulário e da listagem, JavaScript da tela, repasse para a API, filtro de permissão por URL |
| `DataEntry.Presentation.API` | API | Controllers `Controllers/HUB/`, autenticação, filtro global de exceções (`Common/DomainExceptionFilter.cs`), usuário e perfil da requisição (`Common/HttpCurrentUser.cs`, `Common/HttpPerfilUsuario.cs`) |
| `DataEntry.HUB` | Aplicação | Casos de uso do formulário (`Features/Opportunity/`, `Features/Listas/`), contratos e validadores |
| `DataEntry.Opportunity` | Domínio | Entidades do HUB (`Domain/Entities/HUB/`), enums, interfaces dos repositórios e exceções de domínio |
| `DataEntry.Infrastructure` | Infraestrutura | `DataEntryDbContext`, configurações EF (`Persistence/Configurations/HUB/`) e repositórios (`Repositories/HUB/`) |
| `DataEntry.Client` | Domínio de outro módulo | Cadastro de clientes; o HUB consulta o cliente pelo documento e lê o GUP |
| `DataEntry.Identity` | Domínio de outro módulo | Usuários, perfis e permissões do portal |
| `DataEntry.Shared` | Compartilhado | Utilitários sem regra de negócio |
| `DataEntry.Audit` | Outro módulo | Não usado pelo HUB |
| `DataEntry.Auditing` | Outro módulo | Não usado pelo HUB (a auditoria automática não cobre as tabelas do HUB) |
| `DataEntry.Integration` | Outro módulo | Não usado pelo HUB |
| `DataEntry.Notification` | Outro módulo | Não usado pelo HUB |
| `DataEntry.Sync` | Outro módulo | Não usado pelo HUB |

Referências permitidas entre camadas e o padrão de um caso de uso: [06-padroes-e-praticas.md](../../HUB-Oportunidade/06-padroes-e-praticas.md).

## 3. Fluxo de uma gravação

::: mermaid
sequenceDiagram
    participant T as hub-form.js
    participant M as FormularioSolicitacaoController (MVC)
    participant A as HUBOpportunityController (API)
    participant G as GravacaoOportunidade
    participant E as HUBOpportunity
    participant B as SQL Server
    T->>M: POST /FormularioSolicitacao/SalvarRascunho (JSON)
    M->>A: POST api/v1/hub/opportunity/update (ou create/draft sem id)
    A->>G: UpdateOpportunityHandler via MediatR
    G->>E: Alterar(campos, usuário, perfil HUB)
    E-->>G: regras derivadas, campos do HUB e abas não aplicáveis preservados
    G->>B: SaveChanges
    A-->>T: 200 com a solicitação, ou 400, 404, 409, 422
:::

1. `hub-form.js` monta o corpo só a partir dos elementos com `data-campo` (nome JSON do campo) e acrescenta `id`, `versaoLida` e as
   splits. Os JS do time completam o corpo no evento `hub:form-coletando`.
2. O portal escolhe a rota: corpo com `id` vai para `update`; sem `id`, `create/draft`; com `somenteIdIntegracao: true`, `idIntegracao`.
3. A API valida o formato (400), confere o acesso (404), o Team Member Read-Only (409) e, na submetida, se a tela está atualizada
   (`versaoLida`; 409 se outra pessoa gravou depois).
4. `GravacaoOportunidade.AlterarAsync` confere status e datas, pessoas, Team Member e número da oportunidade, aplica os campos pela
   entidade e confere a regra do Finalizado (422).
5. `HUBOpportunity.Alterar` decide o que grava (seção 5).
6. O submit (`create/submit`) faz o mesmo, confere as listas e os obrigatórios e muda a situação para Submetida.

## 4. Classes principais

| Classe | Arquivo | O que faz |
|---|---|---|
| `HUBOpportunity` | `DataEntry.Opportunity/Domain/Entities/HUB/HUBOpportunity.cs` | A solicitação. `CriarRascunho`, `Alterar`, `Submeter`, `Excluir`, `DefinirIdIntegracao`, `ConferirVersaoLida`; regras derivadas (`AplicarRegrasDerivadas`) e Status da criação automático |
| `HUBEtapas` | `.../HUB/HUBEtapas.cs` | Ponto único da aplicabilidade das abas (`Aplicavel`, `TipoPermite`, `DrmsDesliga`, `FluxoReduzido`), opções dos status, etapa atual (`MontarCodigo`, traduzida para SQL), descrição e faixa da listagem (`Descricao`, `Status`) |
| `HUBFinalizacao` | `.../HUB/HUBFinalizacao.cs` | Campos e anexos exigidos quando o HUB marca o status principal de uma aba como Finalizado |
| `HUBAbaNaoAplicavel` | `.../HUB/HUBAbaNaoAplicavel.cs` | Para quem não é HUB, devolve o valor gravado dos campos de aba Não aplicável e dos sub-steps 2 a 4 no fluxo reduzido |
| `HUBCamposPorAba` | `.../HUB/HUBCamposPorAba.cs` | Gerado: campos de cada aba 2 a 5 e dos sub-steps do fluxo reduzido (`SubStepsFluxoReduzido`) |
| `HUBCamposRestritos` | `.../HUB/HUBCamposRestritos.cs` | Campos que só o HUB grava (status das abas, Status da criação e da solicitação, Responsável Hub, Validação do HUB, dados BCK e DCCS, Número do engagement criado e outros). Para os demais perfis a API mantém o valor salvo |
| `HUBCamposPosSubmit` | `.../HUB/HUBCamposPosSubmit.cs` | Gerado: os únicos campos gravados depois do submit (abas 2 a 5 e campos do HUB) |
| `HUBOpportunityRules` | `.../HUB/HUBOpportunityRules*.cs` | Obrigatórios do submit (lista gerada) e regras entre campos (`Extras`, `Colecoes`) |
| `HUBAnexoRegras` | `.../HUB/HUBOpportunityAnexo.cs` | Extensões aceitas (PDF, imagens, Word, PowerPoint e Excel), assinatura do arquivo, limite de 15 MB, limite da requisição de upload e nome seguro |
| `OpportunityFields` | `DataEntry.HUB/Features/Opportunity/OpportunityFields*.cs` | Contrato de entrada. `AplicarEm` grava todos os campos na entidade; os `partial` completam KYC, Basic Information, Team Member, Riscos e Orçamento |
| `OpportunityResponse` | `.../Opportunity/OpportunityResponse*.cs` | Contrato de saída. `ComCpfMascarado` mascara o CPF para quem não é HUB |
| `OpportunityFieldsValidator` | `.../Opportunity/OpportunityFieldsValidator*.cs` | Tamanhos, faixas e formatos (400) |
| `OpportunityListas` | `.../Opportunity/OpportunityListas.cs` | Gerado: campo, rótulo e lista de cada campo de lista conferido no submit |
| `GravacaoOportunidade` | `.../Opportunity/GravacaoOportunidade.cs` | Orquestra a gravação: perfil, pessoas, Team Member, GUP, Pesquisa QSA, anexos não aplicáveis, Finalizado e conferência das listas |
| `AcessoSomenteLeitura` | `.../Opportunity/AcessoSomenteLeitura.cs` | Recusa (409) gravação de Team Member Read-Only |
| `HUBOpportunityRepository` | `DataEntry.Infrastructure/Repositories/HUB/HUBOpportunityRepository.cs` | Regra de acesso, listagem com a etapa calculada no SQL, Read-Only, analistas, resumo e unicidade do Número da Oportunidade |
| `HttpPerfilUsuario` | `DataEntry.Presentation.API/Common/HttpPerfilUsuario.cs` | Diz se o usuário é HUB: cabeçalho `X-User-ProfileId` 1 ou 3, confirmado no cadastro do usuário |
| `HttpCurrentUser` | `DataEntry.Presentation.API/Common/HttpCurrentUser.cs` | E-mail do usuário, lido do token |
| `DomainExceptionFilter` | `DataEntry.Presentation.API/Common/DomainExceptionFilter.cs` | Converte as exceções em 400, 401, 403, 404, 409 e 422 |

## 5. Regras de gravação

`HUBOpportunity.Alterar` aplica, nesta ordem:

| Situação | O que é gravado |
|---|---|
| Rascunho | Tudo o que veio, depois as regras derivadas |
| Submetida, perfil comum | Só os campos de `HUBCamposPosSubmit`; o resto (aba 1 e splits) é ignorado, sem erro |
| Submetida, HUB com o Tipo no corpo | Tudo, em nome do executivo. Se a aba 1 mudou, cobra os obrigatórios do submit (422) e as listas |
| Submetida, HUB sem o Tipo no corpo | Igual ao perfil comum, mais o Team Member |
| Perfil comum (qualquer situação) | Campos de `HUBCamposRestritos` voltam ao valor salvo; campos de aba Não aplicável e dos sub-steps 2 a 4 no fluxo reduzido voltam ao valor salvo; as splits também, no fluxo reduzido |
| HUB | Auditoria de quem e quando trocou os Responsáveis Hub; Responsável Hub definido com "Aguardando atendimento" passa a "Em atendimento" |

Regras derivadas (servidor, sobre o que veio da tela): DRMS existente Não apaga o número; Validação do HUB só com DRMS existente
Sim; Abertura de novo engagement só na Reavaliação; número do engagement só no tipo correspondente; Probability do Stage só quando vem
vazia (editável desde 23/11); motivo e comentário só com Stage Closed; Recurring calcula o total (valor anual x anos); Competidor só com Closed Won ou
Closed Lost; percentual da split calculado; predecessora só com Renew ou Expand; Alliance Partner e campos de Referral só com a
origem correspondente; campos do Framework só com Parent ou Child = Yes.

Atenção: `OpportunityFields.AplicarEm` grava **todos** os campos do contrato. Campo ausente no corpo grava nulo. Por isso a tela
reenvia o valor gravado dos campos que saíram da tela e continuam no contrato (`CAMPOS_FORA_DA_TELA` em `hub-form.js`).

## 6. JavaScript da tela

Pasta `DataEntry.Presentation.MVC/wwwroot/js/hub/`.

| Arquivo | Dono | Responsabilidade |
|---|---|---|
| `hub-form.js` | Fonte do gerador | Liga a tela aos endpoints: carregar, salvar, submeter, excluir, navegação, splits, erros (400 e 422 por campo), aplicabilidade (`aplicabilidade()`), perfil, regras entre campos, Número da Oportunidade. Emite `hub:form-carregado`, `hub:form-coletando`, `hub:split-aberta`, `hub:split-salvando` e `hub:solicitacao-criada`; expõe `window.hubFormUtil` |
| `hub-lista.js` | Fonte do gerador | Listagem: filtros, contadores, faixa de etapas, paginação, exclusão e exportação |
| `hub-pessoa.js` | Fonte do gerador | Busca de pessoa (Select2) para todos os campos de pessoa e o Team Member; valor = e-mail, nome guardado à parte |
| `hub-team-member.js` | Fonte do gerador | Grade do Team Member em Related Details |
| `hub-comentarios.js` | Fonte do gerador | Aba e painel de comentários |
| `hub-anexos-abas.js` | Fonte do gerador | Anexos das abas Independência, Riscos e PAF-Engagement |
| `hub-kyc-qsa.js` | Fonte do gerador | KYC-BCK: GUP com lápis para o cadastro do cliente (só a Central, 25/11), Pesquisa QSA (só HUB), consulta do CNPJ/NIF dos clientes adicionais (com a Razão Social do cadastro, 25/11), CPF das grades conferido ao sair do campo e Analista do BCK |
| `hub-datas.js` | Fonte do gerador | Datas de auditoria em UTC mostradas no horário de Brasília |
| `hub-cliente.js` | Time | Consulta do cliente pelo documento, máscara e dígitos de CPF e CNPJ, botão de cadastro de cliente |
| `hub-anexos.js` | Time | Anexos do KYC-BCK (BCK e QSA) com selo e marcação de não aplicável |
| `hub-kyc-colecoes.js` | Time | Clientes adicionais e pesquisas adicionais do KYC-BCK (até 50 itens cada) |
| `hub-split-colecoes.js` | Time | Coleções da split: Cross Business Offering, External Subcontractor, Growth Platforms e Asset |

"Fonte do gerador": o arquivo é mantido junto com o dicionário e copiado para o MVC a cada geração; não edite a cópia do MVC.
Os arquivos do **time** são mantidos pela equipe de desenvolvimento do cliente: a geração e a ferramenta de publicação só os copiam
quando eles ainda não existem no destino, e nunca sobrescrevem a versão do time. Eles usam os eventos do `hub-form.js` e `window.hubFormUtil.marcarAlterado()`. Falha num deles não
interrompe o salvar: a tela avisa e mantém o que estava salvo.

Estilo: `wwwroot/css/hub/hub.css`. Bibliotecas: Bootstrap do portal e Select2 por CDN.

## 7. Endpoints

### 7.1 API (`DataEntry.Presentation.API/Controllers/HUB/`)

Todas exigem usuário autenticado (token do Azure AD; no build DEBUG o controller aceita chamada anônima com o cabeçalho de teste
`X-Debug-User-Email`). O retorno de sucesso é `{ success, message, data }`; listas paginadas trazem `currentPage`, `totalPages` e
`totalCount`. Prefixo: `api/v1/hub/opportunity`.

| Rota | Verbo | Perfil | Retorno |
|---|---|---|---|
| `create/draft` | POST | Qualquer usuário | 201 com a solicitação criada; 400 |
| `create/submit` | POST | Quem edita o rascunho (corpo com ou sem `id`) | 200 com a submetida; 400, 404, 409, 422 |
| `submit?id=` | POST | Quem edita o rascunho (submete o que está gravado) | 200; 404, 409, 422 |
| `update` | POST ou PUT | Quem tem acesso de edição; campos do HUB só com perfil HUB | 200; 400, 404, 409, 422 |
| `delete?id=` | POST ou DELETE | Quem edita o rascunho | 200 (exclusão lógica); 404, 409 |
| `idIntegracao` | POST | Criador ou HUB, qualquer situação exceto excluída | 200; 400 (repetido, espaço, mais de 50), 403, 404, 409 |
| `get?id=` | GET | Quem tem acesso | 200 (CPF mascarado para quem não é HUB; `podeEditar`, `podeEditarAbas`, `podeEditarIdIntegracao`); 404 |
| `list/byUserAccess` | GET | Quem tem acesso | Página com etapa e faixa. Parâmetros: `pageNumber`, `pageSize`, `status`, `termo`, `etapa`, `tipo`, `statusCriacao`, `atendimento`, `analista` (`-` sem responsável, `eu` o próprio) |
| `list/byUserAccess/exportar` | GET | Quem tem acesso | Todo o resultado do filtro, até 20.000 linhas |
| `list/byUserAccess/analistas` | GET | Quem tem acesso | Responsáveis Hub das solicitações que o usuário vê |
| `list/byUserAccess/resumo?termo=` | GET | Quem tem acesso | Total, rascunhos e submetidas |
| `choiceOptions/get/byField?nomeInterno=` | GET | Qualquer usuário | Opções de uma lista, sem limite, na ordem; 400 sem `nomeInterno` |
| `choiceOptions/get/byId?id=`, `choiceOptions/list` | GET | Qualquer usuário | Uma opção; todas, paginadas |
| `serviceLine3/...`, `serviceLine4/...`, `serviceLine5/...` | GET | Qualquer usuário | Service Lines L3, L4 por L3 e L5 por L4 |
| `anexos/configuracao` | GET | Qualquer usuário | Tipos ativos do KYC-BCK e das abas, tamanho máximo e extensões |
| `anexos/list?id=` | GET | Quem tem acesso | Anexos da solicitação |
| `anexos/upload?id=&categoriaId=` | POST multipart (campo `arquivo`) | KYC-BCK: só HUB. Abas 3 a 5: quem edita; aba Não aplicável só HUB | 200; 400 (tipo, tamanho, assinatura, aba Não aplicável), 403, 404, 409 |
| `anexos/download?anexoId=` | GET | Quem tem acesso | O arquivo; 404 |
| `anexos/remove?anexoId=` | POST | Como no upload | 200 (remoção lógica); 400, 403, 404, 409 |
| `comentarios/list?id=` | GET | Quem tem acesso | Comentários em ordem |
| `comentarios/add?id=` | POST `{ "comentario": "..." }` | Quem tem acesso, inclusive Read-Only | 200; 400 (vazio ou acima de 4000), 404 |

Fora do prefixo, usados pela tela: `GET api/client/validate-document?taxID=&documentTypeId=` (cadastro de clientes) e
`GET api/User/Search/{termo}` (pesquisa de pessoas).

### 7.2 Códigos de resposta

| Código | Exceção | Quando |
|---|---|---|
| 400 | `RequestValidationException` | Formato (validadores), status fora das opções, pessoa que não existe, datas invertidas, anexo inválido, aba Não aplicável para anexo, ID repetido |
| 401 | `UnauthorizedAccessException` | Sem token ou sem e-mail no token |
| 403 | `AcessoNegadoException` | Anexo do KYC-BCK por quem não é HUB; Salvar número (Número da Oportunidade) por quem não é HUB (desde 23/11) |
| 404 | `NotFoundException` | Não existe, foi excluída ou o usuário não tem acesso |
| 409 | `BusinessRuleException` | Excluir ou submeter o que não é rascunho, alterar o que não pode, Team Member Read-Only, **conflito de versão** (tela desatualizada) |
| 422 | `DomainValidationException` | Obrigatórios do submit, listas no submit, regra do Finalizado, HUB alterando a aba 1 da submetida com pendência. O corpo traz `errors` com `id` (nome JSON do campo, por exemplo `splits[0].splitLeaderEmail`) e `message` |

### 7.3 Portal (`DataEntry.Presentation.MVC/Controllers/`)

Cada rota precisa estar cadastrada como permissão `frontend` do perfil (seção 8). Gravações exigem o token antiforgery.

| Rota do portal | Verbo | Encaminha para |
|---|---|---|
| `/FormularioSolicitacao` (`Index`), `/Novo`, `/Editar/{id}`, `/Detalhes/{id}` | GET | Telas |
| `/FormularioSolicitacao/Listar`, `/Resumo`, `/Analistas`, `/Obter/{id}` | GET | `list/byUserAccess`, `resumo`, `analistas`, `get` |
| `/FormularioSolicitacao/Exportar` | GET | `list/byUserAccess/exportar`; monta o Excel no portal |
| `/FormularioSolicitacao/SalvarRascunho` | POST | `create/draft`, `update` ou `idIntegracao` |
| `/FormularioSolicitacao/Submeter` | POST | `create/submit` |
| `/FormularioSolicitacao/Excluir/{id}` | POST | `delete` |
| `/FormularioSolicitacao/Opcoes`, `/ServiceLines3`, `/ServiceLines4`, `/BuscarPessoas` | GET | Listas e pesquisa de pessoas |
| `/FormularioSolicitacaoCliente/Consultar` | GET | `api/client/validate-document` (nunca bloqueia a tela) |
| `/FormularioSolicitacaoAnexos/Configuracao`, `/Listar/{id}`, `/Baixar/{id}` | GET | `anexos/...` |
| `/FormularioSolicitacaoAnexos/Enviar/{id}`, `/Remover/{id}` | POST | `anexos/upload`, `anexos/remove` |
| `/FormularioSolicitacaoComentarios/Listar/{id}` | GET | `comentarios/list` |
| `/FormularioSolicitacaoComentarios/Incluir/{id}` | POST | `comentarios/add` |

Falha de comunicação com a API vira 502 no portal; sessão expirada vira 401.

## 8. Autenticação, perfil e acesso

::: mermaid
sequenceDiagram
    participant U as Usuário
    participant P as Portal
    participant A as API
    U->>P: Login (Azure AD) e escolha do perfil
    P->>P: Sessão guarda UserId, ProfileId e as permissões frontend
    U->>P: Abre /FormularioSolicitacao
    P->>P: CustomAuthorizeFilter confere a URL nas permissões da sessão
    P->>A: Token do usuário + X-User-Id, X-User-ProfileId, X-User-ProfileName, X-User-Host
    A->>A: E-mail do token (HttpCurrentUser) e perfil HUB (HttpPerfilUsuario)
    A->>A: Regra de acesso: perfil HUB vê todas; os demais por criador, projeto em comum, Responsável Hub ou Team Member
:::

- **Portal:** `Filters/CustomAuthorizeFilter.cs` roda em toda requisição. Sem login, vai para a tela de login. Com login, compara a URL
  com as permissões `frontend` dos perfis do usuário, carregadas na sessão no login (`{id}` aceita qualquer número). Sem permissão:
  acesso negado. Permissão nova só vale depois que o usuário sai e entra.
- **Cabeçalhos:** `Handlers/UserIdHeaderHandler.cs` e `Helpers/DownstreamApiHelper.cs` enviam `X-User-Id`, `X-User-ProfileName`,
  `X-User-ProfileId` e `X-User-Host` em cada chamada à API, junto com o token.
- **Usuário na API:** o e-mail vem do token (`HttpCurrentUser`), nunca do corpo. É ele que vira `CriadoPorEmail` e que decide o acesso.
- **Perfil HUB na API:** `X-User-ProfileId` igual a 1 (Administrador) ou 3 (Central de Cadastro) **e** o usuário tem esse perfil em
  `Identity.UserSystemProfile`. Cabeçalho sem vínculo conta como perfil comum.
- **Acesso a uma solicitação** (`HUBOpportunityRepository.ComAcessoAsync`): perfil HUB (`IHUBVisaoTotal`, implementada pelo
  `HttpPerfilUsuario`) vê todas as não excluídas e nunca fica somente leitura. Os demais: não excluída e (criada pelo usuário, ou criada
  por alguém que está num projeto em comum em `Opportunity.OpportunitySecurityAccess`, ou o usuário é o Responsável Hub ou Team Member
  ativo). A função `HUB.fn_GetOpportunitiesByUserAccess` tem a regra dos demais perfis (não recebe o perfil) e serve para conferência no banco.
- **Somente leitura:** Team Member ativo com acesso diferente de Read/Write e sem as outras formas de acesso
  (`SomenteLeituraAsync`).

## 9. Listas

Todas as listas suspensas vêm de `HUB.ERSOpcoesEscolha`: a tela pede `/FormularioSolicitacao/Opcoes?nomeInterno=` (atributo
`data-lista` do campo), a API devolve as opções ordenadas por `Ordem`, e a tela grava o **texto** da opção. Cascata: o filho tem
`data-lista-pai` e a tela filtra por `OpcaoPai`. Service Lines vêm de `HUB.ServiceLineL3`, `L4` e `L5`. Os status das abas, a
Validação do HUB, o Status da criação e o Status da solicitação também são conferidos contra `HUBEtapas.Opcoes`.

## 10. Geração da tela e dos contratos

Existe um **dicionário de campos** (a planilha `HUB-Oportunidade/00-dicionario-campos.xlsx` é a cópia publicada) e **geradores
mantidos fora deste repositório** pela equipe de desenvolvimento. A partir do dicionário eles geram:
- a tela `Views/FormularioSolicitacao/Formulario.cshtml`, copiada para o MVC junto com `Index.cshtml`,
  `Controllers/FormularioSolicitacaoController.cs`, `wwwroot/css/hub/hub.css` e os JS marcados como "Fonte do gerador" na seção 6;
- os contratos e as listas geradas: `HUBCamposPorAba.cs`, `HUBCamposPosSubmit.cs`, `OpportunityListas.cs` (com o aviso "Não editar à
  mão"), as linhas de `OpportunityFields`, `OpportunityResponse`, `OpportunityFieldsValidator`, a entidade e a configuração EF, e os
  obrigatórios de `HUBOpportunityRules.cs`.

Regras:
- **Não edite `Formulario.cshtml` nem os arquivos gerados à mão.** A próxima geração desfaz a edição. Corrija no dicionário e gere de
  novo.
- O gerador só **acrescenta** campos novos ao contrato e à persistência. Retirar um campo do contrato é uma etapa própria: como
  `AplicarEm` grava tudo, um campo que sai da tela e fica no contrato teria o valor apagado se a tela não o reenviasse.
- Os JS do time não são gerados.

## 11. Como alterar um campo

Um campo vive em seis lugares. Confira os seis em qualquer mudança:

| # | Lugar | Arquivo | O que conferir |
|---|---|---|---|
| 1 | Dicionário | Dicionário de campos (planilha `00-dicionario-campos.xlsx`) | Rótulo, aba, sub-step, seção, coluna, tipo SQL, propriedade JSON, controle, lista, obrigatório no submit, quem edita, quando aparece |
| 2 | Entidade e EF | `HUBOpportunity.cs` (ou `HUBOpportunitySplit.cs`) e `HUBOpportunityConfiguration.cs` (ou `HUBOpportunitySplitConfiguration.cs`) | Propriedade; `HasMaxLength`, `HasPrecision` ou `HasColumnType("date")` igual à coluna |
| 3 | Contrato | `OpportunityFields.cs` (linha no `AplicarEm`), `OpportunityResponse.cs` (linha no `From`), `OpportunityFieldsValidator.cs` (`MaximumLength` igual à coluna) | Nome JSON = propriedade em camelCase |
| 4 | Regras | `HUBOpportunityRules.cs` (obrigatório), `HUBCamposRestritos.cs` (só HUB), `HUBCamposPorAba.cs` e `HUBCamposPosSubmit.cs` (aba), `OpportunityListas.cs` (lista conferida no submit), `HUBFinalizacao.cs` (obrigatório ao finalizar) | Se o campo entra em cada regra |
| 5 | Tela gerada | `Formulario.cshtml` (`data-campo`, `data-lista`, `data-lista-pai`, `maxlength`, `data-perfil-edicao`, `data-exibir-se`) | Gerada a partir do dicionário |
| 6 | Banco | Script novo em `Scripts/HUB/mudancas/MUD-nn_descricao.sql` e o rollback de mesmo nome; coluna também no `01_schema_e_tabelas_HUB.sql` para ambiente novo | Idempotente, nível 120, UTF-8 com BOM; entra na ordem do `Scripts/HUB/README.md` e no pacote `Scripts/Commit` e `Scripts/Rollback` |

Depois: compilar os 13 projetos, `node --check` nos JS, rodar o [roteiro da API](07-testes.md) e conferir o campo no checklist da tela
(preencher, salvar, F5, conferir). Lista nova: carregar as opções em `HUB.ERSOpcoesEscolha` com um script de MERGE no formato do
`04_listas_HUB.sql`. Campo de coleção da split: contrato em
[MUD-55_split_colecoes_contrato.md](../../HUB-Oportunidade/mudancas/MUD-55_split_colecoes_contrato.md).
