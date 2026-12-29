# Publicação

Versão: 16/11/2026

[[_TOC_]]

## 1. Regras que valem para todo ambiente

- **Ordem fixa:** banco → API → portal → novo login dos usuários. A API nova lê colunas e tabelas que só existem depois dos scripts, e
  as permissões e o menu do portal são carregados no login.
- **Sempre Release.** Em Debug a API aceita chamada sem login e o cabeçalho de teste `X-Debug-User-Email`: nunca publicar Debug em
  servidor.
- **Configuração do servidor fica.** Os pacotes não levam `web.config`, `appsettings*.json`, `log4net.config`, `launchSettings.json`
  nem `.pdb`, e nenhuma pasta do site é apagada antes da cópia. Esta versão não tem chave de configuração nova.
- **Só GET e POST** no IIS (WebDAV): não é preciso liberar PUT nem DELETE.
- **Backup antes de tudo:** banco (DBA) e pastas dos sites com a data no nome.
- Detalhes do IIS, da configuração por ambiente e dos problemas comuns: [publicacao-iis.md](../../HUB-Oportunidade/publicacao-iis.md).

::: mermaid
graph LR
    B["Backup do banco e dos sites"] --> C1["Conferência antes"]
    C1 --> S["Scripts de banco, um por janela"]
    S --> C2["Conferência depois"]
    C2 --> A["API: parar pool, copiar, iniciar"]
    A --> P["Portal: parar pool, copiar, iniciar"]
    P --> L["Usuários saem e entram"]
    L --> T["Teste pós-publicação"]
:::

## 2. DEV

O DEV é publicado pelo líder técnico com duas ferramentas em PowerShell 5.1 (sem Python), mantidas fora deste repositório:

| Ferramenta | Onde roda | Papel |
|---|---|---|
| `PUBLICAR-DEV.ps1` (orquestrador) | Máquina do líder técnico | Executa as etapas em ordem, cada uma parando no primeiro erro e gravando evidência: (1) atualiza os clones do repositório de desenvolvimento e do Azure DevOps; (2) leva os commits da entrega para uma branch `feature/...` do Azure DevOps e compila os 13 projetos; (3) confere o build; (4) banco: conferência antes, scripts e conferência depois, quando há `sqlcmd` ou `Invoke-Sqlcmd`, ou imprime a ordem para o SSMS; antes de rodar, mostra o caminho da conferência e para sem rodar nada se ele não bate com os scripts que vai rodar ou se algum pré-requisito vier com ATENÇÃO; (5) envia a branch (o PR para a `develop` é aberto no portal do Azure DevOps); (6) gera o publish Release da API e do portal sem os arquivos de configuração; (7) compacta o publish com SHA-256 para copiar ao servidor; (8) depois da liberação, roda de novo o script que precisa repetir (o 48) e a conferência depois |
| `02-publicar-dev.ps1` | Servidor do DEV, como administrador | Faz backup das pastas da API e do portal com data e hora, fora do `wwwroot`; para o pool da API, copia o pacote preservando a configuração do servidor, confere que `web.config` e `appsettings` não mudaram, inicia o pool e repete para o portal. Se algo falhar no meio, restaura os dois sites do backup e religa os pools |

Ordem no DEV: scripts da base confirmados → scripts do formulário na ordem do `Scripts/HUB/README.md` → API e portal → usuários saem
e entram → teste rápido. O DEV já tem os scripts até onde o último inventário mostra `OK`; rodar só os que faltam.

## 3. QA/HML e produção (GMUD)

### 3.1 Pacote da demanda

O pacote vai pelo repositório de GMUD, na pasta da demanda `CVE/PRJ67887`:

| Item | Conteúdo |
|---|---|
| `API/` | Publish Release do `DataEntry.Presentation.API`, sem `web.config`, `appsettings*.json`, `log4net.config`, `launchSettings.json` e `.pdb` |
| `APP/` | Publish Release do `DataEntry.Presentation.MVC`, com as mesmas exclusões |
| `Scripts/Commit/` | Scripts de banco numerados (`NN-DDL-...` ou `NN-DML-...`) |
| `Scripts/Rollback/` | Rollback de cada script, com o **mesmo nome** do Commit |
| `Scripts/conferencia-pacote-hub.sql` | Conferência única antes e depois, somente leitura (seção 5) |
| `Scripts/readme.txt` | Roteiro do banco: regra geral, conferência antes e depois, ordem, o que cada script faz, esperado de cada um, rollback e o que devolver ([Scripts/readme.txt](../../Scripts/readme.txt)) |
| `readme.txt` | Roteiro dos sites: ordem, backup, cópia da API e do portal, configuração e rollback ([Scripts/readme-sites.txt](../../Scripts/readme-sites.txt)) |

