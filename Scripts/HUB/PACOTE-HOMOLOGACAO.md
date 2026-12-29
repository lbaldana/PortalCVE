# Pacote de banco do formulário de solicitações - homologação

Para quem aplica os scripts sem conhecer o projeto. Vale para banco **vazio** (sem nada do formulário) e para banco **parcial** (com parte
dele): a ordem é a mesma; tabela e coluna que já existem não são recriadas (num banco que já tinha as listas, o 04 grava a origem neutra
das listas da integração e o 06 vincula os perfis de `@Perfis`). A publicação dos sites está em `HUB-Oportunidade/publicacao-iis.md`.
Cada objeto criado está descrito em `CATALOGO-OBJETOS.md`.

## 1. Pré-requisitos

| Item | Como conferir |
|---|---|
| SQL Server 2014 ou mais novo; nível de compatibilidade 120 ou maior | `SELECT @@VERSION; SELECT compatibility_level FROM sys.databases WHERE name = DB_NAME();` |
| Banco do portal com os schemas `Identity` e `Opportunity` (o formulário usa `Identity.Permission`, `Identity.SystemProfile`, `Identity.SystemProfilePermission`, `Identity.UserSystemProfile`, `Identity.[User]` e `Opportunity.OpportunitySecurityAccess`) | Linha `02b` do inventário: todas `OK` |
| Usuário que executa: `db_owner` no banco (cria schema, tabelas, função, índices e grava permissões do portal) | `SELECT IS_ROLEMEMBER('db_owner');` = 1 |
| **Backup do banco** antes do primeiro script | Arquivo `.bak` com data e hora |
| SSMS (não precisa do modo SQLCMD). Abrir cada arquivo **em uma janela nova** (Arquivo > Abrir), conferir o banco selecionado na barra de ferramentas e rodar com F5 | - |
| Arquivos em UTF-8: abrir pelo SSMS (Arquivo > Abrir), não copiar e colar de outro editor | Acentos aparecem certos no script |

## 2. Antes de começar

1. Abrir `sustentacao/07_inventario_ambiente_hub.sql`, rodar (F5) e salvar a grade: botão direito > **Save Results As...** > CSV
   (`inventario-antes.csv`). É a foto do ambiente antes.
2. Abrir `06_permissoes_menu_HUB.sql` e ajustar, no topo:
   - `@MenuKey`: chave numérica livre no menu do portal. Para ver as usadas:
     `SELECT [Key], Url FROM Identity.Permission WHERE [Type] = 'menu' ORDER BY [Key];`
   - `@Perfis`: Ids dos perfis que acessam a tela (Administrador, Executivo e Central de Cadastro). Para ver:
     `SELECT Id, Name FROM Identity.SystemProfile ORDER BY Id;`
3. Agendar o `03_indices_acesso.sql` para fora do horário de uso (cria índices numa tabela grande).

## 3. Ordem única

**Pacote atual:** `Scripts/Commit`, de 01 a 57, com o readme cumulativo `Scripts/readme.txt` (o que faz e o esperado de cada script, o
trecho do DEV, só o 57, o de QA/HML, só o 57, o 56 e o 57 ou de 53 a 57 conforme a grade 3 da conferência, e o de um ambiente sem o formulário, de 01 a 57) e a conferência única `Scripts/conferencia-pacote-hub.sql`
(rodar antes e depois). A tabela abaixo e a seção 4 detalham de 01 a 25 (os nomes em `Scripts/Commit` levam o número na frente).

Um script por vez. Depois de cada um, olhar a aba **Messages** (nenhum erro em vermelho) e a grade de conferência do fim do script.
Erro: **parar** e não seguir; anotar a mensagem.

