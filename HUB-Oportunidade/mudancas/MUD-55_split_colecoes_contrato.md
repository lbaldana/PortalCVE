# MUD-55 a MUD-59: coleções 1..N dentro da split

Cross Business Offering, External Subcontractor, Growth Platforms e Asset passam a ser listas de 0..N itens dentro de cada
split. A lista vai e volta no JSON da split, que vai no JSON da solicitação. Não há rota nova.

## 1. Decisão de modelo (decisão técnica do TL)

Cada coleção é gravada como uma lista JSON em uma coluna `NVARCHAR(MAX) NULL` da `HUB.HUBOpportunitySplit`, com tipos C#
(records) e validação na API. Não são criadas tabelas filhas.

| Critério | (a) Tabela filha por coleção | (b) JSON tipado na split (escolhida) |
|---|---|---|
| Esforço até sexta | 4 tabelas, 4 configurações EF, FK, relação "filho do filho" no gerador, `Include` no repositório | 4 colunas, 4 records, 1 auxiliar de serialização, ganchos `partial` |
| EF Core 9.0.6 (`DataEntry.Infrastructure.csproj`) | `HasMany` + cascata; a split é apagada e recriada a cada gravação, então os filhos também | propriedade `string?` simples; sem `OwnsMany().ToJson()`: as consultas do EF sobre coluna JSON usam `OPENJSON`, que não existe no nível 120 |
| Repositório | `HUBOpportunity.SubstituirSplits` limpa e recria as splits; os netos precisam de cascata e `Include` | nada muda: a coluna vai junto com a split |
| Validação | FluentValidation por item | igual (FluentValidation por item, no record) |
| Auditoria | `AuditSaveChangesInterceptor` só audita `ClientInfo` e `User`; o HUB não é auditado | igual: nada muda |
| Relatórios | `JOIN` simples | não há relatório do HUB no repositório; a consulta de sustentação mostra a coluna; filtro por `LIKE` |
| Migração futura para tabelas | - | possível: a aplicação lê o JSON e grava as tabelas (ou `OPENJSON` quando o nível passar a 130+) |
| Envio à integração | montar o JSON aninhado a partir das tabelas | a estrutura já é a do JSON aninhado da integração |

Motivo concreto para tabelas não foi encontrado: não há relatório nem consulta SQL que precise filtrar itens, a auditoria não
cobre o HUB e a split já é substituída inteira a cada gravação.

## 2. Banco

Script `Scripts/HUB/mudancas/MUD-55_split_colecoes.sql` (idempotente, nível 120):

| Coluna | Tipo | Conteúdo |
|---|---|---|
| `CrossBusinessOfferingJson` | `NVARCHAR(MAX) NULL` | lista de Cross Business Offering |
| `ExternalSubcontractorJson` | `NVARCHAR(MAX) NULL` | lista de External Subcontractor |
| `GrowthPlatformsJson` | `NVARCHAR(MAX) NULL` | lista de Growth Platforms |
| `AssetJson` | `NVARCHAR(MAX) NULL` | lista de Asset |

- `NULL` = lista vazia. A API nunca grava `[]`.
- Restrição `CK_HUBOpportunitySplit_<coluna>`: quando preenchida, começa com `[` e termina com `]` (sem `ISJSON`, nível 120).
- O JSON gravado é o mesmo do contrato da API (nomes em camelCase), sem propriedades nulas.

## 3. Contrato da API (leitura e gravação)

A API usa camelCase (padrão do ASP.NET Core). Regra de nome: chave do JSON da integração sem espaços, em PascalCase no C# e
camelCase no JSON. As quatro coleções ficam em `splits[n]`:

```json
{
  "splits": [
    {
      "areAssetsInvolved": "Yes",
      "includesGrowthPlatforms": "Yes",
      "crossBusinessOffering": [
        { "crossBusinessOfferingLevel1": "Converge", "crossBusinessOfferingLevel2": "ConvergeCONSUMER", "cboLevel2Percentage": 10 }
      ],
      "externalSubcontractor": [
        { "externalSubcontractor": "GLOBETESTING", "feesPaidToExternalSubcontractor": 123 }
      ],
      "growthPlatforms": [
        { "growthPlatformsProduct": "Anecdotes", "percentage": 10, "resellDeal": "Yes", "referralDeal": "Yes",
          "referralFee": 200, "totalResellContractDuration": "7", "totalResellPurchasePrice": null }
      ],
      "asset": [
        { "assetName": "ABaaS", "indirectAssetServicesAmount": 1, "directAssetServicesAmount": 1,
          "directAssetOperateAmount": 1, "directAssetLicenseAmount": 1,
          "assetLicenseStartDate": "2026-11-30", "assetLicenseEndDate": "2026-12-03" }
      ]
    }
  ]
}
```

Na leitura, coleção sem itens volta como `[]`.

### 3.1 Itens e tipos

Records novos em `DataEntry.Opportunity/Domain/Entities/HUB/HUBSplitColecoes.cs` (usados também no contrato da API: o padrão
do projeto não cria DTO que só repete campos).

