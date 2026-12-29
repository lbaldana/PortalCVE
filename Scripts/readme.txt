HUB CORPORATIVO - PACOTE DE BANCO ÚNICO: SCRIPTS 01 A 57 (formulário de solicitações completo, até os ajustes da validação de 25/11)
Scripts: 57 em Commit e 57 em Rollback, com os mesmos nomes. Readme cumulativo: vale para DEV, QA/HML e PRODUÇÃO.

QUAL TRECHO RODAR
- DEV: os scripts 01 a 56 já foram aplicados (publicação de 25/11). Executar só o 57.
- QA/HML: a grade 3 da conferência decide. Com 01 a 56 aplicados (pacote de 25/11 já executado): executar só o 57. Com 01 a 55 (pacote
  de 24/11 executado, o de 25/11 não): executar o 56 e o 57. Com 01 a 52 (GMUD de 18/11): executar do 53 ao 57.
  Não rodar de novo o 04 e o 06. Se a conferência disser outro trecho (por exemplo, QA/HML ainda com 01 a 25), seguir a conferência.
- Ambiente sem o formulário (PRODUÇÃO): executar do 01 ao 57. Antes do 06, ajustar no topo dele @MenuKey (chave numérica livre no menu)
  e @Perfis (Ids dos perfis Administrador, Executivo e Central de Cadastro).
- CARGAS DE USUÁRIOS (44 e 46): incluem pessoas e perfis (Central de Cadastro, Executivo e, para 2 pessoas, Administrador). Em PRODUÇÃO,
  só rodar com a confirmação da área de que a lista vale para produção; sem a confirmação, PULAR os dois. Nenhum outro script depende
  deles. Se forem pulados, a conferência continua mostrando o 44 e o 46 como "falta" (esperado).
- Em dúvida: a grade 3 da conferência (abaixo) diz o trecho certo para o banco.

REGRA GERAL
- Backup do banco antes do primeiro script.
- Abrir cada arquivo em uma JANELA NOVA do SSMS. Conferir o banco selecionado e rodar com F5.
- Depois de cada script: aba Messages sem erro em vermelho e a grade de conferência do fim.
- Erro: PARAR, não seguir, enviar a aba Messages.
- Rodar duas vezes qualquer script não muda nada (testado script a script e com a sequência inteira repetida, em banco vazio, em banco
  como QA/HML e numa cópia do DEV).
- O 03 cria índices numa tabela grande de acesso: rodar fora do horário de uso.

CONFERÊNCIA ANTES E DEPOIS
Arquivo: conferencia-pacote-hub.sql (nesta pasta Scripts). Somente leitura. Roda também num banco sem nenhum script do formulário.
Rodar ANTES do primeiro script e DEPOIS do último, em janela nova, e guardar as 5 grades (botão direito > Save Results As).
- Grade 1, pré-requisitos: todas as linhas OK (versão, nível de compatibilidade 120 ou maior, db_owner, tabelas do portal, perfis 1, 2 e 3,
  chave do menu). ATENÇÃO em alguma linha: parar e avisar o TL.
- Grade 2, situação de cada script: antes, os que faltam; depois, todos "aplicado" (o 31 e o 41 não têm marca própria).
- Grade 3, caminho: antes, o trecho a rodar (ou a lista exata dos scripts que faltam); depois, "Todos os scripts estão aplicados".
- Grade 4, contagens: depois do 57, solicitações, submetidas, splits, comentários e anexos iguais a antes; usuários e perfis crescem o que as
  grades do 44 e do 46 mostraram; listas com o valor da coluna "Esperado depois do 57".
- Grade 5, Validação do HUB (DRMS existente): depois do 48, quem estava Vinculado aparece em Aprovado e quem estava Pendente aparece em
  (vazio), com o mesmo total.

ORDEM DE EXECUÇÃO (pasta Commit, cada um em janela nova)
01. 01-DDL-schema_e_tabelas_HUB.sql
    O que faz: cria o schema HUB e as tabelas HUBOpportunities, HUBOpportunitySplit, ERSOpcoesEscolha e ServiceLineL3, L4 e L5, com as colunas e restrições das mudanças até o 21. Só cria o que falta.
    Esperado: grade com as 6 tabelas e a quantidade de colunas.
