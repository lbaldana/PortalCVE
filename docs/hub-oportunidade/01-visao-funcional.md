# Visão funcional

Versão: 16/11/2026

[[_TOC_]]

Este documento descreve o comportamento do formulário como está no código. Cada regra cita a classe ou o arquivo onde ela está,
para quem precisar confirmar. Caminhos relativos à raiz do repositório.

## 1. Jornada da solicitação

::: mermaid
graph LR
    N["Nova solicitação"] --> R["Rascunho"]
    R -->|Salvar rascunho| R
    R -->|Excluir| X["Excluída (lógica)"]
    R -->|Submeter| S["Submetida: Aguardando atendimento"]
    S -->|HUB define o Responsável Hub| E["Em atendimento"]
    E -->|HUB marca os status das abas 2 a 5| E
    E -->|Todas as abas aplicáveis Finalizado ou N/A| C["Etapa atual: Concluída"]
:::

1. **Nova solicitação.** O usuário abre `/FormularioSolicitacao/Novo`. Sem o **Tipo de solicitação** o restante do formulário e os
   botões de salvar ficam bloqueados (`aplicarTipo` em `hub-form.js`). Valores padrão de uma solicitação nova: Stage Identified,
   Primary Geography Brazil, Contracting Currency `BRL - Brazilian Real`, Orals Anticipated No, RFP Process No e Status da criação
   Inicial.
2. **Rascunho** (situação 1). "Salvar rascunho" grava sem cobrar obrigatórios. Antes do primeiro salvar, o Stage só pode ser
   Identified, Contacted, Qualified ou Request to Propose (`GravacaoOportunidade.ConferirStageNaCriacao`). O rascunho pode ser
   editado, submetido e excluído (exclusão lógica: some da lista e nada é apagado).
3. **Submeter.** A API confere os obrigatórios do submit (`HUBOpportunityRules`) e se cada valor de lista existe na lista atual
   (`GravacaoOportunidade.ConferirListasAsync`). Desde 26/11, com "Cliente consta no DESC?" = Sim, "DCCS existente?" = Não e condição
   marcada, o envio também cobra Número, Data Início, Data Fim, Analista e, desde 27/11, as descrições PT e EN (o Link do DCCS não é cobrado) (aba Independência aplicável e DCCS não Finalizado nem
   N/A; `HUBOpportunityRules.DccsDoExecutivoPendentes`). Se faltar algo, responde 422 com a lista de campos e a tela marca cada campo, a aba e o
   sub-step. Se passar: situação 2 (Submetida), data de submissão gravada e **Status da solicitação = Aguardando atendimento**
   (`HUBOpportunity.Submeter`). Submetida não volta a rascunho e não pode ser excluída.
4. **Atendimento pelo HUB.** O HUB atribui o **Responsável Hub**; se o Status da solicitação ainda está "Aguardando atendimento", ele
   passa sozinho a "Em atendimento" (`HUBOpportunity.Alterar`). O HUB preenche as abas 2 a 5 e os status de cada uma. O executivo
   continua alterando os campos dele nas abas 2 a 5 aplicáveis; a aba 1 fica somente leitura para ele, exceto com o Status da solicitação =
   Pendente Engagement Team (abaixo).
5. **Finalização.** Cada aba termina quando o HUB marca o status principal como **Finalizado** (seção 5). Quando todas as abas
   aplicáveis estão com os status Finalizado ou N/A, a etapa atual da listagem passa a **Concluída**.

Observações:
- O **Status da solicitação** (Aguardando atendimento, Em atendimento, Suspensa, Cancelada, Concluída e, desde 26/11, Pendente Engagement
  Team) é informativo: não trava nada (`HUBEtapas`, comentário do `StatusAtendimento`), exceto Pendente Engagement Team na submetida, que
  libera a aba 1 para o Executivo (abaixo). O HUB o altera à mão.
- **Pendente Engagement Team** (desde 26/11): a Central devolve a solicitação ao Executivo, no rascunho ou na submetida. A lista mostra um selo
  lilás (no rascunho, junto do selo "Rascunho"); a solicitação mostra um aviso conforme a situação, com o botão "Abrir Comentários": no
  rascunho, alterar, registrar nos Comentários, salvar e submeter; na submetida, alterar o que foi pedido em qualquer aba e registrar nos
  Comentários. O salvar não exige comentário e o status não muda sozinho (nem ao submeter): a Central confere e muda.
- **Aba 1 na submetida com Pendente Engagement Team** (desde 26/11, `HOM-123`, `HUBOpportunity.Aba1PeloEngagementTeam`): o criador e o Team
  Member Read/Write alteram a aba Dados para Oportunidade e as 5 sub-abas como no rascunho (inclusive splits e Team Member), além das abas 2 a
  5. Continuam com a Central: os campos de `HUBCamposRestritos` (Status da solicitação, Responsável Hub, Status da criação, Validação do HUB e
  os demais), o ID Oportunidade (só pelo Salvar ID; com "A oportunidade já foi criada?" = Sim sem o ID, o salvar pede o número à Central), a
  troca do Tipo de solicitação de ou para Engagement filho e, no Engagement filho, os Dados Gerais que ela preenche (D-75). Cada salvar nesse estado confere a aba 1 como no submit
  (obrigatórios, listas e datas; a Central continua conferindo só quando altera a aba 1). Read-Only e Detalhes: sem edição. Quando a Central
  muda o status, a aba 1 volta a ser só leitura para o Executivo; nada é apagado.
