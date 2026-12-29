# Publicação do HUB Oportunidade (IIS + banco)

Roteiro para publicar a tela de Solicitações de Oportunidade em qualquer ambiente (DEV, HML, PRD).
Seções 1 a 6: quem publica. Seção 7: checklist de uma página para a equipe de infraestrutura.

## 1. O que é publicado

| Peça | Projeto | Tipo |
|---|---|---|
| API | `DataEntry.Presentation.API` | ASP.NET Core 8, hospedado no IIS (módulo ASP.NET Core, modo In-Process) |
| Portal | `DataEntry.Presentation.MVC` | ASP.NET Core 8, hospedado no IIS (mesmo modelo) |
| Banco | `Scripts/HUB/*.sql` | SQL Server, scripts idempotentes, sem migrations |

O portal chama a API pelo endereço configurado em `DownstreamApi:BaseUrl`. Os dois usam login do Azure AD.

**Ordem obrigatória:** banco → API → portal. A API nova lê colunas que só existem depois dos scripts.

## 2. Banco de dados

Passo a passo completo, para quem não conhece o projeto: `Scripts/HUB/PACOTE-HOMOLOGACAO.md` (pré-requisitos, ordem única para banco
vazio ou parcial, objetivo, conferência e rollback de cada script). Resumo:

**Antes de tudo:** backup do banco do ambiente (DBA) e inventário antes (`Scripts/HUB/sustentacao/07_inventario_ambiente_hub.sql`).

| Ordem | Script | O que faz |
|---|---|---|
| 1 a 6 | `01_schema_e_tabelas_HUB.sql` a `06_permissoes_menu_HUB.sql` | Schema, tabelas com todas as colunas, função de acesso, índices de acesso (fora do horário), listas, Service Lines, URLs e menu. **No 06:** ajustar `@MenuKey` e `@Perfis` |
| 7 em diante | `mudancas/MUD-55` até o último da ordem do `Scripts/HUB/README.md` | Mudanças do formulário; num banco montado pelo 1 a 6 desta versão só conferem |

Regras:
- Todos podem ser rodados de novo sem efeito colateral. Erro em um script: parar e não seguir para o próximo.
- Por último: inventário depois e `Scripts/HUB/sustentacao/comparar_inventario.ps1` contra o `inventario-esperado.txt` (zero diferença não
  explicada).
- Usuários que estavam logados precisam sair e entrar no portal (as permissões são carregadas no login).

**DEV:** já tem parte do formulário. Alinhar só com a ordem da seção "DEV (alinhamento)" do `Scripts/HUB/README.md`, antes de publicar.

## 3. Gerar o pacote (máquina com o .NET SDK)

Sempre em **Release**. Em Debug a API aceita chamadas sem login e um cabeçalho de teste: nunca publicar Debug em servidor.

```powershell
cd <raiz do repositório>
dotnet publish DataEntry.Presentation.API\DataEntry.Presentation.API.csproj -c Release -o C:\publicacao\api
dotnet publish DataEntry.Presentation.MVC\DataEntry.Presentation.MVC.csproj -c Release -o C:\publicacao\portal
```

- Se o `restore` reclamar de um feed NuGet privado sem acesso (erro 401), rodar antes
  `dotnet restore <projeto> --ignore-failed-sources` e repetir o `publish`. Nenhum pacote da API ou do portal vem desse feed.
- Conferir que as pastas têm o `.dll` e um `web.config`: `C:\publicacao\api\DataEntry.Presentation.dll` e
  `C:\publicacao\portal\DataEntry.Presentation.MVC.dll`.
- O `web.config` do pacote vem com as variáveis do ambiente de desenvolvimento: no portal, `ASPNETCORE_ENVIRONMENT=Development`; nos
  dois, `ASPNETCORE_HTTPS_PORT` com a porta do desenvolvimento. Ele só é usado na primeira publicação do site e precisa ser ajustado
  antes (4.4).
- **Não** usar os `appsettings.json` do pacote no servidor: cada ambiente tem o seu (seção 5).

## 4. Publicar no IIS (passo a passo)

Fazer para a **API primeiro** e depois para o **portal**. Os passos são os mesmos.