**`HUBSplitCrossBusinessOffering`** (coleção `CrossBusinessOffering`)

| Propriedade C# | JSON HUB | Chave na integração | Tipo | Validação (todo salvar) |
|---|---|---|---|---|
| `CrossBusinessOfferingLevel1` | `crossBusinessOfferingLevel1` | `Cross Business Offering Level 1` | `string?` | máx. 255 |
| `CrossBusinessOfferingLevel2` | `crossBusinessOfferingLevel2` | `Cross Business Offering Level 2` | `string?` | máx. 255 |
| `CboLevel2Percentage` | `cboLevel2Percentage` | `CBO Level 2 Percentage` | `decimal?` (5,2) | 0 a 100 |

**`HUBSplitExternalSubcontractor`** (coleção `ExternalSubcontractor`)

| Propriedade C# | JSON HUB | Chave na integração | Tipo | Validação |
|---|---|---|---|---|
| `ExternalSubcontractor` | `externalSubcontractor` | `External Subcontractor` | `string?` | máx. 255 |
| `FeesPaidToExternalSubcontractor` | `feesPaidToExternalSubcontractor` | `Fees Paid to External Subcontractor` | `decimal?` (18,2) | >= 0 |

**`HUBSplitGrowthPlatform`** (coleção `GrowthPlatforms`)

| Propriedade C# | JSON HUB | Chave na integração | Tipo | Validação |
|---|---|---|---|---|
| `GrowthPlatformsProduct` | `growthPlatformsProduct` | `Growth Platforms Product` | `string?` | máx. 255 |
| `Percentage` | `percentage` | `Percentage` | `decimal?` (5,2) | 0 a 100 |
| `ResellDeal` | `resellDeal` | `Resell Deal` | `string?` | `Yes` ou `No` |
| `ReferralDeal` | `referralDeal` | `Referral Deal` | `string?` | `Yes` ou `No` |
| `ReferralFee` | `referralFee` | `Referral Fee` | `decimal?` (18,2) | >= 0 |
| `TotalResellContractDuration` | `totalResellContractDuration` | `Total Resell Contract Duration` | `string?` | máx. 50 |
| `TotalResellPurchasePrice` | `totalResellPurchasePrice` | `Total Resell Purchase Price` | `decimal?` (18,2) | >= 0 |

**`HUBSplitAsset`** (coleção `Asset`)

| Propriedade C# | JSON HUB | Chave na integração | Tipo | Validação |
|---|---|---|---|---|
| `AssetName` | `assetName` | `Asset Name` | `string?` | máx. 255 |
| `IndirectAssetServicesAmount` | `indirectAssetServicesAmount` | `Indirect Asset Services Amount` | `decimal?` (18,2) | >= 0 |
| `DirectAssetServicesAmount` | `directAssetServicesAmount` | `Direct Asset Services Amount` | `decimal?` (18,2) | >= 0 |
| `DirectAssetOperateAmount` | `directAssetOperateAmount` | `Direct Asset Operate Amount` | `decimal?` (18,2) | >= 0 |
| `DirectAssetLicenseAmount` | `directAssetLicenseAmount` | `Direct Asset License Amount` | `decimal?` (18,2) | >= 0 |
| `AssetLicenseStartDate` | `assetLicenseStartDate` | `Asset License Start Date` | `DateOnly?` (`yyyy-MM-dd`) | data válida |
| `AssetLicenseEndDate` | `assetLicenseEndDate` | `Asset License End Date` | `DateOnly?` (`yyyy-MM-dd`) | data válida |

Coleções na split:

| Propriedade C# (Fields/Response) | JSON HUB | Chave na integração | Coluna |
|---|---|---|---|
| `CrossBusinessOffering` | `crossBusinessOffering` | `Cross Business Offering` | `CrossBusinessOfferingJson` |
| `ExternalSubcontractor` | `externalSubcontractor` | `External Subcontractor` | `ExternalSubcontractorJson` |
| `GrowthPlatforms` | `growthPlatforms` | `Growth Platforms` | `GrowthPlatformsJson` |
| `Asset` | `asset` | `Asset` | `AssetJson` |

### 3.2 Conversões para o envio à integração (registro; o envio está fora destas atividades)

| HUB | Integração |
|---|---|
| `DateOnly` `yyyy-MM-dd` | texto `dd/MM/yyyy` |
| `Yes` / `No` | `true` / `false` |
| `decimal` | número |
| `null` ou ausente | `null` (como no exemplo); texto vazio vira `""` |
| `totalResellContractDuration` (texto) | texto, sem conversão (o exemplo usa `"7"`; a unidade não está definida) |

### 3.3 Textos sem lista

CBO Level 1, CBO Level 2, External Subcontractor, Growth Platforms Product e Asset Name são **texto livre** (máx. 255) enquanto
não houver fonte de opções. A integração exige o texto exato da opção no destino: quando a fonte chegar, viram lista em
`ERSOpcoesEscolha` sem mudar o contrato (continua texto).

## 4. Gravação, rascunho e submit

