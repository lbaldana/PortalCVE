# Scripts HUB - pacote do formulário de solicitações

Sem migrations: os scripts são aplicados manualmente (SSMS, sem modo SQLCMD), um por vez, **cada um em uma janela nova** (estado de sessão como `NOEXEC` ou transação aberta atrapalha o script seguinte), na ordem abaixo. Todos são idempotentes
(rodar de novo não altera nada), em UTF-8 com BOM e compatíveis com o nível de compatibilidade 120 do SQL Server (rodam também no 150).

O passo a passo para quem não conhece o projeto está em `PACOTE-HOMOLOGACAO.md`; cada objeto do banco, com o script que o cria, está em
`CATALOGO-OBJETOS.md`.

**Pacote para QA/HML e produção (GMUD):** `Scripts/Commit` e `Scripts/Rollback` com os scripts 01 a 57 e o mesmo nome nas duas pastas
(número da ordem e tipo na frente). Os de `Commit` são cópias exatas dos arquivos desta pasta; os de `Rollback` de 26 a 57 são cópias dos
`mudancas/MUD-xx_rollback_*.sql` e os de 01 a 25 foram montados a partir do pacote de 09/11, o readme cumulativo `Scripts/readme.txt`, o readme dos sites `Scripts/readme-sites.txt` e a
conferência única antes e depois `Scripts/conferencia-pacote-hub.sql` (somente leitura; roda também num banco sem o formulário e diz o trecho a rodar).

## Antes de começar
- Backup do banco do ambiente.
- Inventário do ambiente **antes** (`sustentacao/07_inventario_ambiente_hub.sql`): salvar a grade (Save Results As > CSV).
- No `06_permissoes_menu_HUB.sql`, ajustar `@MenuKey` (chave numérica livre no menu do ambiente) e `@Perfis` (Ids dos perfis que acessam a tela).
- Rodar um script por vez, na ordem. Erro em um script: parar e não seguir para o próximo.
- `03_indices_acesso.sql` cria índices em `Opportunity.OpportunitySecurityAccess` (tabela grande): rodar fora do horário de uso.

## Ordem única (ambiente vazio ou parcial, como a homologação)

Vale para banco sem nada do formulário e para banco que já tem parte dele: tabela e coluna que já existem não são recriadas. Num banco que
já tinha as listas, o 04 grava a origem neutra (`Lista = Integracao`) nas listas da integração; o 06 vincula os perfis de `@Perfis`.

