# Histórico de mudanças

Versão: 18/11/2026

[[_TOC_]]

Mudanças feitas a partir da homologação, de 09/11 a 18/11. Cada item tem o ID usado nos commits (`HOM-xx` para código e tela,
`MUD-xx` para script de banco), a decisão de negócio resumida e o script relacionado (número do pacote `Scripts/Commit`). Os commits
de correção usam o mesmo ID do item. Para a lista completa: `git log --format=%s` filtrando por `HOM-` e `MUD-`.

## Base anterior

Scripts 01 a 25 (`01_schema_e_tabelas_HUB.sql` a `06_permissoes_menu_HUB.sql` e as mudanças `MUD-55` a `MUD-97`): formulário com as
cinco abas, splits e coleções, KYC-BCK com listas adicionais e anexos BCK e QSA, status das abas, Basic Information, Framework
Agreement, Recurring, Competidor, anexos no banco e as abas Independência, Riscos e Orçamento. Entregues no pacote anterior à
homologação.

## Rodada 09/11

Ajustes pedidos na homologação de 09/11.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-01 | Cabeçalho com Tipo de solicitação e Status da criação da oportunidade | 26 (MUD-98) |
| HOM-02 | Abas aplicáveis por Tipo de solicitação; número do engagement pai ou a ser aditivado conforme o tipo; o tipo diferencia maiúsculas | 26 (MUD-98) |
| HOM-03 | Pergunta "A oportunidade já foi criada?" e Número da Oportunidade, que é o mesmo dado do ID Oportunidade | 26 (MUD-98) |
| HOM-04 | Listagem com tipo, status da criação e filtros | - |
| HOM-05 | Comentários da solicitação (painel lateral, sem edição nem exclusão) | 27 (MUD-99), 28 (MUD-100) |
| HOM-06 | Sales Manager, Sales Partner e percentuais saem da tela e da obrigatoriedade (colunas mantidas) | - |
| HOM-07 | Valores padrão da solicitação nova e da split nova | - |
| HOM-08 | Contracting Entity em texto; Local CSL 5 e 6 fora da tela; Framework; ordem das datas (Project Start não antes da Expected Close) | - |
| HOM-09 | Recurring com valor anual; total calculado (valor anual x anos) | 26 (MUD-98) |
| HOM-10 | Related Details em blocos (Competidor, Tags, Get to Green); Competidor com mais de um valor | - |
| HOM-11 | Team Member da solicitação; o HUB altera o Team Member depois do submit; e-mail repetido recusado | 29 (MUD-101), 32 (MUD-104) |
| HOM-12 | Validação do DRMS pelo HUB | 30 (MUD-102) |
| HOM-13 | Solicitação nova começa em Identified | - |
| HOM-14 | IMO/SGO e Tags viram seleção quando a lista tiver opções | 31 (MUD-103) |
| HOM-15 | Status da solicitação (atendimento do HUB), informativo | 33 (MUD-105) |
| HOM-16 | Responsável pelo atendimento no cabeçalho, na coluna e no filtro da listagem | 34 (MUD-106), 35 (MUD-107) |
| HOM-17 | Exportar a listagem para Excel com todo o resultado do filtro | 35 (MUD-107) |
| HOM-18 | Independência & Conflitos com as condições em várias opções | - |
| HOM-19 | Membro ativo do Team Member vê a solicitação; Read-Only só visualiza | 36 (MUD-108) |
| HOM-20 | Datas de auditoria gravadas em UTC e exibidas no horário de Brasília (tela e exportação) | - |

## Rodada 10/11

Abas KYC-BCK, Independência, Riscos e Orçamento conferidas campo a campo com o documento de telas.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-21 | KYC-BCK com status em texto livre do HUB ao lado da lista BCK (depois retirado da tela pelo HOM-49; a coluna ficou) | 37 (MUD-109) |
| HOM-22 | Status Proposta, PAF e Engagement do Orçamento só aparecem para o HUB (a API continua devolvendo) | - |
| HOM-24 | Caixas "Reservado para texto" do DCCS, DRMS e Orçamento com limite de 500 e contador (só na tela) | - |
| HOM-25 | Rótulos dos status como no documento de telas | - |

O HOM-23 (condições da Independência) foi avaliado e não teve mudança.

## Rodada 11/11