- A situação do registro (`StatusSolicitacao`) só assume 1 (Rascunho) e 2 (Submetida). Os valores 3 a 7 do
  `HUBOpportunityStatusEnum` estão reservados e nenhum código os grava.
- Depois do submit várias pessoas editam a mesma solicitação. Se a tela foi carregada antes de outra gravação, o salvar é recusado
  com "Esta solicitação foi alterada por outra pessoa. Atualize a página (F5)" (`HUBOpportunity.ConferirVersaoLida`). Desde 26/11 vale também
  no rascunho quando quem salva é a Central ou o Administrador (o Executivo no rascunho segue sem a conferência).

## 2. Estrutura da tela

| Parte | Conteúdo |
|---|---|
| Cabeçalho | Tipo de solicitação, Status da criação da oportunidade, Status da solicitação e Responsável Hub; depois de criada, solicitante, data de criação e Número da Oportunidade |
| Aba 1. Dados para Oportunidade | Cinco sub-steps (abaixo) |
| Aba 2. KYC-BCK | Status BCK; cliente e GUP; clientes adicionais, pesquisas adicionais e Pesquisa QSA; dados da solicitação BCK (número, datas e analista); anexos BCK e QSA |
| Aba 3. Independência & Conflitos | Status DESC, SRM e DCCS; condições da Independência (várias opções); DESC (cliente consta no DESC?, data da pesquisa, Link e ID do SRM, Nome do LCSP, Ação a ser tomada); DESC/SRM; descrição da oportunidade em português e inglês; Dados DCCS e Link do DCCS; anexos |
| Aba 4. Risco-DRMS | Status PMR e DRMS; Risco do cliente, Risco do trabalho e Risco Final (calculado: o maior dos dois); dados do DRMS; anexos |
| Aba 5. PAF-Engagement | Status Proposta, PAF e Engagement; Número de envio da PAF e Número do engagement criado; Reembolso das despesas; anexos; texto livre |
| Comentários | Aba vertical na borda direita, disponível em qualquer aba |
| Rodapé | Cancelar, Anterior, Próximo (em Detalhes), Excluir (rascunho), Editar (em Detalhes), Salvar rascunho (Salvar na submetida), Salvar e continuar, Submeter |

Sub-steps da aba 1:

| Sub-step | Conteúdo |
|---|---|
| 1 Dados Gerais | Oportunidade (Abertura de novo engagement?, Número do engagement de origem, A oportunidade já foi criada?, Número da Oportunidade, Número do engagement pai ou a ser aditivado); Dados do Cliente (tipo e número do documento, nome do cliente, consulta ao cadastro); DRMS (DRMS existente, Número do DRMS, Validação do HUB e comentário); Responsáveis Hub (Riscos e Finance); Retorno da integração (Número da Oportunidade, status da oportunidade, engagement criado) |
| 2 Basic Information | Opportunity Leader, nome e descrição, Stage, Probability (sugerida pelo Stage, editável), motivo e comentário do encerramento, Source of Opportunity (com Alliance Partner e campos de Referral), Opportunity Type e predecessora, conta, valores e faturamento (moeda, total, Billing Arrangement, IMO/SGO, Recurring), datas e Eligible for Renewal |
| 3 Split Information | Splits da oportunidade (1..N), cada uma com classificação, responsáveis, valor, service levels em cascata, entidade e local, distribuição Advise/Implement/Operate, recorrência e coleções (Cross Business Offering, External Subcontractor, Growth Platforms e Asset) |
| 4 Opportunity Details | Additional Opportunity Information (inclui Framework Agreement), Key Dates e Additional Account Information (Engagement Industry e Sector em cascata) |
| 5 Related Details | Competidor, Tags, Get to Green (Relationships, Brand, Team, Solution, Pricing e Orals) e Team Member |

As telas são: **Lista** (`Index`), **Nova**, **Edição** e **Detalhes** (todas em `Formulario.cshtml`). Detalhes é somente leitura e
mostra o botão Editar para quem ainda pode alterar.

## 3. Tipos de solicitação

Lista `TipoRequisicao` (script 26, `MUD-98`). O tipo é comparado com maiúsculas e minúsculas exatas: um valor antigo parecido
(por exemplo "Client Retention") segue o fluxo completo (`HUBEtapas.EhTipo`).

| Tipo | Regra própria |
|---|---|
| Oportunidade Local | Fluxo completo |
| Oportunidade referida | Fluxo completo |
| Reavaliação do DRMS | Exige "Abertura de novo engagement?". Com Não, exige o Número do engagement de origem e reduz o fluxo (seção 4) |
| Client retention | Sem Independência e sem PAF-Engagement; sub-steps 2 a 4 Não aplicável; sem a pergunta "A oportunidade já foi criada?" |
| Engagement filho | Exige o Número do engagement pai (da Central de Cadastro; o Executivo não vê, ver abaixo). Opportunity Type sempre Expand (25/11). "A oportunidade já foi criada?" é opcional e só aparece já respondida Sim (25/11: a Central cria a oportunidade do filho); sem resposta, fluxo completo. DRMS existente não desliga nenhuma aba |
| Aditivo | Exige o Número do engagement a ser aditivado. Opportunity Type sempre Expand (25/11). DRMS existente não desliga nenhuma aba |