Scripts opcionais (`Scripts/HUB/opcional/`) não entram no pacote: só rodam com aprovação do líder técnico, à parte.

O pacote é cumulativo: QA/HML já recebeu os scripts 01 a 25 (GMUD de 09/11) e executa do 26 ao último. A grade 3 da conferência antes
diz o trecho de cada ambiente:
- **Caminho A**, ambiente sem o formulário (produção): 01 a 56.
- **Caminho C**, DEV e QA/HML com 01 a 55 (pacote de 24/11 aplicado): só o 56; QA/HML com 01 a 52: 53 a 56 (sempre antes da API: a API desta
  versão lê as colunas do 56). A grade 3 da conferência decide.
- **Caminho B**, ambiente com 01 a 25 aplicados (QA/HML): 26 a 56. Os scripts 04 e 06 não rodam de novo (o 04 regravaria a origem das
  listas e o 06 vincularia os perfis de `@Perfis`).
- Qualquer outro estado (por exemplo, uma execução que parou no meio): a grade 3 lista exatamente os scripts que faltam, em ordem.

### 3.2 Quem executa

| Papel | O que faz |
|---|---|
| Líder técnico | Monta o pacote na pasta da demanda, atualiza o PR da GMUD e envia ao QA o roteiro de teste |
| DBA / time de publicação | Backup do banco, conferência antes, scripts na ordem (cada um em janela nova, F5), conferência depois e devolução das grades |
| Infraestrutura | Backup das pastas dos sites, cópia da API e depois do portal, reciclagem dos pools |
| QA | Teste por perfil e por aba depois da publicação ([07-testes.md](07-testes.md)) |
| Usuários | Saem e entram no portal |

### 3.3 Passo a passo

1. Backup do banco.
2. Conferência antes (seção 5) e escolha do caminho A ou B.
3. Scripts da pasta `Scripts/Commit`, na ordem numérica, cada um numa janela nova do SSMS. Depois de cada um: aba Messages sem erro e
   a grade de conferência do fim igual ao esperado do `readme.txt` ([tabela dos scripts](03-banco-de-dados.md)). Erro: parar, não
   seguir e devolver a aba Messages.
4. Conferência depois.
5. Backup das pastas dos sites API e APP, com data no nome.
6. API: parar o pool, copiar o conteúdo da pasta `API` sobre o site, iniciar o pool, confirmar que a API responde.
7. Portal: parar o pool, copiar o conteúdo da pasta `APP` sobre o site, iniciar o pool, confirmar que o login abre.
8. Usuários saem e entram no portal.
9. Teste pós-publicação (seção 8).

O script 48 (`MUD-120`) converte a Validação do DRMS (Vinculado vira Aprovado, Pendente fica vazio) e deve ser publicado junto com a
API e o portal desta versão: a API anterior recusa Aprovado. Rodar o 48 de novo depois da liberação não altera nada e pega qualquer
valor antigo gravado no intervalo.

## 4. Pull requests

| PR | Origem → destino | Observações |
|---|---|---|
| Entrega | `feature/...` → `develop` | Uma branch por entrega, com um commit por item. Aberto no portal do Azure DevOps depois do envio da branch |
| Release | branch do release → `master` | Atualizar a branch do release com a `develop` atual **sem rebase** (merge da `develop` ou PR `develop` → branch do release, conforme o padrão do repositório). Conferir que `appsettings*` e outros arquivos de ambiente não aparecem na diferença com a `master` |
| GMUD | branch da demanda no repositório de GMUD | Pacote da pasta `CVE/PRJ67887` atualizado na mesma branch, com o resumo no comentário do PR |

Regras do repositório: nunca reescrever histórico publicado (sem `rebase`, `amend`, `reset --hard` ou `push --force`); correção vira
commit novo.

## 5. Conferência antes e depois

| Conferência | Quando | O que mostra |
|---|---|---|
| `Scripts/conferencia-pacote-hub.sql` | Antes do primeiro script e depois do último | Grade 1: pré-requisitos do ambiente (versão, nível 120, `db_owner`, tabelas do portal, perfis 1, 2 e 3, chave do menu). Grade 2: situação de cada script. Grade 3: o trecho a rodar ou a lista dos que faltam. Grade 4: contagens com o esperado depois do 49. Grade 5: Validação do HUB nas solicitações com DRMS existente. Roda também num banco sem nenhum script |
| `Scripts/HUB/sustentacao/07_inventario_ambiente_hub.sql` + `comparar_inventario.ps1` | Antes e depois | Inventário completo comparado com `inventario-esperado.txt`: zero diferença não explicada (`diferencas-explicadas.txt` lista as esperadas) |

Exemplo de comparação (Windows PowerShell 5.1):

