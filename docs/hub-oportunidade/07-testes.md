# Testes

Versão: 16/11/2026

[[_TOC_]]

## 1. Visão geral

| Teste | O que cobre | Onde |
|---|---|---|
| Compilação | Os 13 projetos `.csproj` versionados | `dotnet restore --ignore-failed-sources` e `dotnet build --no-restore` em cada projeto |
| JavaScript | Sintaxe dos JS da tela | `node --check` em cada arquivo de `DataEntry.Presentation.MVC/wwwroot/js/hub/` |
| Roteiro automático da API | CRUD, splits, regras do submit, perfis, abas, anexos, comentários, Team Member, etapa atual e listagem | `HUB-Oportunidade/testes/testar-api-hub.ps1` (seção 2) |
| Cenários de banco | Cada script duas vezes, rollback e reaplicação, inventário | Seção 3 |
| Roteiro manual | Tela por perfil e por aba | Seção 4 e [checklist-tela-campos.md](../../HUB-Oportunidade/testes/checklist-tela-campos.md) |

Não há testes automatizados de unidade da entidade e das regras: a conferência é o roteiro da API, os cenários de banco e o roteiro
manual.

## 2. Roteiro automático da API

### 2.1 Pré-requisitos

- API rodando em **Debug** (o roteiro usa o cabeçalho `X-Debug-User-Email`, que só existe no build DEBUG), apontando para um banco de
  teste com os scripts aplicados. Para rodar local, configure a conexão `DefaultConnection` da API (por variável de ambiente) para um
  banco LocalDB de teste.
- Windows PowerShell 5.1 ou PowerShell 7.
- Para os casos que gravam direto no banco (`-SqlBanco`): `sqlcmd` no PATH.
- Usuários de teste existentes no cadastro de usuários: um sem perfil HUB e, para os casos do HUB, um com Central de Cadastro (e,
  opcionalmente, um Administrador).

### 2.2 Parâmetros

| Parâmetro | Obrigatório | Padrão | Uso |
|---|---|---|---|
| `-Email` | Sim | - | Usuário sem perfil HUB (por exemplo, Executivo) |
| `-BaseUrl` | Não | `https://localhost:61764` | Endereço da API |
| `-OutroEmail` | Não | `ninguem.teste@empresa.com` | Usuário sem acesso, para os casos de 404 e 403 |
| `-EmailHub` | Não | vazio | Usuário com o perfil Central de Cadastro; sem ele, os casos do HUB são pulados |
| `-EmailAdmin` | Não | vazio | Usuário com o perfil Administrador |
| `-PessoaValida` | Não | o `-Email` | E-mail que existe no cadastro de usuários (pesquisa de pessoas) |
| `-IdLegado` | Não | 0 | Id de um rascunho do `-Email` com valores antigos, para o caso de dado legado |
| `-SqlServidor` | Não | `(localdb)\MSSQLLocalDB` | Servidor para os casos que preparam dados por SQL |
| `-SqlBanco` | Não | vazio | Banco de teste; habilita os casos que gravam direto no banco |
| `-Limpar` | Não | desligado | No fim, exclui os rascunhos criados e lista as submetidas (submetida não sai pela API) |
| `-ModoRelease` | Não | desligado | Contra uma API em Release: confere que o cabeçalho de teste é ignorado (401 sem token) e que o Swagger não o oferece |

O perfil vai no cabeçalho `X-User-ProfileId`, como o portal envia.

### 2.3 Como rodar

```powershell
cd HUB-Oportunidade\testes
.\testar-api-hub.ps1 -Email usuario@empresa.com
.\testar-api-hub.ps1 -Email usuario@empresa.com -EmailHub central@empresa.com -PessoaValida usuario@empresa.com -SqlBanco BANCO_DE_TESTE -Limpar
.\testar-api-hub.ps1 -Email usuario@empresa.com -BaseUrl https://servidor-da-api -ModoRelease
```

Toda solicitação criada tem o título começando com `ZZTESTE-`, fácil de achar e de limpar. No fim, o roteiro mostra
"Resultado: N OK, M falha(s)", a lista das falhas e os Ids criados.

### 2.4 O que o roteiro cobre