Trocar o tipo apaga o número que deixou de valer; a tela avisa antes e a API também limpa ao gravar
(`HUBOpportunity.AplicarRegrasDerivadas`).

Ícone "i" ao lado do rótulo "Tipo de solicitação" (25/11): explica cada tipo com os textos da área (ajustes de 23/11).

**Engagement filho sem os Dados Gerais para o Executivo (25/11, documento das áreas):** no rascunho (Novo e Editar), o Executivo e o Team
Member não veem Número do engagement pai, Tipo de documento, Número do documento, Nome do cliente, "Será utilizado um DRMS existente?" e os
campos do DRMS; os títulos das seções somem junto. O submit do Executivo (pela tela ou por Id) não exige nem confere esses campos, e valor
antigo fora da lista não bloqueia. Os valores já gravados continuam gravados. Central de Cadastro e Administrador veem e são cobrados como
antes; Detalhes e a solicitação submetida mostram os campos para todos. A lista é a do dicionário (coluna "Oculto ao executivo quando") e a
da API (`HUBOpportunityRules.OcultosDoExecutivoNoFilho`).

**CPF das grades do KYC-BCK (25/11):** nas Pesquisas adicionais e na Pesquisa QSA, o CPF segue a regra do CPF dos Dados Gerais: ao sair do
campo, vermelho e "Número de CPF inválido."; o rascunho salva; o submit recusa com "Número do documento inválido para CPF." na linha; na
solicitação submetida, o salvar recusa. Na Pesquisa QSA, o CPF é obrigatório ao salvar e tem até 11 dígitos.

**Opportunity Type no Engagement filho e no Aditivo (25/11):** sempre Expand. A tela marca Expand e trava New e Renew no rascunho (e quando a
Central troca o Tipo de uma submetida); a Predecessor Opportunity aparece e é obrigatória no submit. A API grava Expand no rascunho desses
tipos, fora do fluxo reduzido (`HUBOpportunity.Alterar`). A submetida mantém o valor gravado: a Central troca, se precisar. Trocar para outro
tipo destrava e mantém o valor. Consulta das já gravadas: `Scripts/HUB/sustentacao/11_engagement_filho_aditivo.sql`.

## 4. Matriz de aplicabilidade

Fonte única no servidor: `HUBEtapas.Aplicavel` (`DataEntry.Opportunity/Domain/Entities/HUB/HUBEtapas.cs`). Espelho na tela:
`aplicabilidade()` em `DataEntry.Presentation.MVC/wwwroot/js/hub/hub-form.js`. A mesma regra vale para a etapa atual, a faixa da
listagem, a regra do Finalizado, a trava de campos e os anexos.

### 4.1 Abas 2 a 5 por tipo (sem DRMS existente)

| Tipo | KYC-BCK | Independência | Risco-DRMS | PAF-Engagement |
|---|---|---|---|---|
| Oportunidade Local, Oportunidade referida, Engagement filho, Aditivo (e tipo vazio ou antigo) | Aplicável | Aplicável | Aplicável | Aplicável |
| Client retention | Aplicável | Não aplicável | Aplicável | Não aplicável |
| Reavaliação do DRMS com Abertura de novo engagement = Sim | Aplicável | Aplicável | Aplicável | Aplicável |
| Reavaliação do DRMS com Abertura = Não | Não aplicável | Não aplicável | Aplicável | Não aplicável |
| Reavaliação do DRMS sem resposta da Abertura | Aplicável | Aplicável | Aplicável | Não aplicável |

### 4.2 Efeito do DRMS existente e da Validação do HUB

Com "Será utilizado um DRMS existente?" = Sim, exceto nos tipos Aditivo e Engagement filho (`HUBEtapas.DrmsDesliga`):

| Validação do HUB | KYC-BCK | Independência | Risco-DRMS | PAF-Engagement | Etapa atual |
|---|---|---|---|---|---|
| Vazia (aguardando o HUB) | Não aplicável | Não aplicável | Não aplicável | Segue o tipo | Fica em "Riscos: Aguardando a validação do HUB" |
| Aprovado | Não aplicável | Não aplicável | Não aplicável; Risco do cliente e do trabalho desabilitados na tela para todos | Segue o tipo | Segue para PAF-Engagement (ou Concluída) |
| Reprovado | Segue o tipo | Segue o tipo | Aplicável | Segue o tipo | Primeira aba aplicável pendente (em geral KYC-BCK) |

Nos tipos Aditivo e Engagement filho, o DRMS existente não deixa nenhuma aba Não aplicável. Nesses tipos, finalizar o DRMS exige a
Validação do HUB respondida (seção 5).

### 4.3 Sub-steps 2 a 4 (fluxo reduzido)