Todas as abas fechadas a partir da especificação consolidada.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-26 | Matriz única de aplicabilidade das abas, com Reavaliação do DRMS e Abertura de novo engagement; Status da criação automático; o HUB altera a aba Dados depois do submit | 38 (MUD-110) |
| HOM-27 | KYC-BCK: GUP somente leitura vindo do cadastro do cliente, com lápis para editar o cliente; CPF nas pesquisas (mascarado para quem não é HUB); Pesquisa QSA e dados da solicitação BCK só do HUB; Analista do BCK em lista | 40 (MUD-112) |
| HOM-28 | Anexos BCK e QSA com selo Anexado, Pendente ou Não aplicável; marcação de não aplicável, envio e remoção só pelo HUB | 40 (MUD-112) |
| HOM-29 | Independência & Conflitos como no documento de telas; selo nos anexos das abas | - |
| HOM-30 | Um único verde do portal; campos só do HUB em cinza para os demais perfis | - |
| HOM-31 | Responsáveis Hub só com Riscos e Finance; Gerente Suplente sai da tela e vira Team Member Read/Write, sem perda de acesso | 41 (MUD-113) |
| HOM-32 | Regra do Finalizado das abas 2 a 5 (obrigatórios e anexos cobrados quando o HUB finaliza o status principal); vínculo do DRMS | 39 (MUD-111) |
| HOM-33 | Distribuição das abas Risco-DRMS e Orçamento como os prints | - |
| HOM-34 | Correções da revisão: GUP gravado mantido sem cadastro; DRMS Reprovado finaliza; CPF mascarado | - |
| HOM-35 | O HUB que altera a aba Dados de uma submetida passa pelos obrigatórios e pelas listas do submit; CPF mantido em linha sem CPF; Status da criação volta do "Não aplicável" automático; documento trocado descarta o GUP anterior | - |
| HOM-36 | KYC-BCK e abas como os prints (grades, rádios, textos das áreas de anexo) | - |

## Rodada 12/11

Homologação de Independência & Conflitos e reunião do DRMS existente.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-37 | Status em texto livre do HUB em Independência, Risco-DRMS e Orçamento (depois retirado da tela pelo HOM-49; as colunas ficaram) | 42 (MUD-114) |
| HOM-38 | Independência no layout da área: descrição em português e em inglês, ID do SRM, Ação a ser tomada (só HUB), Link do DCCS, Dados DCCS só do HUB | 42 (MUD-114) |
| HOM-39 | Risco-DRMS sem o Analista DRMS na tela; comentário da validação do DRMS existente, só do HUB | 42 (MUD-114) |
| HOM-40 | Aditivo e Engagement filho com DRMS existente mantêm KYC-BCK e Independência aplicáveis (o escopo pode mudar) | - |
| HOM-41 | A tela não acusa pendência em número escondido pela condição; asterisco de "obrigatório para finalizar" só para o HUB | - |
| HOM-42 | GUP igual ao nome do cliente quando ele é a própria controladora e não tem Descrição do Controlador | - |
| HOM-43 | Aba Comentários vertical e sempre visível na borda direita | - |
| HOM-44 | Papel de sales credit do Team Member em lista suspensa de uma opção | - |
| HOM-45 | Tags em seleção múltipla com a lista de 22 opções | 43 (MUD-115) |
| HOM-46 | Listagem em largura total, sem rolagem lateral | - |
| HOM-47 | Busca de pessoa digitando direto no campo, com um componente único | - |
| HOM-48 | Grade das splits mostra os textos sem interpretar HTML gravado | - |

## Rodada 13/11

Homologação de Risco-DRMS, PAF-Engagement e permissões.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-49 | Status sem texto livre nas quatro abas (seção Status só com as listas; colunas e contrato mantidos) | - |
| HOM-50 | Carga de usuários: 6 só Executivo e 23 Central de Cadastro + Executivo; só inclui o que falta, com registro para o rollback | 44 (MUD-116) |
| HOM-51 | Aba Orçamento-PAF passa a se chamar PAF-Engagement | - |
| HOM-52 | Proposta e PAF deixam de ser obrigatórias para finalizar a aba PAF-Engagement | - |
| HOM-53 | Anexos aceitam Word; anexos das abas usam a lista da API | - |
| HOM-54 | Anexos das abas mostram data e hora do envio | - |
| HOM-55 | A coluna e o filtro passam a se chamar Responsável Hub | - |
| HOM-56 | Cabeçalho com solicitante, criação e ID Oportunidade só depois de criada | - |
| HOM-57 | Tags em bloco recolhível | - |
| HOM-58 | Aba Não aplicável não recebe dados de quem não é HUB (tela somente leitura; API mantém o gravado e recusa anexo); Related Details segue aplicável | - |
| HOM-59 | Salvar e submeter só depois de carregar a solicitação | - |
| HOM-60 | Sub-steps 2 a 4 Não aplicável (oportunidade já criada, Client retention, Reavaliação sem novo engagement) somente leitura para quem não é HUB; a Central edita | - |