02. 02-DDL-funcao_acesso_HUB.sql
    O que faz: função HUB.fn_GetOpportunitiesByUserAccess (solicitações que o usuário vê: as que criou e as dos usuários dos mesmos projetos).
    Esperado: a função na conferência.
03. 03-DDL-indices_acesso.sql
    O que faz: até 3 índices em Opportunity.OpportunitySecurityAccess (só cria se não houver um equivalente). FORA DO HORÁRIO DE USO.
    Esperado: índices com chave UserEmail, ServiceProjectName e UserName.
04. 04-DML-listas_HUB.sql
    O que faz: opções de todas as listas da tela em HUB.ERSOpcoesEscolha (só o que falta ou mudou; não apaga).
    Esperado: nenhuma lista com 0 opções, exceto PON.
05. 05-DML-service_lines.sql
    O que faz: Service Lines L3 (8), L4 (25) e L5 (243), numa transação.
    Esperado: as três tabelas com linhas e SemPai = 0.
06. 06-DML-permissoes_menu_HUB.sql (AJUSTAR @MenuKey e @Perfis)
    O que faz: 15 URLs /FormularioSolicitacao, o item de menu e o vínculo com os perfis de @Perfis. Recusa chave em uso e perfil inexistente (nada é gravado).
    Esperado: cada perfil de @Perfis com UrlsDaTela = 15 e Menu = 1.
07. 07-DDL-MUD-55_split_colecoes.sql
    O que faz: 4 colunas JSON das coleções da split e as restrições. Esperado: 4 linhas com AceitaNulo = 1.
08. 08-DDL-MUD-24_drms_existente.sql
    O que faz: colunas do DRMS existente e a lista Sim/Não. Esperado: 2 colunas e a lista com 2 opções ok.
09. 09-DML-MUD-73_permissao_consulta_cliente.sql
    O que faz: URL /FormularioSolicitacaoCliente/Consultar para os perfis que abrem o formulário. Esperado: URL vinculada aos perfis.
10. 10-DDL-MUD-45_anexos_tabelas.sql
    O que faz: tabelas de anexos e as URLs /FormularioSolicitacaoAnexos/... Esperado: tabelas e URLs ok.
11. 11-DDL-MUD-32_anexos_categorias.sql
    O que faz: colunas Aba e Responsavel e os 5 tipos de anexo do KYC-BCK. Esperado: 5 linhas ok (depois do 12, BCK e QSA mostram DIVERGE: esperado).
12. 12-DML-MUD-84_anexos_somente_bck_qsa.sql
    O que faz: só BCK e QSA ficam ativos (os outros 3 tipos ficam com Ativa = 0; nada é apagado). Esperado: 5 linhas ok.
13. 13-DDL-MUD-85_kyc_status_bck.sql
    O que faz: coluna e lista do Status do BCK. Esperado: coluna ok e 6 opções ok.
14. 14-DDL-MUD-75_kyc_colecoes.sql
    O que faz: 2 colunas JSON das listas adicionais do KYC-BCK e as restrições. Esperado: 2 linhas com AceitaNulo = 1.
15. 15-DML-MUD-03_carga_taxonomia_fy27.sql
    O que faz: taxonomia FY27 da split (Client Service Level 1 a 4 e Local, em cascata). Esperado: última grade GRAVOU e 4/16/45/118/710 opções.
16. 16-DDL-MUD-87_status_abas.sql
    O que faz: 8 colunas de status das abas, listas e o ID Oportunidade. Esperado: conferências 1 e 2 ok; conferência 3 sem linhas.
17. 17-DDL-MUD-88_auditoria_responsaveis_hub.sql
    O que faz: 4 colunas de auditoria dos Responsáveis Hub. Esperado: 4 linhas ok.
18. 18-DDL-MUD-89_basic_information.sql
    O que faz: motivo e comentário do encerramento e Billing Arrangement com várias opções. Esperado: 3 linhas ok e listas ok.
19. 19-DDL-MUD-90_framework_agreement.sql
    O que faz: 4 colunas do Framework Agreement. Esperado: 4 linhas ok.