Os sub-steps **Basic Information, Split Information e Opportunity Details** ficam **Não aplicável** quando
(`HUBEtapas.FluxoReduzido`):
- "A oportunidade já foi criada?" = Sim; ou
- Tipo = Client retention; ou
- Tipo = Reavaliação do DRMS com Abertura de novo engagement = Não.

Efeitos:
- Para o **Executivo** (e qualquer perfil que não é HUB), os três sub-steps ficam **somente leitura**, inclusive incluir, editar e
  remover split. A API ignora o que vier desses campos e mantém o gravado (`HUBAbaNaoAplicavel.Restaurar` e
  `HUBCamposPorAba.SubStepsFluxoReduzido`).
- Para quem não é HUB, em edição, aparece abaixo da pergunta (ou do Tipo) o aviso "Basic Information, Split Information e
  Opportunity Details ficam Não aplicável: o que for preenchido nelas não será gravado". Ele some quando a condição deixa de valer.
- A **Central de Cadastro e o Administrador** continuam editando.
- Uma **aba** Não aplicável mostra o motivo no topo do painel (tipo de solicitação, DRMS existente aguardando a Validação do HUB ou
  aprovado) e, para quem não é HUB, que os campos ficam somente leitura e não são gravados. O selo "Não aplicável" fica no canto da aba.
- Os obrigatórios simples deixam de ser cobrados no submit, exceto o Tipo e a pergunta do DRMS existente, e os dados do cliente
  (tipo e número do documento e cliente) quando o tipo não tem a pergunta "já foi criada?". As regras de Dados Gerais continuam:
  número do engagement do tipo, Número da Oportunidade com "já foi criada?" = Sim e Número do DRMS com DRMS existente = Sim
  (`HUBOpportunityRules.Extras`).
- **Related Details** (sub-step 5) continua aplicável e editável.
- "Salvar e continuar" pula o que é Não aplicável.

A pergunta "A oportunidade já foi criada?" não existe em Client retention nem em Reavaliação sem novo engagement. No Engagement filho (25/11)
ela é opcional na API (`HUBEtapas.JaCriadaOpcional`) e a tela só a mostra quando já está respondida Sim; a resposta Sim que ainda não foi
gravada sai quando o tipo passa a Engagement filho. Com Sim, o Número da
Oportunidade é obrigatório no submit e é o mesmo dado do Número da Oportunidade do Retorno da integração (não pode repetir entre solicitações).

### 4.4 O que "Não aplicável" faz

- A aba ou o sub-step aparece com o selo "Não aplicável" e continua visível, com o valor gravado.
- Para quem não é HUB, fica somente leitura e a API mantém o valor gravado, sem erro (`HUBAbaNaoAplicavel`).
- Quem não é HUB não envia nem remove anexo de aba Não aplicável (400).
- A aba não entra na etapa atual nem na regra do Finalizado.
- A aplicabilidade é a do estado resultante do salvar: se o mesmo salvar torna a aba aplicável, ela já aceita os dados.

## 5. Status das abas, Finalizado e etapa atual

### 5.1 Status de cada aba

Só o HUB altera os status (`HUBCamposRestritos`). Opções (`HUBEtapas.Opcoes`, listas carregadas pelos scripts):

| Aba | Status | Opções |
|---|---|---|
| KYC-BCK | BCK (principal) | Inicial, Hub, Gerente, Emissão, Finalizado, N/A |
| Independência | DESC | Inicial, Hub, Gerente, Emissão, Finalizado, N/A |
| Independência | SRM | Inicial, Hub, Gerente, LCSP, Finalizado, N/A |
| Independência | DCCS (principal) | Inicial, Hub, Gerente, Emissão, Rework, Finalizado, N/A |
| Risco-DRMS | PMR | Inicial, Hub, Gerente, Emissão, Finalizado, N/A |
| Risco-DRMS | DRMS (principal) | Inicial, Hub, Gerente, Case Ativo, Erro DRMS, Draft proposta, Draft PAF, QRM, Sócio, Rework, Finalizado, N/A |
| PAF-Engagement | Proposta | Inicial, Hub, Gerente, Finalizado, N/A |
| PAF-Engagement | PAF | Inicial, Hub, Gerente, Sócio, Finalizado, N/A |
| PAF-Engagement | Engagement (principal) | Inicial, Hub, Gerente, Sócio, Finalizado, N/A |

Os status Proposta, PAF e Engagement só aparecem na tela para o HUB. Status fora das opções é recusado (400) quando muda.

### 5.2 Regra do Finalizado

Quando o HUB muda o **status principal** de uma aba **aplicável** para Finalizado, a API cobra os itens abaixo e, se faltar algum,
responde 422 com a lista de pendências (`HUBFinalizacao`, `GravacaoOportunidade.ConferirFinalizacaoAsync`). Salvar e submeter nunca
cobram estes itens. O asterisco "obrigatório para finalizar" só aparece para o HUB.