| Ordem | Script | O que faz | Pronto quando (conferência do fim do script) |
|---|---|---|---|
| 1 | `01_schema_e_tabelas_HUB.sql` | Schema `HUB`; tabelas `HUBOpportunities`, `HUBOpportunitySplit`, `ERSOpcoesEscolha`, `ServiceLineL3`/`L4`/`L5`, com as colunas e restrições de todas as mudanças (MUD-24, 55, 75, 85, 87 a 92) | As 6 tabelas listadas com a quantidade de colunas |
| 2 | `02_funcao_acesso_HUB.sql` | Função `HUB.fn_GetOpportunitiesByUserAccess` | A função aparece na conferência |
| 3 | `03_indices_acesso.sql` | Índices da busca por usuário e projeto em `Opportunity.OpportunitySecurityAccess` (só cria se não houver um equivalente) | Índices com chave `UserEmail`, `ServiceProjectName` e `UserName` |
| 4 | `04_listas_HUB.sql` | Opções das listas da tela em `HUB.ERSOpcoesEscolha`: integração, Get to Green, listas do HUB (exportadas do DEV), Business, status das abas e DRMS existente | Nenhuma lista com 0 opções, exceto `PON` (sem origem definida) |
| 5 | `05_service_lines.sql` | Service Lines L3 (8), L4 (25) e L5 (243), exportadas do DEV | As três tabelas com linhas e `SemPai` = 0 |
| 6 | `06_permissoes_menu_HUB.sql` | 15 URLs `/FormularioSolicitacao`, menu e vínculo com os perfis de `@Perfis` | 15 URLs e o menu em cada perfil de `@Perfis` |
| 7 | `mudancas/MUD-55_split_colecoes.sql` | Coleções da split (4 colunas JSON e restrições) | 4 linhas, cada uma com `AceitaNulo` = 1 e a restrição `CK_HUBOpportunitySplit_*` |
| 8 | `mudancas/MUD-24_drms_existente.sql` | Colunas e lista do DRMS existente | 2 colunas e a lista `UtilizarDrmsExistente` com 2 opções `ok` |
| 9 | `mudancas/MUD-73_permissao_consulta_cliente.sql` | URL `/FormularioSolicitacaoCliente/Consultar` para os perfis que abrem o formulário | URL vinculada aos perfis |
| 10 | `mudancas/MUD-45_anexos_tabelas.sql` | Tabelas de anexos e URLs `/FormularioSolicitacaoAnexos/...` | Tabelas e URLs `ok` |
| 11 | `mudancas/MUD-32_anexos_categorias.sql` | Colunas `Aba` e `Responsavel` e os 5 tipos de anexo do KYC-BCK | 5 linhas `ok` (depois da 12, BCK e QSA mostram `DIVERGE`: esperado) |
| 12 | `mudancas/MUD-84_anexos_somente_bck_qsa.sql` | Só BCK e QSA ativos (os outros 3 ficam com `Ativa = 0`; nada é apagado) | 5 linhas `ok` |
| 13 | `mudancas/MUD-85_kyc_status_bck.sql` | Coluna e lista `StatusBck` | Coluna `ok` e 6 opções `ok` |
| 14 | `mudancas/MUD-75_kyc_colecoes.sql` | Listas adicionais do KYC-BCK (2 colunas JSON e restrições) | 2 linhas, cada uma com `AceitaNulo` = 1 e a restrição `CK_HUBOpportunities_*` |
| 15 | `mudancas/MUD-03_carga_taxonomia_fy27.sql` | Taxonomia FY27 da split (CSL1 a CSL4 e Local CSL, em cascata) | Última grade `GRAVOU` e 4/16/45/118/710 opções |
| 16 | `mudancas/MUD-87_status_abas.sql` | Status das abas (8 colunas e listas) e ID Oportunidade | Conferências 1 e 2 `ok`; conferência 3 sem linhas |
| 17 | `mudancas/MUD-88_auditoria_responsaveis_hub.sql` | Auditoria dos responsáveis do HUB | 4 linhas `ok` |
| 18 | `mudancas/MUD-89_basic_information.sql` | Motivo e comentário do encerramento e Billing Arrangement com várias opções | 3 linhas `ok`; listas `ok` |
| 19 | `mudancas/MUD-90_framework_agreement.sql` | Colunas do Framework Agreement | 4 linhas `ok` |
| 20 | `mudancas/MUD-91_basic_information_complemento.sql` | Recurring (anos e valor por ano) e Competidor | 4 linhas `ok` (3 colunas e a restrição) |
| 21 | `mudancas/MUD-92_split_complemento.sql` | Access Type na split | 2 linhas `ok` |
| 22 | `mudancas/MUD-93_anexos_conteudo.sql` | Conteúdo dos anexos (armazenamento provisório no banco) | 3 linhas `ok` |
| 23 | `mudancas/MUD-95_independencia.sql` | Aba Independência: 4 colunas e 4 tipos de anexo | 8 linhas `ok` |
| 24 | `mudancas/MUD-96_riscos.sql` | Aba Riscos: Analista DRMS e 5 tipos de anexo | 11 linhas `ok` |
| 25 | `mudancas/MUD-97_orcamento.sql` | Aba Orçamento: 3 colunas e 2 tipos de anexo | 6 linhas `ok` |
| 26 | `mudancas/MUD-98_dados_solicitacao.sql` | Dados da solicitação: 5 colunas e listas `TipoRequisicao` (substitui as opções), `StatusCriacaoOportunidade` e `OportunidadeJaCriada`. **Altera dados:** Status da criação = Inicial nas não excluídas | 5 linhas `ok`; listas 6, 6 e 2; `SemStatus` = 0 |
| 27 | `mudancas/MUD-99_comentarios.sql` | Tabela de comentários da solicitação | 3 linhas `ok` |
| 28 | `mudancas/MUD-100_permissoes_rotas_novas.sql` | URLs `/FormularioSolicitacaoComentarios/...` para os perfis que abrem o formulário | 3 URLs com o mesmo número de perfis |
| 29 | `mudancas/MUD-101_team_member.sql` | Tabela de Team Member e 2 listas de papéis | 2 linhas `ok`; listas 10 e 3 |
| 30 | `mudancas/MUD-102_validacao_drms.sql` | Coluna e lista da Validação do DRMS | 1 linha `ok`; lista com 3 opções |
| 31 | `mudancas/MUD-103_listas_sgo_tags.sql` | Listas `IMO_SGO` e `Tags` (hoje sem opções; recebe a carga quando as listas chegarem) | 2 linhas com 0 opções até a carga |
| 32 | `mudancas/MUD-104_team_member_sales_credit.sql` | Lista de sales credit: None, Originator, Lead e Primary | 4 opções na ordem |
| 33 | `mudancas/MUD-105_status_solicitacao.sql` | Status da solicitação (atendimento do HUB): coluna e lista. **Altera dados:** submetidas = Aguardando atendimento | Coluna `ok`; 5 opções; `SemStatus` = 0 |
| 34 | `mudancas/MUD-106_analista_responsavel.sql` | Analista responsável: 2 colunas e índice | 3 linhas `ok` |
| 35 | `mudancas/MUD-107_permissoes_listagem.sql` | URLs `/FormularioSolicitacao/Analistas` e `/Exportar` | 3 URLs com o mesmo número de perfis |
| 36 | `mudancas/MUD-108_acesso_team_member.sql` | Função de acesso acrescenta o membro ativo do Team Member | 1 linha `ok` |
| 37 | `mudancas/MUD-109_kyc_status_texto.sql` | KYC-BCK: coluna do Status em texto livre do HUB | 1 linha `ok` |
| 38 | `mudancas/MUD-110_reavaliacao_drms.sql` | Reavaliação do DRMS: colunas Abertura de novo engagement e Número do engagement de origem; lista `AberturaNovoEngagement` | 2 linhas `ok`; lista com 2 opções |
| 39 | `mudancas/MUD-111_vinculo_drms.sql` | Vínculo do DRMS: a opção Aprovado passa a Vinculado. **Altera dados:** solicitações com Aprovado passam a Vinculado | Lista Pendente, Vinculado, Reprovado; `AindaAprovado` = 0 |
| 40 | `mudancas/MUD-112_kyc_qsa_gup.sql` | KYC-BCK: id do cliente (GUP do cadastro), tabela da Pesquisa QSA, tabela da marcação de anexo não aplicável e lista do Analista do BCK | 4 linhas `ok` |
| 41 | `mudancas/MUD-113_suplente_team_member.sql` | Gerente Suplente vira Team Member Read/Write. **Altera dados:** inclui membros marcados `MUD-113` | `PerdeuAcesso` = 0 |
| 42 | `mudancas/MUD-114_campos_rodada_12_11.sql` | Status em texto livre de Independência, Risco-DRMS e Orçamento; Independência: descrição em português, ID do SRM, Ação a ser tomada e Link do DCCS; Risco-DRMS: comentário da validação do DRMS | 8 linhas `ok` |
| 43 | `mudancas/MUD-115_lista_tags.sql` | Lista `Tags` com as 22 opções (o campo vira seleção múltipla) | `Tags` = 22 |
| 44 | `mudancas/MUD-116_carga_usuarios_13_11.sql` | Carga de usuários da homologação de 12/11: 6 só Executivo e 23 Central de Cadastro + Executivo; só inclui o que não existe, registro em `HUB.CargaUsuarioMUD116`. **Altera dados:** usuários e perfis | `Usuarios` 29, `Inativos` 0, `Executivo` 29, `Central` 23 |
| 45 | `mudancas/MUD-117_menu_hub_solicitacao.sql` | Item de menu `/FormularioSolicitacao` passa de "HUB Oportunidades" para "Hub - Solicitação" (só se ainda estiver com o texto antigo). **Altera dados:** descrição do menu | 1 linha com `Hub - Solicitação` |
| 46 | `mudancas/MUD-118_carga_usuarios_15_11.sql` | Carga de usuários de 15/11: 23 do time do HUB com Central de Cadastro + Executivo, 2 deles também Administrador, e 1 pessoa só Executivo; só inclui o que não existe, registro em `HUB.CargaUsuarioMUD118`. **Altera dados:** usuários e perfis | `Usuarios` 24, `Inativos` 0, `Executivo` 24, `Central` 23, `Administrador` 2 |
| 47 | `mudancas/MUD-119_lista_imo_sgo.sql` | Lista `IMO_SGO` com as 7 opções de 15/11 (o campo vira lista suspensa de uma opção) | `IMO_SGO` = 7 |
| 48 | `mudancas/MUD-120_validacao_hub_drms.sql` | Validação do HUB para DRMS existente: a lista `ValidacaoDrmsHub` passa a Aprovado e Reprovado. **Altera dados:** Vinculado passa a Aprovado e Pendente fica vazio (aguardando). Publicar junto com a API e o portal desta versão. A 30 (`MUD-102`) e a 39 (`MUD-111`) ganharam guarda: rodadas de novo depois desta, não alteram nada | Lista Aprovado, Reprovado; `AindaVinculado` 0; `AindaPendente` 0 |
| 49 | `mudancas/MUD-121_campos_source_opportunity.sql` | Basic Information: colunas Alliance Partner (Source of Opportunity = Alliance Partner Sourced) e Referral Source Category, Primary Referral Source e Primary Referral Source Contact (Referral - External); a Referral Source Category usa a lista da integração do 04 | 4 linhas `ok` |