## Rodada 16/11

Homologação de 13 a 15/11, campos da integração e respostas das áreas.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-61 | Detalhes de uma submetida mostra o botão Editar para quem pode alterar | - |
| HOM-62 | Anexos das abas aceitam PowerPoint | - |
| HOM-63 | Project Start Date e Project End Date deixam de ser obrigatórios no submit (a ordem continua conferida) | - |
| HOM-64 | Rótulos em inglês: Estimated Recurring Number of Years, Estimated Global Annual Fees e Predecessor Opportunity | - |
| HOM-65 | Link do DCCS aparece com condição marcada e é editável por todos; Número, datas e Analista DCCS continuam só do HUB | - |
| HOM-66 | Menu do formulário passa a "Hub - Solicitação" | 45 (MUD-117) |
| HOM-67 | Carga de usuários: 23 do time do HUB com Central de Cadastro + Executivo, 2 deles também Administrador, 1 Executivo | 46 (MUD-118) |
| HOM-68 | IMO/SGO vira lista suspensa de uma opção (7 opções), conferida no submit | 47 (MUD-119) |
| HOM-69 | Eligible for Renewal vira caixa de marcar (valores Yes/No mantidos) | - |
| HOM-70 | Validação do HUB em Dados Gerais (Aprovado ou Reprovado; vazio = aguardando). Com DRMS existente, KYC-BCK, Independência e Risco-DRMS Não aplicável até o HUB reprovar; PAF-Engagement não depende da validação; Aditivo e Engagement filho mantêm as abas | 48 (MUD-120) |
| HOM-72 | Aviso para quem não é HUB quando Basic Information, Split Information e Opportunity Details ficam Não aplicável: o que for preenchido nelas não será gravado (a regra do HOM-60 não muda) | - |
| HOM-73 | Ajustes visuais: a aba Não aplicável diz o motivo no topo do painel; Validação do HUB vazia mostra "Aguardando a validação do HUB" ao Executivo; abas numa linha só, com o selo no canto; avisos de campo legíveis; Detalhes com "—" nos campos vazios e sem "Clique em Editar" para quem não pode editar; Eligible for Renewal com a caixa à esquerda do rótulo; botão dos comentários no verde do portal | - |
| SUS-10 | Consultas de sustentação 01 e 02 consideram o Team Member ativo | - |
| MUD-122 | Script opcional, fora da sequência e do pacote GMUD, só com aprovação do líder técnico: retira a Central de Cadastro de quem a recebeu pela carga do script 44 e não está na lista do time do HUB usada pela carga do script 46; o Executivo fica; com rollback | Opcional |
| HOM-71 | Alliance Partner (obrigatório com Alliance Partner Sourced) e campos de Referral - External, em texto livre; Referral Source Category com a lista da integração | 49 (MUD-121) |

## Rodada 17/11