| Ordem | Script | Tempo | Altera dados? |
|---|---|---|---|
| 1 | `01_schema_e_tabelas_HUB.sql` | < 1 min | Estrutura |
| 2 | `02_funcao_acesso_HUB.sql` | < 1 min | Estrutura |
| 3 | `03_indices_acesso.sql` | 1 a 10 min (tamanho da tabela de acesso) | Índices; **fora do horário** |
| 4 | `04_listas_HUB.sql` | < 1 min | Listas |
| 5 | `05_service_lines.sql` | < 1 min | Listas |
| 6 | `06_permissoes_menu_HUB.sql` (**ajustar `@MenuKey` e `@Perfis`**) | < 1 min | Permissões |
| 7 | `mudancas/MUD-55_split_colecoes.sql` | < 1 min | Estrutura |
| 8 | `mudancas/MUD-24_drms_existente.sql` | < 1 min | Estrutura e lista |
| 9 | `mudancas/MUD-73_permissao_consulta_cliente.sql` | < 1 min | Permissões |
| 10 | `mudancas/MUD-45_anexos_tabelas.sql` | < 1 min | Estrutura e permissões |
| 11 | `mudancas/MUD-32_anexos_categorias.sql` | < 1 min | Estrutura e tipos de anexo |
| 12 | `mudancas/MUD-84_anexos_somente_bck_qsa.sql` | < 1 min | Tipos de anexo |
| 13 | `mudancas/MUD-85_kyc_status_bck.sql` | < 1 min | Estrutura e lista |
| 14 | `mudancas/MUD-75_kyc_colecoes.sql` | < 1 min | Estrutura |
| 15 | `mudancas/MUD-03_carga_taxonomia_fy27.sql` | < 1 min | Listas |
| 16 | `mudancas/MUD-87_status_abas.sql` | < 1 min | Estrutura e listas |
| 17 | `mudancas/MUD-88_auditoria_responsaveis_hub.sql` | < 1 min | Estrutura |
| 18 | `mudancas/MUD-89_basic_information.sql` | < 1 min | Estrutura |
| 19 | `mudancas/MUD-90_framework_agreement.sql` | < 1 min | Estrutura |
| 20 | `mudancas/MUD-91_basic_information_complemento.sql` | < 1 min | Estrutura |
| 21 | `mudancas/MUD-92_split_complemento.sql` | < 1 min | Estrutura |
| 22 | `mudancas/MUD-93_anexos_conteudo.sql` | < 1 min | Estrutura (tabela do conteúdo dos anexos) |
| 23 | `mudancas/MUD-95_independencia.sql` | < 1 min | Estrutura e tipos de anexo |
| 24 | `mudancas/MUD-96_riscos.sql` | < 1 min | Estrutura e tipos de anexo |
| 25 | `mudancas/MUD-97_orcamento.sql` | < 1 min | Estrutura e tipos de anexo |
| 26 | `mudancas/MUD-98_dados_solicitacao.sql` | < 1 min | Estrutura, listas e carga do Status da criação = Inicial |
| 27 | `mudancas/MUD-99_comentarios.sql` | < 1 min | Estrutura (tabela de comentários) |
| 28 | `mudancas/MUD-100_permissoes_rotas_novas.sql` | < 1 min | Permissões das rotas de comentários |
| 29 | `mudancas/MUD-101_team_member.sql` | < 1 min | Estrutura (Team Member) e listas |
| 30 | `mudancas/MUD-102_validacao_drms.sql` | < 1 min | Estrutura e lista |
| 31 | `mudancas/MUD-103_listas_sgo_tags.sql` | < 1 min | Listas IMO_SGO e Tags (sem opções até a carga) |
| 32 | `mudancas/MUD-104_team_member_sales_credit.sql` | < 1 min | Lista de sales credit |
| 33 | `mudancas/MUD-105_status_solicitacao.sql` | < 1 min | Estrutura, lista e carga do Status da solicitação nas submetidas |
| 34 | `mudancas/MUD-106_analista_responsavel.sql` | < 1 min | Estrutura e índice |
| 35 | `mudancas/MUD-107_permissoes_listagem.sql` | < 1 min | Permissões da lista de analistas e da exportação |
| 36 | `mudancas/MUD-108_acesso_team_member.sql` | < 1 min | Função de acesso com o Team Member |


**Conferência da taxonomia (logo depois da `MUD-03`):** a última grade do script diz `GRAVOU` ou `NÃO GRAVOU: <motivo>`. Confira também:

```sql
SELECT NomeInterno, COUNT(*) AS Opcoes
FROM HUB.ERSOpcoesEscolha
WHERE NomeInterno IN (N'ClientServiceLevel1', N'ClientServiceLevel2', N'ClientServiceLevel3', N'ClientServiceLevel4', N'LocalClientServiceLevel')
GROUP BY NomeInterno ORDER BY COUNT(*);
```

Pronto quando: 4, 16, 45, 118 e 710 opções. Diferente: rode o script de novo em uma janela nova do SSMS (é idempotente) e leia a última grade.

Rodar duas vezes qualquer script não muda nada (todos foram testados assim, em banco vazio e em banco parcial). Depois do 6, do 9 e do 10, os usuários precisam sair e
entrar no portal para ver as permissões novas.

## 4. Cada script

### 1. `01_schema_e_tabelas_HUB.sql`
- **Objetivo:** criar o schema `HUB` e as tabelas do formulário com todas as colunas (inclusive as das mudanças).
- **Objetos:** `HUB.HUBOpportunities`, `HUB.HUBOpportunitySplit`, `HUB.ERSOpcoesEscolha`, `HUB.ServiceLineL3`, `L4`, `L5`, índices da listagem e
  restrições `CK_*Json`.