| 50 | `mudancas/MUD-123_dccs_existente.sql` | Aba Independência: coluna `DccsExistente` (pergunta "DCCS existente?", grava Sim ou Não) e lista `DccsExistente` (Sim, Não). Não altera dados | 2 linhas `ok` |
| 51 | `mudancas/MUD-124_get_to_green_pricing_orals.sql` | Get to Green: 13 colunas dos aspectos Pricing (`PricingQ1` a `PricingQ7`) e Orals (`OralsQ1` a `OralsQ6`). Não altera dados | 13 linhas `ok` |
| 52 | `mudancas/MUD-125_acesso_responsavel_hub.sql` | `HUB.fn_GetOpportunitiesByUserAccess` acrescenta o Responsável Hub e o criador sem projeto em comum (regra idêntica à da API); confere antes a `MUD-108` e a coluna da `MUD-106`. Não altera dados | 1 linha `ok` |
| 53 | `mudancas/MUD-126_imo_sgo_none.sql` | Lista `IMO_SGO`: a opção "one" passa a "None". **Altera dados:** IMO/SGO "one" gravado passa a "None". Depois dele, o 47 rodado de novo não recria "one" | 1 linha `ok` |
| 54 | `mudancas/MUD-127_anexo_calculadora_risco.sql` | Tipo de anexo `RSC_CALCULADORA_RISCO` ("Calculadora de risco (aplicável T&T)") na aba Risco-DRMS, opcional. Não altera dados | 1 linha `ok` |
| 55 | `mudancas/MUD-128_gup_informada.sql` | Coluna `GupInformada` NVARCHAR(255) ("GUP correta (se divergente)", aba KYC-BCK) e recompilação da função de acesso. Não altera dados. Antes da API | 1 linha `ok` |
| 56 | `mudancas/MUD-129_confirmacao_kyc_case_continuance.sql` | Colunas `ConfirmacaoEnvolvidosBck` NVARCHAR(10) (confirmação das pessoas envolvidas, aba KYC-BCK), `CaseContinuanceDrms` BIT e `NumeroDrmsAnterior` NVARCHAR(50) ("Case continuance?" e número do DRMS anterior, aba Risco-DRMS) e recompilação da função de acesso. Não altera dados. Antes da API | 3 linhas `ok` |
| 57 | `mudancas/MUD-130_status_pendente_engagement_team.sql` | Lista `StatusAtendimento`: acrescenta a opção "Pendente Engagement Team" no fim (mesmos dados das demais opções). Não altera dados. Na mesma janela da API desta versão | 6 opções, a nova por último; 1 linha `ok` |