| Aba (status principal) | Campos exigidos | Anexos exigidos |
|---|---|---|
| KYC-BCK (BCK) | Número da solicitação BCK, Data da solicitação, Data de conclusão do BCK, Analista responsável | BCK e QSA, cada um anexado ou marcado como não aplicável pelo HUB |
| Independência (DCCS) | Status DESC e SRM preenchidos, condições da Independência, "Cliente consta no DESC?"; com condição marcada diferente de "Nenhuma": Número DCCS, datas e Analista DCCS; "DCCS existente?" = Sim: Número DCCS; "DCCS existente?" = Não: descrições da oportunidade em português e em inglês (desde 17/11; sem resposta, nada a mais). Com "Cliente consta no DESC?" = Sim e "DCCS existente?" = Não (desde 26/11): as descrições não são cobradas com só "Nenhuma". Desde 27/11: sempre que o Número DCCS é cobrado ("DCCS existente?" = Sim ou condição marcada), as duas descrições também são; o Link do DCCS não é obrigatório | DCCS - Resultado com "DCCS existente?" = Sim |
| Risco-DRMS (DRMS) | Status PMR preenchido, Risco do cliente e do trabalho; com DRMS existente, a Validação do HUB respondida | PMR, quando o Risco Final está acima de Normal |
| PAF-Engagement (Engagement) | Reembolso das despesas | Proposta Final e Aceite do cliente |

Tipo de anexo desativado no ambiente não é cobrado.

### 5.3 Etapa atual

Calculada no servidor por uma expressão única, usada no filtro e na coluna da listagem (`HUBEtapas.MontarCodigo`):
1. Rascunho sem nenhum status de aba preenchido: **Dados para Oportunidade**.
2. Senão, a primeira aba aplicável, na ordem KYC-BCK, Independência & Conflitos, Riscos e PAF-Engagement, que tem algum status
   diferente de Finalizado e N/A (vazio conta como pendente).
3. Riscos também fica pendente com DRMS existente sem a Validação do HUB, mesmo Não aplicável.
4. Nenhuma pendente: **Concluída**.

O texto mostrado é "Aba: status mais atrasado" (vazio aparece como "Não iniciado"), por exemplo "KYC-BCK: Hub" ou
"Riscos: Aguardando a validação do HUB". A faixa da listagem mostra cada etapa como Concluída, Em andamento (com o detalhe), Não
iniciado ou Não aplicável (com o motivo: tipo de solicitação ou DRMS existente). Conferência no banco:
`Scripts/HUB/sustentacao/08_etapa_e_status.sql`.

### 5.4 Status da criação da oportunidade

Lista: Inicial, Hub, Gerente, Emissão, Finalizado, Não aplicável. Enquanto está vazio ou Inicial, a API calcula
(`HUBOpportunity.AplicarStatusCriacao`):
- Não aplicável em Client retention e em Reavaliação sem novo engagement;
- Finalizado quando "A oportunidade já foi criada?" = Sim e há Número da Oportunidade;
- Inicial nos demais casos.

Depois que o HUB escolhe outro valor, só o HUB muda.

## 6. Perfis e permissões

O perfil é o escolhido no login (`UserProfileEnum`): **Administrador 1, Executivo 2, Central de Cadastro 3**. Para o HUB valem
Central de Cadastro e Administrador, confirmados no cadastro do usuário (`HttpPerfilUsuario`). No módulo, Administrador e Central de
Cadastro têm as mesmas permissões. O portal libera cada URL por perfil (`CustomAuthorizeFilter`); quem não tem as URLs do formulário
não abre a tela.

### 6.1 Quem vê cada solicitação

A Central de Cadastro e o Administrador (perfil escolhido no login e presente no cadastro) veem todas as solicitações não excluídas
(05/12). Os demais perfis seguem a regra da solicitação (`HUBOpportunityRepository.ComAcessoAsync`) e veem as solicitações não
excluídas:
- que ele criou;
- criadas por pessoas que estão em algum projeto em comum com ele (`Opportunity.OpportunitySecurityAccess`);
- em que ele é Team Member ativo;
- em que ele é o Responsável Hub (desde 17/11), com leitura e escrita, como um Team Member Read/Write; o que edita continua pelo perfil.

Fora disso a API responde 404. Team Member **Read-Only** que não tem outro acesso vê a solicitação, mas não salva, não submete, não
exclui, não envia nem remove anexo e não altera o Número da Oportunidade (409 com a mensagem de somente leitura). Pode incluir comentários.

### 6.2 Quem edita o quê

"Executivo" vale para qualquer usuário que não é HUB e tem acesso de edição (criador, projeto em comum ou Team Member Read/Write).