```powershell
powershell -ExecutionPolicy Bypass -File .\comparar_inventario.ps1 -Antes .\inventario-esperado.txt -Depois .\inventario-depois.csv -Explicadas .\diferencas-explicadas.txt -Saida .\comparacao.txt
```

O inventário é salvo pelo SSMS (botão direito na grade > Save Results As > CSV). O código de saída do comparador é a quantidade de
diferenças não explicadas.

## 6. Rollback

### 6.1 Sites

1. Parar os pools do portal e da API.
2. Restaurar as pastas do backup do passo 5.
3. Se o banco também voltar, fazer agora o rollback do banco (6.2).
4. Iniciar o pool da API e depois o do portal.
5. Usuários saem e entram no portal.

### 6.2 Banco

- Pasta `Scripts/Rollback`, mesmos nomes do Commit, em ordem **decrescente** (do último ao 26), cada um numa janela nova.
- Só com a API e o portal da versão anterior no ar (a API nova lê colunas que o rollback retira).
- O que se perde: o que foi digitado nas colunas e tabelas retiradas (por exemplo, o rollback do 49 retira as colunas de Alliance
  Partner e Referral; o do 27 apaga os comentários; o do 29 apaga o Team Member). O rollback do 48 e do 39 converte valores sem perda.
  O rollback das cargas (44 e 46) retira só os usuários e perfis registrados por elas. Lista completa: seção "ROLLBACK" do
  [Scripts/readme.txt](../../Scripts/readme.txt).
- Scripts 25 a 01 (só se o pacote todo sair, em produção): pasta `Scripts/Rollback`; os que só criam estrutura voltam pelo backup do banco, com o DBA.

## 7. Checklist de publicação

- [ ] Backup do banco feito e identificado.
- [ ] Backup das pastas dos sites API e APP com a data no nome.
- [ ] Conferência antes salva; caminho A ou B decidido.
- [ ] No 06 (só caminho A): `@MenuKey` e `@Perfis` ajustados para o ambiente.
- [ ] Scripts rodados na ordem, cada um em janela nova, com a grade de conferência igual ao esperado.
- [ ] 03 rodado fora do horário de uso (caminho A).
- [ ] Conferência depois salva; inventário comparado sem diferença não explicada.
- [ ] API copiada e respondendo antes do portal.
- [ ] Portal copiado; `web.config`, `appsettings` e `log4net.config` do servidor intactos.
- [ ] Usuários avisados para sair e entrar.

## 8. Checklist pós-publicação

Teste rápido (15 minutos) com um usuário Executivo e um da Central de Cadastro; roteiro completo em
[publicacao-iis.md](../../HUB-Oportunidade/publicacao-iis.md) (seção 6) e [07-testes.md](07-testes.md).

- [ ] Login abre e o menu Oportunidades mostra Dashboard, Consultar e Solicitação; o menu antigo do HUB não aparece no topo; Relatórios só para o Administrador.
- [ ] Listagem abre, com contadores, filtros e a coluna Etapa atual; Exportar baixa o Excel.
- [ ] Nova solicitação: escolher o tipo, salvar rascunho, F5, os dados voltam.
- [ ] Submeter com campo obrigatório vazio mostra a pendência no campo; completar e submeter.
- [ ] Na submetida, o Executivo edita só as abas 2 a 5; a Central atribui o Responsável Hub e o status vira "Em atendimento".
- [ ] DRMS existente = Sim: KYC-BCK, Independência e Risco-DRMS aparecem Não aplicável; a Central marca Reprovado e as abas voltam.
- [ ] Anexo de até 15 MB numa aba aplicável (inclusive um .xlsx de 14 MB no PAF draft): envia, aparece com data e hora, baixa íntegro e remove.
      Erro 404.13 ou 413: o IIS precisa de `maxAllowedContentLength` de pelo menos 16777216 (readme dos sites).
- [ ] Comentário incluído aparece no painel com o horário de Brasília.
- [ ] Log da API sem "Unhandled exception" no período do teste.

## 9. Pontos em aberto

| Ponto | Situação | Onde se procurou |
|---|---|---|
| Pasta definitiva da demanda no repositório de GMUD | **NÃO DEFINIDO**: `CVE/PRJ67887` é o padrão até o time de publicação confirmar | Ferramenta de montagem do pacote |
| Execução dos scripts 01 a 25 em QA/HML | Aplicados pela GMUD de 09/11 (QA/HML executa de 26 a 49); a conferência antes confirma o caminho no banco | `Scripts/readme.txt`, conferência |
| Cargas de usuários (44 e 46) em QA/HML e produção | **PROPOSTA**: vão no pacote; para produção, a área confirma se os mesmos usuários entram. Não são pré-requisito de outro script | `Scripts/readme.txt` |
| Banco de destino de cada ambiente | **NÃO DEFINIDO** neste repositório (é configuração do servidor) | `publicacao-iis.md`, seção 5 |