20. 20-DDL-MUD-91_basic_information_complemento.sql
    O que faz: Recurring (anos e valor por ano) e Competidor. Esperado: 4 linhas ok.
21. 21-DDL-MUD-92_split_complemento.sql
    O que faz: Access Type na split. Esperado: 2 linhas ok.
22. 22-DDL-MUD-93_anexos_conteudo.sql
    O que faz: tabela do conteúdo dos anexos (o limite por arquivo é da API: 15 MB desde 17/11). Esperado: 3 linhas ok.
23. 23-DDL-MUD-95_independencia.sql
    O que faz: aba Independência: 4 colunas e 4 tipos de anexo. Esperado: 8 linhas ok.
24. 24-DDL-MUD-96_riscos.sql
    O que faz: aba Riscos: Analista DRMS e 5 tipos de anexo. Esperado: 11 linhas ok.
25. 25-DDL-MUD-97_orcamento.sql
    O que faz: aba Orçamento: 3 colunas e 2 tipos de anexo. Esperado: 6 linhas ok.
26. 26-DDL-MUD-98_dados_solicitacao.sql
    O que faz: acrescenta em HUB.HUBOpportunities as colunas StatusCriacaoOportunidade, NumeroEngagementPai, NumeroEngagementAditivo, OportunidadeJaCriada e ValorAnualRecorrente, aceitando nulo. Preenche StatusCriacaoOportunidade = Inicial nas solicitações não excluídas. Listas: TipoRequisicao (6 opções novas; as antigas saem da lista e as solicitações gravadas não mudam), StatusCriacaoOportunidade (6) e OportunidadeJaCriada (2).
    Esperado: 5 linhas ok; TipoRequisicao 6, StatusCriacaoOportunidade 6, OportunidadeJaCriada 2; SemStatus = 0.
27. 27-DDL-MUD-99_comentarios.sql
    O que faz: cria HUB.HUBOpportunityComentario, a FK FK_HUBOpportunityComentario_HUBOpportunities e o índice IX_HUBOpportunityComentario_Solicitacao_Data.
    Esperado: 3 linhas ok.
28. 28-DML-MUD-100_permissoes_rotas_novas.sql
    O que faz: URLs frontend /FormularioSolicitacaoComentarios/Listar/{id} e /Incluir/{id} para os perfis que já abrem o formulário.
    Esperado: as 3 URLs da grade com o mesmo número de perfis.
29. 29-DDL-MUD-101_team_member.sql
    O que faz: cria HUB.HUBOpportunityTeamMember (FK em cascata) e o índice IX_HUBOpportunityTeamMember_Solicitacao. Listas TeamMemberPapelOportunidade (10) e TeamMemberPapelSalesCredit (3).
    Esperado: 2 linhas ok; listas com 10 e 3 opções.
30. 30-DDL-MUD-102_validacao_drms.sql
    O que faz: coluna ValidacaoDrmsHub em HUB.HUBOpportunities e lista ValidacaoDrmsHub (3).
    Esperado: 1 linha ok; lista com 3 opções.
31. 31-DML-MUD-103_listas_sgo_tags.sql
    O que faz: prepara a carga das listas IMO_SGO e Tags. Sem as listas oficiais, não grava nenhuma opção.
    Esperado: IMO_SGO 0 e Tags 0, até a carga.
32. 32-DML-MUD-104_team_member_sales_credit.sql
    O que faz: lista TeamMemberPapelSalesCredit passa a None, Originator, Lead e Primary (sai Originator Lead).
    Esperado: 4 opções nessa ordem.
33. 33-DDL-MUD-105_status_solicitacao.sql
    O que faz: coluna StatusAtendimento em HUB.HUBOpportunities e lista StatusAtendimento (5). Altera dados: submetidas existentes recebem Aguardando atendimento.
    Esperado: coluna ok; lista com 5 opções; SemStatus = 0.
34. 34-DDL-MUD-106_analista_responsavel.sql
    O que faz: colunas AnalistaAtendimentoNome e AnalistaAtendimentoEmail e o índice IX_HUBOpportunities_AnalistaAtendimentoEmail.
    Esperado: 3 linhas ok.
