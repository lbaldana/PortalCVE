# CVE | HUB - Padrões e Práticas de Desenvolvimento

| | |
|---|---|
| **Versão** | 1.1 |
| **Responsável** | Tech Lead do projeto |
| **Vale para** | Todo código novo ou alterado na solução `DataEntry.sln` (API, MVC, domínio, infraestrutura e scripts de banco) |

Este documento é a referência de **como** construímos funcionalidades nesta solução. O code review usa este documento como critério. Quem quiser divergir dele abre a discussão antes de começar a codar (ver [Checkpoint de desenho](#11-checkpoint-de-desenho)), e não no PR.

---

## 1. Princípios

| # | Princípio | Por quê |
|---|---|---|
| 1 | **Um campo novo mexe em poucos lugares**: entidade, configuração EF, command, response e script SQL. | Cada camada extra de cópia é um lugar a mais para esquecer um campo. |
| 2 | **A regra de negócio mora na entidade.** O handler orquestra; o controller só recebe e responde. | A regra fica testável e num lugar só, sem se espalhar por controllers e handlers. |
| 3 | **Mapeamento explícito.** Conversões entre objetos são escritas à mão, num método visível. | Um campo renomeado quebra a compilação em vez de sumir em silêncio. |
| 4 | **Validação e erro tratados uma única vez**, no pipeline e no handler global. | Controllers limpos e respostas de erro iguais em toda a API. |
| 5 | **A dependência aponta para dentro.** O domínio não conhece aplicação, infraestrutura nem apresentação. | Dá para trocar banco, framework ou tela sem reescrever a regra. |
| 6 | **Simples primeiro.** Abstração nova (interface genérica, classe base, pacote) só entra com pelo menos dois usos reais. | Complexidade custa a cada manutenção, para todo o time. |

---

## 2. Arquitetura da solução

### 2.1 Camadas e projetos

| Camada | Projeto(s) | Responsabilidade |
|---|---|---|
| Domínio | `DataEntry.Opportunity`, `DataEntry.Client`, `DataEntry.Identity` (por módulo) | Entidades com comportamento, enums, interfaces de repositório, exceções de domínio |
| Aplicação | `DataEntry.HUB` (e equivalentes por módulo) | Casos de uso: commands, queries, handlers, validators, responses |
| Infraestrutura | `DataEntry.Infrastructure` | `DataEntryDbContext`, configurações EF, repositórios, integrações externas |
| API | `DataEntry.Presentation.API` | Controllers REST finos, autenticação, tratamento global de erro |
| Portal | `DataEntry.Presentation.MVC` | Telas Razor + jQuery; fala com a API por HTTP |
| Compartilhado | `DataEntry.Shared` | Utilitários sem regra de negócio |

### 2.2 Referências permitidas

| Projeto | Pode referenciar |
|---|---|
| Domínio | `DataEntry.Shared` |
| Aplicação | Domínio, Shared |
| Infraestrutura | Domínio, Shared |
| API | Aplicação, Infraestrutura (apenas para registrar DI), Shared |
| MVC | Shared (acesso a dados sempre via API) |

Uma `ProjectReference` fora desta tabela precisa de justificativa no PR, aprovada pelo Tech Lead.

### 2.3 Estrutura de pastas de uma feature

```
DataEntry.<Modulo>/                                  ← DOMÍNIO
  Domain/Entities/<Area>/<Entidade>.cs
  Domain/Enums/<Entidade>StatusEnum.cs
  Domain/Interfaces/Repositories/<Area>/I<Entidade>Repository.cs
  Domain/Exceptions/

DataEntry.HUB/                                       ← APLICAÇÃO
  Features/<Feature>/
    <Feature>Response.cs                             saída da feature + From(entidade)
    Create/Create<Feature>Command.cs                 command (+ validator no mesmo arquivo ou ao lado)
    Create/Create<Feature>Handler.cs
    Update/  Delete/  Get/  List/  <Acao>/
  Behaviors/ValidationBehavior.cs

DataEntry.Infrastructure/                            ← INFRAESTRUTURA
  Persistence/Configurations/<Area>/<Entidade>Configuration.cs
  Repositories/<Area>/<Entidade>Repository.cs

DataEntry.Presentation.API/                          ← API
  Controllers/<Area>/<Feature>Controller.cs

DataEntry.Presentation.MVC/                          ← PORTAL
  Controllers/<Area>Controller.cs
  Views/<Area>/*.cshtml    ViewModels/<Area>/*    wwwroot/js/<area>/*    wwwroot/css/<area>.css

Scripts/<Modulo>/NN_descricao.sql                    ← BANCO (versionado)
```

**Implementação de referência:** `DataEntry.HUB/Features/Opportunity` (entidade `HUBOpportunity`, repositório `HUBOpportunityRepository`, controller `HUBOpportunityController`). Na dúvida, copie a estrutura dela.

**Listas de domínio** (consultas sem regra de negócio, ex.: opções de dropdown, Service Lines): query, handler e response podem ficar num arquivo por recurso em `Features/Listas/`.

---

## 3. Fluxo de um caso de uso

```
Tela (JS) ─JSON─► MVC <Area>Controller ─HTTP + token + perfil─► API <Feature>Controller
   └► MediatR.Send(Command)
        ├► ValidationBehavior ............ formato inválido -> 400 com erros por campo
        └► Handler
             repositório.Obter -> entidade.Metodo() -> repositório.Salvar -> Response.From(entidade)
   ◄ ApiResponseWithData<Response>
   Exceções de domínio -> handler global de erro -> 404 / 409 / 422
```

**Tipos por caso de uso:** `Command` ou `Query` (entrada) e `Response` (saída, normalmente compartilhada pela feature). Não criamos objetos intermediários (Request, Dto, Result) que só repetem os mesmos campos.

---

## 4. Exemplo de referência

Exemplo ilustrativo com uma entidade genérica `Solicitacao`.

### 4.1 Entidade com comportamento
```csharp
public class Solicitacao : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;
    public int Status { get; private set; } = (int)SolicitacaoStatusEnum.Rascunho;
    public bool ExclusaoLogica { get; private set; }
    public DateTime? DataSubmissao { get; private set; }
    public string ModificadoPorEmail { get; private set; } = string.Empty;

    public bool PodeEditar => Status == (int)SolicitacaoStatusEnum.Rascunho && !ExclusaoLogica;

    public void Submeter(string usuarioEmail, DateTime agoraUtc)
    {
        if (!PodeEditar) throw new BusinessRuleException("Esta solicitação já foi submetida.");

        var pendencias = SolicitacaoRegras.CamposObrigatorios(this);
        if (pendencias.Count > 0) throw new DomainValidationException(pendencias);

        Status = (int)SolicitacaoStatusEnum.Submetida;
        DataSubmissao = agoraUtc;
        RegistrarAlteracao(usuarioEmail, agoraUtc);
    }

    public void Excluir(string usuarioEmail, DateTime agoraUtc)
    {
        if (!PodeEditar) throw new BusinessRuleException("Somente rascunhos podem ser excluídos.");
        ExclusaoLogica = true;
        RegistrarAlteracao(usuarioEmail, agoraUtc);
    }

    private void RegistrarAlteracao(string usuarioEmail, DateTime agoraUtc)
    {
        ModificadoPorEmail = usuarioEmail;
        ModifiedDate = agoraUtc;
    }
}
```

### 4.2 Command e validator
```csharp
public record SubmeterSolicitacaoCommand(long Id) : IRequest<SolicitacaoResponse>;

public class SubmeterSolicitacaoValidator : AbstractValidator<SubmeterSolicitacaoCommand>
{
    public SubmeterSolicitacaoValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
```

### 4.3 Handler (só orquestra)
```csharp
public class SubmeterSolicitacaoHandler(ISolicitacaoRepository repositorio, ICurrentUser usuario, TimeProvider relogio)
    : IRequestHandler<SubmeterSolicitacaoCommand, SolicitacaoResponse>
{
    public async Task<SolicitacaoResponse> Handle(SubmeterSolicitacaoCommand cmd, CancellationToken ct)
    {
        var solicitacao = await repositorio.ObterDoUsuarioAsync(cmd.Id, usuario, ct)
                          ?? throw new NotFoundException("Solicitação não encontrada.");

        solicitacao.Submeter(usuario.Email, relogio.GetUtcNow().UtcDateTime);
        await repositorio.SalvarAsync(ct);

        return SolicitacaoResponse.From(solicitacao);
    }
}
```

### 4.4 Response com mapeamento explícito
```csharp
public record SolicitacaoResponse(long Id, string Titulo, int Status, DateTime? DataSubmissao)
{
    public static SolicitacaoResponse From(Solicitacao s) => new(s.Id, s.Titulo, s.Status, s.DataSubmissao);
}
```
Em entradas com muitos campos (create/update), o command expõe `AplicarEm(Solicitacao entidade)`: a cópia fica num lugar só, fácil de revisar.

### 4.5 Controller fino
```csharp
[Route("api/v1/solicitacoes")]
[Authorize]
public class SolicitacoesController(ISender sender) : BaseController
{
    [HttpGet("{id:long}")]
    public async Task<IActionResult> Obter(long id, CancellationToken ct)
        => Ok(await sender.Send(new ObterSolicitacaoQuery(id), ct));

    [HttpPost("{id:long}/submeter")]
    public async Task<IActionResult> Submeter(long id, CancellationToken ct)
        => Ok(await sender.Send(new SubmeterSolicitacaoCommand(id), ct), "Solicitação submetida com sucesso.");
}
```

---

## 5. Regras por camada

### 5.1 Domínio
- O estado (status, exclusão, campos de auditoria) só muda por métodos da entidade, com `private set`.
- A interface de repositório recebe e devolve **entidade**.
- A regra de transição de estado fica na entidade, nunca no handler nem no controller.
- Proibido referenciar Application, Infrastructure, EF ou ASP.NET.

### 5.2 Aplicação
- Uma pasta por caso de uso, com Command/Query (+ Validator) e Handler.
- O handler não tem `if` de regra de negócio. Se precisar de um, a regra vai para a entidade.
- O usuário corrente vem de `ICurrentUser` (e-mail e perfil). **Nunca** do corpo da requisição.
- Ownership é aplicado na consulta (ex.: `ObterDoUsuarioAsync`). Recurso de outro usuário responde 404.
- Data e hora vêm de `TimeProvider` e são gravadas sempre em UTC.

### 5.3 Infraestrutura (EF Core / SQL Server)
- Toda entidade tem `IEntityTypeConfiguration` com tabela/schema, `HasMaxLength`, `HasPrecision` e `IsRequired`.
- Toda listagem é paginada **no banco** (`Skip`/`Take` antes de materializar), com `AsNoTracking` e filtro de exclusão lógica.
- Exclusão de registro de negócio é **lógica** (`ExclusaoLogica`), salvo decisão registrada.
- Repositório não tem regra de negócio, só persistência e consulta.

### 5.4 API
- `[Authorize]` na classe. `[AllowAnonymous]` só com justificativa aprovada no PR.
- Uma action envia o command e devolve a resposta: sem `try/catch`, sem validação manual, sem mapeamento.
- Rotas REST no plural:

| Operação | Rota |
|---|---|
| Listar | `GET /api/v1/<recurso>` |
| Obter | `GET /api/v1/<recurso>/{id}` |
| Criar | `POST /api/v1/<recurso>` |
| Alterar | `PUT /api/v1/<recurso>/{id}` |
| Excluir | `DELETE /api/v1/<recurso>/{id}` |
| Ação de negócio | `POST /api/v1/<recurso>/{id}/<acao>` |

- Contrato de resposta: `ApiResponse` / `ApiResponseWithData<T>`, com erros no formato `{ "id": "NomeDoCampo", "message": "..." }`.

### 5.5 Status HTTP

| Situação | Status | Origem |
|---|---|---|
| Sucesso (consulta, alteração, ação) | 200 | Controller |
| Criação | 201 | Controller |
| Formato inválido | 400 | `ValidationBehavior` |
| Não autenticado / sem permissão | 401 / 403 | Autenticação |
| Não existe ou não pertence ao usuário | 404 | `NotFoundException` |
| Regra de estado violada (ex.: editar algo já submetido) | 409 | `BusinessRuleException` |
| Pendência de negócio numa transição (ex.: obrigatórios na submissão) | 422 | `DomainValidationException` |
| Erro inesperado | 500 | Handler global (log + traceId) |

---

## 6. Portal (MVC / Razor / jQuery)

- **Página:** a view Razor monta o layout. Os dados trafegam em JSON entre o JS e o controller MVC, que repassa para a API via `DownstreamApiHelper` (token e perfil do usuário).
- **Proxy de erro:** quando a API retorna erro, o `DownstreamApiHelper` já escreve status e corpo na resposta. A action devolve `EmptyResult` e não escreve de novo.
- **Segurança:** POST, PUT e DELETE com `[ValidateAntiForgeryToken]`, `@Html.AntiForgeryToken()` na view e o header `RequestVerificationToken` no JS.
- **Formulários:** os campos são definidos num lugar só (classe de definição do formulário). O `name` do campo é o nome da propriedade da API.
- **Permissões:** toda URL nova (incluindo a rota padrão `/<Area>`) precisa da permissão `frontend` e do vínculo com os perfis, entregues no script SQL da feature. Itens de menu usam `Type = 'menu'`.
- **Layout do portal:**
  - Bootstrap 5, fonte Montserrat, verdes Deloitte `#86BC25` / `#26890D`.
  - `required-label` para campo obrigatório.
  - SweetAlert2 para confirmação e alerta; Select2 para busca.
  - Ícones do Bootstrap Icons.
- **JS:**
  - Um arquivo por tela em `wwwroot/js/<area>/`, mais um `<area>-common.js` para utilitários.
  - Sem script inline extenso na view.
  - Textos vindos da API sempre escapados antes de virar HTML.

---

## 7. Banco de dados e scripts

- A solução **não usa migrations**. O schema é versionado em scripts em `Scripts/<Modulo>/`:
  - nomeados `NN_descricao.sql`, na ordem de execução;
  - **idempotentes** (`IF OBJECT_ID(...) IS NULL`, `IF COL_LENGTH(...) IS NULL`), podendo rodar mais de uma vez;
  - salvos em **UTF-8 com BOM**;
  - acompanhados de um `README.md` com a ordem de execução e a instrução para o DBA.
- O DEV é atualizado pelo time. HML e PRD pelo DBA, a partir dos scripts do repositório.
- Identificadores de tabela e coluna sem acento nem espaço.
- Colunas de negócio de formulários com rascunho são `NULL`. A obrigatoriedade é validada na regra de negócio.
- Toda tabela de negócio tem `Id`, `CreatedDate`, `ModifiedDate`, `ExclusaoLogica`, criado por e modificado por.
- Índice para os filtros da listagem principal.

---

## 8. Nomenclatura

- **Idioma:**
  - Termos de negócio em português, como o negócio fala (`Solicitacao`, `Submeter`, `ExclusaoLogica`).
  - Sufixos técnicos em inglês (`Command`, `Query`, `Handler`, `Repository`, `Response`, `Configuration`).
- Classes e métodos em PascalCase; variáveis e parâmetros em camelCase; métodos assíncronos terminam em `Async`.
- JSON da API em camelCase (padrão do ASP.NET Core).
- Arquivo com o mesmo nome da classe principal.

---

## 9. Logs, erros e observabilidade

- Log estruturado, com argumento: `_logger.LogInformation("Solicitação {Id} submetida", id)`.
- A mensagem descreve a operação real. Nada de texto copiado de outra feature.
- `LogWarning` para falha de validação ou regra; `LogError` só para erro inesperado (com a exceção).
- Proibido `Console.WriteLine` em código de produção.
- Dado pessoal ou sensível não vai para o log.

---

## 10. Segurança

- Autenticação via Azure AD, em todos os endpoints.
- A identidade sempre vem do token. Dados como criador e responsável nunca vêm do corpo da requisição.
- Autorização por perfil e por ownership nos dados.
- Segredos fora do repositório (configuração do ambiente / cofre).
- Pacote novo: aprovação do Tech Lead, com checagem de **licença** e de vulnerabilidades.
- **AutoMapper:** não é usado em código novo. Mapeamento explícito (princípio 3).
- **MediatR:** permitido conforme este documento, até decisão de arquitetura em contrário.

---

## 11. Checkpoint de desenho

**O que é:** uma conversa de até 15 minutos **antes de codar**, para validar o desenho de algo que ainda não tem padrão.

**Quando é obrigatório:**
- módulo novo;
- padrão novo (forma de validar, mapear, tratar erro, organizar pastas);
- pacote ou biblioteca nova;
- mudança de camadas ou de referências entre projetos;
- integração nova com outro sistema.

Funcionalidade que **segue este documento** não precisa de checkpoint.

**Como funciona:**
1. Quem vai implementar mostra a estrutura de pastas e arquivos, os tipos de cada caso de uso, o fluxo de uma requisição, as referências entre projetos e as dependências novas. Vale rascunho, desenho ou um PR esqueleto só com assinaturas.
2. Três perguntas guiam a conversa:
   - Qual a alternativa mais simples, e por que não ela?
   - Como isso será testado?
   - O que acontece quando entrar um campo ou um caso de uso novo?
3. O resultado é um destes:
   - **aprovado**;
   - **aprovado com ajuste** (anotado na task);
   - **vira ADR** (decisão irreversível ou que diverge deste documento).

Se não houver resposta em até 1 dia útil, segue o desenho proposto e isso é registrado na task.

---

## 12. Testes

Mínimo por funcionalidade:
- Testes unitários da entidade: cada transição de estado válida e inválida, e as regras de obrigatoriedade.
- Teste de handler para ownership (outro usuário recebe NotFound).
- Teste de validator para as regras de formato relevantes.

Boas práticas:
- Nome no formato `Metodo_Cenario_ResultadoEsperado`.
- Testes independentes de banco real e de sistemas externos (usar dublês).

---

## 13. Pull Request

- PR pequeno e focado: uma funcionalidade ou correção. Acima de ~400 linhas de código de produção, considere dividir.
- Vinculado ao item de trabalho no Azure DevOps.
- Descrição com o que mudou, como testar e o checklist abaixo.

```
- [ ] Segue o documento de Padrões e Práticas (ou divergência aprovada no checkpoint: link)
- [ ] Regra de negócio na entidade; handler orquestra; controller fino
- [ ] [Authorize] + ownership + identidade vinda do token
- [ ] Validação no Command; erros por campo; status 400/404/409/422 corretos
- [ ] Configuração EF + script SQL idempotente (UTF-8 com BOM) em Scripts/<Modulo>
- [ ] Listagem paginada no banco, sem registros excluídos
- [ ] Permissões frontend/menu no script (quando há tela nova)
- [ ] Testes da entidade, do ownership e dos validators
- [ ] Logs estruturados; sem Console.WriteLine; sem dado sensível em log
```

---

## 14. Código existente

- Funcionalidades anteriores a este documento são adequadas **progressivamente**, quando forem alteradas ou por itens de backlog técnico.
- Código novo **sempre** segue este documento, mesmo dentro de um módulo antigo.
- Ao alterar código antigo, prefira mudanças mínimas e seguras. Não misture refatoração ampla com entrega de funcionalidade no mesmo PR.

---

## 15. Evolução deste documento

- Mudanças são propostas por PR neste arquivo (ou na página do wiki), com o motivo.
- O Tech Lead aprova; decisões irreversíveis viram ADR.
- Cada mudança relevante incrementa a versão no cabeçalho.