Ajustes pedidos na apresentação de 16/11, chat da homologação de 17/11 e respostas da área.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-74 | Menu: "Solicitação" como submenu de Oportunidades (Dashboard, Consultar e Solicitação) e menu Relatórios oculto; só na montagem do menu (rota, permissão e `Identity.Permission` iguais) | - |
| HOM-75 | Dados do DRMS (Número, datas e Reservado para texto) só da Central de Cadastro e do Administrador, na tela e na API | - |
| HOM-76 | Anexos aceitam Excel (.xls e .xlsx) em todas as abas e no KYC-BCK, com limite de 15 MB por arquivo; KYC-BCK com a mesma lista das abas | - |
| HOM-77 | Placeholders de orientação nas descrições da oportunidade (português e inglês), não gravados | - |
| HOM-78 | Pergunta "DCCS existente?" (Sim/Não) na seção DCCS, que passa para antes da Descrição da oportunidade. Sim: Número DCCS e anexo DCCS - Resultado obrigatórios para finalizar; Não: Número, datas e Analista DCCS desabilitados (com condição marcada, continuam com a Central) e descrições PT e EN obrigatórias para finalizar; resposta gravada como Sim ou Não | 50 (MUD-123) |
| HOM-79 | Get to Green com Pricing e Orals depois de Solution | 51 (MUD-124) |
| HOM-80 | Split Information: rótulos do Júpiter e obrigatórios de Asset (Asset Name, Indirect Asset Services Amount) e Growth Platforms (Product, Percentage, Is this a Resell Deal?) | - |
| HOM-81 | Responsável Hub acessa a solicitação com leitura e escrita, como um Team Member Read/Write (regra de acesso; o que edita continua pelo perfil) | 52 (MUD-125) |
| HOM-82 | DCCS existente? = Não com condição marcada mantém Número, datas e Analista DCCS editáveis para a Central; resposta gravada como Sim ou Não | - |
| HOM-83 | Nota do DCCS existente? = Não (valor guardado; para o Executivo, a Central exige as descrições); item de Growth Platforms só com o valor padrão descartado; ação de remover dos itens do split sempre visível; "15 MB" sem quebra nos anexos | - |

## Rodada 23/11

Pedidos do chat de 18/11, das sessões com as áreas de 18 e 19/11 e do consolidado de testes da área (23/11).

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-84 | Solicitação submetida: a Central volta a incluir e editar splits e a alterar Opportunity Type, Billing Arrangement e Tags (o bloqueio do pós-submit vale só para quem não é HUB); o Executivo continua alterando só as abas 2 a 5 | - |
| HOM-85 | Pesquisa QSA: asterisco só para quem a preenche (Central e Administrador) | - |
| HOM-86 | Anexo PMR: asterisco e selo Pendente só com Risco Final "Maior que o normal" ou "Muito maior que o normal"; com risco Normal, Não aplicável (o envio continua disponível) | - |
| HOM-87 | Número do DRMS com asterisco quando "Será utilizado um DRMS existente?" = Sim (a API já exigia no submit) | - |
| HOM-88 | Responsáveis Hub e Retorno da integração ocultos para quem não é HUB em Novo e Editar (em Detalhes, só quando preenchidos); botão Salvar ID só da Central e do Administrador; cabeçalho "Número da Oportunidade" | - |
| HOM-89 | Nome do cliente vindo do cadastro bloqueado (também ao reabrir); trocar o documento ou o tipo libera e limpa o nome do cadastro | - |
| HOM-90 | IMO/SGO com a opção "None" no lugar de "one" (lista e valores gravados) | 53 (MUD-126) |
| HOM-91 | Tipo de anexo "Calculadora de risco (aplicável T&T)" na aba Risco-DRMS, opcional | 54 (MUD-127) |
| HOM-92 | PAF draft aceita só Excel com macros (.xlsm); extensões e mensagem por tipo de anexo vindas da API | - |
| HOM-93 | DCCS existente?: com Sim o Executivo informa o Número DCCS (até a Central finalizar o DCCS) e anexa o DCCS - Resultado; com Não a Central abre o DCCS (Número, datas, Analista e Link); Link visível também com Não | - |
| HOM-94 | Growth Platforms como no Júpiter: Resell e Not Resell; com Resell, Commission/Referral Deal e Total Resell Contract Duration (1 a 10 ou One-time); Fee com Yes; Purchase Price com No; Yes e No antigos lidos como Resell e Not Resell | - |
| HOM-95 | Probability (%) editável: o Stage sugere; a API grava o valor enviado e calcula pelo Stage só quando vem vazio | - |
| HOM-96 | Campo "GUP correta (se divergente)" na aba KYC-BCK, opcional, editável pelo Executivo e pela Central (também depois do submit) | 55 (MUD-128) |
| HOM-97 | Pergunta das condições da Independência com o asterisco visível também para o Executivo (continua exigida só ao finalizar) | - |
| HOM-98 | Correções do QA e da revisão independente: DCCS reaplicado no fim das etapas; GUP e lápis do cliente anterior limpos ao trocar o documento; GUP relida depois do salvar; marca do 53 confere a opção None; checklist e documentação | - |
| HOM-99 | Ajustes de UX: selo Opcional nos anexos não exigidos; asterisco do PMR e das descrições (DCCS Não) também para o Executivo; nota do DCCS na largura da linha; nota do nome do cliente bloqueado; faixa da submetida; aviso da Probability; Growth Platforms no painel; cabeçalho em 1366 px | - |
| HOM-100 | Menu: o item do formulário é reconhecido em qualquer forma (ações de `/FormularioSolicitacao`, endereço completo, tela antiga `/HUB/Index`); só o submenu Solicitação de Oportunidades; Relatórios só para o Administrador | - |
| HOM-101 | DCCS: Link do DCCS só da Central; "DCCS existente?" gravada Não com o Número DCCS gravado fica só da Central; selo do DCCS - Resultado acompanha a resposta | - |
| HOM-102 | Calculadora de risco aceita também `.xlsm` | - |
| HOM-103 | Growth Platforms com Resell: "Is this a Commission/Referral Deal?" obrigatória no submit | - |
| HOM-104 | Rótulos: "Número da Oportunidade" também no Retorno da integração; mensagens com "Central de Cadastro" | - |