| Parte | Executivo no rascunho | Executivo na submetida | Central de Cadastro e Administrador | Team Member Read-Only |
|---|---|---|---|---|
| Cabeçalho: Tipo de solicitação | Edita | Vê | Edita | Vê |
| Cabeçalho: Status da criação, Status da solicitação, Responsável Hub | Vê (cinza) | Vê | Edita, em qualquer situação | Vê |
| Aba 1, sub-steps aplicáveis | Edita | Vê | Edita (na submetida, com os obrigatórios e as listas do submit) | Vê |
| Aba 1, sub-steps 2 a 4 Não aplicável | Vê | Vê | Edita | Vê |
| Validação do HUB e comentário da validação | Vê (cinza) | Vê | Edita | Vê |
| Responsáveis Hub e Retorno da integração (Dados Gerais; desde 23/11) | Não vê em Novo e Editar; em Detalhes, vê se preenchidos | Idem | Edita | Vê se preenchidos |
| Número da Oportunidade (botão Salvar número; desde 23/11 só do HUB; o criador informa o mesmo número em "Número da Oportunidade" com a oportunidade já criada) | Não | Não | Edita | Vê |
| Team Member | Edita | Vê | Edita, inclusive depois do submit | Vê |
| KYC-BCK: clientes adicionais, pesquisas adicionais e GUP correta (se divergente, desde 23/11) | Edita | Edita | Edita | Vê |
| KYC-BCK: confirmação "Confirma que foram inseridas todas as pessoas..." (desde 25/11; não obrigatória) | Edita | Edita | Edita | Vê |
| KYC-BCK: lápis da GUP (edição do cliente no portal; desde 25/11 só da Central) | Não vê | Não vê | Vê e usa | Não vê |
| KYC-BCK: status, Pesquisa QSA, dados da solicitação BCK, anexos BCK e QSA | Vê (CPF mascarado) | Vê (CPF mascarado) | Edita e vê o CPF completo; marca anexo como não aplicável | Vê (CPF mascarado) |
| Independência: condições, DESC, SRM, "DCCS existente?" e descrições | Edita | Edita | Edita | Vê |
| Independência: "DCCS existente?" gravada Não com o Número DCCS gravado (desde 24/11) | Vê | Vê | Edita | Vê |
| Independência: Número DCCS com "DCCS existente?" = Sim (desde 23/11, até a Central marcar o DCCS como Finalizado ou N/A) | Edita | Edita | Edita | Vê |
| Independência: Número, datas, Analista e Link do DCCS com "Cliente consta no DESC?" = Sim, "DCCS existente?" = Não e condição marcada (desde 26/11; até a Central marcar o DCCS como Finalizado ou N/A; Número, datas e Analista obrigatórios no envio e para finalizar, com as descrições PT e EN desde 27/11; Link opcional; vazio enviado não apaga o gravado) | Edita | Edita | Edita | Vê |
| Independência: status, Ação a ser tomada, datas, Analista e Link do DCCS (Link só da Central desde 24/11), e o Número DCCS nos demais casos (com Não, a Central abre o DCCS) | Vê (Ação a ser tomada não aparece) | Vê (Ação a ser tomada não aparece) | Edita | Vê (Ação a ser tomada não aparece) |
| Risco-DRMS: riscos | Edita | Edita | Edita | Vê |
| Risco-DRMS: Dados do DRMS (Número, datas e Reservado para texto; só Central desde 17/11) | Vê (cinza) | Vê (cinza) | Edita | Vê |
| Risco-DRMS: status PMR e DRMS | Vê | Vê | Edita | Vê |
| Risco-DRMS: "Case continuance?" e Número do DRMS anterior (desde 25/11; não obrigatórios; com Não o número fica oculto e gravado) | Vê | Vê | Edita | Vê |
| PAF-Engagement: Número de envio da PAF, Reembolso, texto livre | Edita | Edita | Edita | Vê |
| PAF-Engagement: status e Número do engagement criado | Não vê os status; vê o número | Idem | Edita | Idem |
| Anexos das abas 3 a 5 | Envia e remove | Envia e remove | Envia e remove | Baixa |
| Abas 2 a 5 Não aplicável | Vê | Vê | Edita | Vê |
| Comentários | Inclui | Inclui | Inclui | Inclui |
| Excluir | Só rascunho | Não | Só rascunho | Não |

A tela só reflete as regras: os campos do HUB são marcados com `data-perfil-edicao="central"` e ficam desabilitados para os demais.
A API aplica a regra de verdade: o valor que um perfil comum envia num campo do HUB é descartado e o gravado fica, sem erro
(`HUBCamposRestritos`). Depois do submit, o que o executivo envia fora das abas 2 a 5 também é descartado (`HUBCamposPosSubmit`).

## 7. Listas

Todas as listas suspensas vêm de `HUB.ERSOpcoesEscolha`, pelo nome interno (`NomeInterno`); o valor gravado na solicitação é o texto
da opção. Valor gravado que não está mais na lista aparece como "(valor anterior)": o rascunho salva; o submit recusa (422). Lista sem
nenhuma opção no ambiente não bloqueia o submit (a API registra no log). Listas em cascata usam `OpcaoPai` (por exemplo, Client
Service Level 1 a 4 e Local Client Service Level da split; Engagement Industry e Sector).