35. 35-DML-MUD-107_permissoes_listagem.sql
    O que faz: URLs frontend /FormularioSolicitacao/Analistas e /FormularioSolicitacao/Exportar para os perfis que já abrem o formulário.
    Esperado: as 3 URLs da grade com o mesmo número de perfis.
36. 36-DDL-MUD-108_acesso_team_member.sql
    O que faz: altera HUB.fn_GetOpportunitiesByUserAccess só para acrescentar o membro ativo do Team Member; a regra dos projetos não muda.
    Esperado: 1 linha ok.
37. 37-DDL-MUD-109_kyc_status_texto.sql
    O que faz: coluna StatusTextoBck em HUB.HUBOpportunities (Status em texto livre do KYC-BCK, preenchido pelo HUB). Não altera dados.
    Esperado: 1 linha ok.
38. 38-DDL-MUD-110_reavaliacao_drms.sql
    O que faz: colunas AberturaNovoEngagement e NumeroEngagementOrigem em HUB.HUBOpportunities e lista AberturaNovoEngagement (Sim, Não). Não altera dados.
    Esperado: 2 linhas ok; lista com 2 opções.
39. 39-DML-MUD-111_vinculo_drms.sql
    O que faz: na lista ValidacaoDrmsHub a opção Aprovado passa a Vinculado. Altera dados: solicitações com Aprovado passam a Vinculado (troca 1 para 1). Mostra a contagem antes e depois.
    Esperado: lista Pendente, Vinculado, Reprovado; AindaAprovado = 0; a grade Depois com a mesma soma da grade Antes.
40. 40-DDL-MUD-112_kyc_qsa_gup.sql
    O que faz: coluna ClienteId em HUB.HUBOpportunities; tabelas HUB.HUBOpportunityPesquisaQsa e HUB.HUBOpportunityAnexoNaoAplicavel (com FKs em cascata); lista AnalistaResponsavelBck com 1 opção. Não altera dados.
    Esperado: 4 linhas ok.
41. 41-DML-MUD-113_suplente_team_member.sql
    O que faz: cada Gerente Suplente gravado vira Team Member ativo, Read/Write, papel Pursuit Support (marcado MUD-113). Não duplica quem já é membro e não apaga a coluna GerenteSuplente. Nome sem usuário no portal fica só na coluna (aparece na grade como "sem usuário no portal").
    Esperado: PerdeuAcesso = 0; a grade lista cada suplente com AcessoAntes e AcessoDepois.
42. 42-DDL-MUD-114_campos_rodada_12_11.sql
    O que faz: 8 colunas em HUB.HUBOpportunities (Status em texto livre de Independência, Risco-DRMS e Orçamento; descrição da oportunidade em português, ID do SRM, Ação a ser tomada e Link do DCCS; comentário da validação do DRMS existente). Não altera dados.
    Esperado: 8 linhas ok.
43. 43-DML-MUD-115_lista_tags.sql
    O que faz: lista Tags com as 22 opções do Júpiter; o campo Tags passa a seleção múltipla. Não altera as Tags gravadas nas solicitações.
    Esperado: Tags = 22. Na segunda execução: 0 opções incluídas.
44. 44-DML-MUD-116_carga_usuarios.sql
    O que faz: inclui os usuários pedidos na homologação de 12/11 que ainda não existem (pelo e-mail) e os perfis que ainda não têm: 6 só Executivo e 23 com Central de Cadastro e Executivo. Não altera nem apaga usuário ou perfil existente. O que incluiu fica registrado em HUB.CargaUsuarioMUD116 (o rollback retira só isso).
    Esperado: Usuarios 29, Inativos 0, Executivo 29, Central 23 (em qualquer execução). Inativos maior que 0: usuário que já existia desativado; avisar o TL. Na segunda execução: 0 usuários e 0 perfis incluídos. Os usuários carregados entram no portal com novo login.
45. 45-DML-MUD-117_menu_hub_solicitacao.sql
    O que faz: o item de menu /FormularioSolicitacao passa de "HUB Oportunidades" para "Hub - Solicitação". Só altera se o texto ainda for o antigo; URLs e perfis não mudam.
    Esperado: 1 linha com Description = Hub - Solicitação. Outro texto: avisar o TL. Na segunda execução: 0 itens alterados. O menu novo aparece com novo login.