| Seções | Assunto |
|---|---|
| 1 a 9 | Rascunho, splits, submit com pendências, formato (400), submit completo, exclusão, acesso de outro usuário, listagem, filtros, resumo e listas |
| 10 a 18 | Listas do KYC-BCK, Número da Oportunidade, status das abas e campos do HUB, etapa atual, DRMS existente, pessoas, Basic Information, split e Framework, predecessora |
| 19 a 25 | Coleções da split, data do BCK, Recurring e Competidor, Stage antes do primeiro salvar, documento pelo tipo, anexos BCK e QSA, dado antigo |
| 26 a 31 | Edição depois do submit, Independência, Riscos, Orçamento, tipo de solicitação e etapas aplicáveis, listagem |
| 32 a 39 | Comentários, Team Member, validação do DRMS, Status da solicitação, Responsável Hub, exportação, condições da Independência, acesso do Team Member |
| 40 a 46 | KYC-BCK (GUP, CPF, Pesquisa QSA, dados BCK), campos de texto das abas, aba Não aplicável e sub-steps 2 a 4 sem dados de quem não é HUB, Validação do HUB com valores antigos, IMO/SGO e Referral |

### 2.5 Falhas esperadas em banco local

"Lista X com opções" falha num banco local sem as listas do ambiente (por exemplo `TipoRequisicao` sem texto): é falta de carga, não
erro da API. No DEV, a mesma falha é real.

## 3. Cenários de banco

Os scripts são testados como carga de produção, num SQL Server local com nível de compatibilidade 120, em três cenários:

| Cenário | Banco de partida | O que roda |
|---|---|---|
| Vazio | Banco sem nada do formulário | Ordem única de 01 a 56 (`Scripts/Commit`) |
| Parcial | Banco com os scripts 01 a 52 e solicitações gravadas, como QA/HML antes do pacote de 24/11 | 53 a 56 |
| Parcial 56 | Banco com os scripts 01 a 55 e solicitações gravadas, como o DEV e QA/HML com o pacote de 24/11 | só o 56 |
| DEV | Banco montado com a estrutura, as listas e os dados exportados do DEV, alinhado até o 44 | 45 a 49 |

Método:
1. Cada script roda **duas vezes**. A segunda execução não pode mudar nada: o executor compara o inventário
   (`07_inventario_ambiente_hub.sql`) e uma assinatura de dados (checksum de todas as tabelas dos schemas `HUB`, `Identity` e
   `Opportunity` e das funções do HUB) antes e depois da segunda execução.
2. Depois, a **sequência inteira** roda de novo e também não pode mudar nada (pega um script que desfaça o efeito de outro posterior).
3. Cada script precisa terminar sem erro e com a grade de conferência no esperado (falhas = 0).
4. A conferência única `Scripts/conferencia-pacote-hub.sql` roda antes e depois de cada cenário sem erro, e a grade 3 diz o trecho certo
   ("Ambiente sem o formulário", "Como QA/HML hoje", "Como o DEV hoje" e, depois, "Todos os scripts estão aplicados").
5. Com a opção de rollback: no parcial, `Scripts/Rollback` do 49 ao 26 (cada um duas vezes), com o inventário igual ao de antes do 26, e
   reaplicação com o inventário igual ao de depois do 49; no DEV, o mesmo do 49 ao 45 e do 49 ao 26; no vazio, do 49 ao 01 e reaplicação.
   O checksum dos dados muda só nas tabelas em que o rollback devolve linhas, porque elas voltam com outro Id.
6. No fim, o inventário de cada cenário é comparado com `inventario-esperado.txt` pelo `comparar_inventario.ps1`: zero diferença não
   explicada.

Quando um script muda, o `inventario-esperado.txt` e o `diferencas-explicadas.txt` são atualizados no mesmo commit.

## 4. Roteiro manual por perfil e por aba

Preparar três usuários: **Executivo** (perfil 2), **Central de Cadastro** (perfil 3) e um terceiro incluído como **Team Member
Read-Only**. Em cada passo: salvar, F5 e conferir que voltou igual. Campo a campo: [checklist-tela-campos.md](../../HUB-Oportunidade/testes/checklist-tela-campos.md).

### 4.1 Executivo