| Lista (`NomeInterno`) | Valores |
|---|---|
| `TipoRequisicao` | Oportunidade Local, Oportunidade referida, Reavaliação do DRMS, Client retention, Engagement filho, Aditivo |
| `StatusCriacaoOportunidade` | Inicial, Hub, Gerente, Emissão, Finalizado, Não aplicável |
| `StatusAtendimento` | Aguardando atendimento, Em atendimento, Suspensa, Cancelada, Concluída, Pendente Engagement Team (MUD-130) |
| `OportunidadeJaCriada`, `AberturaNovoEngagement`, `UtilizarDrmsExistente` | Sim, Não |
| `ValidacaoDrmsHub` | Aprovado, Reprovado (vazio = aguardando o HUB) |
| `TipoDocumento` | CNPJ (Matriz), CPF (Pes.Fis.), NIF (IWRF). CPF e CNPJ têm dígito verificador conferido no submit; NIF é livre |
| `StatusBck`, `StatusDesc`, `StatusSrm`, `StatusDccs`, `StatusPmr`, `StatusDrms`, `StatusProposta`, `StatusPaf`, `StatusEngagement` | Ver a seção 5.1 |
| `RiscoCliente`, `RiscoTrabalho` | Normal, Maior que o normal, Muito maior que o normal (Risco Final = o maior dos dois) |
| `TeamMemberPapelOportunidade` | None, Pursuit Coach, Pursuit Primary, Pursuit Support, Sales Executive, Referred by, Business Development Representative, Catalyst Coach, Growth Platform Manager / Channel Sales, Lead Sales Executive |
| `TeamMemberPapelSalesCredit` | None, Originator, Lead, Primary |
| `Tags` | 22 opções (seleção múltipla, gravada separada por "; ") |
| `IMO_SGO` | 7 opções (lista suspensa de uma opção) |
| `AnalistaResponsavelBck` | Analistas do BCK (lista do ambiente) |
| Listas da integração (`StageName`, `gCRM_*`, `CurrencyIsoCode` e outras) | Carregadas pelo script 04; taxonomia da split pela `MUD-03` |
| Get to Green (`G2G_Status`, `G2G_Incumbent`) | Carregadas pelo script 04 |

Probability (desde 23/11) é editável: trocar o Stage sugere o valor do Stage (Identified 0, Contacted 0, Qualified 10, Request to Propose 25,
Proposal Submitted 25, Orals 50, Verbal Commit 90, Closed Won 100, demais Closed 0, `HUBBasicInformation`); a API grava o valor enviado e
só calcula pelo Stage quando ele vem vazio.

## 8. Anexos

Regras do arquivo (`HUBAnexoRegras`): PDF, JPG/JPEG, PNG, Word (`.doc`, `.docx`), PowerPoint (`.ppt`, `.pptx`) e Excel (`.xls`, `.xlsx`, desde
17/11), até **15 MB** (desde 17/11), em todas as abas e no KYC-BCK. Exceção (23/11): o PAF draft aceita só Excel com macros (`.xlsm`); a
configuração de anexos devolve as extensões e a mensagem de cada tipo. A API
confere a extensão e o começo do conteúdo (assinatura do arquivo); nome sem caminho e sem caracteres reservados, até 255
caracteres. O arquivo fica no banco (`HUB.HUBOpportunityAnexoConteudo`). Remover é lógico. Anexos só depois do primeiro salvar.

| Aba | Tipos ativos (código) | Quem envia e remove |
|---|---|---|
| KYC-BCK | BCK (`BCK_BCKS`) e QSA (`BCK_QSA_EMPRESAS`) | Só o HUB; o HUB também marca o tipo como não aplicável |
| Independência & Conflitos | DESC - Pesquisa, SRM aprovado, DCCS - Resultado, DCCS - Ações (`IND_*`) | Quem pode editar a solicitação; aba Não aplicável só o HUB |
| Risco-DRMS | PMR, Proposta draft, PAF draft (só `.xlsm`), Memorando, DRMS aprovado e Calculadora de risco (aplicável T&T, opcional, desde 23/11; formatos padrão e `.xlsm` desde 24/11) (`RSC_*`) | Idem |
| PAF-Engagement | Proposta Final e Aceite do cliente (`ORC_*`) | Idem |

Cada tipo mostra o selo Anexado, Pendente ou Não aplicável. Três tipos antigos do KYC-BCK (SRM Aprovado, Resultado DCCS e Ações DCCS)
existem com `Ativa = 0` e não aparecem. A tela do KYC-BCK é mantida pelo time (`hub-anexos.js`) e hoje oferece só PDF, JPG e PNG.

## 9. Comentários

Painel lateral aberto pela aba "Comentários (n)" na borda direita. Quem tem acesso à solicitação lista e inclui comentários, em
qualquer situação, inclusive o Team Member Read-Only. Até 4000 caracteres, texto puro, sem edição nem exclusão. Grava nome, e-mail e
data (UTC; a tela mostra no horário de Brasília). API: `comentarios/list` e `comentarios/add`.

## 10. Team Member

Em Related Details. Cada linha tem pessoa (busca no cadastro de usuários), papel na oportunidade, participação, papel e percentual de
sales credit, acesso (Read-Only, padrão, ou Read/Write) e Team Admin. A coluna `Ativo` não aparece na tela: o membro incluído é
ativo e a tela devolve o valor gravado. Regras:
- membro ativo passa a ver a solicitação; Read-Only só visualiza;
- o mesmo usuário não pode aparecer duas vezes;
- pessoa nova precisa existir no cadastro de usuários;
- depois do submit só o HUB altera a lista;
- com a tag GIP, o submit exige um membro com papel Referred by.

## 11. Listagem e exportação