46. 46-DML-MUD-118_carga_usuarios.sql
    O que faz: inclui os usuários pedidos em 15/11 que ainda não existem (pelo e-mail) e os perfis que ainda não têm: 23 do time do HUB com Central de Cadastro e Executivo, 2 deles também com Administrador, e 1 pessoa só com Executivo. Não altera nem apaga usuário ou perfil existente. O que incluiu fica registrado em HUB.CargaUsuarioMUD118 (o rollback retira só isso).
    Esperado: Usuarios 24, Inativos 0, Executivo 24, Central 23, Administrador 2 (em qualquer execução). Inativos maior que 0: avisar o TL. Na segunda execução: 0 usuários e 0 perfis incluídos. Os usuários carregados entram no portal com novo login.
47. 47-DML-MUD-119_lista_imo_sgo.sql
    O que faz: lista IMO_SGO com as 7 opções pedidas em 15/11; o campo IMO/SGO passa a lista suspensa de uma opção. Não altera o IMO/SGO gravado nas solicitações (texto antigo aparece como valor anterior).
    Esperado: IMO_SGO = 7. Na segunda execução: 0 opções incluídas.
48. 48-DML-MUD-120_validacao_hub_drms.sql
    O que faz: Validação do HUB para DRMS existente: na lista ValidacaoDrmsHub, Vinculado volta a Aprovado e Pendente sai (fica Aprovado e Reprovado). Altera dados: solicitações com Vinculado passam a Aprovado e com Pendente ficam vazias (aguardando a validação do HUB). Mostra a contagem antes e depois. Rodar junto com a publicação da API e do portal desta versão (a API anterior recusa Aprovado). Os scripts 30 e 39, rodados de novo depois deste, não alteram nada.
    Esperado: lista com Aprovado (1) e Reprovado (2); AindaVinculado = 0 e AindaPendente = 0; a grade Depois com a mesma soma da grade Antes (Vinculado somado em Aprovado e Pendente somado em vazio). Na segunda execução: 0 solicitações alteradas.
49. 49-DDL-MUD-121_campos_source_opportunity.sql
    O que faz: 4 colunas NVARCHAR(255) NULL em HUB.HUBOpportunities: AlliancePartner, ReferralSourceCategory, PrimaryReferralSource e PrimaryReferralSourceContact (campos do Júpiter que aparecem conforme a Source of Opportunity; a Referral Source Category usa a lista da integração já carregada pelo 04). Não altera dados.
    Esperado: 4 linhas ok.
50. 50-DDL-MUD-123_dccs_existente.sql
    O que faz: coluna DccsExistente NVARCHAR(3) NULL em HUB.HUBOpportunities (pergunta "DCCS existente?" da aba Independência, grava Sim ou Não) e a lista DccsExistente com Sim e Não. Não altera dados (registro antigo fica sem resposta).
    Esperado: 2 linhas ok. Na segunda execução: 0 opções incluídas.
51. 51-DDL-MUD-124_get_to_green_pricing_orals.sql
    O que faz: 13 colunas NVARCHAR NULL em HUB.HUBOpportunities para os aspectos Pricing (PricingQ1 a PricingQ7) e Orals (OralsQ1 a OralsQ6) do Get to Green. Não altera dados.
    Esperado: 13 linhas ok.
52. 52-DDL-MUD-125_acesso_responsavel_hub.sql
    O que faz: altera HUB.fn_GetOpportunitiesByUserAccess só para acrescentar o Responsável Hub da solicitação e o criador mesmo sem projeto em comum (a regra fica idêntica à da API). Confere antes que a função já tem o Team Member (36) e que a coluna do Responsável Hub existe (34); se faltar, nada é alterado. Não altera dados.
    Esperado: 1 linha ok. Na segunda execução: "função já considera o Responsável Hub e o criador".
53. 53-DML-MUD-126_imo_sgo_none.sql
    O que faz: na lista IMO_SGO a opção "one" passa a "None" (texto pedido pela área em 23/11). Altera dados: solicitações com IMO/SGO "one" passam a "None" (mesma opção). Depois dele, o 47 rodado de novo não recria "one".
    Esperado: 1 linha ok. Na segunda execução: 0 opções trocadas e 0 solicitações convertidas.