Situação em 26/11: DEV com 01 a 56 aplicados (rodar só o 57); QA/HML com 01 a 56 (só o 57), 01 a 55 (o 56 e o 57) ou 01 a 52 (do 53 ao 57),
conforme a grade 3 da conferência; antes da API e do portal desta versão (o 57 na mesma janela).

Rollback dos scripts 26 a 57: arquivos `mudancas/MUD-xx_rollback_*.sql`, de 57 a 26, só com a API e o portal da versão anterior (o do 52
antes do 36).

Depois do 6, da 9, da 10 e da 28 (`MUD-100`) da 35 (`MUD-107`) e da 45 (`MUD-117`), os usuários precisam sair e entrar no portal (as permissões ficam na sessão).
Por último: inventário **depois** e `sustentacao/comparar_inventario.ps1` contra `sustentacao/inventario-esperado.txt` (zero diferença
não explicada; diferenças esperadas em `sustentacao/diferencas-explicadas.txt`).

## DEV (alinhamento)

O DEV já tem 01, 02, 04, 05, 06, MUD-45 e MUD-32 (inventário de 07/11). Para alinhar, só estes, nesta ordem, **antes** de publicar a API e o
portal (a API desta versão lê colunas que só existem depois deles):

`03` → `MUD-55` → `MUD-24` → `MUD-73` → `MUD-84` → `MUD-85` → `MUD-75` → `MUD-03` → `MUD-87` → `MUD-88` → `MUD-89` → `MUD-90` → `MUD-91` →
`MUD-92` → `MUD-93` → `MUD-95` → `MUD-96` → `MUD-97` → `MUD-98` → `MUD-99` → `MUD-100` → `MUD-101` → `MUD-102` → `MUD-103` → `MUD-104` → `MUD-105` → `MUD-106` → `MUD-107` → `MUD-108` → `MUD-109` → `MUD-110` → `MUD-111` → `MUD-112` → `MUD-113` → `MUD-114` → `MUD-115` → `MUD-116` → `MUD-117` → `MUD-118` → `MUD-119` → `MUD-120` → `MUD-121`