- A coleção vai junto com a split, que vai junto com a solicitação. Cada salvar substitui todas as splits e, com elas, todas as
  coleções.
- Item com todos os campos vazios é descartado ao gravar. Lista sem itens grava `NULL`.
- Todo salvar (rascunho e submit): tamanhos, faixas, `Yes`/`No`, datas válidas e no máximo 50 itens por coleção (400 no campo).
- Rascunho: nenhum campo dos itens é obrigatório.
- Submit (propostas ao negócio, MUD-59): nome do item obrigatório (CBO Level 1, External Subcontractor, Growth Platforms Product,
  Asset Name); Asset License End Date >= Start Date; Growth Platforms vazio quando Includes Growth Platforms não for `Yes`;
  Asset vazio quando Are Assets Involved não for `Yes` (422 no campo). Nenhuma regra de soma de percentuais.
- Erro de item: `splits[n].<coleção>[i].<campo>` (ex.: `splits[0].asset[1].assetLicenseEndDate`).

## 5. Ganchos no código gerado (TL)

As classes da split são geradas a partir do dicionário. O TL faz uma vez:

| Arquivo gerado | Mudança |
|---|---|
| `OpportunitySplitFields.cs` | `public partial record`; no `ParaEntidade`, `CompletarEntidade(s);` antes do `return`; declaração `partial void CompletarEntidade(HUBOpportunitySplit s);` |
| `OpportunitySplitResponse.cs` | `public partial record`; `From` com corpo: monta `r`, chama `CompletarResposta(s, ref r);` e retorna; declaração `static partial void CompletarResposta(HUBOpportunitySplit s, ref OpportunitySplitResponse r);` |
| `OpportunitySplitFieldsValidator.cs` | `public partial class`; `RegrasExtras();` no fim do construtor; declaração `partial void RegrasExtras();` |
| `HUBOpportunityRules.cs` | `public static partial class`; no laço das splits, `ValidarSplitExtra(splits[indice], indice, erros);`; declaração `static partial void ValidarSplitExtra(HUBOpportunitySplit split, int indice, List<CampoErro> erros);` |
| `HUBOpportunitySplit.cs` / `HUBOpportunitySplitConfiguration.cs` | as 4 colunas como `string?` (sem `HasMaxLength`: o EF usa `nvarchar(max)`) |
| `Formulario.cshtml` | 4 marcadores `<section class="bloco" data-colecao="<json>" data-rotulo="<rótulo>"></section>` no painel da split e `<script src="~/js/hub/hub-split-colecoes.js">` depois do `hub-form.js` |
| `hub-form.js` | evento `hub:split-aberta` no `abrirSplit` (detail: `split`, `indice`, `somenteLeitura`); evento cancelável `hub:split-salvando` no `salvarSplit` (detail: `split`); `window.hubFormUtil = { paraNumero, formatarMoeda, confirmar }` |

No dicionário, as 4 colunas entram com tipo `nvarchar(max)` e controle `colecao`; o gerador não cria propriedade em
Fields/Response/Validator para controle `colecao` (o time declara a lista tipada no arquivo `partial`).

Arquivos novos do time:

| Arquivo | Conteúdo |
|---|---|
| `DataEntry.Opportunity/Domain/Entities/HUB/HUBSplitColecoes.cs` | 4 records e `HUBSplitColecoesJson` (`Ler<T>`, `Gravar<T>`; `System.Text.Json`, camelCase, ignora nulos) |
| `DataEntry.Opportunity/Domain/Entities/HUB/HUBOpportunityRules.Colecoes.cs` | `ValidarSplitExtra` (regras do submit, MUD-59) |
| `DataEntry.HUB/Features/Opportunity/OpportunitySplitFields.Colecoes.cs` | 4 listas tipadas e `CompletarEntidade` |
| `DataEntry.HUB/Features/Opportunity/OpportunitySplitResponse.Colecoes.cs` | 4 listas tipadas e `CompletarResposta` |
| `DataEntry.HUB/Features/Opportunity/OpportunitySplitFieldsValidator.Colecoes.cs` | `RegrasExtras` e os 4 validators de item |
| `DataEntry.Presentation.MVC/wwwroot/js/hub/hub-split-colecoes.js` | sub-listas no painel da split |

## 6. Tela

- No painel da split, cada marcador `data-colecao` vira uma tabela simples com uma linha por item (campos editáveis na própria
  linha), botão **Incluir** e botão **Remover** por linha. Não abre outro painel.
- Os campos das linhas não usam `data-campo` (o `hub-form.js` não os lê); a lista é posta na split pelo evento
  `hub:split-salvando`.
- Growth Platforms só aparece com Includes Growth Platforms = `Yes`; Asset só com Are Assets Involved = `Yes`. Ao trocar a
  resposta para outro valor com itens na lista, a tela pergunta se remove os itens; se a pessoa não confirmar, a resposta volta.
- Detalhes: as tabelas aparecem sem botões e com os campos desabilitados.
- Campos vazios vão como `null` (data vazia nunca vai como `""`).