54. 54-DML-MUD-127_anexo_calculadora_risco.sql
    O que faz: tipo de anexo "Calculadora de risco (aplicável T&T)" na aba Risco-DRMS, opcional (não é cobrado ao finalizar). Não altera dados.
    Esperado: 1 linha ok. Na segunda execução: 0 tipos incluídos.
55. 55-DDL-MUD-128_gup_informada.sql
    O que faz: coluna GupInformada NVARCHAR(255) NULL em HUB.HUBOpportunities ("GUP correta (se divergente)", aba KYC-BCK) e recompila a função de acesso (SELECT O.*). Não altera dados. Rodar ANTES de publicar a API desta versão.
    Esperado: 1 linha ok.
56. 56-DDL-MUD-129_confirmacao_kyc_case_continuance.sql
    O que faz: colunas ConfirmacaoEnvolvidosBck NVARCHAR(10) NULL (confirmação das pessoas envolvidas, aba KYC-BCK), CaseContinuanceDrms BIT NULL e NumeroDrmsAnterior NVARCHAR(50) NULL ("Case continuance?" e o número do DRMS anterior, aba Risco-DRMS) em HUB.HUBOpportunities e recompila a função de acesso (SELECT O.*). Não altera dados. Rodar ANTES de publicar a API desta versão (sem o 56, a API dá erro ao abrir qualquer solicitação).
    Esperado: 3 linhas ok.
57. 57-DML-MUD-130_status_pendente_engagement_team.sql
    O que faz: acrescenta a opção "Pendente Engagement Team" no fim da lista do Status da solicitação (StatusAtendimento), com os mesmos dados das demais opções. Não altera solicitações nem as outras opções. Rodar na mesma janela da publicação da API desta versão (a API anterior recusa o valor novo com "Escolha uma opção da lista.").
    Esperado: grade com 6 opções, a nova por último, e 1 linha ok. Na segunda execução: 0 opção incluída.

NOVO LOGIN
Os usuários precisam sair e entrar no portal depois do 06, do 09, do 10, do 28, do 35, do 44, do 45 e do 46 (as permissões e os perfis ficam
na sessão). Na prática: avisar uma vez, depois da publicação dos sites.

O QUE ESTES SCRIPTS NÃO FAZEM
Não apagam nem renomeiam coluna ou tabela existente. Alteram dados só no 26 (Status da criação = Inicial), no 33 (submetidas = Aguardando
atendimento), no 39 e no 48 (Validação do DRMS: o 39 troca Aprovado por Vinculado e o 48 troca Vinculado por Aprovado e Pendente por vazio;
em sequência, o resultado é Aprovado), no 41 (Gerente Suplente vira Team Member), nos 44 e 46 (usuários e perfis que faltam), no 45 (texto
do menu) e no 53 (IMO/SGO "one" passa a "None").

ROLLBACK (pasta Rollback, mesmos nomes de Commit)
- Rodar em ordem numérica DECRESCENTE, cada um em janela nova, só depois de voltar a API e o portal à versão anterior.
- DEV e QA/HML: o 57 (desfaz só esta versão); para voltar também o pacote de 25/11, do 57 ao 56; e o de 24/11, do 57 ao 53 (testado: o
  banco volta ao inventário de antes do 57, do 56 ou do 53; rodar de novo não muda nada).
- PRODUÇÃO, se o pacote todo precisar sair: do 57 ao 02 pela pasta Rollback. Os rollbacks do 01, 07, 08, 10, 11, 13, 14 e 16 a 21 só mostram
  um aviso e não alteram nada: esses scripts criam tabelas e colunas (alguns também opções de lista e tipos de anexo) só quando faltam, sem
  guardar o que já existia. Para tirar também essa estrutura, restaurar o backup feito antes do pacote (desfaz tudo o que foi gravado depois
  dele); com o formulário fora do ar, ela não atrapalha outras telas.
- 57: retira a opção "Pendente Engagement Team" quando nenhuma solicitação (nem excluída) tem esse status. Com solicitação usando o valor,
  a opção fica e a grade lista as solicitações; nenhum status é alterado (a versão anterior da tela mostra o valor gravado e o mantém).