Tela `/FormularioSolicitacao`. Colunas: Nº, Número da Oportunidade, Tipo de solicitação, Status da criação, Responsável Hub, Título,
Cliente, Opportunity Leader, Valor total, Status da solicitação, Etapa atual e etapas, Atualizado em e Ações.

| Filtro | Valores |
|---|---|
| Busca | Número, documento, Número da Oportunidade, título ou cliente |
| Status | Rascunho, Submetidas (todas) ou um Status da solicitação |
| Etapa | Dados para Oportunidade, KYC-BCK, Independência & Conflitos, Riscos, PAF-Engagement, Concluída |
| Responsável Hub | Todos, Sem responsável, Atribuídas a mim ou um analista |
| Tipo e Status da criação | As opções das listas |

Contadores no topo: total, rascunhos e submetidas. Ações: Detalhes (sempre), Editar (rascunho editável ou submetida) e Excluir (só
rascunho). Só aparecem as solicitações que o usuário pode ver (seção 6.1).

**Exportar** gera um Excel com todo o resultado do filtro atual, até 20.000 linhas (acima disso, a planilha avisa para refinar o
filtro). Colunas: Nº, Número da Oportunidade, tipo, Status da solicitação, Status da criação, Responsável Hub, título, cliente,
documento, Opportunity Leader, valor total, etapa atual, uma coluna por etapa com a situação, Validação do HUB, criado por, datas de
criação, submissão e atualização (horário de Brasília) e atualizado por (`FormularioSolicitacaoController.Exportar`).

## 12. DRMS existente e Validação do HUB

Em Dados Gerais, seção DRMS:
1. "Será utilizado um DRMS existente?" é obrigatória no submit. Sim exige o Número do DRMS. Não apaga o número (a tela avisa antes).
2. Com Sim aparecem a **Validação do HUB** (Aprovado ou Reprovado) e o **Comentário da validação do DRMS** (até 500). Só o HUB edita;
   o executivo vê em cinza. Vazio significa "aguardando a validação do HUB".
3. Enquanto vazia ou Aprovado, KYC-BCK, Independência e Risco-DRMS ficam Não aplicável (seção 4.2). PAF-Engagement não depende da
   validação.
4. Vazia: a etapa fica em "Riscos: Aguardando a validação do HUB" e não passa para PAF-Engagement.
5. Aprovado: Risco do cliente e do trabalho ficam desabilitados na tela, também para o HUB (o valor gravado continua visível).
6. Reprovado: as três abas voltam a ser aplicáveis e seguem o fluxo normal.
7. Aditivo e Engagement filho: as abas continuam aplicáveis; finalizar o DRMS exige a validação respondida.

Valores antigos "Vinculado" e "Pendente" são lidos como Aprovado e vazio e convertidos ao gravar (`HUBEtapas.NormalizarValidacaoDrms`);
o script 48 (`MUD-120`) converte os gravados.

## 13. Pontos em aberto

| Ponto | Situação | Onde se procurou |
|---|---|---|
| Etapa "Riscos: Aguardando a validação do HUB" com a validação vazia | **PROPOSTA**: implementada, aguardando confirmação da área | `HUBEtapas.AguardaVinculoDrms` |
| Risco do cliente e do trabalho desabilitados para o HUB com DRMS Aprovado (só na tela; a API não bloqueia o HUB) | **PROPOSTA** | `travarRiscosDrmsAprovado` em `hub-form.js` |
| Os cinco anexos de Riscos ficam Não aplicável com a aba (inclusive PMR e DRMS aprovado) | **PROPOSTA** | `hub-anexos-abas.js`, `Anexos.cs` |
| Reavaliação do DRMS sem novo engagement com DRMS existente Aprovado deixa as abas 2 a 5 todas Não aplicável e a etapa vai direto a Concluída | **NÃO DEFINIDO** se é o desejado | `HUBEtapas.MontarCodigo`; nenhuma regra de negócio registrada no repositório |
| A regra da Validação do HUB vale para Aditivo e Engagement filho? Hoje esses tipos ignoram o DRMS existente | **NÃO DEFINIDO** | `HUBEtapas.DrmsDesliga` |
| A Central de Cadastro deveria ver todas as solicitações? | Decidido em 05/12: Central de Cadastro e Administrador veem todas as não excluídas (seção 6.1) | `HUBOpportunityRepository.ComAcessoAsync`, `IHUBVisaoTotal` |
| Com a visão total, Central de Cadastro e Administrador também alteram, submetem e excluem o rascunho de qualquer criador (antes, só quem era do mesmo projeto) | **NÃO DEFINIDO** se é o desejado; deixar somente leitura os rascunhos fora da regra da solicitação é **PROPOSTA** | `HUBOpportunityRepository.SomenteLeituraAsync` |
| A solicitação deveria travar depois de Concluída, Suspensa ou Cancelada? Hoje continua editável | **NÃO DEFINIDO** | `HUBOpportunity.PodeEditarAbas`, `HUBEtapas` |
| Soma das splits igual ao total (bloqueia o submit) | Implementada, marcada para validação no código | `HUBOpportunityRules.cs` |
| Lista `PON` sem origem | Vazia por definição | `Scripts/HUB/04_listas_HUB.sql` |