| # | Aba | Passo | Esperado |
|---|---|---|---|
| E1 | Cabeçalho | Abrir Nova solicitação sem escolher o tipo | Formulário e botões de salvar bloqueados |
| E2 | Cabeçalho | Escolher "Oportunidade Local" | Formulário liberado; Status da criação, Status da solicitação e Responsável Hub em cinza |
| E3 | Dados Gerais | Informar CNPJ de cliente cadastrado | Nome do cliente e GUP preenchidos pela consulta |
| E4 | Dados Gerais | DRMS existente = Sim | Número do DRMS aparece; Validação do HUB em cinza; KYC-BCK, Independência e Risco-DRMS com selo Não aplicável |
| E5 | Dados Gerais | DRMS existente = Não, confirmar o aviso | Número apagado; abas voltam a aplicáveis |
| E6 | Dados Gerais | "A oportunidade já foi criada?" = Sim | Basic Information, Split Information e Opportunity Details Não aplicável e somente leitura, com o aviso de que o preenchido nelas não será gravado; Related Details editável |
| E7 | Basic Information | Stage diferente dos iniciais antes do primeiro salvar | Recusado com a mensagem do Stage |
| E8 | Split Information | Incluir duas splits com soma diferente do total e submeter | 422 marcando as splits |
| E9 | Related Details | Incluir um Team Member Read-Only | Membro gravado; o mesmo usuário duas vezes é recusado |
| E10 | Todas | Submeter com obrigatório vazio | Pendência marcada no campo, na aba e no sub-step |
| E11 | Todas | Completar e submeter | Detalhes da submetida; Status da solicitação "Aguardando atendimento" |
| E12 | Dados para Oportunidade | Editar a submetida | Aba 1 somente leitura |
| E13 | KYC-BCK | Incluir cliente adicional e pesquisa adicional | Gravados; status, Pesquisa QSA, dados BCK e anexos BCK/QSA em cinza; CPF mascarado |
| E14 | Independência | Marcar condição diferente de "Nenhuma", preencher DESC e Link do DCCS | Gravados; Ação a ser tomada não aparece; status e Dados DCCS em cinza |
| E15 | Risco-DRMS | Informar riscos e enviar anexo PDF | Risco Final calculado; anexo com data e hora |
| E16 | PAF-Engagement | Informar Reembolso e Número de envio da PAF | Gravados; status não aparecem |
| E17 | Comentários | Incluir comentário | Aparece no painel com o horário de Brasília |
| E18 | Listagem | Filtrar por etapa e exportar | Excel com o resultado do filtro |

### 4.2 Central de Cadastro

| # | Aba | Passo | Esperado |
|---|---|---|---|
| C1 | Listagem | Abrir uma submetida do Executivo (com projeto em comum ou como Team Member) | Detalhes com o botão Editar |
| C2 | Cabeçalho | Atribuir o Responsável Hub | Status da solicitação passa a "Em atendimento" |
| C3 | Dados Gerais | Com DRMS existente = Sim, Validação do HUB = Reprovado | KYC-BCK, Independência e Risco-DRMS aplicáveis; etapa em KYC-BCK |
| C4 | Dados Gerais | Validação do HUB = Aprovado | As três abas Não aplicável; Risco do cliente e do trabalho desabilitados; etapa segue para PAF-Engagement |
| C5 | Dados para Oportunidade | Alterar um campo da aba 1 na submetida deixando obrigatório vazio | 422 com os obrigatórios do submit |
| C6 | KYC-BCK | Marcar BCK = Finalizado sem os dados BCK | 422 com a lista de pendências |
| C7 | KYC-BCK | Preencher dados BCK, anexar BCK e marcar QSA como não aplicável; Finalizado | Gravado; etapa avança |
| C8 | Independência | DCCS = Finalizado com condição marcada e sem Dados DCCS | 422 pedindo os Dados DCCS |
| C9 | Risco-DRMS | DRMS = Finalizado com risco acima de Normal e sem PMR | 422 pedindo o anexo PMR |
| C10 | PAF-Engagement | Engagement = Finalizado sem Proposta Final e Aceite do cliente | 422 pedindo os anexos |
| C11 | Todas | Todos os status em Finalizado ou N/A | Etapa atual "Concluída" na listagem |
| C12 | Abas Não aplicável | Editar campo de aba Não aplicável | Permitido para a Central |
| C13 | Related Details | Alterar o Team Member na submetida | Gravado |

### 4.3 Team Member Read-Only

| # | Passo | Esperado |
|---|---|---|
| R1 | Abrir a solicitação pela listagem | Vê a solicitação, sem Editar nem Excluir |
| R2 | Tentar salvar pela API ou enviar anexo | 409 "acesso somente leitura" |
| R3 | Incluir comentário | Permitido |

### 4.4 Tipos de solicitação

| # | Tipo | Esperado |
|---|---|---|
| T1 | Client retention | Independência e PAF-Engagement Não aplicável; sub-steps 2 a 4 Não aplicável; sem a pergunta "já foi criada?"; Status da criação "Não aplicável" |
| T2 | Reavaliação do DRMS, Abertura = Não | Exige o Número do engagement de origem; só Dados para Oportunidade e Risco-DRMS aplicáveis |
| T3 | Reavaliação do DRMS, Abertura = Sim | Todas as abas aplicáveis |
| T4 | Engagement filho e Aditivo | Exigem o número do engagement; com DRMS existente, todas as abas continuam aplicáveis |