- 56: retira as 3 colunas ConfirmacaoEnvolvidosBck, CaseContinuanceDrms e NumeroDrmsAnterior (as respostas se perdem: as grades listam o que se
  perde; salvar antes de seguir) e recompila a função de acesso.
- 55: retira a coluna GupInformada (a GUP informada se perde: a primeira grade lista o que se perde; salvar antes de seguir) e recompila a
  função de acesso.
- 54: retira o tipo de anexo Calculadora de risco quando não há anexo gravado nele (com anexo, o tipo fica e aparece na grade).
- 53: "None" volta a "one" na lista IMO_SGO e nas solicitações (sem perda).
- 52: devolve a função de acesso do 36 (com o Team Member, sem o Responsável Hub e sem o criador fora de projeto). Rodar antes do rollback do 36.
- 51: retira as 13 colunas de Pricing e Orals (as respostas se perdem) e recompila a função de acesso.
- 50: retira a lista DccsExistente e a coluna DccsExistente (as respostas se perdem) e recompila a função de acesso.
- A função de acesso guarda a lista de colunas da última compilação: os rollbacks do 56, do 55, do 51 e do 50 a recompilam. Num rollback mais fundo (abaixo
  do 50), ela volta a ser recompilada pelo rollback do 36; até lá não é usada pelos rollbacks nem pela API. Se o rollback parar entre o 49
  e o 37, recompilar antes de consultar a função: EXEC sys.sp_refreshsqlmodule N'HUB.fn_GetOpportunitiesByUserAccess';
- 49: retira as 4 colunas da MUD-121 (o que foi digitado nelas se perde).
- 48: a lista volta a Pendente, Vinculado e Reprovado; Aprovado volta a Vinculado e DRMS existente sem validação volta a Pendente (sem perda).
- 47: retira as 7 opções da lista IMO_SGO, com "one" ou "None" (o IMO/SGO gravado fica; o campo volta a texto livre).
- 46 e 44: retiram só os usuários e perfis incluídos por eles (registros HUB.CargaUsuarioMUD118 e HUB.CargaUsuarioMUD116). Usuário que já tem
  outro vínculo fica e aparece na grade final.
- 45: o menu volta a "HUB Oportunidades" (só se estiver com o texto do 45).
- 43: retira as 22 opções da lista Tags (as Tags gravadas ficam).
- 42: retira as 8 colunas da MUD-114 (o que foi digitado nelas se perde).
- 41: apaga os Team Members marcados MUD-113 (a coluna GerenteSuplente continua com o valor).
- 40: apaga a Pesquisa QSA, as marcações de anexo não aplicável, a coluna ClienteId e a lista do Analista do BCK.
- 39: Vinculado volta a Aprovado na lista e nas solicitações (sem perda).
- 38: retira as colunas AberturaNovoEngagement e NumeroEngagementOrigem e a lista.
- 37: retira a coluna StatusTextoBck.
- 36: devolve a função de acesso do 02.
- 35 e 28: retiram as URLs novas e seus vínculos.
- 34, 33, 30 e 26: retiram as colunas criadas e as listas novas; o 26 devolve as 7 opções anteriores de TipoRequisicao.
- 32: devolve a lista de sales credit da MUD-101.
- 31: retira as opções de IMO_SGO e Tags.
- 29 e 27: apagam as tabelas de Team Member e de comentários (os registros se perdem).
- 25, 24 e 23: retiram as colunas das abas Orçamento, Riscos e Independência e os tipos de anexo sem anexo gravado.
- 22: apaga a tabela do conteúdo dos anexos (os arquivos enviados se perdem).
- 15: desfaz a carga da taxonomia FY27.
- 12: reativa os 3 tipos de anexo do KYC-BCK.
- 09 e 06: tiram dos perfis a URL da consulta de cliente e o menu do formulário.
- 05 e 04: não necessário (opções novas não afetam outras telas).
- 03: remove os 3 índices de mesmo nome. 02: remove a função de acesso.

SITES
Executar estes scripts antes dos sites. Publicação de API e APP no readme.txt dos sites.

DEVOLVER
As 5 grades da conferência antes e depois, um print da conferência do fim de cada script e, em caso de erro, a aba Messages.