- **Parâmetros:** nenhum.
- **Resultado esperado:** grade com as 6 tabelas e a quantidade de colunas; nenhum erro. Em banco que já tinha a tabela com `CriadoPorEmail`
  em `NVARCHAR(MAX)`, aparece a mensagem de que os índices da listagem não foram criados (esperado).
- **Se diferente:** tabela faltando na grade = parar e enviar a aba Messages.
- **Rollback:** restaurar o backup (o script só cria o que falta; não apaga nada).

### 2. `02_funcao_acesso_HUB.sql`
- **Objetivo:** função que diz quais solicitações um usuário vê (as que criou e as dos usuários dos mesmos projetos).
- **Objetos:** `HUB.fn_GetOpportunitiesByUserAccess` (lê `Opportunity.OpportunitySecurityAccess`).
- **Resultado esperado:** a função aparece na conferência.
- **Rollback:** `DROP FUNCTION HUB.fn_GetOpportunitiesByUserAccess;` (só se o formulário for retirado).

### 3. `03_indices_acesso.sql`
- **Objetivo:** índices na tabela de acesso por projeto, para a lista de solicitações abrir rápido.
- **Objetos:** em `Opportunity.OpportunitySecurityAccess`, até 3 índices (`IX_OpportunitySecurityAccess_UserEmail_Projeto`, `..._Projeto_UserEmail`,
  `..._UserName`); cada um só é criado se não houver um equivalente.
- **Impacto:** criação de índice numa tabela grande (bloqueio de escrita durante a criação): **fora do horário de uso**.
- **Resultado esperado:** grade com índices de chave `UserEmail`, `ServiceProjectName` e `UserName`.
- **Rollback:** `DROP INDEX <nome> ON Opportunity.OpportunitySecurityAccess;` para os criados (mensagem "Índice criado: ...").

### 4. `04_listas_HUB.sql`
- **Objetivo:** opções de todas as listas da tela.
- **Cargas:** listas da integração e Get to Green; listas do HUB e Tipo da Requisição (exportadas do DEV); Business; status das abas; DRMS
  existente. Grava por lista e opção (só o que falta ou mudou; não apaga).
- **Resultado esperado:** grade com cada lista da tela e a quantidade de opções; só `PON` com 0 (sem origem definida); a segunda grade mostra
  as listas da integração com `Opcoes` = `Esperado`.
- **Se diferente:** lista da tela com 0 opções (fora `PON`) = avisar o TL.
- **Rollback:** não necessário (opções novas não afetam outras telas).

### 5. `05_service_lines.sql`
- **Objetivo:** Service Lines L3 (8), L4 (25) e L5 (243), exportadas do DEV.
- **Resultado esperado:** três tabelas com linhas e `SemPai` = 0.

### 6. `06_permissoes_menu_HUB.sql`
- **Objetivo:** liberar a tela no portal (15 URLs e o item de menu "HUB Oportunidades") para os perfis de `@Perfis`.
- **Parâmetros:** `@MenuKey` e `@Perfis` (seção 2). O script recusa chave em uso, chave não numérica e perfil inexistente; nesse caso
  **nada é gravado** e a mensagem diz o motivo.
- **Resultado esperado:** cada perfil de `@Perfis` com `UrlsDaTela` = 15 e `Menu` = 1.
- **Rollback (só o menu):**
  `DELETE spp FROM [Identity].[SystemProfilePermission] spp JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId WHERE p.[Type] = N'menu' AND p.Url = N'/FormularioSolicitacao';`

### 7 em diante. Scripts de mudança (`mudancas/`)
Num banco montado pelos scripts 1 a 6 desta versão, a estrutura e as listas já existem: estes scripts só conferem (e criam o que faltar
num banco parcial). Cada um termina com uma grade de conferência.