## Rodada 25/11

Validação final de 24/11 (reunião, resumo e transcrição), ajustes de regras de 24/11 e ajustes de 19 e 23/11 que não tinham vindo.
Decisões em `_contexto/contexto-projeto/entrega-24-11/DECISOES.md` (D-49 a D-65).

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-105 | Engagement filho e Aditivo: Opportunity Type Expand e travado na tela no rascunho (e quando a Central troca o Tipo de uma submetida); a API grava Expand no rascunho, fora do fluxo reduzido, e a submetida mantém o gravado; no Engagement filho a pergunta "A oportunidade já foi criada?" é opcional e só aparece já respondida Sim (fluxo completo sem resposta) | - |
| HOM-106 | Ícone "i" ao lado do Tipo de solicitação com a explicação de cada tipo | - |
| HOM-107 | Menu: o formulário volta a ser item de topo, "Hub - Solicitação", logo depois de Oportunidades (sem esse menu, no fim da barra); item único em qualquer forma e Relatórios só para o Administrador continuam | - |
| HOM-108 | Lápis da GUP só para a Central de Cadastro e o Administrador | - |
| HOM-109 | CPF inválido das grades do KYC-BCK em vermelho ao sair do campo e no erro do salvar (item da linha certa); erro da grade inteira embaixo da grade | - |
| HOM-110 | Clientes adicionais com CNPJ/NIF primeiro e Razão Social do cadastro quando há um único cliente com o documento (sem bloqueio) | - |
| HOM-111 | KYC-BCK: confirmação das pessoas envolvidas abaixo da Pesquisa QSA (Executivo e Central; opcional). Risco-DRMS: "Case continuance?" e Número do DRMS anterior (só a Central; opcionais; Não não apaga) | 56 (MUD-129) |
| HOM-112 | Revisão de UX: nota visível com o Opportunity Type travado e aviso ao sair de Engagement filho ou Aditivo com Expand; Sim/Não com aparência de rádio não desmarca no segundo clique; rolagem até o primeiro erro; origem da Razão Social nos Clientes adicionais; orientação na Predecessor Opportunity e na GUP correta | - |
| SUS-13 | Sustentação 11: Engagement filho e Aditivo já gravados (somente leitura) | - |
| HOM-113 | Troca de Tipo desfeita no Voltar não destrava nem força o Opportunity Type de uma submetida; no Engagement filho com "A oportunidade já foi criada?" = Sim gravada, a pergunta continua visível depois de trocada para Não | - |
| SUS-14 | Sustentação com o menu de topo (consulta 03 e guias) e consulta 11 com o tipo exato, como a API | - |
| HOM-114 | Aviso do salvar com a linha da tela nas grades do KYC-BCK (com linha vazia antes, citava a posição da lista enviada) | - |
| HOM-115 | Aviso do salvar sem ponto duplo; Clientes adicionais: com a consulta de cliente indisponível depois de trocar o CNPJ/NIF, a Razão Social preenchida pelo cadastro do documento anterior sai (a digitada continua) | - |
| HOM-116 | CPF das Pesquisas adicionais e da Pesquisa QSA com a regra do CPF dos Dados Gerais: aviso "Número de CPF inválido." ao sair do campo; o rascunho salva; o submit (pela tela e por Id, em qualquer fluxo) recusa com "Número do documento inválido para CPF." na linha; a submetida recusa ao salvar; QSA com até 11 dígitos e máscara | - |
| HOM-117 | Engagement filho sem os Dados Gerais para o Executivo (Número do engagement pai, Dados do Cliente e DRMS) no rascunho; o submit do Executivo não exige nem confere esses campos; valores gravados mantidos; Central, Detalhes e submetida sem mudança | - |
| HOM-118 | Etapa Dados Gerais do Executivo no Engagement filho, sem campos, orienta a seguir para Basic Information e informar a Predecessor Opportunity; aviso do submit recusado: "campos obrigatórios não preenchidos ou inválidos" | - |

