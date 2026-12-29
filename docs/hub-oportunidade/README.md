# HUB Oportunidade: documentação de sustentação

Versão: 16/11/2026

[[_TOC_]]

## O que é o HUB de Oportunidade

O HUB de Oportunidade é o formulário de **solicitações de oportunidade** do portal CVE (item de topo "Hub - Solicitação" da barra do portal, ao lado de Oportunidades, desde 25/11). O executivo
registra a oportunidade (dados do cliente, Basic Information, splits, Opportunity Details e Related Details) e submete. A partir do
submit, o time do HUB (perfil Central de Cadastro) atende a solicitação nas abas KYC-BCK, Independência & Conflitos, Risco-DRMS e
PAF-Engagement, marcando o status de cada etapa até a finalização. A listagem mostra a etapa atual de cada solicitação, com filtros e
exportação para Excel.

A solução tem três partes: o **portal** (ASP.NET Core MVC, telas e JavaScript), a **API** (ASP.NET Core, casos de uso com MediatR e
regras no domínio) e o **banco** SQL Server (schema `HUB`). O portal só repassa JSON para a API; as regras de negócio ficam na API.

::: mermaid
graph LR
    U["Usuário no navegador"] --> P["Portal MVC /FormularioSolicitacao"]
    P --> A["API api/v1/hub/opportunity"]
    A --> B["SQL Server schema HUB"]
:::

## Documentos

| Documento | Para quem | O que tem |
|---|---|---|
| [01-visao-funcional.md](01-visao-funcional.md) | Quem atende usuários, analistas e QA | Jornada da solicitação, tipos, abas, matriz de aplicabilidade, Finalizado, etapa atual, perfis, listas, anexos, comentários, listagem, DRMS existente e Validação do HUB |
| [02-arquitetura.md](02-arquitetura.md) | Desenvolvedores | Projetos, camadas, fluxo, classes principais, JavaScript da tela, endpoints da API, regras de acesso e como alterar um campo |
| [03-banco-de-dados.md](03-banco-de-dados.md) | Desenvolvedores e DBA | Schema `HUB`, dicionário de dados, listas, função de acesso, índices e a tabela dos scripts 01 a 49 |
| [04-publicacao.md](04-publicacao.md) | Quem publica (TL, infraestrutura, GMUD) | DEV, QA/HML e produção, PRs, backup, conferência, rollback e checklists |
| [05-sustentacao.md](05-sustentacao.md) | Sustentação | Como investigar os problemas comuns, consultas prontas, logs, erros conhecidos e perguntas frequentes |
| [06-historico-de-mudancas.md](06-historico-de-mudancas.md) | Todos | Mudanças por rodada de homologação, com o script de banco relacionado |
| [07-testes.md](07-testes.md) | QA e desenvolvedores | Roteiro automático da API, cenários de banco e roteiro manual por perfil e por aba |

## Como começar

1. Leia a [visão funcional](01-visao-funcional.md) até a seção de perfis: ela explica o vocabulário (aba, sub-step, Não aplicável,
   Finalizado, etapa atual).
2. Desenvolvedor: leia a [arquitetura](02-arquitetura.md) e abra, nesta ordem, `HUBEtapas.cs`, `HUBOpportunity.cs` e `hub-form.js`.
3. Sustentação: vá direto ao [guia de sustentação](05-sustentacao.md) e às consultas de `Scripts/HUB/sustentacao/`.
4. Publicação: siga o [roteiro de publicação](04-publicacao.md); a ordem é sempre banco, API, portal e novo login dos usuários.

## Documentação que já existe no repositório

Estes documentos continuam válidos e não são repetidos aqui. Os links apontam para fora desta pasta: abrem no explorador de
arquivos do repositório.

| Arquivo | Resumo |
|---|---|
| [HUB-Oportunidade/README.md](../../HUB-Oportunidade/README.md) | Visão da entrega e decisões funcionais da primeira fase |
| [HUB-Oportunidade/06-padroes-e-praticas.md](../../HUB-Oportunidade/06-padroes-e-praticas.md) | Padrão de código da solução (camadas, caso de uso, status HTTP, PR) |
| [HUB-Oportunidade/publicacao-iis.md](../../HUB-Oportunidade/publicacao-iis.md) | Publicação no IIS por ambiente, configuração e problemas comuns |
| [HUB-Oportunidade/sustentacao.md](../../HUB-Oportunidade/sustentacao.md) | Guia de sustentação original, com o runbook de chamados |
| [HUB-Oportunidade/testes/checklist-tela-campos.md](../../HUB-Oportunidade/testes/checklist-tela-campos.md) | Checklist de teste da tela, campo a campo |
| [HUB-Oportunidade/00-dicionario-campos.xlsx](../../HUB-Oportunidade/00-dicionario-campos.xlsx) | Planilha do dicionário de campos (rótulo, aba, coluna, tipo, lista e obrigatoriedade) |
| [Scripts/HUB/README.md](../../Scripts/HUB/README.md) | Ordem única dos scripts de banco e consultas de sustentação |
| [Scripts/HUB/CATALOGO-OBJETOS.md](../../Scripts/HUB/CATALOGO-OBJETOS.md) | Objetos de banco com o script que cria cada um |
| [Scripts/HUB/PACOTE-HOMOLOGACAO.md](../../Scripts/HUB/PACOTE-HOMOLOGACAO.md) | Passo a passo dos scripts para quem não conhece o projeto |
| [Scripts/readme.txt](../../Scripts/readme.txt) | Roteiro do pacote de banco (`Scripts/Commit` e `Scripts/Rollback`) |
| [Scripts/readme-sites.txt](../../Scripts/readme-sites.txt) | Roteiro do pacote de sites (API e APP) |

Quando este conjunto e um documento antigo divergirem, vale o código. As divergências conhecidas estão na seção "Divergências
conhecidas na documentação antiga" do [05-sustentacao.md](05-sustentacao.md).

## Glossário

| Termo | Significado |
|---|---|
| Solicitação | Um registro de `HUB.HUBOpportunities`: a oportunidade pedida pelo executivo |
| HUB (perfil) | Usuário com o perfil Central de Cadastro (3) ou Administrador (1) escolhido no login |
| Aba | Uma das cinco partes da tela: 1 Dados para Oportunidade, 2 KYC-BCK, 3 Independência & Conflitos, 4 Risco-DRMS, 5 PAF-Engagement |
| Sub-step | Uma das cinco partes da aba 1: Dados Gerais, Basic Information, Split Information, Opportunity Details e Related Details |
| Não aplicável | Aba ou sub-step que não vale para a solicitação (pelo tipo ou pelo DRMS existente): somente leitura para quem não é HUB e fora da etapa atual |
| Finalizado | Opção dos status das abas 2 a 5. Marcar o status principal como Finalizado cobra os obrigatórios e os anexos da aba |
| Etapa atual | A primeira aba aplicável que ainda tem status diferente de Finalizado e N/A; aparece na listagem |
| Team Member | Pessoa incluída na solicitação (Related Details) que passa a ver a solicitação; Read-Only só visualiza |
| DRMS existente | Resposta "Sim" à pergunta "Será utilizado um DRMS existente?"; depende da Validação do HUB |