Os já aplicados no DEV (01, 02, 04, 05, 06, MUD-45, MUD-32) **não** são rodados de novo (o 04 regravaria a origem das listas e o 06 vincularia
os perfis de `@Perfis`). Cada um dos scripts acima pode rodar de novo sem efeito (testado). Inventário antes e depois e comparação com
`comparar_inventario.ps1`. Depois da validação do time: `sustentacao/limpeza_dev_hub.sql` (diagnóstico; grava só com `@Confirmar = 1`).

## Opcionais (fora da sequência e do pacote GMUD)

Só rodam com aprovação do TL. Não entram na ordem acima nem em `Scripts/Commit`/`Scripts/Rollback`.

| Script | O que faz | Rollback |
|---|---|---|
| `opcional/OPCIONAL-MUD-122_retirar_central_fora_planilha_15_11.sql` | Retira o perfil Central de Cadastro de quem não está na planilha de 15/11 do time do HUB e o recebeu pela carga de 13/11 (registro `HUB.CargaUsuarioMUD116`). Hoje: 1 pessoa. O Executivo fica. Grava o retirado em `HUB.RetiradaPerfilMUD122`. **Altera dados.** Rodar o 44 de novo depois dele devolve o perfil (o 44 inclui o que falta): se precisar repetir o 44, rode este de novo em seguida | `opcional/OPCIONAL-MUD-122_rollback_retirar_central_fora_planilha_15_11.sql` devolve o perfil. Em rollback geral, rode-o **antes** do rollback do 44 |

## Somente leitura (conferências)

| Script | Para que serve |
|---|---|
| `sustentacao/07_inventario_ambiente_hub.sql` | Inventário do ambiente: resumo por script (`OK`/`FALTA`), objetos, colunas, restrições, índices, listas, URLs e solicitações |
| `sustentacao/comparar_inventario.ps1` | Compara dois inventários (ou um com o `inventario-esperado.txt`). Windows PowerShell 5.1 |
| `mudancas/MUD-01_exportar_listas_dev.sql` | Exporta as listas do HUB e as Service Lines (já estão no 04 e no 05; usar só se o DEV mudar) |
| `mudancas/MUD-40_conferencia_listas.sql` | Conferência das listas da tela |
| `mudancas/MUD-06_impacto_solicitacoes.sql` | Solicitações gravadas com valor fora das listas novas |
| `mudancas/MUD-86_conferir_nulidade.sql` | Colunas do KYC-BCK e das mudanças: existem e aceitam NULL |
| `tools/diagnostico_completo_hub.sql` | Diagnóstico por usuário (`@Email`): acesso, perfis e URLs |