| Script | Objetivo | Resultado esperado | Rollback |
|---|---|---|---|
| MUD-55 | 4 colunas JSON das coleções da split e as restrições | 4 linhas com `AceitaNulo` = 1 e a restrição `CK_HUBOpportunitySplit_*` | backup |
| MUD-24 | Colunas do DRMS existente e a lista (Sim, Não) | 2 colunas e a lista com 2 opções `ok` | backup |
| MUD-73 | URL da consulta de cliente (`/FormularioSolicitacaoCliente/Consultar`) para os perfis que já abrem o formulário | URL vinculada aos perfis | `DELETE spp FROM [Identity].[SystemProfilePermission] spp JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId WHERE p.Url = N'/FormularioSolicitacaoCliente/Consultar';` |
| MUD-45 | Tabelas de anexos e as 5 URLs `/FormularioSolicitacaoAnexos/...` | tabelas e URLs `ok` | backup |
| MUD-32 | Colunas `Aba` e `Responsavel` e os 5 tipos de anexo | 5 linhas `ok` (depois da MUD-84, BCK e QSA mostram `DIVERGE`: esperado) | backup |
| MUD-84 | Deixa só BCK e QSA ativos (os outros 3 ficam inativos; nada é apagado) | 5 linhas `ok` | `UPDATE HUB.HUBOpportunityAnexoCategoria SET Ativa = 1 WHERE Codigo IN (N'BCK_SRM_APROVADO', N'BCK_RESULTADO_DCCS', N'BCK_ACOES_DCCS'); UPDATE HUB.HUBOpportunityAnexoCategoria SET Nome = N'BCKs', Ordem = 40 WHERE Codigo = N'BCK_BCKS'; UPDATE HUB.HUBOpportunityAnexoCategoria SET Nome = N'QSA empresas', Ordem = 50 WHERE Codigo = N'BCK_QSA_EMPRESAS';` |
| MUD-85 | Coluna e lista do Status do BCK | coluna `ok` e 6 opções `ok` | backup |
| MUD-75 | Colunas das listas adicionais do KYC-BCK e restrições | 2 linhas com `AceitaNulo` = 1 e a restrição `CK_HUBOpportunities_*` | backup |
| MUD-03 | Taxonomia FY27 da split (4/16/45/118/710 opções, em cascata) | última grade `GRAVOU` e contagens iguais | `mudancas/MUD-03_rollback_taxonomia_fy27.sql` |
| MUD-87 | Status das abas (8 colunas e listas) e ID da integração | conferências 1 e 2 `ok`; conferência 3 sem linhas | backup |
| MUD-88 | Auditoria dos responsáveis do HUB (4 colunas) | 4 linhas `ok` | backup |
| MUD-89 | Motivo e comentário do encerramento e Billing Arrangement com várias opções | 3 linhas `ok`; listas `ok` (se a lista de motivo vier `FALTA`, avisar o TL) | backup |
| MUD-90 | Colunas do Framework Agreement | 4 linhas `ok` | backup |
| MUD-91 | Recurring (anos de 1 a 10 e lista JSON com o valor de cada ano) e Competidor | 4 linhas `ok` (3 colunas e a restrição) | backup |
| MUD-92 | Access Type na split (a API grava Default quando vem vazio) | 2 linhas `ok` | backup |
| MUD-93 | Tabela do conteúdo dos anexos (armazenamento provisório no banco, até 10 MB por arquivo) | 3 linhas `ok` | `DROP TABLE HUB.HUBOpportunityAnexoConteudo;` só se o formulário for retirado (apaga os arquivos enviados) |
| MUD-95 | Aba Independência: condições, DESC, LCSP e link do SRM; 4 tipos de anexo | 8 linhas `ok` | backup |
| MUD-96 | Aba Riscos: Analista DRMS; 5 tipos de anexo; confere as listas de risco | 11 linhas `ok` | backup |
| MUD-97 | Aba Orçamento: Número do engagement, reembolso e texto; 2 tipos de anexo | 6 linhas `ok` | backup |

## 5. Conferência final

1. Rodar `sustentacao/07_inventario_ambiente_hub.sql` de novo e salvar como `inventario-depois.csv`.
2. Na seção `01 Resumo por script`, todas as linhas `OK` (nenhuma `FALTA` ou `A MAIS`).
3. Comparar com o esperado (Windows PowerShell, na pasta `Scripts\HUB\sustentacao`):
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\comparar_inventario.ps1 -Antes .\inventario-esperado.txt -Depois C:\caminho\inventario-depois.csv -Explicadas .\diferencas-explicadas.txt -Saida C:\caminho\comparacao.txt
   ```
   Pronto quando: "RESULTADO: iguais (sem diferença não explicada)". Em banco vazio com `@Perfis` = 1, 2 e 3, nem as explicadas aparecem;
   com outros perfis, a quantidade de perfis por URL aparece como explicada.
   A grade pode ser salva como CSV (Save Results As) ou copiada inteira para um `.txt`: o script lê só a coluna `Linha`.
4. Diferença não explicada: enviar ao TL o `comparacao.txt`, os dois inventários e a aba Messages do script suspeito.
5. Guardar como evidência: os dois inventários, a comparação e um print da conferência de cada script.

## 6. Depois do banco

Publicar a API e depois o portal (`HUB-Oportunidade/publicacao-iis.md`). Avisar os usuários para sair e entrar no portal.