### 4.1 Localizar o site (uma vez por servidor)
1. No servidor, abrir o **Gerenciador do IIS** (`Win + R` → `inetmgr`).
2. Painel da esquerda: servidor → **Sites**. Identificar o site da API e o do portal.
3. Clicar no site → à direita, **Configurações Básicas...**: anotar o **Caminho físico** (pasta) e o **Pool de aplicativos**.
4. Em **Pools de Aplicativos**, conferir o pool do site: **Versão do .NET CLR = Sem Código Gerenciado**, **Pipeline = Integrado**.
5. Conferir que o servidor tem o **ASP.NET Core Hosting Bundle 8** (Painel de Controle → Programas: "Microsoft .NET 8 ... Windows
   Server Hosting"). Sem ele o site dá erro 500.19 ou 500.30.

### 4.2 Backup
```powershell
$site = '<caminho físico do site>'
Copy-Item $site "$site-backup-$(Get-Date -Format yyyyMMdd-HHmm)" -Recurse
```

### 4.3 Tirar o site do ar
Criar um arquivo `app_offline.htm` na pasta do site. O IIS para a aplicação e libera os arquivos.
```powershell
Set-Content "$site\app_offline.htm" '<html><body>Em manutenção. Volte em alguns minutos.</body></html>'
Start-Sleep -Seconds 5
```

### 4.4 Copiar os arquivos novos, preservando a configuração do servidor
```powershell
robocopy C:\publicacao\api $site /E /XF appsettings.json appsettings.*.json web.config app_offline.htm /R:2 /W:2
```
(para o portal, origem `C:\publicacao\portal` e o `$site` do portal)

- `/XF` mantém no servidor o `appsettings.json` do ambiente e o `web.config` dele (que pode ter variáveis de ambiente e cabeçalhos
  próprios). Se for a **primeira** publicação do site, copiar também o `web.config` do pacote e, antes de voltar ao ar, editar no
  bloco `<environmentVariables>`: `ASPNETCORE_ENVIRONMENT` com o valor do ambiente (seção 5; o do pacote do portal vem `Development`)
  e `ASPNETCORE_HTTPS_PORT` com a porta HTTPS do site (ou remover a linha). Criar também o `appsettings.json` do ambiente (seção 5).
- Código de saída do robocopy de 0 a 7 é sucesso; 8 ou mais é erro.

### 4.5 Voltar ao ar
```powershell
Remove-Item "$site\app_offline.htm"
```
No Gerenciador do IIS: **Pools de Aplicativos** → pool do site → **Reciclar**.

### 4.6 Conferir
- API: abrir `https://<endereço da API>/swagger` (a raiz `/` também leva para lá) e ver as rotas `api/v1/hub/opportunity/...`. O
  Swagger fica disponível em todos os ambientes: o código da API não o restringe por ambiente.
- Portal: seção 6.

## 5. Configuração por ambiente (sem valores neste documento)

| Onde | Chave | O que é |
|---|---|---|
| API `appsettings.json` | `ConnectionStrings:DefaultConnection` | Banco do ambiente. A API tenta descriptografar o valor (padrão dos ambientes: valor criptografado pelo utilitário de criptografia do portal); se não conseguir, usa o texto como está. Em texto, instância nomeada usa barra dupla no JSON: `"Server=SERVIDOR\\INSTANCIA;..."` |
| API `appsettings.json` | `AzureAd:Instance`, `TenantId`, `ClientId` | Aplicação da API no Azure AD do ambiente |
| API `appsettings.json` | `EmailTemplates:BasePath` | Pasta dos modelos de e-mail no servidor |
| Portal `appsettings.json` | `DownstreamApi:BaseUrl` | Endereço da API **deste** ambiente |
| Portal `appsettings.json` | `DownstreamApi:Scopes` | Escopo da API no Azure AD (`api://<id da API>/.default`) |
| Portal `appsettings.json` | `AzureAd:ClientId`, `ClientSecret`, `CallbackPath` | Aplicação do portal no Azure AD; o endereço do portal + `CallbackPath` tem que estar cadastrado como Redirect URI |
| Portal `appsettings.json` | `IntegrationSAPApi:BaseUrl`, `Scopes` | Outra API usada pelo portal (fora do HUB): manter o valor do ambiente |
| `web.config` dos dois | `ASPNETCORE_ENVIRONMENT` | `Development` em DEV; `Staging` ou `Production` nos demais (fora de Development, erros não mostram detalhes ao usuário e o `appsettings.Development.json` não é lido). O `web.config` do pacote do portal vem com `Development` (4.4) |
| `web.config` dos dois | `ASPNETCORE_HTTPS_PORT` | Porta HTTPS do site no servidor (o pacote vem com a porta do desenvolvimento) |

## 6. Teste depois da publicação (15 min)
Com um usuário de perfil comum (Executivo) e outro com perfil HUB (Central de Cadastro ou Administrador). Título do teste começando por
`ZZTESTE-` (fácil de achar e de limpar).
1. Entrar no portal (Executivo). Menu **HUB Oportunidades** (um item só) → abre a lista com os contadores e, em cada linha, a etapa atual e
   os 5 selos de etapa.
2. **Nova solicitação** → escolher o Tipo da Requisição → Tipo de documento `CNPJ (Matriz)`, número, sair do campo: mensagem da consulta de
   cliente (localizado, não localizado ou indisponível; nada bloqueia) → Stage mostra só até Request to Propose → **Salvar rascunho** →
   "Rascunho salvo"; depois disso o Stage mostra todos.
3. F5 → os campos voltam. Status do BCK aparece desabilitado e as seções Responsáveis Hub e Retorno da integração não aparecem (perfil comum).
4. Sair, entrar como Central de Cadastro, abrir a mesma solicitação: Status do BCK habilitado; escolher, salvar, F5: volta igual. Informar o
   **Número da Oportunidade** e clicar **Salvar número**: mensagem de sucesso.
5. Lista → buscar pelo Número da Oportunidade → abrir **Detalhes** → voltar e **Excluir** o rascunho de teste → some da lista.

Se algo falhar, a seção 8 diz o que olhar.

## 7. Checklist para a equipe de infraestrutura (HML / PRD)

| # | Passo | Responsável | Pronto quando |
|---|---|---|---|
| 1 | Scripts na ordem da seção 2 (`Scripts/HUB/PACOTE-HOMOLOGACAO.md`), com `@MenuKey` e `@Perfis` do ambiente no `06` | DBA | Inventário depois sem `FALTA` e `comparar_inventario.ps1` sem diferença não explicada |
| 2 | Pacote em Release (seção 3) | Quem gera o build | Pastas `api` e `portal` com `.dll` e `web.config` |
| 3 | Backup das pastas dos dois sites | Infra | Pastas `-backup-<data>` criadas |
| 4 | Publicar API (4.3 a 4.5) | Infra | `/swagger` abre |
| 5 | Publicar portal (4.3 a 4.5) | Infra | Login abre |
| 6 | Conferir configuração (seção 5), sem sobrescrever o `appsettings.json` do ambiente | Infra | `BaseUrl` do portal aponta para a API do mesmo ambiente |
| 7 | Teste da seção 6 (perfil comum e perfil HUB) | Time / negócio | 5 passos ok |
| 8 | Avisar usuários para sair e entrar no portal | Time | — |

**Antes do passo 1:** backup do banco do ambiente (DBA).

**Rollback:**
- Aplicação: restaurar as pastas de backup dos dois sites e reciclar os pools.
- Banco: os scripts criam o schema `HUB`, suas tabelas e a função, os índices de acesso, listas e permissões, e não apagam dados.
  Voltar o banco só se o código anterior falhar com ele, a partir do backup, com o DBA.
- Menu: o `06` cria o item `/FormularioSolicitacao`. Para tirá-lo dos perfis sem voltar o banco:
  `DELETE spp FROM [Identity].[SystemProfilePermission] spp JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId WHERE p.[Type] = N'menu' AND p.Url = N'/FormularioSolicitacao';`

## 8. Problemas comuns

| Sintoma | Causa provável | O que fazer |
|---|---|---|
| HTTP 500.19 ou 500.30 ao abrir o site | Hosting Bundle 8 ausente, ou `web.config` inválido | 4.1 item 5; conferir o `web.config` |
| HTTP 502.5 / aplicação não sobe | Erro na inicialização (configuração) | No `web.config`, `stdoutLogEnabled="true"` e `stdoutLogFile=".\logs\stdout"`; criar a pasta `logs` com permissão de escrita para `IIS AppPool\<pool>`; reciclar e ler o log. Voltar para `false` depois |
| Login da API falha com SqlException "error: 26" | Connection string da instância nomeada | Barra dupla no JSON (seção 5) |
| Tela "Acesso negado" ou menu sem o item | Permissões do `06` ou sessão antiga | Diagnóstico, blocos 8 a 11; sair e entrar no portal |
| Menu do formulário duplicado, ou "Solicitação" ainda dentro de Oportunidades | Portal anterior a esta versão, com item extra da mesma tela no perfil (`/HUB/Index` da tela antiga, como no DEV) | Publicar o portal desta versão (desde 25/11 mostra um só item de topo, "Hub - Solicitação", ao lado de Oportunidades); `03_acesso_do_usuario.sql`, bloco 3, lista os itens |
| HTTP 405 em alguma tela | WebDAV do IIS bloqueia PUT/DELETE | A tela do HUB só usa GET/POST. Se acontecer em outra tela do portal, é anterior a esta entrega |
| Lista suspensa vazia | Lista sem opções no banco | Diagnóstico, bloco 6; `04_listas_HUB.sql` e `05_service_lines.sql` |
| Lista de solicitações lenta ou com erro intermitente | Consulta de acesso por projeto sem índice | `03_indices_acesso.sql`; diagnóstico, blocos 15 e 16 |
