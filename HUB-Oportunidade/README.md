# HUB Oportunidade - solicitação de oportunidade no portal CVE

Entrega: formulário de solicitação de oportunidade no portal CVE, com os campos da oportunidade da integração, splits (1..N),
abas e sub-abas, rascunho e submissão, e as telas de lista, nova, edição, detalhes e exclusão.

## O que tem aqui
| Arquivo | O que é |
|---|---|
| `README.md` | Visão da entrega, decisões funcionais e pendências |
| `00-dicionario-campos.xlsx` | **Fonte única** dos campos: rótulo, aba, sub-aba, seção, coluna, tipo SQL, propriedade JSON, controle, lista, obrigatoriedade |
| `06-padroes-e-praticas.md` | Padrão de código da solução |
| `publicacao-iis.md` | Publicação no IIS e no banco, por ambiente |
| `sustentacao.md` | Guia da equipe de sustentação: arquitetura, modelo de dados, regras, permissões, como mudar um campo, logs e runbook de chamados |
| `testes/testar-api-hub.ps1` | Roteiro automático da API (build Debug): CRUD, splits, regras do submit, filtros, listas |
| `testes/checklist-tela-campos.md` | Checklist de teste da tela, campo a campo |

Fora desta pasta: o código da solução e os scripts de banco em `Scripts/HUB/` (ordem e instruções no `README.md` de lá).

Regra: **nome de coluna, propriedade C# e propriedade JSON saem do dicionário**. Legenda da coluna "Situação": `EXISTE=INTEGRACAO`
(campos que já existiam e batem com a integração), `NOVO` (colunas novas e tabela de splits), `SEM USO` (coluna existente fora da
tela), `EXISTE` (já estava na tabela), `SISTEMA` (não é digitado), `MENSAGEM` (texto fixo, sem coluna), `PENDENTE` (falta definição).

## Estrutura da tela
```
Topo: Tipo da Requisição
Aba 1. Dados para Oportunidade
   sub-abas: Dados Gerais | Basic Information | Split Information | Opportunity Details | Related Details
Aba 2. KYC - BCK   Aba 3. Independência   Aba 4. Risco - DRMS   Aba 5. Orçamento - PAF
Rodapé: Cancelar | Anterior | Editar | Salvar rascunho | Salvar e continuar | Submeter
```
Telas: **Lista** (contadores, filtros, status, ações) -> **Nova** -> **Edição** (rascunho; depois do submit, as abas 2 a 5 para quem tem
acesso e todas as abas para a Central de Cadastro) -> **Detalhes** (somente leitura, para rascunho e submetida, com o botão Editar quando
a pessoa ainda pode alterar); exclusão lógica com confirmação, só de rascunho. Documentação completa: `docs/hub-oportunidade/`.
Splits: lista na tela (incluir, editar, remover); vai inteira no JSON do salvar/submeter e a API grava em `HUB.HUBOpportunitySplit`.

## Decisões funcionais
1. Splits em tabela filha `HUB.HUBOpportunitySplit`, salvas junto com a oportunidade (o update substitui a coleção).
2. Split Leader e Split Manager ficam na split, não na oportunidade.
3. Perguntas do questionário (Related Details): coluna genérica `<Bloco>Q<n>` (ex.: `BrandQ3`). A pergunta fica só no rótulo.
4. Campos Yes/No e de lista gravam o **texto da opção** (`nvarchar`), como o resto do HUB e como a integração seleciona a opção.
   `bit` só para flags internas. A coluna, o validator, a configuração EF e o `maxlength` da tela usam o tamanho do dicionário,
   que comporta o maior texto da lista. Contracting Currency grava o texto (ex.: `BRL - Brazilian Real`; o código ISO são as
   3 primeiras letras), em `nvarchar(50)`.
5. Opportunity Leader = `OpportunityLeaderNome/Email`; o "Gerente Owner" é o mesmo papel e não aparece na tela [VALIDAR].
6. Campos repetidos entre Basic Information e Opportunity Details (datas) são a mesma coluna exibida nos dois lugares.
7. Obrigatório no submit = obrigatórios do HUB (Tipo da Requisição, Tipo Target, Documento, Cliente, Título, Descrição) somados aos
   obrigatórios da integração. No rascunho nada é obrigatório.