`mudancas/MUD-03_rollback_taxonomia_fy27.sql` desfaz a carga da MUD-03 (altera dados). Rodar só por decisão do TL.

## Consultas de sustentação (`sustentacao/`)
Para atender chamados. Parâmetros no topo de cada script; todos são somente leitura, exceto o `06` e a `limpeza_dev_hub.sql`. Uso de cada um no runbook do
`HUB-Oportunidade/sustentacao.md`.

| Script | Para que serve |
|---|---|
| `01_solicitacao_por_id.sql` | Uma solicitação: status, criador, datas, splits, soma e quem pode ver |
| `02_por_que_usuario_nao_ve.sql` | Por que um usuário vê ou não uma solicitação (excluída, criador, projetos em comum) |
| `03_acesso_do_usuario.sql` | Perfis do usuário, URLs da tela que faltam, menu e permissões repetidas |
| `04_listas.sql` | Opções de uma lista, cascatas sem pai e listas vazias |
| `05_saude_do_modulo.sql` | Contagens por status, rascunhos parados, inconsistências, índices e tamanho das tabelas |
| `06_restaurar_exclusao_logica.sql` | **Altera dados.** Desfaz a exclusão lógica de uma solicitação, em transação, com `@Confirmar = 1` |
| `07_inventario_ambiente_hub.sql` | Inventário do ambiente (antes e depois de cada aplicação) |
| `08_etapa_e_status.sql` | Etapa atual e situação de cada etapa de uma solicitação (mesma regra da listagem) |
| `09_id_integracao.sql` | Busca pelo ID Oportunidade e IDs repetidos |
| `10_perfil_hub_do_usuario.sql` | Se o usuário tem o perfil HUB (Central de Cadastro ou Administrador) |
| `11_engagement_filho_aditivo.sql` | Engagement filho e Aditivo já gravados: Opportunity Type e "já foi criada?" (regra de 25/11) |
| `12_status_pendente_engagement_team.sql` | Opções do Status da solicitação, solicitações com "Pendente Engagement Team" e DCCS com o cliente no DESC e Não, por situação, condição e status do DCCS (rascunhos que o envio passa a cobrar) |
| `13_perfis_e_menu_do_usuario.sql` | Perfis de um usuário (por e-mail), origem de cada vínculo (cargas 44 e 46), menu e páginas de Administração de cada perfil e perfis do ambiente ligados a Administração |
| `14_visao_central_admin.sql` | Visão da Central de Cadastro e do Administrador: perfis do ambiente e do usuário, quantas solicitações ele vê pela regra da solicitação e quantas não vê, as 20 mais recentes que não vê |
| `limpeza_dev_hub.sql` | **Altera dados (só DEV).** Exclusão lógica das solicitações de teste listadas, vínculos repetidos e vínculos das URLs antigas; diagnóstico por padrão, grava com `@Confirmar = 1` em transação, com cópia em `HUB.LimpezaDev*` |

## Observações
- **Regra de acesso:** a Central de Cadastro e o Administrador (perfil escolhido no login e presente no cadastro) veem todas as
  solicitações não excluídas. Para os demais perfis, a API aplica a mesma regra da `HUB.fn_GetOpportunitiesByUserAccess` (o usuário vê
  as solicitações que criou, as dos usuários dos mesmos projetos e aquelas de que é Responsável Hub ou Team Member ativo).
- **Listas do HUB e Service Lines (04 e 05):** vêm da exportação da MUD-01 no DEV (inventário de 07/11), sem linhas repetidas e sem opções
  de teste. A coluna `Lista` guarda a origem de cada opção como no DEV (valor de dado; a tela não mostra).
- **Lista `PON`:** sem origem definida; fica vazia na tela até a definição de negócio.
- **MUD-03 fora do 04:** a taxonomia tem a mesma opção em pais diferentes (cascata); o 04 grava por lista e opção, então a carga continua
  num script próprio, na ordem acima.