## Rodada 26/11

Validação de 25/11: resposta da área à árvore do DCCS (aba Independência & Conflitos) e status "Pendente Engagement Team".
Decisões em `_contexto/contexto-projeto/entrega-25-11/DECISOES.md` (D-76 a D-93).

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-119 | DCCS com "Cliente consta no DESC?" = Sim e "DCCS existente?" = Não: com condição marcada, o Executivo e o Team Member R/W informam Número, datas, Analista e Link do DCCS, cada um enquanto vazio e até a Central marcar o DCCS como Finalizado ou N/A (o gravado fica; para corrigir, a Central), e os cinco são cobrados ao finalizar, com as descrições; com só "Nenhuma das condições" marcada, as descrições não são cobradas; demais estados como antes; o submit não cobra o DCCS | - |
| HOM-120 | Status da solicitação "Pendente Engagement Team" no fim da lista (só a Central e o Administrador alteram): selo próprio na lista (o rascunho continua com "Rascunho"), filtro e exportação; aviso na solicitação conforme a situação, com "Abrir Comentários"; sem acesso novo e sem troca automática do status; salvar com a tela desatualizada recusado também no rascunho para a Central e o Administrador | 57 (MUD-130) |
| SUS-15 | Sustentação 12: opções do Status da solicitação, solicitações com "Pendente Engagement Team" e DCCS com o cliente no DESC e Não | - |
| HOM-121 | Correções das revisões: Salvar e enviar de um rascunho pela Central ou pelo Administrador também recusa a tela desatualizada; selo do status em lilás com ícone; "Abrir Comentários" com contraste; notas do DCCS mais curtas e sem pedir preenchimento com o DCCS encerrado ou em Detalhes; aviso do status pede o registro nos Comentários; sustentação 12 com a contagem por condição | - |
| HOM-122 | DCCS com "Cliente consta no DESC?" = Sim e "DCCS existente?" = Não, conforme o documento da gestão: as descrições da oportunidade não são obrigatórias em nenhum caso; com condição marcada, o Executivo e o Team Member R/W editam Número, datas, Analista e Link do DCCS também depois de salvos, até a Central marcar o DCCS como Finalizado ou N/A (vazio enviado não apaga o gravado), e os cinco são obrigatórios no envio e para finalizar (o envio não cobra com a aba não aplicável ou o DCCS encerrado); notas por estado; sustentação 12 por situação. Substitui a regra do HOM-119 nesses pontos | - |
| SUS-16 | Sustentação 13: perfis de um usuário, menu e páginas de Administração de cada perfil (menu "Administração" visível com o selo Executivo: dado do portal, não do HUB) | - |
| HOM-123 | Submetida com o Status da solicitação "Pendente Engagement Team": o criador e o Team Member Read/Write alteram a aba Dados para Oportunidade e as 5 sub-abas como no rascunho (API e tela), além das abas 2 a 5; campos da Central, ID Oportunidade, a troca do Tipo de ou para Engagement filho e, no Engagement filho, os Dados Gerais da Central continuam com ela; cada salvar nesse estado confere a aba 1 como no submit; com outro status, a aba 1 volta a ser só leitura para o Executivo, sem apagar nada. Faixas da tela por situação | - |

## Rodada 27/11

Homologação das áreas de 27/11, documento da gestão da aba Independência & Conflitos com as regras do TL e varredura de pacotes do build.
Produção antecipada para 27/11. Decisões em `_contexto/contexto-projeto/entrega-27-11/DECISOES.md` (D-102 a D-112). Sem script de banco.