8. Colunas que existem e não estão no mapa final: Tipo Target, Nível de Suporte e Finalidade do contato ficam na tela [VALIDAR];
   GerenteOwner, CidadeEmissaoFaturamento e Deloitte_Para_Faturamento ficam sem uso ("SEM USO" no dicionário).
9. Nomes na tela são neutros (sem o nome do sistema de destino nem de áreas internas): a tela não muda se mudar o sistema de destino.
10. Campos de sistema da integração (Access Type, Data Administration Group, Reopen Count) não são gravados; a integração usa o padrão.
11. Listas em cascata pela coluna `OpcaoPai` de `HUB.ERSOpcoesEscolha`: Client Service Level 1 > 2 > 3 da split usam as listas
    Business Level 2 e 3 da integração (os valores do Level 1 coincidem) [VALIDAR fonte]; Engagement Industry > Engagement Sector.
12. Campo sem fonte de lista não fica como lista: Client Service Level 4, Local Client Service Level 5 e 6, Global or Regional Delivery
    Center, IMO/SGO e Deloitte Legal Entity são texto [VALIDAR fonte]; Contracting Entity usa a lista "Deloitte para o Faturamento"
    [VALIDAR].
13. Tipo da Requisição abre o formulário: sem ele os demais campos e os botões de salvar ficam bloqueados. A API exige o tipo só no
    submit (decisão 7 mantida para o rascunho).
14. Regras entre campos da fase 1: as cascatas acima, Stage só com estágios abertos na criação (os de encerramento vêm da integração)
    e o alerta de honorários contingentes só quando a resposta é Sim.
15. Colunas que aceitam texto longo: o limite é o do validator e fica registrado no dicionário (Opportunity Name 255, descrições 2000,
    Link do CLM 1000).
16. Acesso às solicitações: a Central de Cadastro e o Administrador (perfil escolhido no login e presente no cadastro) veem todas as
    não excluídas. Os demais veem as que criaram, as criadas por pessoas dos mesmos projetos (tabela de acesso por projeto), aquelas de
    que são Responsável Hub e aquelas em que são Team Member ativo (Read/Write edita como quem tem acesso; Read-Only só visualiza).
    Para esses perfis, a API aplica a mesma regra da função `HUB.fn_GetOpportunitiesByUserAccess`.

## Pendências [VALIDAR] (arquiteto/negócio)
- Origem de Member Firm. Fonte das listas CSL2/CSL3 (hoje Business Level 2/3), CSL4 e Local CSL5-6 (hoje texto), Global or Regional
  Delivery Center, IMO/SGO e Deloitte Legal Entity (hoje texto) e Contracting Entity (hoje lista de faturamento).
- Regras entre campos fora da fase 1: "Outra empresa envolvida?" abre Razão Social e CNPJ das entidades (sem coluna); Operate libera
  Percentual Operate e Operate Type; "Outra Service Lines?" libera Service Lines Adicionais; despesas liberam a área de detalhamento;
  regras por Business.
- Texto do aviso sobre envolvimento de terceiros (fora da tela até ser definido) e texto completo do alerta de honorários contingentes.
- Rótulo "Número Smartnet" fica na tela nesta fase; confirmar se o nome do sistema pode aparecer (decisão 9).
- Regras de soma: Split Amount = Total (implementada, bloqueia o submit); Split % = 100; Advise + Implement + Operate = 100%.
- Lista PON sem origem conhecida (fica vazia na tela).
- Campos da aba Orçamento (PAF).
- Tag Assignments entra nesta fase?
- Listas do Get to Green (Status, Incumbent, Yes/No/N.A.): confirmar textos.
- Tipo Target e Nível de Suporte: continuam? Tipo Target segue obrigatório.
- Finalidade do contato: continua?
- "Responsável Centro de Serviços" (coluna `ResponsavelCSC`): confirmar rótulo.