| ID | Mudança e decisão | Script |
|---|---|---|
| HOM-124 | Pacotes NuGet: AutoMapper 16.1.1 -> 16.3.0 (NU1903) e referência direta às versões corrigidas de System.Security.Cryptography.Pkcs 8.0.2 e Xml 8.0.5, Microsoft.Build 17.8.43, System.Text.RegularExpressions 4.3.1 e Microsoft.AspNetCore.WebUtilities 2.3.14; log4net 2.0.15 fica como exceção (só a major 3 corrige) | - |
| HOM-125 | Cor do status "Pendente Engagement Team" pela paleta oficial (Teal): selo da lista e faixa do formulário | - |
| HOM-126 | Seção "Get to Green Questionnaire" como no Júpiter: aviso de questionário incompleto (só com status ou pergunta sem resposta), Guidance e Directions acima do Overall Rating | - |
| HOM-127 | DCCS: sempre que o Número DCCS é obrigatório, as descrições PT e EN também são (no estado novo, no envio e para finalizar; com "DCCS existente?" = Sim ou condição marcada, para finalizar); Link do DCCS editável e não obrigatório; asterisco de obrigatório do Executivo só onde ele edita | - |
| HOM-128 | "Salvar e continuar" do Executivo com as descrições obrigatórias vazias: salva, avisa e fica na aba | - |
| HOM-129 | "Case continuance?" e Número do DRMS anterior também editáveis pelo Executivo (opcionais) | - |
| HOM-130 | Engagement filho: Proposta Final e Aceite do cliente opcionais para finalizar o Engagement (valem os do engagement pai) | - |
| HOM-131 | Central de Cadastro e Administrador (perfil escolhido no login e presente no cadastro) veem todas as solicitações não excluídas, sem somente leitura; demais perfis sem mudança; sustentação 14 (somente leitura) mede quantas um usuário não via | - |

## Scripts por ID

| Script | ID | Resumo | Altera dados |
|---|---|---|---|
| 26 | MUD-98 | Dados da solicitação e listas do tipo, do status da criação e da pergunta "já foi criada?" | Sim |
| 27 | MUD-99 | Tabela de comentários | Não |
| 28 | MUD-100 | URLs de comentários | Não |
| 29 | MUD-101 | Tabela de Team Member e listas de papéis | Não |
| 30 | MUD-102 | Coluna e lista da validação do DRMS | Não |
| 31 | MUD-103 | Listas IMO/SGO e Tags preparadas | Não |
| 32 | MUD-104 | Lista de sales credit | Não |
| 33 | MUD-105 | Status da solicitação | Sim |
| 34 | MUD-106 | Responsável Hub | Não |
| 35 | MUD-107 | URLs de Analistas e Exportar | Não |
| 36 | MUD-108 | Função de acesso com o Team Member | Não |
| 37 | MUD-109 | Status em texto do KYC-BCK | Não |
| 38 | MUD-110 | Reavaliação do DRMS | Não |
| 39 | MUD-111 | Aprovado passa a Vinculado | Sim |
| 40 | MUD-112 | `ClienteId`, Pesquisa QSA, anexo não aplicável e Analista do BCK | Não |
| 41 | MUD-113 | Gerente Suplente vira Team Member | Sim |
| 42 | MUD-114 | Oito colunas de Independência, Riscos e Orçamento | Não |
| 43 | MUD-115 | Lista Tags | Não |
| 44 | MUD-116 | Carga de usuários | Sim |
| 45 | MUD-117 | Texto do menu | Sim |
| 46 | MUD-118 | Carga de usuários | Sim |
| 47 | MUD-119 | Lista IMO/SGO | Não |
| 48 | MUD-120 | Validação do HUB: Vinculado passa a Aprovado e Pendente fica vazio | Sim |
| 49 | MUD-121 | Alliance Partner e campos de Referral | Não |
| 50 | MUD-123 | "DCCS existente?": coluna e lista Sim/Não | Não |
| 51 | MUD-124 | Get to Green: 13 colunas de Pricing e Orals | Não |
| 52 | MUD-125 | Função de acesso com o Responsável Hub e o criador (idêntica à API) | Não |
| 53 | MUD-126 | IMO/SGO: opção "one" passa a "None" (lista e valores gravados) | Sim |
| 54 | MUD-127 | Tipo de anexo Calculadora de risco (aba RISCO) | Não |
| 55 | MUD-128 | Coluna GupInformada (GUP correta, se divergente) | Não |
| 56 | MUD-129 | Colunas da confirmação do KYC-BCK, do Case continuance e do Número do DRMS anterior | Não |
| 57 | MUD-130 | Opção "Pendente Engagement Team" no fim da lista do Status da solicitação | Não |

Detalhe de cada script, esperado e rollback: [03-banco-de-dados.md](03-banco-de-dados.md), seção 6.
