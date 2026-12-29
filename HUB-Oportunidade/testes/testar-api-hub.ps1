<#
  Roteiro de teste da API do formulário (build DEBUG, sem token): CRUD, splits, regras do submit, filtros, resumo e listas do KYC-BCK.
  update e delete por POST, como o portal faz (o IIS com WebDAV rejeita PUT e DELETE); a API aceita os dois.
  Toda solicitação criada tem título iniciado por ZZTESTE- (fácil de achar e de limpar). -Limpar exclui no fim os rascunhos criados
  nesta execução e lista os Ids das submetidas (submetida não é excluída pela API; vão para a limpeza do banco).
  Banco sem os textos das listas do DEV: "lista X com opções" falha por falta de carga, não por erro da API.
  Passos 11 a 17: ID da integração, status das abas, etapa atual e status das etapas, DRMS, pessoas e percentuais, Basic Information,
  split e Framework. Passos 18 a 23: predecessora, data do BCK, Stage antes do primeiro salvar, documento pelo tipo e pessoa antiga.
  Passos 19, 21 e 24: split (Assets e Growth Platforms, Split Percentage, Access Type), Recurring e Competidor, anexos BCK e QSA.
  Passo 43: rodada 12/11 (Status em texto das abas 3 a 5 e os itens seguintes da rodada).
  Passo 42 (precisa de -EmailHub e -SqlBanco): GUP mantido sem cadastro, cliente da tela conferido pelo documento, busca sem
  documento vazio e sem descartados, vínculo Reprovado, HUB alterando a aba Dados da submetida, CPF sem a coluna e Status da criação.
  Passo 74 (precisa de -EmailHub; -EmailAdmin e -EmailTmRo completam): Central de Cadastro e Administrador veem todas as solicitações.
  -Email: usuário sem perfil HUB (ex.: Executivo). -EmailHub: usuário com o perfil Central de Cadastro no cadastro (sem ele, os
  casos do HUB são pulados). -EmailAdmin (opcional): usuário com o perfil Administrador. -PessoaValida: e-mail que existe no cadastro
  de usuários (a pesquisa de pessoas da tela). O perfil vai no cabeçalho X-User-ProfileId, como o portal envia.
  -EmailTmRw e -EmailTmRo (opcionais, passos 70 e 72): usuários do cadastro incluídos como Team Member Read/Write e Read-Only.
  -IdLegado (opcional): Id de uma solicitação em rascunho do -Email com nome (não e-mail) gravado em Gerente Suplente.
  Com valores antigos na solicitação legado (lista, status e datas invertidas), o passo 25 confere que o rascunho salva e o submit recusa.
  -ModoRelease: API publicada em Release (IIS ou dotnet). Confere que o cabeçalho de teste X-Debug-User-Email é ignorado
  (401 sem token em todas as rotas do formulário) e que o Swagger não oferece esse cabeçalho; o roteiro completo precisa do build DEBUG.

  Windows PowerShell 5.1 ou PowerShell 7:
  .\testar-api-hub.ps1 -Email seu.email@empresa.com
  .\testar-api-hub.ps1 -Email seu.email@empresa.com -EmailHub central@empresa.com -PessoaValida seu.email@empresa.com -Limpar
  .\testar-api-hub.ps1 -Email seu.email@empresa.com -BaseUrl https://servidor-da-api -ModoRelease
#>
param(
    [Parameter(Mandatory = $true)][string]$Email,
    [string]$BaseUrl = "https://localhost:61764",
    [string]$OutroEmail = "ninguem.teste@empresa.com",
    [string]$EmailHub = "",
    [string]$EmailAdmin = "",
    [string]$PessoaValida = "",
    [string]$EmailTmRw = "",
    [string]$EmailTmRo = "",
    [long]$IdLegado = 0,
    [string]$SqlServidor = "(localdb)\MSSQLLocalDB",
    [string]$SqlBanco = "",
    [switch]$Limpar,
    [switch]$ModoRelease
)
if (-not $PessoaValida) { $PessoaValida = $Email }
$Prefixo = "ZZTESTE-"
$criados = New-Object System.Collections.Generic.List[long]

$ErrorActionPreference = "Stop"
$api = "$BaseUrl/api/v1/hub/opportunity"
$ok = 0; $falhas = New-Object System.Collections.Generic.List[string]

if ($PSVersionTable.PSVersion.Major -lt 6) {
    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }
    [System.Net.ServicePointManager]::SecurityProtocol = [System.Net.SecurityProtocolType]::Tls12
}

function Chamar([string]$metodo, [string]$url, $corpo = $null, [string]$usuario = $Email, [string]$perfil = "") {
    $h = @{ "X-Debug-User-Email" = $usuario }
    if ($perfil) { $h["X-User-ProfileId"] = $perfil }
    $p = @{ Method = $metodo; Uri = $url; Headers = $h; UseBasicParsing = $true }
    if ($PSVersionTable.PSVersion.Major -ge 6) { $p.SkipCertificateCheck = $true; $p.SkipHttpErrorCheck = $true }
    if ($null -ne $corpo) {
        $p.ContentType = "application/json; charset=utf-8"
        $p.Body = [System.Text.Encoding]::UTF8.GetBytes(($corpo | ConvertTo-Json -Depth 10))
    }
    try {
        $r = Invoke-WebRequest @p
        $status = [int]$r.StatusCode; $texto = $r.Content
    } catch [System.Net.WebException] {
        $resp = $_.Exception.Response
        if ($null -eq $resp) { throw }
        $status = [int]$resp.StatusCode
        $texto = (New-Object System.IO.StreamReader($resp.GetResponseStream())).ReadToEnd()
    }
    $json = $null
    if ($texto) { try { $json = $texto | ConvertFrom-Json } catch { } }
    # Guarda o Id de toda solicitação criada (para -Limpar)
    if ($metodo -eq "POST" -and $url -match "/create/(draft|submit)$" -and $status -in 200, 201 -and $json -and $json.data -and $json.data.id) {
        if (-not $script:criados.Contains([long]$json.data.id)) { $script:criados.Add([long]$json.data.id) }
    }
    [pscustomobject]@{ Status = $status; Json = $json; Texto = $texto }
}

function Conferir([string]$passo, [bool]$condicao, [string]$detalhe = "") {
    if ($condicao) { $script:ok++; Write-Host "  OK    $passo" -ForegroundColor Green }
    else { $script:falhas.Add("$passo $detalhe"); Write-Host "  FALHA $passo $detalhe" -ForegroundColor Red }
}

function Ids($r) { if ($r.Json -and $r.Json.errors) { @($r.Json.errors | ForEach-Object { $_.id }) } else { @() } }

function NovaSplit([string]$lider, [decimal]$valor) {
    [ordered]@{
        areAssetsInvolved = "No"; includesGrowthPlatforms = "No"
        splitLeaderNome = $lider; splitLeaderEmail = "$($lider.ToLower())@teste.com"
        splitManagerNome = "Gestor $lider"; splitManagerEmail = "gestor.$($lider.ToLower())@teste.com"
        splitAmount = $valor; splitGeography = "Brazil"
        clientServiceLevel1 = "Technology & Transformation"; clientServiceLevel2 = "Customer"; clientServiceLevel3 = "Customer Strategy & Design"
        clientServiceLevel4 = "Customer Insights"; localClientServiceLevel = "Applied Design"; contractingEntity = $EntidadeTeste; operatePercent = 0
    }
}

function PrimeiraOpcao([string]$lista, [string]$padrao) {
    $o = (Chamar GET "$api/choiceOptions/get/byField?nomeInterno=$lista").Json.data
    if ($o -and @($o).Count -gt 0) { return @($o)[0].opcao }
    return $padrao
}
$TipoRequisicaoTeste = PrimeiraOpcao "TipoRequisicao" "Oportunidade Local"
$EntidadeTeste = PrimeiraOpcao "DeloitteparaoFaturamento" "Deloitte"
# Banco local simulado: a tabela de clientes tem só as colunas usadas pelo GUP (o DEV tem todas)
if ($SqlBanco) {
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "IF OBJECT_ID('Client.Client') IS NOT NULL AND COL_LENGTH('Client.Client','EntityName') IS NULL ALTER TABLE Client.Client ADD EntityName NVARCHAR(500) NULL; IF OBJECT_ID('Client.Client') IS NOT NULL AND COL_LENGTH('Client.Client','IsGlobalController') IS NULL ALTER TABLE Client.Client ADD IsGlobalController BIT NULL;" | Out-Null
}

function Completa([string]$titulo, [decimal]$total, $splits, $id = $null) {
    $o = [ordered]@{
        tipoDocumento = "CNPJ (Matriz)"; documento = "11222333000181"; tipoRequisicao = $TipoRequisicaoTeste; utilizarDrmsExistente = "Não"; oportunidadeJaCriada = "Não"
        opportunityLeaderNome = "Lider Teste"; opportunityLeaderEmail = $Email
        tituloOportunidade = "$Prefixo$titulo"; descricaoOportunidade = "Criada pelo roteiro de teste"
        stage = "Identified"; probability = 50; opportunityType = "New"; primaryGeography = "Brazil"
        cliente = "Cliente Teste"; contractingCurrency = "BRL - Brazilian Real"; expectedAmountBRL = $total; recurring = "No"
        expectedCloseDate = "2026-12-15"; expectedStartDate = "2027-01-04"; projectedCloseDate = "2027-06-30"
        oralsAnticipated = "No"; rfpProcess = "No"; splits = @($splits)
    }
    if ($id) { $o.id = $id }
    $o
}

Write-Host "`nAPI: $api   usuário: $Email`n"

if ($ModoRelease) {
    Write-Host "Release: cabeçalho de teste ignorado"
    $r = Chamar GET "$api/list/byUserAccess?pageNumber=1&pageSize=1"
    Conferir "listagem só com X-Debug-User-Email -> 401 (cabeçalho ignorado)" ($r.Status -eq 401) "status $($r.Status)"
    $r = Chamar GET "$api/get?id=1"
    Conferir "get só com X-Debug-User-Email -> 401" ($r.Status -eq 401) "status $($r.Status)"
    $r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Release" })
    Conferir "create/draft só com X-Debug-User-Email -> 401" ($r.Status -eq 401) "status $($r.Status)"
    $r = Chamar POST "$api/idIntegracao" ([ordered]@{ id = 1; jupiterOpportunityId = "X" })
    Conferir "idIntegracao só com X-Debug-User-Email -> 401" ($r.Status -eq 401) "status $($r.Status)"
    $r = Chamar GET "$api/choiceOptions/get/byField?nomeInterno=StageName"
    Conferir "listas só com X-Debug-User-Email -> 401" ($r.Status -eq 401) "status $($r.Status)"
    $r = Chamar GET "$api/anexos/list?id=1"
    Conferir "anexos (lista) só com X-Debug-User-Email -> 401" ($r.Status -eq 401) "status $($r.Status)"
    $r = Chamar GET "$api/anexos/download?anexoId=1"
    Conferir "anexos (download) só com X-Debug-User-Email -> 401" ($r.Status -eq 401) "status $($r.Status)"
    $r = Chamar GET "$BaseUrl/swagger/v1/swagger.json"
    if ($r.Status -eq 200) { Conferir "Swagger sem o cabeçalho de teste" (-not ($r.Texto -match "X-Debug-User-Email")) }
    else { Write-Host "  PULADO Swagger: status $($r.Status)" -ForegroundColor Yellow }
    Write-Host "`nResultado: $ok OK, $($falhas.Count) falha(s)" -ForegroundColor $(if ($falhas.Count) { "Yellow" } else { "Green" })
    $falhas | ForEach-Object { Write-Host " - $_" -ForegroundColor Red }
    exit $falhas.Count
}

Write-Host "1. Rascunho"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste rascunho A"; business = "T&T" })
Conferir "create/draft -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
if ($r.Status -ne 201) { Write-Host "`nSem o rascunho não dá para seguir. Confira API no ar, build DEBUG e scripts 02/09/10/11/12." -ForegroundColor Red; exit 1 }
$a = $r.Json.data
Conferir "statusSolicitacao = 1" ($a.statusSolicitacao -eq 1)
Conferir "criadoPorEmail = usuário do header" ($a.criadoPorEmail -eq $Email) "veio '$($a.criadoPorEmail)'"
Conferir "podeEditar = true" ($a.podeEditar -eq $true)

Write-Host "2. Splits (gravar 3, trocar por 2)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $a.id; tituloOportunidade = "$($Prefixo)Teste rascunho A"; business = "T&T"; splits = @((NovaSplit "Ana" 100), (NovaSplit "Bia" 200), (NovaSplit "Caio" 300)) })
Conferir "update com 3 splits -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar GET "$api/get?id=$($a.id)"
Conferir "get traz 3 splits" (@($r.Json.data.splits).Count -eq 3) "veio $(@($r.Json.data.splits).Count)"
Conferir "ordem 1..3" ((@($r.Json.data.splits | ForEach-Object { $_.ordem }) -join ",") -eq "1,2,3")
$r = Chamar POST "$api/update" ([ordered]@{ id = $a.id; tituloOportunidade = "$($Prefixo)Teste rascunho A"; business = "T&T"; splits = @((NovaSplit "Ana" 100), (NovaSplit "Bia" 200)) })
$r = Chamar GET "$api/get?id=$($a.id)"
Conferir "depois de trocar, get traz 2 splits" (@($r.Json.data.splits).Count -eq 2) "veio $(@($r.Json.data.splits).Count)"
Conferir "campo da split volta igual" ($r.Json.data.splits[1].splitLeaderEmail -eq "bia@teste.com")

Write-Host "3. Submit com pendências"
$r = Chamar POST "$api/submit?id=$($a.id)"
$ids = Ids $r
Conferir "submit incompleto -> 422" ($r.Status -eq 422) "status $($r.Status)"
Conferir "erro em campo da oportunidade (stage)" ($ids -contains "stage") ($ids -join ", ")
Conferir "erro no total (expectedAmountBRL)" ($ids -contains "expectedAmountBRL") ($ids -join ", ")
Conferir "pergunta do DRMS sem resposta (utilizarDrmsExistente)" ($ids -contains "utilizarDrmsExistente") ($ids -join ", ")

Write-Host "4. Validação de formato (400)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $a.id; splits = @([ordered]@{ splitLeaderEmail = "x"; splitPercentage = 150 }) })
$ids = Ids $r
Conferir "split com e-mail inválido -> 400" ($r.Status -eq 400) "status $($r.Status)"
Conferir "id splits[0].splitLeaderEmail" ($ids -contains "splits[0].splitLeaderEmail") ($ids -join ", ")
Conferir "Split Percentage enviado não é validado (é calculado pela API)" (-not ($ids -contains "splits[0].splitPercentage")) ($ids -join ", ")
$r = Chamar POST "$api/update" ([ordered]@{ id = $a.id; tituloOportunidade = "$($Prefixo)Teste rascunho A"; opportunityLeaderEmail = "invalido" })
Conferir "Opportunity Leader com e-mail novo inválido -> 400 id opportunityLeaderEmail" ($r.Status -eq 400 -and (Ids $r) -contains "opportunityLeaderEmail") "status $($r.Status) $((Ids $r) -join ', ')"

Write-Host "5. Submit completo"
$r = Chamar POST "$api/create/submit" (Completa "Teste submetida C" 1000 @((NovaSplit "Ana" 600), (NovaSplit "Bia" 500)))
$ids = Ids $r
Conferir "soma 1100 x total 1000 -> 422 com id splits" ($r.Status -eq 422 -and $ids -contains "splits") "status $($r.Status) $($ids -join ', ')"
$r = Chamar POST "$api/create/submit" (Completa "Teste submetida C" 1000 @((NovaSplit "Ana" 600), (NovaSplit "Bia" 400)))
Conferir "create/submit completo -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$c = $r.Json.data
Conferir "statusSolicitacao = 2 e dataSubmissao" ($c.statusSolicitacao -eq 2 -and $c.dataSubmissao)
Conferir "moeda grava o texto da lista (script 15)" ($c.contractingCurrency -eq "BRL - Brazilian Real") "veio '$($c.contractingCurrency)'"
Conferir "podeEditar = false" ($c.podeEditar -eq $false)
Conferir "podeEditarAbas = true na submetida" ($c.podeEditarAbas -eq $true)
$r = Chamar POST "$api/update" (Completa "x" 1000 @((NovaSplit "Ana" 1000)) $c.id)
Conferir "update da submetida -> 200 sem mudar a aba Dados" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)Teste submetida C" -and @($r.Json.data.splits).Count -eq 2) "status $($r.Status) '$($r.Json.data.tituloOportunidade)'"
$r = Chamar POST "$api/create/submit" (Completa "x" 1000 @((NovaSplit "Ana" 1000)) $c.id)
Conferir "submeter de novo -> 409" ($r.Status -eq 409) "status $($r.Status)"
$r = Chamar POST "$api/delete?id=$($c.id)"
Conferir "delete da submetida -> 409" ($r.Status -eq 409) "status $($r.Status)"

Write-Host "6. Rascunho completo (fica para a demo) e exclusão"
$r = Chamar POST "$api/create/draft" (Completa "Teste rascunho B" 900 @((NovaSplit "Ana" 300), (NovaSplit "Bia" 300), (NovaSplit "Caio" 300)))
Conferir "rascunho B com 3 splits -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste para excluir" })
$x = $r.Json.data
$r = Chamar POST "$api/delete?id=$($x.id)"
Conferir "delete do rascunho -> 200" ($r.Status -eq 200) "status $($r.Status)"
$r = Chamar GET "$api/get?id=$($x.id)"
Conferir "get do excluído -> 404" ($r.Status -eq 404) "status $($r.Status)"

Write-Host "7. Acesso de outro usuário"
$r = Chamar GET "$api/get?id=$($a.id)" -usuario $OutroEmail
Conferir "get com outro e-mail -> 404 (se ele não for do mesmo projeto)" ($r.Status -eq 404) "status $($r.Status)"

Write-Host "8. Lista, filtros e resumo"
$r = Chamar GET "$api/list/byUserAccess?pageNumber=1&pageSize=50"
$todos = @($r.Json.data)
Conferir "lista -> 200" ($r.Status -eq 200) "status $($r.Status)"
Conferir "lista sem o excluído" (-not ($todos | Where-Object { $_.id -eq $x.id }))
Conferir "item enxuto (sem splits)" ($null -eq $todos[0].splits)
$r = Chamar GET "$api/list/byUserAccess?pageNumber=1&pageSize=50&status=2"
Conferir "filtro status=2 só submetidas" (@($r.Json.data | Where-Object { $_.statusSolicitacao -ne 2 }).Count -eq 0)
$r = Chamar GET "$api/list/byUserAccess?termo=$($c.id)"
Conferir "termo = id encontra a submetida" (@($r.Json.data | Where-Object { $_.id -eq $c.id }).Count -eq 1)
$r = Chamar GET "$api/list/byUserAccess?termo=$($Prefixo)Teste%20rascunho"
Conferir "termo texto procura no título" (@($r.Json.data).Count -ge 2)
$r = Chamar GET "$api/list/byUserAccess/resumo"
$s = $r.Json.data
Conferir "resumo -> 200" ($r.Status -eq 200) "status $($r.Status)"
Conferir "resumo: total = rascunhos + submetidas" ($s.total -eq ($s.rascunhos + $s.submetidas)) "($($s.total), $($s.rascunhos), $($s.submetidas))"
Conferir "resumo bate com a lista" ($s.total -eq $todos.Count -or $todos.Count -eq 50) "resumo $($s.total) x lista $($todos.Count)"
$r = Chamar GET "$api/list/byUserAccess?pageSize=500"
Conferir "pageSize limitado a 50" (@($r.Json.data).Count -le 50)

Write-Host "9. Listas"
foreach ($n in "TipoRequisicao", "Business", "StageName", "CurrencyIsoCode", "gCRM_Country__c", "G2G_Status", "DeloitteparaoFaturamento", "ClientServiceLevel1") {
    $r = Chamar GET "$api/choiceOptions/get/byField?nomeInterno=$n"
    Conferir "lista $n com opções" ($r.Status -eq 200 -and @($r.Json.data).Count -gt 0) "status $($r.Status), $(@($r.Json.data).Count) opções"
}
foreach ($n in "ClientServiceLevel2", "ClientServiceLevel3", "ClientServiceLevel4", "LocalClientServiceLevel", "gCRM_Engagement_Sector__c") {
    $r = Chamar GET "$api/choiceOptions/get/byField?nomeInterno=$n"
    $semPai = @($r.Json.data | Where-Object { -not $_.opcaoPai }).Count
    Conferir "cascata $n com opcaoPai" ($r.Status -eq 200 -and @($r.Json.data).Count -gt 0 -and $semPai -eq 0) "status $($r.Status), $(@($r.Json.data).Count) opções, $semPai sem opcaoPai"
}

Write-Host "10. Listas adicionais do KYC-BCK"
$k = [ordered]@{ tituloOportunidade = "$($Prefixo)Teste listas KYC"
    clientesAdicionais = @([ordered]@{ razaoSocial = "Empresa Um Ltda"; documento = "11222333000181" },
                           [ordered]@{ razaoSocial = "Empresa Dois SA"; documento = "NIF-998877" },
                           [ordered]@{ razaoSocial = " "; documento = $null })
    pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Maria Teste"; funcao = "Diretora" }) }
$r = Chamar POST "$api/create/draft" $k
Conferir "rascunho com 3 linhas de cliente (1 vazia) e 1 pesquisa -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$k = $r.Json.data
$r = Chamar GET "$api/get?id=$($k.id)"
$d = $r.Json.data
Conferir "get traz 2 clientes (linha vazia descartada)" (@($d.clientesAdicionais).Count -eq 2) "veio $(@($d.clientesAdicionais).Count)"
Conferir "cliente volta igual" ($d.clientesAdicionais[0].razaoSocial -eq "Empresa Um Ltda" -and $d.clientesAdicionais[0].documento -eq "11222333000181")
Conferir "segunda linha volta igual" ($d.clientesAdicionais[1].razaoSocial -eq "Empresa Dois SA" -and $d.clientesAdicionais[1].documento -eq "NIF-998877")
$r = Chamar POST "$api/update" ([ordered]@{ id = $k.id; tituloOportunidade = "$($Prefixo)Teste listas KYC"; clientesAdicionais = @([ordered]@{ razaoSocial = "Sem documento" }); pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Sem funcao" }) })
Conferir "linha nova incompleta (cliente sem CNPJ/NIF, pesquisa sem Função) -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "clientesAdicionais" -and (Ids $r) -contains "pesquisasAdicionais") "status $($r.Status) $((Ids $r) -join ', ')"
if ($SqlBanco) {
    $null = & sqlcmd -S $SqlServidor -E -d $SqlBanco -b -Q "UPDATE HUB.HUBOpportunities SET ClientesAdicionaisJson = CONCAT(N'[{', CHAR(34), N'razaoSocial', CHAR(34), N':', CHAR(34), N'Linha antiga', CHAR(34), N'}]') WHERE Id = $($k.id)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $k.id; tituloOportunidade = "$($Prefixo)Teste listas KYC"; clientesAdicionais = @([ordered]@{ razaoSocial = "Linha antiga" }) })
    Conferir "linha antiga incompleta, sem mudança, continua salvando" ($r.Status -eq 200 -and $r.Json.data.clientesAdicionais[0].razaoSocial -eq "Linha antiga") "status $($r.Status) $($r.Texto)"
}
Conferir "get traz 1 pesquisa" (@($d.pesquisasAdicionais).Count -eq 1 -and $d.pesquisasAdicionais[0].nomeCompleto -eq "Maria Teste" -and $d.pesquisasAdicionais[0].funcao -eq "Diretora")
$r = Chamar POST "$api/update" ([ordered]@{ id = $k.id; tituloOportunidade = "$($Prefixo)Teste listas KYC"; clientesAdicionais = @(); pesquisasAdicionais = @() })
Conferir "update com listas vazias -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar GET "$api/get?id=$($k.id)"
Conferir "listas vazias voltam [] (no banco: NULL)" (@($r.Json.data.clientesAdicionais).Count -eq 0 -and @($r.Json.data.pesquisasAdicionais).Count -eq 0)
$r = Chamar POST "$api/update" ([ordered]@{ id = $k.id; clientesAdicionais = @([ordered]@{ razaoSocial = ("x" * 256) }); pesquisasAdicionais = @([ordered]@{ funcao = ("y" * 256) }) })
$ids = Ids $r
Conferir "256 caracteres -> 400" ($r.Status -eq 400) "status $($r.Status)"
Conferir "id clientesAdicionais[0].razaoSocial" ($ids -contains "clientesAdicionais[0].razaoSocial") ($ids -join ", ")
Conferir "id pesquisasAdicionais[0].funcao" ($ids -contains "pesquisasAdicionais[0].funcao") ($ids -join ", ")
$r = Chamar POST "$api/update" ([ordered]@{ id = $k.id; clientesAdicionais = @([ordered]@{ razaoSocial = ("x" * 255); documento = "1" }) })
Conferir "255 caracteres -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$cli = @(1..51 | ForEach-Object { [ordered]@{ razaoSocial = "Empresa $_"; documento = "$_" } })
$pes = @(1..51 | ForEach-Object { [ordered]@{ nomeCompleto = "Pessoa $_"; funcao = "Sócia" } })
$r = Chamar POST "$api/update" ([ordered]@{ id = $k.id; clientesAdicionais = $cli; pesquisasAdicionais = $pes })
$ids = Ids $r
Conferir "51 itens por lista -> 400" ($r.Status -eq 400) "status $($r.Status)"
Conferir "id clientesAdicionais e pesquisasAdicionais" ($ids -contains "clientesAdicionais" -and $ids -contains "pesquisasAdicionais") ($ids -join ", ")
$r = Chamar POST "$api/update" ([ordered]@{ id = $k.id; clientesAdicionais = @($cli[0..49]); pesquisasAdicionais = @($pes[0..49]) })
Conferir "50 itens por lista -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar GET "$api/get?id=$($k.id)"
Conferir "get traz 50 clientes e 50 pesquisas" (@($r.Json.data.clientesAdicionais).Count -eq 50 -and @($r.Json.data.pesquisasAdicionais).Count -eq 50)

Write-Host "11. ID da integração (botão Salvar ID só do HUB desde 23/11; o criador usa o Número da Oportunidade)"
$sufixo = Get-Date -Format "MMddHHmmss"
$j1 = "INT-$sufixo"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste ID integracao 1" })
$ja = $r.Json.data
$r = Chamar POST "$api/idIntegracao" ([ordered]@{ id = $ja.id; jupiterOpportunityId = "  $j1  " })
Conferir "criador sem perfil HUB no Salvar ID -> 403" ($r.Status -eq 403) "status $($r.Status) $($r.Texto)"
$r = Chamar GET "$api/get?id=$($ja.id)"
Conferir "get do criador sem perfil HUB: podeEditarIdIntegracao = false e ID vazio" ($r.Json.data.podeEditarIdIntegracao -eq $false -and -not $r.Json.data.jupiterOpportunityId)
$r = Chamar POST "$api/idIntegracao" ([ordered]@{ id = $ja.id; jupiterOpportunityId = "$j1-X" }) -usuario $OutroEmail
Conferir "usuário sem acesso -> 404" ($r.Status -eq 404) "status $($r.Status)"
if ($EmailHub) {
    function IdHub($corpo) { Chamar POST "$api/idIntegracao" $corpo -usuario $EmailHub -perfil 3 }
    $r = IdHub ([ordered]@{ id = $ja.id; jupiterOpportunityId = "  $j1  " })
    if ($r.Status -ne 404) {
        Conferir "HUB grava o ID na solicitação do criador -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
        Conferir "ID gravado sem espaços nas pontas" ($r.Json.data.jupiterOpportunityId -eq $j1) "veio '$($r.Json.data.jupiterOpportunityId)'"
        $r = Chamar GET "$api/get?id=$($ja.id)" -usuario $EmailHub -perfil 3
        Conferir "get do HUB traz o ID e podeEditarIdIntegracao = true" ($r.Json.data.jupiterOpportunityId -eq $j1 -and $r.Json.data.podeEditarIdIntegracao -eq $true)
        $r = IdHub ([ordered]@{ id = $ja.id; jupiterOpportunityId = "INT 123" })
        Conferir "ID com espaço no meio -> 400 id jupiterOpportunityId" ($r.Status -eq 400 -and (Ids $r) -contains "jupiterOpportunityId") "status $($r.Status) $((Ids $r) -join ', ')"
        $r = IdHub ([ordered]@{ id = $ja.id; jupiterOpportunityId = ("J" * 51) })
        Conferir "ID com 51 caracteres -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "jupiterOpportunityId") "status $($r.Status)"
        $r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste ID integracao 2" })
        $jb = $r.Json.data
        $r = IdHub ([ordered]@{ id = $jb.id; jupiterOpportunityId = $j1 })
        Conferir "ID repetido -> 400 com o nº da outra e mensagem neutra" ($r.Status -eq 400 -and $r.Texto -match "nº $($ja.id)" -and $r.Texto -match "Número da Oportunidade") "status $($r.Status) $($r.Texto)"
        $r = IdHub ([ordered]@{ id = $c.id; jupiterOpportunityId = "$j1-SUB" })
        Conferir "ID na solicitação submetida -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
        $r = Chamar POST "$api/update" ([ordered]@{ id = $ja.id; tituloOportunidade = "$($Prefixo)Teste ID integracao 1"; jupiterOpportunityId = "OUTRO" })
        $r = Chamar GET "$api/get?id=$($ja.id)"
        Conferir "update do formulário não muda o ID" ($r.Json.data.jupiterOpportunityId -eq $j1) "veio '$($r.Json.data.jupiterOpportunityId)'"
        $r = Chamar GET "$api/list/byUserAccess?termo=$j1&pageSize=50"
        Conferir "busca da lista pelo ID da integração" (@($r.Json.data | Where-Object { $_.id -eq $ja.id -and $_.jupiterOpportunityId -eq $j1 }).Count -eq 1)
        $r = Chamar POST "$api/update" ([ordered]@{ id = $jb.id; tituloOportunidade = "$($Prefixo)Teste ID integracao 2"; oportunidadeJaCriada = "Sim"; numeroOportunidade = "$j1-NUM" })
        Conferir "criador informa o Número da Oportunidade no rascunho (já criada = Sim) -> 200" ($r.Status -eq 200 -and $r.Json.data.jupiterOpportunityId -eq "$j1-NUM") "status $($r.Status) $($r.Texto)"
        $r = IdHub ([ordered]@{ id = $ja.id; jupiterOpportunityId = "" })
        Conferir "ID vazio apaga -> 200" ($r.Status -eq 200 -and -not $r.Json.data.jupiterOpportunityId) "status $($r.Status)"
        $r = IdHub ([ordered]@{ id = $ja.id; jupiterOpportunityId = $j1 })
    } else { Write-Host "  PULADO ID pelo HUB: $Email e $EmailHub não estão no mesmo projeto" -ForegroundColor Yellow }
    $r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste ID do HUB" }) -usuario $EmailHub -perfil 3
    $jh = $r.Json.data
    $r = Chamar GET "$api/get?id=$($jh.id)"
    if ($r.Status -eq 200) {
        $r = Chamar POST "$api/idIntegracao" ([ordered]@{ id = $jh.id; jupiterOpportunityId = "$j1-H" })
        Conferir "outro perfil, sem ser o criador (mesmo projeto) -> 403" ($r.Status -eq 403) "status $($r.Status)"
    } else { Write-Host "  PULADO 403 em solicitação alheia: $Email e $EmailHub não estão no mesmo projeto" -ForegroundColor Yellow }
}

Write-Host "12. Status das abas e campos do HUB (D2, D6 e regra de perfil)"
$st = [ordered]@{ tituloOportunidade = "$($Prefixo)Teste status HUB"; statusTextoBck = "Aguardando QSA"; statusBck = "Hub"; statusDesc = "Emissão"; statusDrms = "Case Ativo"; statusEngagement = "Sócio"
    responsavelCelula = $PessoaValida; responsavelCSC = $PessoaValida }
$r = Chamar POST "$api/create/draft" $st -perfil 2
$s1 = $r.Json.data
Conferir "perfil comum: rascunho -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
Conferir "perfil comum: status e responsáveis do HUB não gravam" (-not $s1.statusTextoBck -and -not $s1.statusBck -and -not $s1.statusDesc -and -not $s1.statusDrms -and -not $s1.responsavelCelula -and -not $s1.responsavelCSC)
$r = Chamar POST "$api/create/draft" $st -perfil 3
$s2 = $r.Json.data
Conferir "cabeçalho de perfil HUB sem o perfil no cadastro: não grava" (-not $s2.statusBck -and -not $s2.responsavelCSC)
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste status inválido"; statusDccs = "Qualquer" })
Conferir "status fora da lista -> 400 id statusDccs" ($r.Status -eq 400 -and (Ids $r) -contains "statusDccs") "status $($r.Status) $((Ids $r) -join ', ')"
if ($EmailHub) {
    $r = Chamar POST "$api/create/draft" $st -usuario $EmailHub -perfil 3
    $s3 = $r.Json.data
    Conferir "HUB: status e responsáveis gravam" ($s3.statusTextoBck -eq "Aguardando QSA" -and $s3.statusBck -eq "Hub" -and $s3.statusDesc -eq "Emissão" -and $s3.statusDrms -eq "Case Ativo" -and $s3.statusEngagement -eq "Sócio" -and $s3.responsavelCelula -eq $PessoaValida) $r.Texto
    Conferir "HUB: auditoria do responsável (quem e quando)" ($s3.responsavelCelulaAlteradoPor -eq $EmailHub -and $s3.responsavelCelulaAlteradoEm -and $s3.responsavelCSCAlteradoPor -eq $EmailHub)
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s3.id; tituloOportunidade = "$($Prefixo)Teste status HUB"; statusBck = "Emissão"; responsavelCelula = $null; responsavelCSC = $PessoaValida }) -usuario $EmailHub
    Conferir "mesmo usuário sem o perfil HUB na sessão: status não muda" ($r.Json.data.statusBck -eq "Hub" -and $r.Json.data.responsavelCelula -eq $PessoaValida) $r.Texto
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s3.id; tituloOportunidade = "$($Prefixo)Teste status HUB"; statusBck = "Emissão"; responsavelCelula = $null; responsavelCSC = $PessoaValida }) -usuario $EmailHub -perfil 3
    Conferir "HUB: troca o status e limpa o responsável" ($r.Json.data.statusBck -eq "Emissão" -and -not $r.Json.data.responsavelCelula) $r.Texto
    if ($EmailAdmin) {
        $r = Chamar POST "$api/create/draft" $st -usuario $EmailAdmin -perfil 1
        Conferir "Administrador: status grava" ($r.Json.data.statusBck -eq "Hub") $r.Texto
    }
} else { Write-Host "  PULADO casos do perfil HUB: informe -EmailHub" -ForegroundColor Yellow }

Write-Host "13. Etapa atual na listagem (D3)"
if ($EmailHub) {
    function Etapa($corpo) {
        $x = Chamar POST "$api/create/draft" $corpo -usuario $EmailHub -perfil 3
        $l = Chamar GET "$api/list/byUserAccess?termo=$($x.Json.data.id)&pageSize=50" -usuario $EmailHub
        @($l.Json.data | Where-Object { $_.id -eq $x.Json.data.id })[0]
    }
    $e0 = Etapa ([ordered]@{ tituloOportunidade = "$($Prefixo)Etapa sem status" })
    Conferir "sem status -> Dados para Oportunidade" ($e0.etapa -eq 0 -and $e0.etapaAtual -eq "Dados para Oportunidade") "veio $($e0.etapa) '$($e0.etapaAtual)'"
    $se = @($e0.statusEtapas)
    Conferir "statusEtapas com 5 etapas (rascunho: Dados em andamento, demais não iniciadas)" ($se.Count -eq 5 -and $se[0].situacao -eq "Em andamento" -and $se[0].atual -eq $true -and @($se[1..4] | Where-Object { $_.situacao -ne "Não iniciado" }).Count -eq 0) (($se | ForEach-Object { "$($_.etapa)=$($_.situacao)" }) -join "; ")
    $e1 = Etapa ([ordered]@{ tituloOportunidade = "$($Prefixo)Etapa KYC"; statusBck = "Gerente" })
    Conferir "BCK Gerente -> KYC-BCK: Gerente" ($e1.etapa -eq 1 -and $e1.etapaAtual -eq "KYC-BCK: Gerente") "veio $($e1.etapa) '$($e1.etapaAtual)'"
    $k1 = @($e1.statusEtapas)[1]
    Conferir "statusEtapas: KYC-BCK em andamento, atual, detalhe com o status" ($k1.situacao -eq "Em andamento" -and $k1.atual -eq $true -and $k1.detalhe -match "BCK: Gerente") "veio $($k1.situacao) '$($k1.detalhe)'"
    $e2 = Etapa ([ordered]@{ tituloOportunidade = "$($Prefixo)Etapa Independência"; statusBck = "N/A"; statusDesc = "Finalizado"; statusSrm = "N/A"; statusDccs = "Rework" })
    Conferir "BCK ok, DCCS Rework -> Independência: Rework" ($e2.etapa -eq 2 -and $e2.etapaAtual -eq "Independência & Conflitos: Rework") "veio $($e2.etapa) '$($e2.etapaAtual)'"
    $e3 = Etapa ([ordered]@{ tituloOportunidade = "$($Prefixo)Etapa DRMS existente"; utilizarDrmsExistente = "Sim"; numeroCaseDrms = "123"; statusProposta = "Hub" })
    Conferir "DRMS existente sem a Validação do HUB: etapa em Riscos aguardando a validação (16/11)" ($e3.etapa -eq 3 -and $e3.etapaAtual -eq "Riscos: Aguardando a validação do HUB") "veio $($e3.etapa) '$($e3.etapaAtual)'"
    $se = @($e3.statusEtapas)
    Conferir "statusEtapas: DRMS existente = KYC-BCK e Independência não aplicáveis; Riscos aguardando a validação; Orçamento em andamento" (@($se[1..2] | Where-Object { $_.situacao -ne "Não aplicável" }).Count -eq 0 -and $se[3].situacao -eq "Em andamento" -and $se[3].detalhe -eq "Aguardando a validação do HUB" -and $se[4].situacao -eq "Em andamento") (($se | ForEach-Object { "$($_.etapa)=$($_.situacao)" }) -join "; ")
    $e5 = Etapa ([ordered]@{ tituloOportunidade = "$($Prefixo)Etapa concluída"; statusBck = "N/A"; statusDesc = "N/A"; statusSrm = "N/A"; statusDccs = "N/A"; statusPmr = "N/A"
        statusDrms = "N/A"; statusProposta = "Finalizado"; statusPaf = "Finalizado"; statusEngagement = "N/A" })
    Conferir "tudo Finalizado ou N/A -> Concluída" ($e5.etapa -eq 5 -and $e5.etapaAtual -eq "Concluída") "veio $($e5.etapa) '$($e5.etapaAtual)'"
    Conferir "statusEtapas: etapas 2 a 5 concluídas" (@(@($e5.statusEtapas)[1..4] | Where-Object { $_.situacao -ne "Concluída" }).Count -eq 0)
    $r = Chamar GET "$api/list/byUserAccess?etapa=1&pageSize=50" -usuario $EmailHub
    Conferir "filtro etapa=1 só traz KYC-BCK" (@($r.Json.data).Count -ge 1 -and @($r.Json.data | Where-Object { $_.etapa -ne 1 }).Count -eq 0) "status $($r.Status)"
    $r = Chamar GET "$api/list/byUserAccess?etapa=5&pageSize=50" -usuario $EmailHub
    Conferir "filtro etapa=5 traz a concluída" (@($r.Json.data | Where-Object { $_.id -eq $e5.id }).Count -eq 1)
} else { Write-Host "  PULADO: informe -EmailHub (só o HUB grava status)" -ForegroundColor Yellow }

Write-Host "14. DRMS existente (D4)"
$sp = @((NovaSplit "Ana" 1000))
$o = Completa "Teste DRMS sem número" 1000 $sp; $o.utilizarDrmsExistente = "Sim"
$r = Chamar POST "$api/create/submit" $o
Conferir "DRMS Sim sem número -> 422 id numeroCaseDrms" ($r.Status -eq 422 -and (Ids $r) -contains "numeroCaseDrms") "status $($r.Status) $((Ids $r) -join ', ')"
$o.numeroCaseDrms = "DRMS-001"
$r = Chamar POST "$api/create/submit" $o
Conferir "DRMS Sim com número -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste DRMS Não"; utilizarDrmsExistente = "Não"; numeroCaseDrms = "DRMS-002" })
Conferir "DRMS Não apaga o número no servidor" ($r.Status -eq 201 -and -not $r.Json.data.numeroCaseDrms) "status $($r.Status) numero '$($r.Json.data.numeroCaseDrms)'"

Write-Host "15. Pessoas e percentuais (D5)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste pessoa livre"; salesManager = "Fulano de Tal" })
Conferir "pessoa em texto livre -> 400 id salesManager" ($r.Status -eq 400 -and (Ids $r) -contains "salesManager") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste pessoa fora"; gerenteSuplente = "nao.existe.$sufixo@empresa.com" })
Conferir "pessoa fora do cadastro -> 400 id gerenteSuplente" ($r.Status -eq 400 -and (Ids $r) -contains "gerenteSuplente") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste pessoa ok"; gerenteSuplente = $PessoaValida; salesManager = $PessoaValida })
Conferir "pessoa do cadastro -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste percentual"; percentualSalesManager = 33.333 })
Conferir "percentual com 3 casas -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "percentualSalesManager") "status $($r.Status)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste percentual"; percentualSalesPartner = -1 })
Conferir "percentual negativo -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "percentualSalesPartner") "status $($r.Status)"
$o = Completa "Teste percentuais fora da tela" 1000 $sp; $o.salesManager = $PessoaValida; $o.percentualSalesManager = 40
$r = Chamar POST "$api/create/submit" $o
Conferir "percentual de Sales Manager não bloqueia mais o submit" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"

Write-Host "16. Basic Information (D7)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste datas"; expectedCloseDate = "2026-12-15"; expectedStartDate = "2026-12-01"; projectedCloseDate = "2026-11-30" })
$ids = Ids $r
Conferir "Start antes do Close e End antes do Start -> 400 nos dois" ($r.Status -eq 400 -and $ids -contains "expectedStartDate" -and $ids -contains "projectedCloseDate") "status $($r.Status) $($ids -join ', ')"
$o = Completa "Teste datas submit" 1000 @((NovaSplit "Ana" 1000)); $o.expectedStartDate = "2027-02-01"; $o.projectedCloseDate = "2027-01-31"
$r = Chamar POST "$api/create/submit" $o
Conferir "End antes do Start -> recusado no submit" ($r.Status -in 400, 422 -and (Ids $r) -contains "projectedCloseDate") "status $($r.Status) $((Ids $r) -join ', ')"
$o = Completa "Teste datas aviso" 1000 @((NovaSplit "Ana" 1000)); $o.opportunityCloseDate = "2027-01-01"
$r = Chamar POST "$api/create/submit" $o
Conferir "Proposal Due depois da Expected Close só avisa na tela -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
# IMO/SGO: lista suspensa de uma opção (16/11); só confere com a lista IMO_SGO carregada (script 47)
$imo = @((Chamar GET "$api/choiceOptions/get/byField?nomeInterno=IMO_SGO").Json.data)
if ($imo.Count -gt 0) {
    $o = Completa "Teste IMO SGO" 1000 @((NovaSplit "Ana" 1000)); $o.imoSgo = "Operate"
    $r = Chamar POST "$api/create/submit" $o
    Conferir "IMO/SGO com opção da lista -> 200" ($r.Status -eq 200 -and $r.Json.data.imoSgo -eq "Operate") "status $($r.Status) $((Ids $r) -join ', ')"
    $o = Completa "Teste IMO SGO livre" 1000 @((NovaSplit "Ana" 1000)); $o.imoSgo = "GenAI; Operate"
    $r = Chamar POST "$api/create/submit" $o
    Conferir "IMO/SGO com texto fora da lista -> 422 id imoSgo" ($r.Status -eq 422 -and (Ids $r) -contains "imoSgo") "status $($r.Status) $((Ids $r) -join ', ')"
} else { Write-Host "  (lista IMO_SGO vazia no banco: casos do IMO/SGO não rodados)" }
# Source of Opportunity (16/11): Alliance Partner obrigatório com Alliance Partner Sourced; campos de Referral só com Referral - External
$o = Completa "Teste Alliance" 1000 @((NovaSplit "Ana" 1000)); $o.origemOportunidade = "Alliance Partner Sourced"
$r = Chamar POST "$api/create/submit" $o
Conferir "Alliance Partner Sourced sem Alliance Partner -> 422 id alliancePartner" ($r.Status -eq 422 -and (Ids $r) -contains "alliancePartner") "status $($r.Status) $((Ids $r) -join ', ')"
$o.alliancePartner = "Parceiro Teste"; $o.referralSourceCategory = "Categoria fora da origem"
$r = Chamar POST "$api/create/submit" $o
Conferir "Alliance Partner gravado; campo de Referral de outra origem é apagado" ($r.Status -eq 200 -and $r.Json.data.alliancePartner -eq "Parceiro Teste" -and -not $r.Json.data.referralSourceCategory) "status $($r.Status) '$($r.Json.data.alliancePartner)' '$($r.Json.data.referralSourceCategory)'"
$d = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste Referral"; origemOportunidade = "Referral - External"; referralSourceCategory = "Categoria"; primaryReferralSource = "Fonte"; primaryReferralSourceContact = "Contato"; alliancePartner = "Fora" })).Json.data
Conferir "Referral - External grava os 3 campos e apaga o Alliance Partner" ($d.referralSourceCategory -eq "Categoria" -and $d.primaryReferralSource -eq "Fonte" -and $d.primaryReferralSourceContact -eq "Contato" -and -not $d.alliancePartner) "'$($d.referralSourceCategory)' '$($d.primaryReferralSource)' '$($d.primaryReferralSourceContact)' '$($d.alliancePartner)'"
$r = Chamar POST "$api/update" ([ordered]@{ id = $d.id; tituloOportunidade = "$($Prefixo)Teste Referral"; origemOportunidade = "None"; referralSourceCategory = "Categoria"; primaryReferralSource = "Fonte"; primaryReferralSourceContact = "Contato" })
Conferir "outra origem apaga os campos de Referral ao gravar" ($r.Status -eq 200 -and -not $r.Json.data.referralSourceCategory -and -not $r.Json.data.primaryReferralSource -and -not $r.Json.data.primaryReferralSourceContact) "status $($r.Status)"
$o = Completa "Teste datas opcionais" 1000 @((NovaSplit "Ana" 1000)); $o.expectedStartDate = $null; $o.projectedCloseDate = $null; $o.opportunityCloseDate = $null
$r = Chamar POST "$api/create/submit" $o
Conferir "submit sem Project Start, Proposal Due e Project End Date -> 200 (opcionais desde 16/11)" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste datas ok"; expectedCloseDate = "2026-12-15"; expectedStartDate = "2026-12-15"; projectedCloseDate = "2027-01-31" })
Conferir "datas em ordem (Start = Close) -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste probability"; stage = "Identified" })
$r = Chamar POST "$api/update" ([ordered]@{ id = $r.Json.data.id; tituloOportunidade = "$($Prefixo)Teste probability"; stage = "Verbal Commit"; probability = 5 })
Conferir "Probability editável (23/11): com Stage Verbal Commit, o 5 enviado é gravado" ($r.Json.data.probability -eq 5) "veio $($r.Json.data.probability)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $r.Json.data.id; tituloOportunidade = "$($Prefixo)Teste probability"; stage = "Orals"; probability = 0 })
Conferir "Probability 0 enviado é gravado (0 não é vazio)" ($r.Json.data.probability -eq 0) "veio $($r.Json.data.probability)"
$r2 = Chamar POST "$api/update" ([ordered]@{ id = $r.Json.data.id; tituloOportunidade = "$($Prefixo)Teste probability"; stage = "Orals"; probability = 101 })
Conferir "Probability 101 -> 400" ($r2.Status -eq 400 -and (Ids $r2) -contains "probability") "status $($r2.Status)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $r.Json.data.id; tituloOportunidade = "$($Prefixo)Teste probability"; stage = "Qualified" })
Conferir "Probability vazia sai do Stage (Qualified = 10)" ($r.Json.data.probability -eq 10) "veio $($r.Json.data.probability)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste closed lost" })
$r = Chamar POST "$api/update" ([ordered]@{ id = $r.Json.data.id; tituloOportunidade = "$($Prefixo)Teste closed lost"; stage = "Closed Lost" })
Conferir "Closed Lost = 0" ($r.Json.data.probability -eq 0) "veio $($r.Json.data.probability)"
$r = Chamar POST "$api/create/draft" (Completa "Teste closed sem motivo" 1000 $sp)
$o = Completa "Teste closed sem motivo" 1000 $sp $r.Json.data.id; $o.stage = "Closed Won"
$r = Chamar POST "$api/create/submit" $o
$ids = Ids $r
Conferir "Closed sem motivo e comentário -> 422 nos dois" ($r.Status -eq 422 -and $ids -contains "motivoEncerramento" -and $ids -contains "comentarioEncerramento") "status $($r.Status) $($ids -join ', ')"
$o.motivoEncerramento = "Price"; $o.comentarioEncerramento = "Ganhou pelo preço"; $o.competidor = "Concorrente Exemplo"
$r = Chamar POST "$api/create/submit" $o
Conferir "Closed Won com motivo e comentário -> 200 e a Probability enviada (50) gravada" ($r.Status -eq 200 -and $r.Json.data.probability -eq 50) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste motivo sem closed"; stage = "Qualified" })
$r = Chamar POST "$api/update" ([ordered]@{ id = $r.Json.data.id; tituloOportunidade = "$($Prefixo)Teste motivo sem closed"; stage = "Orals"; motivoEncerramento = "Price"; comentarioEncerramento = "x" })
Conferir "Stage aberto apaga motivo e comentário" ($r.Status -eq 200 -and -not $r.Json.data.motivoEncerramento -and -not $r.Json.data.comentarioEncerramento)
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste billing"; billingArrangements = @("Fixed Fee", "Time & Materials", "Fixed Fee", " ") })
$bi = $r.Json.data
Conferir "Billing com 2 opções (repetida e vazia descartadas)" ($r.Status -eq 201 -and @($bi.billingArrangements).Count -eq 2 -and $bi.billingArrangements[1] -eq "Time & Materials") "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $bi.id; tituloOportunidade = "$($Prefixo)Teste billing"; billingArrangements = @() })
Conferir "Billing vazio volta []" ($r.Status -eq 200 -and @($r.Json.data.billingArrangements).Count -eq 0) "status $($r.Status)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $bi.id; tituloOportunidade = "$($Prefixo)Teste billing"; billingArrangements = @(1..21 | ForEach-Object { "Opção $_" }) })
Conferir "Billing com 21 opções -> 400 id billingArrangements" ($r.Status -eq 400 -and (Ids $r) -contains "billingArrangements") "status $($r.Status) $((Ids $r) -join ', ')"

Write-Host "17. Split e Framework Agreement (D8)"
$s = NovaSplit "Ana" 1000; $s.splitManagerNome = $null; $s.splitManagerEmail = $null; $s.clientServiceLevel4 = $null
$r = Chamar POST "$api/create/submit" (Completa "Teste split incompleta" 1000 @($s))
$ids = Ids $r
Conferir "split sem Split Manager e CSL4 -> 422 nos dois" ($r.Status -eq 422 -and $ids -contains "splits[0].splitManagerEmail" -and $ids -contains "splits[0].clientServiceLevel4") "status $($r.Status) $($ids -join ', ')"
$o = Completa "Teste parent sem dados" 1000 $sp; $o.isParentFrameworkAgreement = "Yes"
$r = Chamar POST "$api/create/submit" $o
$ids = Ids $r
Conferir "Parent = Yes sem valor e datas -> 422 nos três" ($r.Status -eq 422 -and $ids -contains "expectedFrameworkAmount" -and $ids -contains "frameworkStartDate" -and $ids -contains "frameworkEndDate") "status $($r.Status) $($ids -join ', ')"
$o.expectedFrameworkAmount = 5000; $o.frameworkStartDate = "2027-01-01"; $o.frameworkEndDate = "2026-12-31"
$r = Chamar POST "$api/create/submit" $o
Conferir "Framework End antes do Start -> 400 id frameworkEndDate" ($r.Status -eq 400 -and (Ids $r) -contains "frameworkEndDate") "status $($r.Status) $((Ids $r) -join ', ')"
$o.frameworkEndDate = "2027-12-31"
$r = Chamar POST "$api/create/submit" $o
Conferir "Parent = Yes completo -> 200" ($r.Status -eq 200 -and $r.Json.data.expectedFrameworkAmount -eq 5000) "status $($r.Status) $($r.Texto)"
$o = Completa "Teste parent e child" 1000 $sp; $o.isParentFrameworkAgreement = "Yes"; $o.isChildFrameworkAgreement = "Yes"
$o.expectedFrameworkAmount = 1; $o.frameworkStartDate = "2027-01-01"; $o.frameworkEndDate = "2027-02-01"; $o.frameworkParentOpportunity = "OPP-1"
$r = Chamar POST "$api/create/submit" $o
Conferir "Parent e Child = Yes -> 422 id isChildFrameworkAgreement" ($r.Status -eq 422 -and (Ids $r) -contains "isChildFrameworkAgreement") "status $($r.Status) $((Ids $r) -join ', ')"
$o = Completa "Teste child" 1000 $sp; $o.isChildFrameworkAgreement = "Yes"
$r = Chamar POST "$api/create/submit" $o
Conferir "Child = Yes sem Parent Opportunity -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "frameworkParentOpportunity") "status $($r.Status) $((Ids $r) -join ', ')"
$o.frameworkParentOpportunity = "OPP-0001"
$r = Chamar POST "$api/create/submit" $o
Conferir "Child = Yes com Parent Opportunity -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste framework No"; isParentFrameworkAgreement = "No"; expectedFrameworkAmount = 10; frameworkParentOpportunity = "X" })
Conferir "Parent e Child diferentes de Yes apagam os campos do Framework" ($r.Status -eq 201 -and $null -eq $r.Json.data.expectedFrameworkAmount -and -not $r.Json.data.frameworkParentOpportunity)

Write-Host "18. Oportunidade predecessora (Renew ou Expand)"
$o = Completa "Teste renew sem predecessora" 1000 $sp; $o.opportunityType = "Renew"
$r = Chamar POST "$api/create/submit" $o
Conferir "Renew sem predecessora -> 422 id oportunidadePredecessora" ($r.Status -eq 422 -and (Ids $r) -contains "oportunidadePredecessora") "status $($r.Status) $((Ids $r) -join ', ')"
$o = Completa "Teste expand com predecessora" 1000 $sp; $o.opportunityType = "Expand"; $o.oportunidadePredecessora = "OPP-PRED-01"
$r = Chamar POST "$api/create/submit" $o
Conferir "Expand com predecessora -> 200 e relida igual" ($r.Status -eq 200 -and $r.Json.data.oportunidadePredecessora -eq "OPP-PRED-01") "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste new com predecessora"; opportunityType = "New"; oportunidadePredecessora = "OPP-X" })
Conferir "New apaga a predecessora ao gravar" ($r.Status -eq 201 -and -not $r.Json.data.oportunidadePredecessora) "status $($r.Status) '$($r.Json.data.oportunidadePredecessora)'"

Write-Host "20. Data de conclusão do BCK"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste data BCK"; dataInicio = "2026-11-10"; dataFim = "2026-11-09" })
Conferir "conclusão um dia antes da solicitação -> 400 id dataFim" ($r.Status -eq 400 -and (Ids $r) -contains "dataFim") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste data BCK"; dataInicio = "2026-11-10"; dataFim = "2026-11-10" })
Conferir "mesmo dia -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste data BCK"; dataFim = "2026-11-01" })
Conferir "só a conclusão (sem a solicitação) -> 201" ($r.Status -eq 201) "status $($r.Status)"

Write-Host "22. Stage antes do primeiro salvar"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste stage inicial"; stage = "Orals" })
Conferir "rascunho novo com Orals -> 400 id stage" ($r.Status -eq 400 -and (Ids $r) -contains "stage") "status $($r.Status) $((Ids $r) -join ', ')"
$o = Completa "Teste stage inicial submit" 1000 $sp; $o.stage = "Proposal Submitted"
$r = Chamar POST "$api/create/submit" $o
Conferir "submit sem rascunho com Proposal Submitted -> 400 id stage" ($r.Status -eq 400 -and (Ids $r) -contains "stage") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste stage inicial"; stage = "Request to Propose" })
Conferir "rascunho novo com Request to Propose -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $r.Json.data.id; tituloOportunidade = "$($Prefixo)Teste stage inicial"; stage = "Orals" })
Conferir "depois de salvo, Orals -> 200" ($r.Status -eq 200 -and $r.Json.data.stage -eq "Orals") "status $($r.Status) $($r.Texto)"

Write-Host "23. Documento pelo tipo (começo do texto) e pessoa já gravada"
$o = Completa "Teste CPF invalido" 1000 $sp; $o.tipoDocumento = "CPF (Pes.Fis.)"; $o.documento = "123.456.789-00"
$r = Chamar POST "$api/create/submit" $o
Conferir "CPF (Pes.Fis.) com dígito errado -> 422 id documento" ($r.Status -eq 422 -and (Ids $r) -contains "documento") "status $($r.Status) $((Ids $r) -join ', ')"
$o.documento = "529.982.247-25"
$r = Chamar POST "$api/create/submit" $o
Conferir "CPF (Pes.Fis.) válido com máscara -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$o = Completa "Teste CNPJ invalido" 1000 $sp; $o.documento = "11222333000180"
$r = Chamar POST "$api/create/submit" $o
Conferir "CNPJ (Matriz) com dígito errado -> 422 id documento" ($r.Status -eq 422 -and (Ids $r) -contains "documento") "status $($r.Status) $((Ids $r) -join ', ')"
$o = Completa "Teste NIF" 1000 $sp; $o.tipoDocumento = "NIF (IWRF)"; $o.documento = "PT-ABC 123"
$r = Chamar POST "$api/create/submit" $o
Conferir "NIF (IWRF) livre -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
Write-Host "25. Dado antigo: rascunho salva com valor fora da lista; submit recusa"
if ($IdLegado -gt 0) {
    $leg = (Chamar GET "$api/get?id=$IdLegado").Json.data
    if ($leg -and $leg.statusSolicitacao -eq 1) {
        $corpo = [ordered]@{ id = $IdLegado; tituloOportunidade = $leg.tituloOportunidade; tipoRequisicao = $leg.tipoRequisicao; stage = $leg.stage; gerenteSuplente = $leg.gerenteSuplente; expectedCloseDate = $leg.expectedCloseDate; expectedStartDate = $leg.expectedStartDate; statusBck = $leg.statusBck; splits = @($leg.splits) }
        $r = Chamar POST "$api/update" $corpo
        Conferir "valores antigos inalterados não bloqueiam o rascunho -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
        if ($leg.splits.Count) { Conferir "valor antigo da split continua igual" ($r.Json.data.splits[0].clientServiceLevel1 -eq $leg.splits[0].clientServiceLevel1) $r.Texto }
        Conferir "tipo e stage antigos continuam iguais" ($r.Json.data.tipoRequisicao -eq $leg.tipoRequisicao -and $r.Json.data.stage -eq $leg.stage) $r.Texto
        if ($leg.expectedCloseDate -and $leg.expectedStartDate) {
            $outra = [ordered]@{}; $corpo.Keys | ForEach-Object { $outra[$_] = $corpo[$_] }; $outra.expectedStartDate = "2000-01-01"
            $r = Chamar POST "$api/update" $outra
            Conferir "data alterada e invertida -> 400 id expectedStartDate" ($r.Status -eq 400 -and (Ids $r) -contains "expectedStartDate") "status $($r.Status) $($r.Texto)"
        }
        $sub = Completa "Teste submit com valor antigo" 1000 @($leg.splits)
        $sub.id = $IdLegado; $sub.tipoRequisicao = $leg.tipoRequisicao
        $r = Chamar POST "$api/create/submit" $sub
        Conferir "submit com valor fora da lista -> 422 com a mensagem da lista" ($r.Status -eq 422 -and $r.Texto -match "lista atual") "status $($r.Status) $($r.Texto)"
    } else { Write-Host "  PULADO dado antigo: -IdLegado não é rascunho do -Email" -ForegroundColor Yellow }
} else { Write-Host "  PULADO dado antigo: informe -IdLegado" -ForegroundColor Yellow }

if ($IdLegado -gt 0) {
    $r = Chamar GET "$api/get?id=$IdLegado"
    $leg = $r.Json.data
    if ($r.Status -eq 200 -and $leg.gerenteSuplente -and $leg.gerenteSuplente -notmatch "@") {
        $corpo = [ordered]@{ id = $IdLegado; tituloOportunidade = $leg.tituloOportunidade; gerenteSuplente = $leg.gerenteSuplente }
        $r = Chamar POST "$api/update" $corpo
        Conferir "pessoa antiga (nome) igual à salva não bloqueia -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
        $corpo.gerenteSuplente = "Outro Nome Livre"
        $r = Chamar POST "$api/update" $corpo
        Conferir "pessoa trocada por texto livre -> 400 id gerenteSuplente" ($r.Status -eq 400 -and (Ids $r) -contains "gerenteSuplente") "status $($r.Status)"
    } else { Write-Host "  PULADO pessoa antiga: -IdLegado $IdLegado não é rascunho do -Email com nome em Gerente Suplente" -ForegroundColor Yellow }
} else { Write-Host "  PULADO pessoa antiga: informe -IdLegado" -ForegroundColor Yellow }

Write-Host "19. Split: detalhe de Assets e Growth Platforms, Split Percentage e Access Type"
$s1 = NovaSplit "Ana" 300; $s1.areAssetsInvolved = "Yes"; $s1.splitPercentage = 99
$s2 = NovaSplit "Bia" 700; $s2.includesGrowthPlatforms = "Yes"; $s2.accessType = $null
$r = Chamar POST "$api/create/submit" (Completa "Teste split detalhes" 1000 @($s1, $s2))
$ids = Ids $r
Conferir "Assets = Yes sem item e Growth = Yes sem item -> 422 em splits[0].asset e splits[1].growthPlatforms" ($r.Status -eq 422 -and $ids -contains "splits[0].asset" -and $ids -contains "splits[1].growthPlatforms") "status $($r.Status) $($ids -join ', ')"
$s1.asset = @([ordered]@{ assetName = $null; directAssetLicenseAmount = 10 })
$r = Chamar POST "$api/create/submit" (Completa "Teste split detalhes" 1000 @($s1, $s2))
Conferir "Asset sem nome -> 422 em splits[0].asset[0].assetName" ($r.Status -eq 422 -and (Ids $r) -contains "splits[0].asset[0].assetName") "status $($r.Status) $((Ids $r) -join ', ')"
$s1.asset = @([ordered]@{ assetName = "ABaaS"; directAssetLicenseAmount = 10; assetLicenseStartDate = "2026-12-01"; assetLicenseEndDate = "2026-11-30" })
$r = Chamar POST "$api/create/draft" (Completa "Teste split detalhes" 1000 @($s1, $s2))
Conferir "Asset License End antes do Start -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "splits[0].asset[0].assetLicenseEndDate") "status $($r.Status) $((Ids $r) -join ', ')"
$s1.asset = @([ordered]@{ assetName = "ABaaS"; indirectAssetServicesAmount = 5; directAssetLicenseAmount = 10; assetLicenseStartDate = "2026-12-01"; assetLicenseEndDate = "2027-11-30" }, [ordered]@{ assetName = $null })
$s2.growthPlatforms = @([ordered]@{ growthPlatformsProduct = "Produto X"; percentage = 10; resellDeal = "Not Resell" })
$r = Chamar POST "$api/create/submit" (Completa "Teste split detalhes" 1000 @($s1, $s2))
Conferir "split completa -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$sp1 = @($r.Json.data.splits)
Conferir "Split Percentage calculado (30,00 e 70,00; o 99 enviado é ignorado)" ($sp1[0].splitPercentage -eq 30 -and $sp1[1].splitPercentage -eq 70) "veio $($sp1[0].splitPercentage) e $($sp1[1].splitPercentage)"
Conferir "Access Type vazio grava Default" ($sp1[1].accessType -eq "Default") "veio '$($sp1[1].accessType)'"
Conferir "Asset volta com 1 item (linha vazia descartada) e Growth Platforms com 1" (@($sp1[0].asset).Count -eq 1 -and $sp1[0].asset[0].assetName -eq "ABaaS" -and @($sp1[1].growthPlatforms).Count -eq 1)
$s3 = NovaSplit "Caio" 1000; $s3.areAssetsInvolved = "No"; $s3.asset = @([ordered]@{ assetName = "Ignorado" })
$r = Chamar POST "$api/create/draft" (Completa "Teste split assets no" 1000 @($s3))
Conferir "Assets = No apaga os itens de Asset" ($r.Status -eq 201 -and @($r.Json.data.splits[0].asset).Count -eq 0) "status $($r.Status)"
$s4 = NovaSplit "Duda" 5000000; $r = Chamar POST "$api/create/draft" (Completa "Teste split percentual grande" 1 @($s4))
Conferir "split muito maior que o total grava sem percentual (sem erro)" ($r.Status -eq 201 -and $null -eq $r.Json.data.splits[0].splitPercentage) "status $($r.Status)"

Write-Host "21. Recurring com anos e valores e Competidor"
$o = Completa "Teste recurring" 1000 $sp; $o.recurring = "Yes"
$r = Chamar POST "$api/create/submit" $o
Conferir "Recurring = Yes sem anos -> 422 id recurringAnos" ($r.Status -eq 422 -and (Ids $r) -contains "recurringAnos") "status $($r.Status) $((Ids $r) -join ', ')"
$o.recurringAnos = 3; $o.recurringValores = @(100, 200)
$r = Chamar POST "$api/create/submit" $o
Conferir "sem Valor anual -> 422 id valorAnualRecorrente" ($r.Status -eq 422 -and (Ids $r) -contains "valorAnualRecorrente") "status $($r.Status) $((Ids $r) -join ', ')"
$o.recurringAnos = 11
$r = Chamar POST "$api/create/draft" $o
Conferir "11 anos -> 400 id recurringAnos" ($r.Status -eq 400 -and (Ids $r) -contains "recurringAnos") "status $($r.Status)"
$o.recurringAnos = 3; $o.valorAnualRecorrente = 1000; $o.expectedAmountBRL = 1; $o.splits = @((NovaSplit "Ana" 3000))
$r = Chamar POST "$api/create/submit" $o
Conferir "total recalculado: valor anual x anos" ($r.Status -eq 200 -and $r.Json.data.expectedAmountBRL -eq 3000) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste recurring no"; recurring = "No"; recurringAnos = 2; valorAnualRecorrente = 10; expectedAmountBRL = 77 })
Conferir "Recurring = No apaga anos e valor anual e mantém o total" ($r.Status -eq 201 -and $null -eq $r.Json.data.recurringAnos -and $null -eq $r.Json.data.valorAnualRecorrente -and $r.Json.data.expectedAmountBRL -eq 77) "status $($r.Status)"
$r = Chamar POST "$api/create/draft" (Completa "Teste competidor" 1000 $sp)
$o = Completa "Teste competidor" 1000 $sp $r.Json.data.id; $o.stage = "Closed Lost"; $o.motivoEncerramento = "Price"; $o.comentarioEncerramento = "Perdeu"
$r = Chamar POST "$api/create/submit" $o
Conferir "Closed Lost sem Competidor -> 422 id competidor" ($r.Status -eq 422 -and (Ids $r) -contains "competidor") "status $($r.Status) $((Ids $r) -join ', ')"
$o.competidor = "Concorrente Exemplo"
$r = Chamar POST "$api/create/submit" $o
Conferir "Closed Lost com Competidor -> 200 e relido" ($r.Status -eq 200 -and $r.Json.data.competidor -eq "Concorrente Exemplo") "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste competidor aberto"; competidor = "X" })
Conferir "Stage aberto apaga o Competidor" ($r.Status -eq 201 -and -not $r.Json.data.competidor) "status $($r.Status)"

Write-Host "24. Anexos BCK e QSA"
Add-Type -AssemblyName System.Net.Http
function Arquivo([string]$url, [byte[]]$bytes, [string]$nome, [string]$usuario = $Email, [string]$perfil = "") {
    $c = New-Object System.Net.Http.HttpClient
    $c.DefaultRequestHeaders.Add("X-Debug-User-Email", $usuario)
    if ($perfil) { $c.DefaultRequestHeaders.Add("X-User-ProfileId", $perfil) }
    $mp = New-Object System.Net.Http.MultipartFormDataContent
    $mp.Add((New-Object System.Net.Http.ByteArrayContent(, $bytes)), "arquivo", $nome)
    $tamanho = $mp.Headers.ContentLength   # tamanho real da requisição multipart (arquivo + cabeçalhos do formulário)
    # Kestrel local pode fechar a conexão de upload acima do limite: vira status 0 em vez de parar o roteiro
    try { $resp = $c.PostAsync($url, $mp).Result; $texto = $resp.Content.ReadAsStringAsync().Result }
    catch { $c.Dispose(); $m = if ($_.Exception.InnerException) { $_.Exception.InnerException.Message } else { $_.Exception.Message }; return [pscustomobject]@{ Status = 0; Json = $null; Texto = $m; Tamanho = $tamanho } }
    $json = $null; try { $json = $texto | ConvertFrom-Json } catch { }
    $c.Dispose()
    [pscustomobject]@{ Status = [int]$resp.StatusCode; Json = $json; Texto = $texto; Tamanho = $tamanho }
}
$an = "$api/anexos"
$r = Chamar GET "$an/configuracao"
$tipos = @($r.Json.data.tipos)
Conferir "configuração com 2 tipos ativos (BCK e QSA) e limite de 15 MB (17/11)" ($r.Status -eq 200 -and $tipos.Count -eq 2 -and $r.Json.data.tamanhoMaximoBytes -eq 15728640) "status $($r.Status) $($tipos.Count) tipos $($r.Json.data.tamanhoMaximoBytes)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Teste anexos" })
$ax = $r.Json.data
$pdf = New-Object byte[] (1024 * 1024); [Text.Encoding]::ASCII.GetBytes("%PDF-1.4`n").CopyTo($pdf, 0)
# BCK e QSA: só o HUB envia e remove (11/11)
$kycU = if ($EmailHub) { $EmailHub } else { $Email }; $kycP = if ($EmailHub) { "3" } else { "" }
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $pdf "doc.pdf"
Conferir "Executivo não envia anexo do BCK/QSA -> 403" ($r.Status -eq 403) "status $($r.Status) $($r.Texto)"
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $pdf "documento teste.pdf" $kycU $kycP
Conferir "enviar PDF de 1 MB -> 200" ($r.Status -eq 200 -and $r.Json.data.id) "status $($r.Status) $($r.Texto)"
$anexoId = $r.Json.data.id
$r = Chamar GET "$an/list?id=$($ax.id)"
Conferir "listar traz o anexo com nome e tamanho" (@($r.Json.data | Where-Object { $_.id -eq $anexoId -and $_.nomeArquivo -eq "documento teste.pdf" -and $_.tamanhoBytes -eq 1048576 }).Count -eq 1)
$c = New-Object System.Net.Http.HttpClient; $c.DefaultRequestHeaders.Add("X-Debug-User-Email", $Email)
$resp = $c.GetAsync("$an/download?anexoId=$anexoId").Result; $baixado = $resp.Content.ReadAsByteArrayAsync().Result; $c.Dispose()
Conferir "baixar devolve o mesmo arquivo (tamanho e início)" ([int]$resp.StatusCode -eq 200 -and $baixado.Length -eq 1048576 -and [Text.Encoding]::ASCII.GetString($baixado, 0, 4) -eq "%PDF") "status $([int]$resp.StatusCode) $($baixado.Length) bytes"
$grande = New-Object byte[] (16 * 1024 * 1024); [Text.Encoding]::ASCII.GetBytes("%PDF-1.4`n").CopyTo($grande, 0)
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $grande "grande.pdf" $kycU $kycP
Conferir "arquivo de 16 MB -> recusado (400, 413 ou conexão fechada pelo Kestrel)" ($r.Status -in 0, 400, 413) "status $($r.Status)"
$exe = [byte[]](0x4D, 0x5A, 0x90, 0x00) + (New-Object byte[] 100)
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $exe "programa.exe" $kycU $kycP
Conferir "executável -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $exe "disfarcado.pdf" $kycU $kycP
Conferir "conteúdo que não é PDF com nome .pdf -> 400" ($r.Status -eq 400) "status $($r.Status)"
$docx = [byte[]](0x50, 0x4B, 0x03, 0x04) + (New-Object byte[] 100)
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $docx "proposta.docx" $kycU $kycP
Conferir "Word (.docx) -> 200 com data de criação" ($r.Status -eq 200 -and $r.Json.data.createdDate) "status $($r.Status) $($r.Texto)"
if ($r.Status -eq 200) { $null = Chamar POST "$an/remove?anexoId=$($r.Json.data.id)" -usuario $kycU -perfil $kycP }
$doc = [byte[]](0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1) + (New-Object byte[] 100)
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $doc "proposta.doc" $kycU $kycP
Conferir "Word (.doc) -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
if ($r.Status -eq 200) { $null = Chamar POST "$an/remove?anexoId=$($r.Json.data.id)" -usuario $kycU -perfil $kycP }
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $exe "disfarcado.docx" $kycU $kycP
Conferir "conteúdo que não é Word com nome .docx -> 400" ($r.Status -eq 400) "status $($r.Status)"
# PowerPoint (16/11)
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $docx "apresentacao.pptx" $kycU $kycP
Conferir "PowerPoint (.pptx) -> 200" ($r.Status -eq 200 -and $r.Json.data.createdDate) "status $($r.Status) $($r.Texto)"
if ($r.Status -eq 200) { $null = Chamar POST "$an/remove?anexoId=$($r.Json.data.id)" -usuario $kycU -perfil $kycP }
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $doc "apresentacao.ppt" $kycU $kycP
Conferir "PowerPoint (.ppt) -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
if ($r.Status -eq 200) { $null = Chamar POST "$an/remove?anexoId=$($r.Json.data.id)" -usuario $kycU -perfil $kycP }
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $exe "disfarcado.pptx" $kycU $kycP
Conferir "conteúdo que não é PowerPoint com nome .pptx -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Chamar GET "$an/configuracao"
Conferir "configuração lista .ppt e .pptx nas extensões aceitas" ((@($r.Json.data.extensoes) -contains ".pptx") -and (@($r.Json.data.extensoes) -contains ".ppt")) "$(@($r.Json.data.extensoes) -join ', ')"
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=999999" $pdf "doc.pdf" $kycU $kycP
Conferir "tipo de anexo inexistente ou inativo -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "categoriaId") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Arquivo "$an/upload?id=$($ax.id)&categoriaId=$($tipos[0].id)" $pdf "doc.pdf" $OutroEmail
Conferir "usuário sem acesso à solicitação -> 404 (mesma regra da solicitação)" ($r.Status -eq 404) "status $($r.Status)"
$r = Chamar GET "$an/list?id=$($ax.id)" -usuario $OutroEmail
Conferir "usuário sem acesso não lista -> 404" ($r.Status -eq 404) "status $($r.Status)"
$r = Chamar POST "$an/remove?anexoId=$anexoId" -usuario $OutroEmail
Conferir "usuário sem acesso não remove -> 404" ($r.Status -eq 404) "status $($r.Status)"
$r = Chamar POST "$an/remove?anexoId=$anexoId"
Conferir "Executivo não remove anexo do BCK/QSA -> 403" ($r.Status -eq 403) "status $($r.Status)"
$r = Chamar POST "$an/remove?anexoId=$anexoId" -usuario $kycU -perfil $kycP
Conferir "remover -> 200 e some da lista (remoção lógica)" ($r.Status -eq 200 -and @((Chamar GET "$an/list?id=$($ax.id)").Json.data | Where-Object { $_.id -eq $anexoId }).Count -eq 0) "status $($r.Status)"
$r = Chamar GET "$an/download?anexoId=$anexoId"
Conferir "anexo removido não baixa -> 404" ($r.Status -eq 404) "status $($r.Status)"

Write-Host "26. Depois do submit: abas KYC-BCK, Independência, Riscos e Orçamento"
$s0 = (Chamar POST "$api/create/submit" (Completa "Pos-submit comum" 1000 @((NovaSplit "Ana" 1000)))).Json.data
Conferir "submetida sem status: etapa não fica em Dados" ($s0.statusSolicitacao -eq 2) "veio $($s0.statusSolicitacao)"
function ItemLista($id, [string]$usuario = $Email) { @((Chamar GET "$api/list/byUserAccess?termo=$id&pageSize=50" -usuario $usuario).Json.data | Where-Object { $_.id -eq $id })[0] }
$i0 = ItemLista $s0.id
Conferir "etapa atual da submetida sem status = KYC-BCK" ($i0.etapa -eq 1 -and $i0.etapaAtual -eq "KYC-BCK: Não iniciado") "veio $($i0.etapa) '$($i0.etapaAtual)'"
$se = @($i0.statusEtapas)
Conferir "selos: Dados concluída e KYC-BCK atual" ($se[0].situacao -eq "Concluída" -and $se[0].atual -eq $false -and $se[1].atual -eq $true) (($se | ForEach-Object { "$($_.etapa)=$($_.situacao)/$($_.atual)" }) -join "; ")
Conferir "lista libera Editar (podeEditarAbas) e não Excluir (podeEditar)" ($i0.podeEditarAbas -eq $true -and $i0.podeEditar -eq $false) "abas $($i0.podeEditarAbas) editar $($i0.podeEditar)"
$corpo = [ordered]@{ id = $s0.id; gup = "GUP-POS"; solicitacaoBCK = "BCK-1"; reservadoTextoDESCSRM = "texto"; numeroDMRs = 77; riscoCliente = "Normal"
    clientesAdicionais = @([ordered]@{ razaoSocial = "Empresa"; documento = "1" }); pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa"; funcao = "Sócia" })
    statusBck = "Finalizado"; statusTextoBck = "Executivo"; tituloOportunidade = "$($Prefixo)ALTERADO"; expectedAmountBRL = 1; documento = "X"; stage = "Orals"; utilizarDrmsExistente = "Sim"; responsavelCelula = "ninguem@teste.com"
    expectedCloseDate = "2030-01-10"; expectedStartDate = "2030-01-01"; splits = @() }
$r = Chamar POST "$api/update" $corpo
Conferir "perfil comum salva KYC, Independência e Riscos -> 200 (Dados do DRMS só Central desde 17/11)" ($r.Status -eq 200 -and $r.Json.data.reservadoTextoDESCSRM -eq "texto" -and $r.Json.data.riscoCliente -eq "Normal" -and -not $r.Json.data.numeroDMRs -and @($r.Json.data.clientesAdicionais).Count -eq 1) "status $($r.Status) $($r.Texto)"
Conferir "GUP digitado é ignorado (vem do cadastro) e Dados da solicitação BCK só do HUB" ($r.Json.data.gup -ne "GUP-POS" -and -not $r.Json.data.solicitacaoBCK) "'$($r.Json.data.gup)' '$($r.Json.data.solicitacaoBCK)'"
Conferir "listas 1..N do KYC gravam" (@($r.Json.data.clientesAdicionais).Count -eq 1 -and @($r.Json.data.pesquisasAdicionais).Count -eq 1) $r.Texto
$d = $r.Json.data
Conferir "aba Dados ignorada, sem erro (título, valor, documento, Stage, DRMS, datas)" ($d.tituloOportunidade -eq "$($Prefixo)Pos-submit comum" -and $d.expectedAmountBRL -eq 1000 -and $d.documento -eq "11222333000181" -and $d.stage -eq "Identified" -and $d.utilizarDrmsExistente -eq "Não" -and "$($d.expectedCloseDate)" -like "2026-12-15*") "$($d.tituloOportunidade) $($d.expectedAmountBRL) $($d.documento) $($d.stage) $($d.utilizarDrmsExistente) $($d.expectedCloseDate)"
Conferir "splits mantidas" (@($d.splits).Count -eq 1 -and $d.splits[0].splitLeaderEmail -eq "ana@teste.com") "veio $(@($d.splits).Count)"
Conferir "perfil comum não muda responsável depois do submit" (-not $d.responsavelCelula) "veio '$($d.responsavelCelula)'"
Conferir "perfil comum não muda status" (-not $d.statusBck -and -not $d.statusTextoBck) "veio '$($d.statusBck)' '$($d.statusTextoBck)'"
$atual = (Chamar GET "$api/get?id=$($s0.id)").Json.data
$r = Chamar POST "$api/update" ([ordered]@{ id = $s0.id; gup = "GUP-VELHO"; versaoLida = "2020-01-01T00:00:00" })
$r2 = Chamar POST "$api/update" ([ordered]@{ id = $s0.id; reservadoTextoDESCSRM = "VELHO"; versaoLida = "2020-01-01T00:00:00" })
Conferir "tela desatualizada -> 409 e nada grava" ($r.Status -eq 409 -and $r2.Status -eq 409 -and (Chamar GET "$api/get?id=$($s0.id)").Json.data.reservadoTextoDESCSRM -eq "texto") "status $($r.Status)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $s0.id; gup = "GUP-POS"; solicitacaoBCK = "BCK-1"; reservadoTextoDESCSRM = "texto"; numeroDMRs = 77; clientesAdicionais = $atual.clientesAdicionais; pesquisasAdicionais = $atual.pesquisasAdicionais; versaoLida = $atual.modifiedDate })
Conferir "versão atual -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$rv = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Versao" })).Json.data
$r = Chamar POST "$api/update" ([ordered]@{ id = $rv.id; tituloOportunidade = "$($Prefixo)Versao 2"; versaoLida = "2020-01-01T00:00:00" })
Conferir "rascunho não confere a versão (igual a antes)" ($r.Status -eq 200) "status $($r.Status)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $s0.id; dataInicio = "2026-02-02"; dataFim = "2026-02-01" })
Conferir "data do BCK invertida -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "dataFim") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/update" ([ordered]@{ id = $s0.id; gup = "GUP-2"; splits = @([ordered]@{ splitLeaderEmail = "ok@teste.com" }) })
Conferir "split no corpo é ignorada" ($r.Status -eq 200 -and @($r.Json.data.splits).Count -eq 1 -and $r.Json.data.splits[0].splitLeaderEmail -eq "ana@teste.com") "status $($r.Status)"
$r = Arquivo "$an/upload?id=$($s0.id)&categoriaId=$($tipos[0].id)" $pdf "pos-submit.pdf" $kycU $kycP
Conferir "anexo na submetida -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $s0.id; gup = "x" }) -usuario $OutroEmail
Conferir "sem acesso -> 404" ($r.Status -eq 404) "status $($r.Status)"
$ex = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Excluida" })).Json.data
$null = Chamar POST "$api/delete?id=$($ex.id)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $ex.id; gup = "x" })
Conferir "excluída recusa -> 404" ($r.Status -eq 404) "status $($r.Status)"
if ($EmailHub) {
    function ComoHub($id, $extra) { $b = [ordered]@{ id = $id }; foreach ($k in $extra.Keys) { $b[$k] = $extra[$k] }; Chamar POST "$api/update" $b -usuario $EmailHub -perfil 3 }
    function Etapa2($id) { ItemLista $id $EmailHub }
    $o = Completa "Pos-submit HUB" 1000 @((NovaSplit "Ana" 1000))
    $sh = (Chamar POST "$api/create/submit" $o -usuario $EmailHub -perfil 3).Json.data
    $b = [ordered]@{ statusBck = "Gerente"; statusTextoBck = "Em análise" }
    $r = ComoHub $sh.id $b
    Conferir "HUB grava status na submetida" ($r.Status -eq 200 -and $r.Json.data.statusBck -eq "Gerente" -and $r.Json.data.statusTextoBck -eq "Em análise") "status $($r.Status) $($r.Texto)"
    $r = ComoHub $sh.id ([ordered]@{ statusBck = "Gerente"; statusTextoBck = ("x" * 501) })
    Conferir "Status texto do KYC acima de 500 -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "statusTextoBck") "status $($r.Status) $((Ids $r) -join ', ')"
    $e = Etapa2 $sh.id
    Conferir "etapa: KYC-BCK: Gerente" ($e.etapa -eq 1 -and $e.etapaAtual -eq "KYC-BCK: Gerente") "veio $($e.etapa) '$($e.etapaAtual)'"
    $b.statusBck = "N/A"; $null = ComoHub $sh.id $b; $e = Etapa2 $sh.id
    Conferir "BCK Finalizado -> Independência" ($e.etapa -eq 2 -and $e.etapaAtual -eq "Independência & Conflitos: Não iniciado") "veio $($e.etapa) '$($e.etapaAtual)'"
    $r = Chamar GET "$api/list/byUserAccess?etapa=2&termo=$($sh.id)&pageSize=50" -usuario $EmailHub
    Conferir "filtro etapa=2 traz a submetida" (@($r.Json.data | Where-Object { $_.id -eq $sh.id }).Count -eq 1)
    $b.statusDesc = "N/A"; $b.statusSrm = "Finalizado"; $b.statusDccs = "N/A"; $null = ComoHub $sh.id $b; $e = Etapa2 $sh.id
    Conferir "Independência ok -> Riscos" ($e.etapa -eq 3 -and $e.etapaAtual -eq "Riscos: Não iniciado") "veio $($e.etapa) '$($e.etapaAtual)'"
    $b.statusPmr = "Finalizado"; $b.statusDrms = "N/A"; $b.statusProposta = "Hub"; $r = ComoHub $sh.id $b; $e = Etapa2 $sh.id
    Conferir "Riscos ok -> Orçamento: status grava e etapa mostra o mais atrasado" ($e.etapa -eq 4 -and $r.Json.data.statusProposta -eq "Hub" -and $e.etapaAtual -eq "PAF-Engagement: Não iniciado") "veio $($e.etapa) '$($e.etapaAtual)' '$($r.Json.data.statusProposta)'"
    $b.statusProposta = "Finalizado"; $b.statusPaf = "N/A"; $b.statusEngagement = "N/A"; $r = ComoHub $sh.id $b; $e = Etapa2 $sh.id
    Conferir "Orçamento ok -> Concluída" ($e.etapa -eq 5 -and $e.etapaAtual -eq "Concluída") "veio $($e.etapa) '$($e.etapaAtual)'"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s0.id; gup = "GUP-POS"; solicitacaoBCK = "BCK-1"; reservadoTextoDESCSRM = "texto"; numeroDMRs = 77; clientesAdicionais = $atual.clientesAdicionais; pesquisasAdicionais = $atual.pesquisasAdicionais; statusProposta = "Finalizado" })
    Conferir "perfil comum não muda status do Orçamento" ($r.Status -eq 200 -and -not $r.Json.data.statusProposta) "status $($r.Status) '$($r.Json.data.statusProposta)'"
    $b.responsavelCelula = $PessoaValida; $b.responsavelCSC = $PessoaValida; $r = ComoHub $sh.id $b
    Conferir "HUB grava os Responsáveis depois do submit, com auditoria" ($r.Status -eq 200 -and $r.Json.data.responsavelCelula -eq $PessoaValida -and $r.Json.data.responsavelCSC -eq $PessoaValida -and $r.Json.data.responsavelCelulaAlteradoPor -eq $EmailHub -and $r.Json.data.responsavelCSCAlteradoPor -eq $EmailHub -and $r.Json.data.responsavelCelulaAlteradoEm) "status $($r.Status) $($r.Texto)"
    Conferir "corpo só com as abas: aba Dados fica como estava para o HUB" ($r.Json.data.tituloOportunidade -eq "$($Prefixo)Pos-submit HUB") "'$($r.Json.data.tituloOportunidade)'"
    $em = $r.Json.data.responsavelCelulaAlteradoEm; $r = ComoHub $sh.id $b
    Conferir "sem mudança, a auditoria não muda" ("$($r.Json.data.responsavelCelulaAlteradoEm)".TrimEnd("Z") -eq "$em".TrimEnd("Z")) "'$em' x '$($r.Json.data.responsavelCelulaAlteradoEm)'"
    $bx = [ordered]@{}; foreach ($k in $b.Keys) { $bx[$k] = $b[$k] }; $bx.responsavelCSC = "ninguem.inexistente@empresa.com"; $r = ComoHub $sh.id $bx
    Conferir "Responsável fora do cadastro -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "responsavelCSC") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = ComoHub $sh.id ([ordered]@{ statusBck = "Inventado" })
    Conferir "status fora das opções na submetida -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "statusBck") "status $($r.Status)"
    $o = Completa "Pos-submit DRMS" 1000 @((NovaSplit "Ana" 1000)); $o.utilizarDrmsExistente = "Sim"; $o.numeroCaseDrms = "123"
    $sd = (Chamar POST "$api/create/submit" $o -usuario $EmailHub -perfil 3).Json.data
    $e = Etapa2 $sd.id
    Conferir "DRMS existente: submetida aguarda a Validação do HUB em Riscos" ($e.etapa -eq 3 -and $e.etapaAtual -eq "Riscos: Aguardando a validação do HUB") "veio $($e.etapa) '$($e.etapaAtual)'"
    Conferir "submetida começa sem a Validação do HUB (vazio = aguardando)" (-not $sd.validacaoDrmsHub) "'$($sd.validacaoDrmsHub)'"
    $r = ComoHub $sd.id ([ordered]@{ riscoCliente = "Normal"; riscoTrabalho = "Normal"; statusPmr = "Finalizado"; statusDrms = "Finalizado" })
    Conferir "DRMS existente aguardando: Risco-DRMS Não aplicável, o Finalizado do DRMS não é cobrado -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
    $e = Etapa2 $sd.id
    Conferir "DRMS existente sem validação: Riscos finalizado não passa ao Orçamento" ($e.etapa -eq 3 -and $e.etapaAtual -match "^Riscos") "veio $($e.etapa) '$($e.etapaAtual)'"
    Conferir "faixa mostra aguardando a validação do HUB" (@($e.statusEtapas)[3].detalhe -match "validação do HUB") "'$(@($e.statusEtapas)[3].detalhe)'"
    $r = ComoHub $sd.id ([ordered]@{ validacaoDrmsHub = "Aprovado"; riscoCliente = "Normal"; riscoTrabalho = "Normal" })
    Conferir "HUB grava a Validação do HUB numa submetida (sem cobrar a aba Dados) -> 200" ($r.Status -eq 200 -and $r.Json.data.validacaoDrmsHub -eq "Aprovado") "status $($r.Status) $((Ids $r) -join ', ')"
    $e = Etapa2 $sd.id
    Conferir "Validação do HUB Aprovado: etapa passa ao Orçamento; KYC-BCK, Independência e Riscos Não aplicável" ($e.etapa -eq 4 -and (@($e.statusEtapas | Where-Object { $_.situacao -eq "Não aplicável" } | ForEach-Object { $_.codigo }) -join ",") -eq "1,2,3") "veio $($e.etapa) '$($e.etapaAtual)' NA '$(@($e.statusEtapas | Where-Object { $_.situacao -eq "Não aplicável" } | ForEach-Object { $_.codigo }) -join ",")'"
    $g = (Chamar GET "$api/get?id=$($sd.id)").Json.data
    $g | Add-Member -NotePropertyName versaoLida -NotePropertyValue $g.modifiedDate -Force
    $g.riscoCliente = "Muito maior que o normal"
    $r = Chamar POST "$api/update" $g
    Conferir "Aprovado: Executivo não altera Risco do cliente (aba Não aplicável, valor gravado fica)" ($r.Status -eq 200 -and $r.Json.data.riscoCliente -eq "Normal") "status $($r.Status) '$($r.Json.data.riscoCliente)'"
    $r = ComoHub $sd.id ([ordered]@{ validacaoDrmsHub = "Reprovado" })
    $e = Etapa2 $sd.id
    Conferir "Validação do HUB Reprovado: KYC-BCK, Independência e Riscos voltam a ser aplicáveis" ($r.Status -eq 200 -and (@($e.statusEtapas | Where-Object { $_.situacao -eq "Não aplicável" } | ForEach-Object { $_.codigo }) -join ",") -eq "" -and $e.etapa -eq 1) "status $($r.Status) NA '$(@($e.statusEtapas | Where-Object { $_.situacao -eq "Não aplicável" } | ForEach-Object { $_.codigo }) -join ",")' etapa $($e.etapa)"
    $r = ComoHub $sd.id ([ordered]@{ validacaoDrmsHub = "Vinculado" })
    Conferir "Vinculado (valor antigo) não é mais opção -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "validacaoDrmsHub") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = ComoHub $sd.id ([ordered]@{ validacaoDrmsHub = "Aprovado" })
    $o2 = Completa "Pos-submit HUB aba 1" 1000 @((NovaSplit "Ana" 1000))
    $s2 = (Chamar POST "$api/create/submit" $o2).Json.data
    $o2.id = $s2.id; $o2.tituloOportunidade = "$($Prefixo)Titulo pelo HUB"; $o2.versaoLida = $s2.modifiedDate
    $r = Chamar POST "$api/update" $o2 -usuario $EmailHub -perfil 3
    Conferir "HUB altera a aba Dados depois do submit (corpo completo)" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)Titulo pelo HUB" -and @($r.Json.data.splits).Count -eq 1) "status $($r.Status) $($r.Texto)"
    $o2.tituloOportunidade = $null; $o2.versaoLida = $r.Json.data.modifiedDate
    $r3 = Chamar POST "$api/update" $o2 -usuario $EmailHub -perfil 3
    Conferir "HUB não deixa obrigatório da aba Dados pendente na submetida -> 422" ($r3.Status -eq 422 -and (Ids $r3) -contains "tituloOportunidade") "status $($r3.Status) $((Ids $r3) -join ', ')"
    $o2.tituloOportunidade = "$($Prefixo)Titulo pelo executivo"; $o2.versaoLida = $r.Json.data.modifiedDate
    $r = Chamar POST "$api/update" $o2
    Conferir "Executivo continua sem alterar a aba Dados depois do submit" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)Titulo pelo HUB") "status $($r.Status) '$($r.Json.data.tituloOportunidade)'"
    $r = ComoHub $sd.id ([ordered]@{ statusTextoBck = "GUP-DRMS" })
    Conferir "DRMS existente: abas não aplicáveis continuam salvando" ($r.Status -eq 200 -and $r.Json.data.statusTextoBck -eq "GUP-DRMS") "status $($r.Status)"
} else { Write-Host "  PULADO casos do perfil HUB: informe -EmailHub" -ForegroundColor Yellow }

Write-Host "27. Independência"
$r = Chamar GET "$an/configuracao"
$dasAbas = @($r.Json.data.tiposDasAbas | Where-Object { $_.aba -eq "INDEPENDENCIA" })
Conferir "4 tipos de anexo da Independência, fora dos tipos do KYC" ($dasAbas.Count -eq 4 -and @($r.Json.data.tipos).Count -eq 2) "$($dasAbas.Count) e $(@($r.Json.data.tipos).Count)"
$ind = Completa "Independencia" 1000 @((NovaSplit "Ana" 1000))
$cond1 = "O serviço está relacionado a litígio ou disputa."
$r = Chamar POST "$api/create/submit" $ind
Conferir "submit não exige os campos novos -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$ind = $r.Json.data
$r = Chamar POST "$api/update" ([ordered]@{ id = $ind.id; condicoesIndependencia = $cond1; clienteConstaDesc = $true; nomeLcsp = $PessoaValida; linkSrm = "https://srm/1" })
Conferir "grava condições, DESC, LCSP e link" ($r.Status -eq 200 -and $r.Json.data.condicoesIndependencia -eq $cond1 -and $r.Json.data.clienteConstaDesc -eq $true -and $r.Json.data.nomeLcsp -eq $PessoaValida -and $r.Json.data.linkSrm -eq "https://srm/1") "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $ind.id; condicoesIndependencia = "$cond1;Nenhuma das condições acima se aplica." })
Conferir "Nenhuma junto com outra -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "condicoesIndependencia") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/update" ([ordered]@{ id = $ind.id; condicoesIndependencia = "Nenhuma das condições acima se aplica." })
Conferir "Nenhuma sozinha -> 200" ($r.Status -eq 200) "status $($r.Status)"
$r = Arquivo "$an/upload?id=$($ind.id)&categoriaId=$($dasAbas[0].id)" $pdf "desc.pdf"
Conferir "anexo da Independência -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
if ($EmailHub) {
    $ih = (Chamar POST "$api/create/submit" (Completa "Independencia HUB" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub $ih.id ([ordered]@{ condicoesIndependencia = $cond1; statusDccs = "Finalizado" })
    Conferir "Finalizado do DCCS com pendências -> 422 com a lista (DESC, SRM, Cliente consta no DESC e Dados DCCS)" ($r.Status -eq 422 -and (Ids $r) -contains "numeroDCCs" -and (Ids $r) -contains "statusDesc" -and (Ids $r) -contains "clienteConstaDesc" -and (Ids $r) -contains "analistaDCCs") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = ComoHub $ih.id ([ordered]@{ condicoesIndependencia = $cond1; statusDccs = "Hub" })
    Conferir "sem os obrigatórios, outro status salva -> 200" ($r.Status -eq 200) "status $($r.Status)"
    $fim = [ordered]@{ condicoesIndependencia = $cond1; statusDesc = "Finalizado"; statusSrm = "N/A"; clienteConstaDesc = $false; numeroDCCs = 55; dataInicioDCCs = "2026-11-01"; dataFimDCCs = "2026-11-20"; analistaDCCs = $PessoaValida; descricaoOportunidadePt = "Serviço de consultoria"; descricaoOportunidadeIngles = "Consulting service"; statusDccs = "Finalizado" }
    $r = ComoHub $ih.id $fim
    Conferir "com os obrigatórios da aba (27/11: com as descrições, o Número é obrigatório): Finalizado -> 200" ($r.Status -eq 200 -and $r.Json.data.statusDccs -eq "Finalizado") "status $($r.Status) $($r.Texto)"
    $fim.statusDesc = $null; $r = ComoHub $ih.id $fim
    Conferir "aba já Finalizada não volta a cobrar ao salvar" ($r.Status -eq 200) "status $($r.Status)"
    $cr = (Chamar POST "$api/create/submit" ([ordered]@{ tipoRequisicao = "Client retention"; tipoDocumento = "CNPJ (Matriz)"; documento = "11222333000181"; cliente = "Cliente CR"; utilizarDrmsExistente = "Não"; tituloOportunidade = "$($Prefixo)CR finalizar" }) -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub $cr.id ([ordered]@{ statusDccs = "Finalizado"; statusEngagement = "Finalizado" })
    Conferir "aba não aplicável (Client retention) não cobra o Finalizado" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
}

Write-Host "28. Riscos"
$r = Chamar GET "$an/configuracao"
$tiposRisco = @($r.Json.data.tiposDasAbas | Where-Object { $_.aba -eq "RISCO" })
Conferir "6 tipos de anexo de Riscos (com a Calculadora de risco do script 54)" ($tiposRisco.Count -eq 6) "$($tiposRisco.Count)"
$rs = (Chamar POST "$api/create/submit" (Completa "Riscos" 1000 @((NovaSplit "Ana" 1000)))).Json.data
Conferir "submit não exige os campos de Riscos" ($rs.statusSolicitacao -eq 2)
$r = Chamar POST "$api/update" ([ordered]@{ id = $rs.id; riscoCliente = "Maior que o normal"; riscoTrabalho = "Normal"; riscofinal = "Normal"; analistaDrms = $PessoaValida })
Conferir "Risco Final = o maior, valor enviado ignorado; Analista DRMS (fora da tela desde 12/11) não muda na submetida" ($r.Status -eq 200 -and $r.Json.data.riscofinal -eq "Maior que o normal" -and -not $r.Json.data.analistaDrms) "status $($r.Status) '$($r.Json.data.riscofinal)'"
$r = Chamar POST "$api/update" ([ordered]@{ id = $rs.id; riscoCliente = "Normal"; riscoTrabalho = "Muito maior que o normal" })
Conferir "Risco Final recalcula" ($r.Json.data.riscofinal -eq "Muito maior que o normal") "'$($r.Json.data.riscofinal)'"
$r = Chamar POST "$api/update" ([ordered]@{ id = $rs.id; riscoCliente = $null; riscoTrabalho = $null })
Conferir "limpar os dois riscos limpa o Risco Final" ($r.Status -eq 200 -and -not $r.Json.data.riscofinal) "'$($r.Json.data.riscofinal)'"
$r = Arquivo "$an/upload?id=$($rs.id)&categoriaId=$($tiposRisco[1].id)" $pdf "proposta.pdf"
Conferir "anexo de Riscos -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
if ($EmailHub) {
    $rh = (Chamar POST "$api/create/submit" (Completa "Riscos HUB" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $corpoR = [ordered]@{ riscoCliente = "Maior que o normal"; riscoTrabalho = "Normal"; statusPmr = "Finalizado"; statusDrms = "Finalizado" }
    $r = ComoHub $rh.id $corpoR
    Conferir "risco acima do Normal sem PMR: DRMS Finalizado -> 422 (anexo PMR)" ($r.Status -eq 422 -and (Ids $r) -contains "anexos" -and $r.Json.message -match "PMR") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Arquivo "$an/upload?id=$($rh.id)&categoriaId=$($tiposRisco[0].id)" $pdf "pmr.pdf" $EmailHub
    Conferir "anexa o PMR" ($r.Status -eq 200) "status $($r.Status)"
    $r = ComoHub $rh.id $corpoR
    Conferir "com PMR: DRMS Finalizado -> 200" ($r.Status -eq 200 -and $r.Json.data.statusDrms -eq "Finalizado") "status $($r.Status) $($r.Texto)"
    $rn = (Chamar POST "$api/create/submit" (Completa "Riscos Normal" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub $rn.id ([ordered]@{ riscoCliente = "Normal"; riscoTrabalho = "Normal"; statusPmr = "Finalizado"; statusDrms = "Finalizado" })
    Conferir "risco Normal não exige PMR" ($r.Status -eq 200) "status $($r.Status)"
}

Write-Host "29. Orçamento"
$r = Chamar GET "$an/configuracao"
$tiposOrc = @($r.Json.data.tiposDasAbas | Where-Object { $_.aba -eq "ORCAMENTO" })
Conferir "2 tipos de anexo do Orçamento" ($tiposOrc.Count -eq 2) "$($tiposOrc.Count)"
$reemb = "Pagará despesas através de faturamento de despesas"
$oc = (Chamar POST "$api/create/submit" (Completa "Orcamento" 1000 @((NovaSplit "Ana" 1000)))).Json.data
Conferir "submit não exige os campos do Orçamento" ($oc.statusSolicitacao -eq 2)
$r = Chamar POST "$api/update" ([ordered]@{ id = $oc.id; numEnvioPAF = 12; reembolsoDespesas = $reemb; reservadoTextoOrcamento = "obs"; numeroEngagementCriado = "ENG-COMUM" })
Conferir "grava envio da PAF, reembolso e texto" ($r.Status -eq 200 -and $r.Json.data.numEnvioPAF -eq 12 -and $r.Json.data.reembolsoDespesas -eq $reemb -and $r.Json.data.reservadoTextoOrcamento -eq "obs") "status $($r.Status) $($r.Texto)"
Conferir "perfil comum não grava o Número do engagement" (-not $r.Json.data.numeroEngagementCriado) "'$($r.Json.data.numeroEngagementCriado)'"
$r = Arquivo "$an/upload?id=$($oc.id)&categoriaId=$($tiposOrc[0].id)" $pdf "proposta-final.pdf"
Conferir "anexo do Orçamento -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
if ($EmailHub) {
    $oh = (Chamar POST "$api/create/submit" (Completa "Orcamento HUB" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub $oh.id ([ordered]@{ numeroEngagementCriado = "ENG-1" })
    Conferir "HUB grava o Número do engagement" ($r.Status -eq 200 -and $r.Json.data.numeroEngagementCriado -eq "ENG-1") "status $($r.Status) $($r.Texto)"
}

Write-Host "30. Tipo de solicitação, etapas aplicáveis e oportunidade já criada"
function Etapas($id) { @((Chamar GET "$api/list/byUserAccess?termo=$id&pageSize=10").Json.data | Where-Object { $_.id -eq $id })[0] }
function NA($item) { @($item.statusEtapas | Where-Object { $_.situacao -eq "Não aplicável" } | ForEach-Object { $_.codigo }) -join "," }
$o = (Chamar POST "$api/create/submit" (Completa "Local" 1000 @((NovaSplit "Ana" 1000)))).Json.data
Conferir "regressão: fluxo completo tem todas as etapas aplicáveis e etapa atual KYC-BCK" ((NA (Etapas $o.id)) -eq "" -and (Etapas $o.id).etapa -eq 1) "$(NA (Etapas $o.id))"
Conferir "criação grava Status da criação Inicial" ($o.statusCriacaoOportunidade -eq "Inicial") "'$($o.statusCriacaoOportunidade)'"
$c = Completa "Local DRMS" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-1"
$o = (Chamar POST "$api/create/submit" $c).Json.data
Conferir "DRMS Sim deixa KYC e Independência não aplicáveis; Riscos aplicável e etapa atual Riscos" ((NA (Etapas $o.id)) -eq "1,2" -and (Etapas $o.id).etapa -eq 3) "$(NA (Etapas $o.id)) etapa $((Etapas $o.id).etapa)"
$c = Completa "Reavaliacao" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = "Reavaliação do DRMS"
$r = Chamar POST "$api/create/submit" $c
Conferir "Reavaliação sem Abertura de novo engagement -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "aberturaNovoEngagement") "status $($r.Status) $((Ids $r) -join ', ')"
$c.aberturaNovoEngagement = "Sim"; $c.numeroEngagementOrigem = "ORIG-IGNORADO"
$o = (Chamar POST "$api/create/submit" $c).Json.data
Conferir "Reavaliação + Sim: todas as abas aplicáveis; número de origem apagado" ((NA (Etapas $o.id)) -eq "" -and -not $o.numeroEngagementOrigem -and $o.aberturaNovoEngagement -eq "Sim") "$(NA (Etapas $o.id)) '$($o.numeroEngagementOrigem)'"
$c = [ordered]@{ tipoRequisicao = "Reavaliação do DRMS"; aberturaNovoEngagement = "Não"; tipoDocumento = "CNPJ (Matriz)"; documento = "11222333000181"; cliente = "Cliente Reav"; utilizarDrmsExistente = "Não"; oportunidadeJaCriada = "Não"; tituloOportunidade = "$($Prefixo)Reavaliacao sem novo" }
$r = Chamar POST "$api/create/submit" $c
Conferir "Reavaliação + Não sem número de origem -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "numeroEngagementOrigem") "status $($r.Status) $((Ids $r) -join ', ')"
$c.numeroEngagementOrigem = "ENG-ORIGEM-1"
$r = Chamar POST "$api/create/submit" $c
Conferir "Reavaliação + Não submete só com Dados Gerais" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
Conferir "Reavaliação + Não: só Dados e Riscos; status da criação Não aplicável; sem a pergunta já criada" ((NA (Etapas $r.Json.data.id)) -eq "1,2,4" -and $r.Json.data.statusCriacaoOportunidade -eq "Não aplicável" -and -not $r.Json.data.oportunidadeJaCriada -and $r.Json.data.numeroEngagementOrigem -eq "ENG-ORIGEM-1") "$(NA (Etapas $r.Json.data.id)) '$($r.Json.data.statusCriacaoOportunidade)' '$($r.Json.data.oportunidadeJaCriada)'"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tipoRequisicao = "Oportunidade Local"; aberturaNovoEngagement = "Não"; numeroEngagementOrigem = "X"; tituloOportunidade = "$($Prefixo)Abertura fora da Reavaliacao" })
Conferir "Abertura e número de origem só na Reavaliação (outro tipo apaga)" ($r.Status -eq 201 -and -not $r.Json.data.aberturaNovoEngagement -and -not $r.Json.data.numeroEngagementOrigem) "status $($r.Status) '$($r.Json.data.aberturaNovoEngagement)'"
$c = [ordered]@{ tipoRequisicao = "Client retention"; tipoDocumento = "CNPJ (Matriz)"; documento = "11222333000181"; cliente = "Cliente CR"; utilizarDrmsExistente = "Não"; tituloOportunidade = "$($Prefixo)Client retention" }
$r = Chamar POST "$api/create/submit" $c
Conferir "Client retention submete só com Dados Gerais" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
Conferir "Client retention: Independência e Orçamento não aplicáveis, status Não aplicável" ((NA (Etapas $r.Json.data.id)) -eq "2,4" -and $r.Json.data.statusCriacaoOportunidade -eq "Não aplicável") "$(NA (Etapas $r.Json.data.id)) '$($r.Json.data.statusCriacaoOportunidade)'"
$c.cliente = $null
$r = Chamar POST "$api/create/submit" $c
Conferir "Client retention sem cliente -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "cliente") "status $($r.Status)"
$c = [ordered]@{ tipoRequisicao = "Oportunidade Local"; oportunidadeJaCriada = "Sim"; utilizarDrmsExistente = "Não"; tituloOportunidade = "$($Prefixo)Ja criada" }
$r = Chamar POST "$api/create/submit" $c
Conferir "já criada sem número -> 422 id numeroOportunidade" ($r.Status -eq 422 -and (Ids $r) -contains "numeroOportunidade") "status $($r.Status) $((Ids $r) -join ', ')"
$numero = "ZZ-$([guid]::NewGuid().ToString('N').Substring(0, 12))"
$c.numeroOportunidade = $numero
$r = Chamar POST "$api/create/submit" $c
Conferir "já criada com número submete sem o restante; número grava no ID Oportunidade e Finalizado" ($r.Status -eq 200 -and $r.Json.data.jupiterOpportunityId -eq $numero -and $r.Json.data.statusCriacaoOportunidade -eq "Finalizado") "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Numero repetido"; oportunidadeJaCriada = "Sim"; numeroOportunidade = $numero })
Conferir "número repetido -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "numeroOportunidade") "status $($r.Status)"
$c = Completa "Sem pergunta" 1000 @((NovaSplit "Ana" 1000)); $c.oportunidadeJaCriada = $null
$r = Chamar POST "$api/create/submit" $c
$c2 = Completa "Tipo antigo parecido" 1000 @((NovaSplit "Ana" 1000)); $c2.tipoRequisicao = "Client Retention"
$r2 = Chamar POST "$api/create/draft" $c2
Conferir "valor antigo 'Client Retention' segue o fluxo completo" ($r2.Status -eq 201 -and (NA (Etapas $r2.Json.data.id)) -eq "" -and $r2.Json.data.statusCriacaoOportunidade -eq "Inicial") "$(NA (Etapas $r2.Json.data.id)) '$($r2.Json.data.statusCriacaoOportunidade)'"
Conferir "pergunta obrigatória -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "oportunidadeJaCriada") "status $($r.Status)"
$c = Completa "Filho" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = "Engagement filho"
if ($EmailHub) {
    $r = Chamar POST "$api/create/submit" $c -usuario $EmailHub -perfil 3
    Conferir "Central: Engagement filho sem número -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "numeroEngagementPai") "status $($r.Status)"
}
$r = Chamar POST "$api/create/submit" $c
Conferir "Executivo: Engagement filho sem número não cobra o número (campo oculto ao Executivo desde 25/11; passo 69)" (-not ((Ids $r) -contains "numeroEngagementPai")) "status $($r.Status) $((Ids $r) -join ', ')"
$c = Completa "Aditivo" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = "Aditivo"; $c.numeroEngagementPai = "E-1"; $c.numeroEngagementAditivo = "E-2"; $c.oportunidadePredecessora = "OPP-PAI"
$r = Chamar POST "$api/create/submit" $c
Conferir "Aditivo grava o número e limpa o do outro tipo" ($r.Status -eq 200 -and $r.Json.data.numeroEngagementAditivo -eq "E-2" -and -not $r.Json.data.numeroEngagementPai) "status $($r.Status) $($r.Texto)"

Write-Host "31. Listagem: Tipo de solicitação e Status da criação"
$r = Chamar GET "$api/list/byUserAccess?tipo=Client%20retention&pageSize=50"
Conferir "filtro por tipo" ($r.Status -eq 200 -and @($r.Json.data).Count -ge 1 -and @($r.Json.data | Where-Object { $_.tipoRequisicao -ne "Client retention" }).Count -eq 0) "status $($r.Status)"
$r = Chamar GET "$api/list/byUserAccess?statusCriacao=Finalizado&pageSize=50"
Conferir "filtro por status da criação" ($r.Status -eq 200 -and @($r.Json.data).Count -ge 1 -and @($r.Json.data | Where-Object { $_.statusCriacaoOportunidade -ne "Finalizado" }).Count -eq 0) "status $($r.Status)"

Write-Host "32. Comentários"
$cm = "$api/comentarios"
$oc = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Comentarios" })).Json.data
$r = Chamar GET "$cm/list?id=$($oc.id)"
Conferir "lista vazia" ($r.Status -eq 200 -and @($r.Json.data).Count -eq 0) "status $($r.Status)"
$r = Chamar POST "$cm/add?id=$($oc.id)" ([ordered]@{ comentario = "Primeiro`nsegunda linha <b>x</b>" })
Conferir "inclui comentário" ($r.Status -eq 200 -and $r.Json.data.criadoPorEmail -eq $Email) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$cm/add?id=$($oc.id)" ([ordered]@{ comentario = "Segundo" })
$r = Chamar GET "$cm/list?id=$($oc.id)"
Conferir "mais novo primeiro e texto preservado" (@($r.Json.data).Count -eq 2 -and $r.Json.data[0].comentario -eq "Segundo" -and $r.Json.data[1].comentario -match "<b>x</b>") "$($r.Texto)"
$r = Chamar POST "$cm/add?id=$($oc.id)" ([ordered]@{ comentario = "   " })
Conferir "texto vazio -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Chamar POST "$cm/add?id=$($oc.id)" ([ordered]@{ comentario = ("x" * 4001) })
Conferir "4001 caracteres -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Chamar GET "$cm/list?id=$($oc.id)" -usuario $OutroEmail
Conferir "sem acesso: listar -> 404" ($r.Status -eq 404) "status $($r.Status)"
$r = Chamar POST "$cm/add?id=$($oc.id)" ([ordered]@{ comentario = "Intruso" }) -usuario $OutroEmail
Conferir "sem acesso: incluir -> 404" ($r.Status -eq 404) "status $($r.Status)"
$sub = (Chamar POST "$api/create/submit" (Completa "Comentario submetida" 1000 @((NovaSplit "Ana" 1000)))).Json.data
$r = Chamar POST "$cm/add?id=$($sub.id)" ([ordered]@{ comentario = "Depois do submit" })
Conferir "comenta depois do submit" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"

Write-Host "33. Team Member"
$o = Completa "Team member" 1000 @((NovaSplit "Ana" 1000))
$o.teamMembers = @([ordered]@{ usuarioEmail = $PessoaValida; usuarioNome = "Pessoa"; papelOportunidade = "Pursuit Primary"; participacaoPercentual = 50; acessoOportunidade = "Read/Write"; teamAdmin = $true })
$r = Chamar POST "$api/create/draft" $o
Conferir "grava membro no rascunho" ($r.Status -eq 201 -and @($r.Json.data.teamMembers).Count -eq 1 -and $r.Json.data.teamMembers[0].teamAdmin -eq $true) "status $($r.Status) $($r.Texto)"
$tm = $r.Json.data.id
$o2 = [ordered]@{ id = $tm; tituloOportunidade = "$($Prefixo)Team member sem lista" }
$r = Chamar POST "$api/update" $o2
Conferir "sem a lista no corpo mantém os membros" ($r.Status -eq 200 -and @($r.Json.data.teamMembers).Count -eq 1) "$($r.Texto)"
$o.id = $tm; $o.teamMembers = @([ordered]@{ usuarioEmail = "naoexiste@empresa.com"; papelOportunidade = "None" })
$r = Chamar POST "$api/update" $o
Conferir "e-mail fora do cadastro -> 400 id teamMembers" ($r.Status -eq 400 -and (Ids $r) -contains "teamMembers") "status $($r.Status) $($r.Texto)"
$o.teamMembers = @([ordered]@{ usuarioEmail = $PessoaValida; participacaoPercentual = 101 })
$r = Chamar POST "$api/update" $o
Conferir "percentual acima de 100 -> 400" ($r.Status -eq 400) "status $($r.Status)"
$o.teamMembers = @([ordered]@{ usuarioEmail = $PessoaValida; papelOportunidade = "None" }, [ordered]@{ usuarioEmail = $PessoaValida; papelOportunidade = "Referred by" })
$r = Chamar POST "$api/create/submit" $o
Conferir "mesmo usuário duas vezes é recusado" ($r.Status -in 400, 422 -and (Ids $r) -contains "teamMembers") "status $($r.Status) $($r.Texto)"
$o.teamMembers = @([ordered]@{ usuarioEmail = $PessoaValida; papelOportunidade = "None" }); $o.tagAssignments = "GIP; Outra"
$r = Chamar POST "$api/create/submit" $o
Conferir "tag GIP sem Referred by -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "teamMembers") "status $($r.Status) $($r.Texto)"
$o.teamMembers = @([ordered]@{ usuarioEmail = $PessoaValida; papelOportunidade = "Referred by" })
$r = Chamar POST "$api/create/submit" $o
Conferir "tag GIP com Referred by -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $tm; teamMembers = @() })
Conferir "depois do submit o Executivo não muda a lista" ($r.Status -eq 200 -and @($r.Json.data.teamMembers).Count -eq 1) "status $($r.Status) $($r.Texto)"
if ($EmailHub) {
    $th = Completa "Team member HUB" 1000 @((NovaSplit "Ana" 1000))
    $th.teamMembers = @([ordered]@{ usuarioEmail = $PessoaValida; papelOportunidade = "None" })
    $sh = (Chamar POST "$api/create/submit" $th -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub $sh.id ([ordered]@{ teamMembers = @([ordered]@{ usuarioEmail = $PessoaValida; papelOportunidade = "Pursuit Coach"; papelSalesCredit = "Originator; Lead" }) })
    Conferir "HUB troca o membro depois do submit" ($r.Status -eq 200 -and $r.Json.data.teamMembers[0].papelOportunidade -eq "Pursuit Coach" -and $r.Json.data.teamMembers[0].papelSalesCredit -eq "Originator; Lead") "status $($r.Status) $($r.Texto)"
    $r = ComoHub $sh.id ([ordered]@{ teamMembers = @() })
    Conferir "HUB remove membros depois do submit" ($r.Status -eq 200 -and @($r.Json.data.teamMembers).Count -eq 0) "status $($r.Status) $($r.Texto)"
}

Write-Host "34. Validação do DRMS"
if ($EmailHub) {
    $c = Completa "Validacao DRMS" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-9"
    $vd = (Chamar POST "$api/create/submit" $c -usuario $EmailHub -perfil 3).Json.data
    Conferir "DRMS Sim começa sem a Validação do HUB" (-not $vd.validacaoDrmsHub) "'$($vd.validacaoDrmsHub)'"
    $r = ComoHub $vd.id ([ordered]@{ validacaoDrmsHub = "Reprovado" })
    Conferir "HUB reprova o DRMS" ($r.Status -eq 200 -and $r.Json.data.validacaoDrmsHub -eq "Reprovado") "status $($r.Status) $($r.Texto)"
    $it = @((Chamar GET "$api/list/byUserAccess?termo=$($vd.id)&pageSize=10" -usuario $EmailHub).Json.data | Where-Object { $_.id -eq $vd.id })[0]
    Conferir "reprovado reabre KYC, Independência e Riscos (etapa atual KYC)" ((NA $it) -eq "" -and $it.etapa -eq 1) "$(NA $it) etapa $($it.etapa)"
    $r = ComoHub $vd.id ([ordered]@{ validacaoDrmsHub = "Aprovado" })
    $it = @((Chamar GET "$api/list/byUserAccess?termo=$($vd.id)&pageSize=10" -usuario $EmailHub).Json.data | Where-Object { $_.id -eq $vd.id })[0]
    Conferir "aprovado deixa KYC, Independência e Riscos não aplicáveis" ($r.Status -eq 200 -and (NA $it) -eq "1,2,3") "status $($r.Status) $(NA $it)"
    $r = ComoHub $vd.id ([ordered]@{ validacaoDrmsHub = "Pendente" })
    Conferir "valor antigo Pendente não é mais opção -> 400" ($r.Status -eq 400) "status $($r.Status)"
    $r = ComoHub $vd.id ([ordered]@{ validacaoDrmsHub = "Outro" })
    Conferir "valor fora das opções -> 400" ($r.Status -eq 400) "status $($r.Status)"
}
$c = Completa "Validacao comum" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-9"; $c.validacaoDrmsHub = "Reprovado"
$r = Chamar POST "$api/create/draft" $c
Conferir "perfil comum não define a validação (fica vazia)" ($r.Status -eq 201 -and -not $r.Json.data.validacaoDrmsHub) "status $($r.Status) '$($r.Json.data.validacaoDrmsHub)'"

Write-Host "35. Status da solicitação"
$sa = (Chamar POST "$api/create/submit" (Completa "Atendimento" 1000 @((NovaSplit "Ana" 1000)))).Json.data
Conferir "submeter grava Aguardando atendimento" ($sa.statusAtendimento -eq "Aguardando atendimento") "'$($sa.statusAtendimento)'"
$r = Chamar POST "$api/update" ([ordered]@{ id = $sa.id; statusAtendimento = "Cancelada" })
Conferir "perfil comum não altera o status da solicitação" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq "Aguardando atendimento") "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
if ($EmailHub) {
    $sh = (Chamar POST "$api/create/submit" (Completa "Atendimento HUB" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub $sh.id ([ordered]@{ statusAtendimento = "Suspensa" })
    Conferir "HUB altera o status da solicitação depois do submit" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq "Suspensa") "status $($r.Status) $($r.Texto)"
    $r = Chamar GET "$api/list/byUserAccess?atendimento=Suspensa&pageSize=50" -usuario $EmailHub
    Conferir "filtro por status da solicitação" ($r.Status -eq 200 -and @($r.Json.data).Count -ge 1 -and @($r.Json.data | Where-Object { $_.statusAtendimento -ne "Suspensa" }).Count -eq 0) "status $($r.Status)"
    $r = ComoHub $sh.id ([ordered]@{ statusAtendimento = "Outro" })
    Conferir "status fora das opções -> 400" ($r.Status -eq 400) "status $($r.Status)"
}

Write-Host "36. Analista responsável"
if ($EmailHub) {
    $an = (Chamar POST "$api/create/submit" (Completa "Analista" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub $an.id ([ordered]@{ analistaAtendimentoNome = "Analista"; analistaAtendimentoEmail = $EmailHub; statusAtendimento = "Aguardando atendimento" })
    Conferir "HUB define o analista e o status passa a Em atendimento" ($r.Status -eq 200 -and $r.Json.data.analistaAtendimentoEmail -eq $EmailHub -and $r.Json.data.statusAtendimento -eq "Em atendimento") "status $($r.Status) $($r.Texto)"
    $r = Chamar GET "$api/list/byUserAccess?analista=eu&pageSize=50" -usuario $EmailHub
    Conferir "filtro Atribuídas a mim" ($r.Status -eq 200 -and @($r.Json.data | Where-Object { $_.id -eq $an.id }).Count -eq 1 -and @($r.Json.data | Where-Object { $_.analistaAtendimentoEmail -ne $EmailHub }).Count -eq 0) "status $($r.Status)"
    $r = Chamar GET "$api/list/byUserAccess?analista=-&pageSize=50" -usuario $EmailHub
    Conferir "filtro Sem responsável" ($r.Status -eq 200 -and @($r.Json.data | Where-Object { $_.analistaAtendimentoEmail }).Count -eq 0) "status $($r.Status)"
    $r = Chamar GET "$api/list/byUserAccess/analistas" -usuario $EmailHub
    Conferir "lista de analistas" ($r.Status -eq 200 -and @($r.Json.data | Where-Object { $_.email -eq $EmailHub }).Count -eq 1) "status $($r.Status) $($r.Texto)"
}
$r = Chamar POST "$api/update" ([ordered]@{ id = $sa.id; analistaAtendimentoNome = "X"; analistaAtendimentoEmail = $Email })
Conferir "perfil comum não define o analista" ($r.Status -eq 200 -and -not $r.Json.data.analistaAtendimentoEmail) "status $($r.Status) '$($r.Json.data.analistaAtendimentoEmail)'"

Write-Host "37. Exportação"
$r = Chamar GET "$api/list/byUserAccess/exportar?tipo=Client%20retention"
$total = (Chamar GET "$api/list/byUserAccess?tipo=Client%20retention&pageSize=1").Json.totalCount
Conferir "exporta todo o resultado do filtro, sem paginação" ($r.Status -eq 200 -and @($r.Json.data).Count -eq $total -and $total -ge 1) "exportadas $(@($r.Json.data).Count), total $total"
$r = Chamar GET "$api/list/byUserAccess/exportar" -usuario $OutroEmail
Conferir "exportação respeita a regra de acesso" ($r.Status -eq 200 -and @($r.Json.data).Count -eq 0) "status $($r.Status) $(@($r.Json.data).Count)"

Write-Host "38. Independência & Conflitos: condições com várias opções"
$ic = (Chamar POST "$api/create/submit" (Completa "Condicoes" 1000 @((NovaSplit "Ana" 1000)))).Json.data
$cond = "O serviço proposto é de auditoria ou asseguração.; O serviço está relacionado a litígio ou disputa."
$r = Chamar POST "$api/update" ([ordered]@{ id = $ic.id; condicoesIndependencia = $cond })
Conferir "grava duas condições separadas por '; '" ($r.Status -eq 200 -and $r.Json.data.condicoesIndependencia -eq $cond) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $ic.id; condicoesIndependencia = "O serviço proposto é de auditoria ou asseguração.; Nenhuma das condições acima se aplica." })
Conferir "Nenhuma junto com outra -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Chamar GET "$api/list/byUserAccess?termo=$($ic.id)&pageSize=10"
Conferir "listagem com o nome Independência & Conflitos" (@($r.Json.data)[0].statusEtapas[2].etapa -eq "Independência & Conflitos") "$(@($r.Json.data)[0].statusEtapas[2].etapa)"

Write-Host "40. KYC-BCK 11/11: GUP do cadastro, CPF, Pesquisa QSA e Dados da solicitação BCK"
$kq = Completa "KYC 11-11" 1000 @((NovaSplit "Ana" 1000))
$kq.gup = "DIGITADO"; $kq.solicitacaoBCK = "BCK-EXEC"
$kq.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa CPF"; funcao = "Sócia"; cpf = "529.982.247-25" })
$kq.pesquisasQsa = @([ordered]@{ nomeCompleto = "QSA Executivo"; funcao = "Sócio"; cpf = "52998224725" })
$r = Chamar POST "$api/create/draft" $kq
$kd = $r.Json.data
Conferir "rascunho com CPF nas pesquisas -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
Conferir "Executivo vê o CPF mascarado" ($kd.pesquisasAdicionais[0].cpf -eq "***.***.*47-25") "'$($kd.pesquisasAdicionais[0].cpf)'"
Conferir "GUP digitado ignorado; Dados da solicitação BCK do Executivo ignorados; QSA do Executivo ignorada" ($kd.gup -ne "DIGITADO" -and -not $kd.solicitacaoBCK -and @($kd.pesquisasQsa).Count -eq 0) "'$($kd.gup)' '$($kd.solicitacaoBCK)' $(@($kd.pesquisasQsa).Count)"
if ($SqlBanco) {
    $gupCad = @(& sqlcmd -S $SqlServidor -E -d $SqlBanco -h -1 -W -Q "SET NOCOUNT ON; IF OBJECT_ID('Client.Client') IS NOT NULL SELECT ISNULL(ControllerDescription, '') FROM Client.Client WHERE TaxID IN ('11222333000181', '11.222.333/0001-81')")
    if ($gupCad.Count -eq 1) { Conferir "GUP = Descrição do Controlador do cadastro do cliente" ("$($kd.gup)" -eq "$($gupCad[0])".Trim() -and $kd.clienteId) "'$($kd.gup)' x '$($gupCad[0])'" }
    else { Write-Host "  PULADO GUP do cadastro: documento de teste com $($gupCad.Count) cadastros" -ForegroundColor Yellow }
}
$kq.id = $kd.id; $kq.pesquisasAdicionais = $kd.pesquisasAdicionais
$r = Chamar POST "$api/update" $kq
Conferir "Executivo salva com o CPF mascarado sem perder o CPF" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)KYC 11-11 CPF"; pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Outra"; funcao = "F"; cpf = "111.111.111-11" }) })
Conferir "CPF inválido no rascunho -> 201 (desde 25/11, como o documento dos Dados Gerais; o submit recusa: passo 68)" ($r.Status -eq 201) "status $($r.Status) $((Ids $r) -join ', ')"
$kq.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa CPF Corrigida"; funcao = "Sócia"; cpf = "***.***.*47-25" })
$r = Chamar POST "$api/update" $kq
Conferir "Executivo corrige o nome de uma linha com CPF mascarado sem perder o CPF" ($r.Status -eq 200 -and $r.Json.data.pesquisasAdicionais[0].nomeCompleto -eq "Pessoa CPF Corrigida") "status $($r.Status) $($r.Texto)"
if ($EmailHub) {
    $h = (Chamar GET "$api/get?id=$($kd.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "HUB vê o CPF completo (o mascarado não sobrescreveu)" ($h.pesquisasAdicionais[0].cpf -eq "52998224725") "'$($h.pesquisasAdicionais[0].cpf)'"
    $kh = Completa "KYC 11-11 HUB" 1000 @((NovaSplit "Ana" 1000))
    $kh.solicitacaoBCK = "BCK-HUB"; $kh.analistaResponsavel = "Edson Terayama <eterayama@deloitte.com>"
    $kh.pesquisasQsa = @([ordered]@{ nomeCompleto = "Sócio QSA"; funcao = "Administrador"; cpf = "529.982.247-25" })
    $r = Chamar POST "$api/create/draft" $kh -usuario $EmailHub -perfil 3
    $hd = $r.Json.data
    Conferir "HUB grava a Pesquisa QSA e os Dados da solicitação BCK" ($r.Status -eq 201 -and @($hd.pesquisasQsa).Count -eq 1 -and $hd.pesquisasQsa[0].cpf -eq "52998224725" -and $hd.solicitacaoBCK -eq "BCK-HUB" -and $hd.analistaResponsavel -like "Edson Terayama*") "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $hd.id; tituloOportunidade = "$($Prefixo)KYC 11-11 HUB"; pesquisasQsa = @([ordered]@{ nomeCompleto = "Sem CPF"; funcao = "X" }) }) -usuario $EmailHub -perfil 3
    Conferir "Pesquisa QSA sem CPF -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "pesquisasQsa[0].cpf") "status $($r.Status) $((Ids $r) -join ', ')"
    $sub = Completa "KYC 11-11 QSA submetida" 1000 @((NovaSplit "Ana" 1000))
    $sq = (Chamar POST "$api/create/submit" $sub).Json.data
    $r = ComoHub $sq.id ([ordered]@{ pesquisasQsa = @([ordered]@{ nomeCompleto = "QSA Pos"; funcao = "Sócio"; cpf = "52998224725" }) })
    Conferir "HUB inclui QSA na submetida" ($r.Status -eq 200 -and @($r.Json.data.pesquisasQsa).Count -eq 1) "status $($r.Status) $($r.Texto)"
    $e = (Chamar GET "$api/get?id=$($sq.id)").Json.data
    Conferir "Executivo vê a QSA com CPF mascarado" (@($e.pesquisasQsa).Count -eq 1 -and $e.pesquisasQsa[0].cpf -eq "***.***.*47-25") "'$($e.pesquisasQsa[0].cpf)'"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $sq.id; pesquisasQsa = @() })
    Conferir "Executivo não apaga a QSA" ($r.Status -eq 200 -and @($r.Json.data.pesquisasQsa).Count -eq 1) "status $($r.Status) $(@($r.Json.data.pesquisasQsa).Count)"
    $r = ComoHub $sq.id ([ordered]@{ pesquisasQsa = $e.pesquisasQsa })
    $h = (Chamar GET "$api/get?id=$($sq.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "QSA reenviada mascarada mantém o CPF" ($r.Status -eq 200 -and $h.pesquisasQsa[0].cpf -eq "52998224725") "status $($r.Status) '$($h.pesquisasQsa[0].cpf)'"
}

if ($EmailHub) {
    Write-Host "41. Anexos do KYC-BCK marcados como não aplicáveis"
    $na = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Anexo NA" })).Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $na.id; tituloOportunidade = "$($Prefixo)Anexo NA"; anexosNaoAplicaveis = @($tipos[1].id) })
    Conferir "Executivo não marca anexo como não aplicável" ($r.Status -eq 200 -and @($r.Json.data.anexosNaoAplicaveis).Count -eq 0) "status $($r.Status)"
    $r = ComoHub $na.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Anexo NA"; anexosNaoAplicaveis = @($tipos[1].id, 999999) })
    Conferir "HUB marca QSA como não aplicável (tipo inexistente ignorado)" ($r.Status -eq 200 -and "$(@($r.Json.data.anexosNaoAplicaveis) -join ',')" -eq "$($tipos[1].id)") "status $($r.Status) $(@($r.Json.data.anexosNaoAplicaveis) -join ',')"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $na.id; tituloOportunidade = "$($Prefixo)Anexo NA" })
    Conferir "salvar do Executivo mantém a marcação" ($r.Status -eq 200 -and @($r.Json.data.anexosNaoAplicaveis).Count -eq 1) "status $($r.Status)"
    $r = ComoHub $na.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Anexo NA"; anexosNaoAplicaveis = @() })
    Conferir "HUB desfaz a marcação" ($r.Status -eq 200 -and @($r.Json.data.anexosNaoAplicaveis).Count -eq 0) "status $($r.Status)"
}

if ($EmailHub -and $SqlBanco) {
    Write-Host "42. Validação 11/11: GUP, cliente pela tela, vínculo Reprovado, aba Dados do HUB, CPF e Status da criação"
    function Sql([string]$q) { @(& sqlcmd -S $SqlServidor -E -d $SqlBanco -h -1 -W -I -Q "SET NOCOUNT ON; $q") }
    function CnpjValido([string]$base) {
        $dv = { param($d, $p) $s = 0; for ($i = 0; $i -lt $p.Count; $i++) { $s += ([int][string]$d[$i]) * $p[$i] }; $r = $s % 11; if ($r -lt 2) { 0 } else { 11 - $r } }
        $d1 = & $dv $base @(5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2); $d2 = & $dv "$base$d1" @(6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2); "$base$d1$d2"
    }
    $docDescartado = CnpjValido "424242420001"; $docSemGup = CnpjValido "434343430001"
    # Clientes de teste no cadastro local: sem documento, descartado, sem Descrição do Controlador e outro cliente
    $null = Sql "IF COL_LENGTH('Client.Client','StatusID') IS NULL ALTER TABLE Client.Client ADD StatusID INT NULL;"
    $null = Sql "IF NOT EXISTS (SELECT 1 FROM Client.Client WHERE ControllerDescription = N'ZZ GUP SEM DOCUMENTO') INSERT Client.Client (TaxID, ControllerDescription, StatusID) VALUES (N'', N'ZZ GUP SEM DOCUMENTO', 5);
        IF NOT EXISTS (SELECT 1 FROM Client.Client WHERE TaxID = N'$docDescartado') INSERT Client.Client (TaxID, ControllerDescription, StatusID) VALUES (N'$docDescartado', N'ZZ GUP DESCARTADO', 8);
        IF NOT EXISTS (SELECT 1 FROM Client.Client WHERE TaxID = N'$docSemGup') INSERT Client.Client (TaxID, ControllerDescription, StatusID) VALUES (N'$docSemGup', NULL, 5);
        IF NOT EXISTS (SELECT 1 FROM Client.Client WHERE TaxID = N'99999999000191') INSERT Client.Client (TaxID, ControllerDescription, StatusID) VALUES (N'99999999000191', N'ZZ GUP OUTRO CLIENTE', 5);"
    $idOutro = [int]@(Sql "SELECT ClientID FROM Client.Client WHERE TaxID = N'99999999000191'")[0]
    $gupDoc = "$(@(Sql "SELECT TOP 1 ISNULL(ControllerDescription, '') FROM Client.Client WHERE TaxID = N'11222333000181'")[0])".Trim()

    # M1: cadastro sem Descrição do Controlador mantém o GUP gravado
    $g1 = Completa "GUP mantido" 1000 @((NovaSplit "Ana" 1000)); $g1.documento = $docSemGup
    $d1 = (Chamar POST "$api/create/draft" $g1).Json.data
    $null = Sql "UPDATE HUB.HUBOpportunities SET GUP = N'GUP ANTIGO' WHERE Id = $($d1.id)"
    $g1.id = $d1.id; $r = Chamar POST "$api/update" $g1
    Conferir "M1: cadastro sem GUP mantém o GUP gravado" ($r.Status -eq 200 -and $r.Json.data.gup -eq "GUP ANTIGO" -and $r.Json.data.clienteId) "status $($r.Status) '$($r.Json.data.gup)' id $($r.Json.data.clienteId)"
    $g1.documento = CnpjValido "454545450001"; $r = Chamar POST "$api/update" $g1
    Conferir "GUP: documento trocado para um sem cadastro não leva o GUP do cliente anterior" ($r.Status -eq 200 -and -not $r.Json.data.gup -and -not $r.Json.data.clienteId) "status $($r.Status) '$($r.Json.data.gup)' id $($r.Json.data.clienteId)"

    # M2: id do cliente vindo da tela só vale com o mesmo documento
    $g2 = Completa "Cliente da tela" 1000 @((NovaSplit "Ana" 1000)); $g2.clienteId = $idOutro
    $r = Chamar POST "$api/create/draft" $g2
    Conferir "M2: clienteId de outro documento é ignorado (GUP pelo documento)" ($r.Status -eq 201 -and $r.Json.data.gup -eq $gupDoc -and $r.Json.data.clienteId -ne $idOutro) "status $($r.Status) '$($r.Json.data.gup)' x '$gupDoc' id $($r.Json.data.clienteId) x $idOutro"

    # B3: documento sem dígitos não casa com cliente sem documento; descartado não vale
    $g3 = Completa "NIF sem digitos" 1000 @((NovaSplit "Ana" 1000)); $g3.tipoDocumento = "NIF (IWRF)"; $g3.documento = "ABCDEF"
    $r = Chamar POST "$api/create/draft" $g3
    Conferir "B3: NIF só de letras não pega o cliente sem documento" ($r.Status -eq 201 -and $r.Json.data.gup -ne "ZZ GUP SEM DOCUMENTO" -and -not $r.Json.data.clienteId) "status $($r.Status) '$($r.Json.data.gup)' id $($r.Json.data.clienteId)"
    $g4 = Completa "Cliente descartado" 1000 @((NovaSplit "Ana" 1000)); $g4.documento = $docDescartado
    $r = Chamar POST "$api/create/draft" $g4
    Conferir "B3: cliente descartado não fornece GUP" ($r.Status -eq 201 -and $r.Json.data.gup -ne "ZZ GUP DESCARTADO" -and -not $r.Json.data.clienteId) "status $($r.Status) '$($r.Json.data.gup)' id $($r.Json.data.clienteId)"

    # M3: DRMS existente com vínculo Reprovado finaliza o DRMS (DRMS novo)
    $o3 = Completa "DRMS Reprovado" 1000 @((NovaSplit "Ana" 1000)); $o3.utilizarDrmsExistente = "Sim"; $o3.numeroCaseDrms = "456"
    $s3 = (Chamar POST "$api/create/submit" $o3).Json.data
    $r = ComoHub $s3.id ([ordered]@{ validacaoDrmsHub = "Reprovado"; riscoCliente = "Normal"; riscoTrabalho = "Normal"; statusPmr = "Finalizado"; statusDrms = "Finalizado" })
    Conferir "M3: vínculo Reprovado finaliza o DRMS sem exigir Vinculado" ($r.Status -eq 200 -and $r.Json.data.statusDrms -eq "Finalizado") "status $($r.Status) $((Ids $r) -join ', ') $($r.Texto)"
    # Aditivo com DRMS existente: Riscos segue aplicável e o Finalizado do DRMS exige a Validação do HUB respondida (16/11)
    $o3 = Completa "DRMS Aditivo sem validação" 1000 @((NovaSplit "Ana" 1000)); $o3.tipoRequisicao = "Aditivo"; $o3.numeroEngagementAditivo = "ENG-M3"; $o3.oportunidadePredecessora = "OPP-PAI"   # Expand no Aditivo (24/11)
    $o3.utilizarDrmsExistente = "Sim"; $o3.numeroCaseDrms = "457"
    $s3 = (Chamar POST "$api/create/submit" $o3).Json.data
    $r = ComoHub $s3.id ([ordered]@{ riscoCliente = "Normal"; riscoTrabalho = "Normal"; statusPmr = "Finalizado"; statusDrms = "Finalizado" })
    Conferir "M3: Aditivo com DRMS existente sem a Validação do HUB não finaliza o DRMS -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "validacaoDrmsHub") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = ComoHub $s3.id ([ordered]@{ validacaoDrmsHub = "Aprovado"; riscoCliente = "Normal"; riscoTrabalho = "Normal"; statusPmr = "Finalizado"; statusDrms = "Finalizado" })
    Conferir "M3: Aditivo com a Validação do HUB Aprovado finaliza o DRMS (Riscos segue aplicável)" ($r.Status -eq 200 -and $r.Json.data.statusDrms -eq "Finalizado" -and (NA (Etapa2 $s3.id)) -eq "") "status $($r.Status) $((Ids $r) -join ', ')"

    # M4: HUB alterando a aba Dados da submetida passa pelos obrigatórios e pelas listas do submit; salvar das outras abas não cobra
    $o4 = Completa "Aba Dados legado" 1000 @((NovaSplit "Ana" 1000))
    $s4 = (Chamar POST "$api/create/submit" $o4).Json.data
    # Legado fora da regra atual: sem Recurring, documento com máscara, data com hora e Probability diferente do Stage
    $null = Sql "UPDATE HUB.HUBOpportunities SET Recurring = NULL, Documento = N'11.222.333/0001-81', ExpectedCloseDate = '2026-12-15T14:30:00', Probability = 7 WHERE Id = $($s4.id)"
    $g = (Chamar GET "$api/get?id=$($s4.id)" -usuario $EmailHub -perfil 3).Json.data
    $g | Add-Member -NotePropertyName versaoLida -NotePropertyValue $g.modifiedDate -Force
    # como a tela devolve: documento só com os dígitos e data sem hora
    $g.documento = "11222333000181"; $g.expectedCloseDate = "2026-12-15"
    $g.statusTextoBck = "Legado sem Recurring"
    $r = Chamar POST "$api/update" $g -usuario $EmailHub -perfil 3
    Conferir "M4: HUB salva o KYC de submetida com pendência antiga na aba Dados (aba Dados sem mudança)" ($r.Status -eq 200 -and $r.Json.data.statusTextoBck -eq "Legado sem Recurring") "status $($r.Status) $((Ids $r) -join ', ') $($r.Texto)"
    $g = $r.Json.data; $g | Add-Member -NotePropertyName versaoLida -NotePropertyValue $g.modifiedDate -Force
    $g.tituloOportunidade = "$($Prefixo)Aba Dados legado alterada"
    $r = Chamar POST "$api/update" $g -usuario $EmailHub -perfil 3
    Conferir "M4: HUB alterando a aba Dados cobra os obrigatórios do submit (Recurring pendente) -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "recurring") "status $($r.Status) $((Ids $r) -join ', ')"
    $g.recurring = "No"; $g.primaryGeography = "Inventada"
    $r = Chamar POST "$api/update" $g -usuario $EmailHub -perfil 3
    Conferir "M4: HUB alterando a aba Dados com valor fora da lista -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "primaryGeography") "status $($r.Status) $((Ids $r) -join ', ')"
    $h = (Chamar GET "$api/get?id=$($s4.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "M4: recusa não grava nada" ($h.tituloOportunidade -eq "$($Prefixo)Aba Dados legado" -and $h.primaryGeography -ne "Inventada") "'$($h.tituloOportunidade)' '$($h.primaryGeography)'"

    # M5: linha sem CPF com o mesmo nome e função mantém o CPF gravado
    $o5 = Completa "CPF sem coluna" 1000 @((NovaSplit "Ana" 1000))
    $o5.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Sem Coluna"; funcao = "Diretora"; cpf = "529.982.247-25" })
    $d5 = (Chamar POST "$api/create/draft" $o5).Json.data
    $o5.id = $d5.id; $o5.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Sem Coluna"; funcao = "Diretora" })
    $r = Chamar POST "$api/update" $o5
    $h = (Chamar GET "$api/get?id=$($d5.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "M5: linha sem CPF (mesmo nome e função) mantém o CPF" ($r.Status -eq 200 -and $h.pesquisasAdicionais[0].cpf -eq "52998224725") "status $($r.Status) '$($h.pesquisasAdicionais[0].cpf)'"
    $o5.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Sem Coluna"; funcao = "Outra função" })
    $r = Chamar POST "$api/update" $o5
    $h = (Chamar GET "$api/get?id=$($d5.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "M5: função diferente não herda o CPF" ($r.Status -eq 200 -and -not $h.pesquisasAdicionais[0].cpf) "status $($r.Status) '$($h.pesquisasAdicionais[0].cpf)'"

    # B1: Status da criação volta do Não aplicável automático quando a regra deixa de valer
    $b1 = [ordered]@{ tituloOportunidade = "$($Prefixo)Status criacao"; tipoRequisicao = "Reavaliação do DRMS"; aberturaNovoEngagement = "Não" }
    $d6 = (Chamar POST "$api/create/draft" $b1).Json.data
    Conferir "B1: Reavaliação sem novo engagement -> Status da criação Não aplicável" ($d6.statusCriacaoOportunidade -eq "Não aplicável") "'$($d6.statusCriacaoOportunidade)'"
    $b1.id = $d6.id; $b1.aberturaNovoEngagement = "Sim"
    $r = Chamar POST "$api/update" $b1
    Conferir "B1: Abertura passa a Sim -> Status da criação volta a Inicial" ($r.Status -eq 200 -and $r.Json.data.statusCriacaoOportunidade -eq "Inicial") "status $($r.Status) '$($r.Json.data.statusCriacaoOportunidade)'"
    $r = ComoHub $d6.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Status criacao"; tipoRequisicao = "Oportunidade Local"; statusCriacaoOportunidade = "Não aplicável" })
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d6.id; tituloOportunidade = "$($Prefixo)Status criacao"; tipoRequisicao = "Oportunidade Local" })
    Conferir "B1: Não aplicável escolhido pelo HUB fica" ($r.Status -eq 200 -and $r.Json.data.statusCriacaoOportunidade -eq "Não aplicável") "status $($r.Status) '$($r.Json.data.statusCriacaoOportunidade)'"
} else { Write-Host "  PULADO 42: informe -EmailHub e -SqlBanco" -ForegroundColor Yellow }

Write-Host "39. Team Member concede acesso"
if ($EmailHub) {
    $leitor = "zz.leitor@empresa.com"; $escritor = "zz.escritor@empresa.com"
    $base = (Chamar POST "$api/create/draft" (Completa "Acesso" 1000 @((NovaSplit "Ana" 1000)))).Json.data
    $antes = @{}
    foreach ($u in @($Email, $EmailHub, $leitor, $escritor, $OutroEmail)) { $antes[$u] = (Chamar GET "$api/get?id=$($base.id)" -usuario $u).Status }
    Conferir "antes: criador e HUB do projeto veem; sem vínculo, não" ($antes[$Email] -eq 200 -and $antes[$leitor] -eq 404 -and $antes[$escritor] -eq 404 -and $antes[$OutroEmail] -eq 404) "$($antes | Out-String)"
    $totalAntes = @{}; foreach ($u in @($Email, $EmailHub)) { $totalAntes[$u] = (Chamar GET "$api/list/byUserAccess?pageSize=1" -usuario $u).Json.totalCount }
    $tm = @([ordered]@{ usuarioEmail = $leitor; papelOportunidade = "None"; acessoOportunidade = "Read-Only" }, [ordered]@{ usuarioEmail = $escritor; papelOportunidade = "None"; acessoOportunidade = "Read/Write" })
    $sql = "INSERT INTO HUB.HUBOpportunityTeamMember (HUBOpportunityId, UsuarioEmail, UsuarioNome, PapelOportunidade, AcessoOportunidade, TeamAdmin, Ativo, CriadoPorEmail) VALUES ($($base.id), '$leitor', 'Leitor', 'None', 'Read-Only', 0, 1, '$Email'), ($($base.id), '$escritor', 'Escritor', 'None', 'Read/Write', 0, 1, '$Email')"
    if ($SqlBanco) { & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q $sql | Out-Null } else { Write-Host "  PULADO inclusão direta: informe -SqlBanco" -ForegroundColor Yellow }
    if ($SqlBanco) {
        $r = Chamar GET "$api/get?id=$($base.id)" -usuario $leitor
        Conferir "membro Read-Only vê, sem poder editar" ($r.Status -eq 200 -and $r.Json.data.podeEditar -eq $false) "status $($r.Status)"
        $l = @((Chamar GET "$api/list/byUserAccess?pageSize=50" -usuario $leitor).Json.data | Where-Object { $_.id -eq $base.id })
        Conferir "Read-Only na listagem, sem lápis" ($l.Count -eq 1 -and $l[0].podeEditar -eq $false) "$($l.Count)"
        $r = Chamar POST "$api/update" ([ordered]@{ id = $base.id; tituloOportunidade = "$($Prefixo)Leitor" }) -usuario $leitor
        Conferir "Read-Only não altera -> 409" ($r.Status -eq 409) "status $($r.Status)"
        $r = Chamar POST "$api/submit?id=$($base.id)" -usuario $leitor
        Conferir "Read-Only não submete -> 409" ($r.Status -eq 409) "status $($r.Status)"
        $r = Chamar POST "$api/delete?id=$($base.id)" -usuario $leitor
        Conferir "Read-Only não exclui -> 409" ($r.Status -eq 409) "status $($r.Status)"
        $r = Chamar GET "$api/get?id=$($base.id)" -usuario $escritor
        Conferir "membro Read/Write vê e pode editar" ($r.Status -eq 200 -and $r.Json.data.podeEditar -eq $true) "status $($r.Status)"
        $r = Chamar POST "$api/update" ([ordered]@{ id = $base.id; tituloOportunidade = "$($Prefixo)Escritor" }) -usuario $escritor
        Conferir "Read/Write altera" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
        Conferir "sem vínculo continua sem ver" ((Chamar GET "$api/get?id=$($base.id)" -usuario $OutroEmail).Status -eq 404) ""
        foreach ($u in @($Email, $EmailHub)) { Conferir "listagem de $u igual a antes" ((Chamar GET "$api/list/byUserAccess?pageSize=1" -usuario $u).Json.totalCount -eq $totalAntes[$u]) "" }
    }
}

Write-Host "43. Rodada 12/11: Status em texto das abas, Independência, Risco-DRMS, Aditivo com DRMS existente"
if ($EmailHub) {
    function ComoHub43($id, $extra) { $b = [ordered]@{ id = $id }; foreach ($k in $extra.Keys) { $b[$k] = $extra[$k] }; Chamar POST "$api/update" $b -usuario $EmailHub -perfil 3 }
    $s43 = (Chamar POST "$api/create/submit" (Completa "Status texto HUB" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub43 $s43.id ([ordered]@{ statusTextoIndependencia = "DCCS iniciado"; statusTextoRisco = "Aguardando PMR"; statusTextoOrcamento = "Proposta em revisão" })
    Conferir "HUB grava o Status em texto de Independência, Risco e Orçamento na submetida" ($r.Status -eq 200 -and $r.Json.data.statusTextoIndependencia -eq "DCCS iniciado" -and $r.Json.data.statusTextoRisco -eq "Aguardando PMR" -and $r.Json.data.statusTextoOrcamento -eq "Proposta em revisão") "status $($r.Status) $($r.Texto)"
    $r = ComoHub43 $s43.id ([ordered]@{ statusTextoRisco = ("x" * 501) })
    Conferir "Status em texto com 501 caracteres -> 400" ($r.Status -eq 400) "status $($r.Status)"
    $r = ComoHub43 $s43.id ([ordered]@{ statusTextoRisco = ("á" * 500) })
    Conferir "Status em texto com 500 caracteres acentuados grava" ($r.Status -eq 200 -and $r.Json.data.statusTextoRisco.Length -eq 500) "status $($r.Status)"
}
$c = Completa "Status texto Exec" 1000 @((NovaSplit "Ana" 1000)); $c.statusTextoIndependencia = "EXEC"; $c.statusTextoRisco = "EXEC"; $c.statusTextoOrcamento = "EXEC"
$e43 = (Chamar POST "$api/create/draft" $c -perfil 2).Json.data
Conferir "Executivo não grava o Status em texto das abas (só HUB)" ($e43 -and -not $e43.statusTextoIndependencia -and -not $e43.statusTextoRisco -and -not $e43.statusTextoOrcamento) "'$($e43.statusTextoIndependencia)' '$($e43.statusTextoRisco)' '$($e43.statusTextoOrcamento)'"

# Independência (12/11): descrições, ID do SRM, Ação a ser tomada e Dados DCCS só do HUB
$c = Completa "Independencia Exec" 1000 @((NovaSplit "Ana" 1000))
$c.idSrm = "SRM-123"; $c.descricaoOportunidadePt = "Descrição em português"; $c.descricaoOportunidadeIngles = "English description"
$c.acaoASerTomada = "EXEC"; $c.numeroDCCs = 55; $c.linkDccs = "http://exec"; $c.analistaDCCs = "exec@teste.com"; $c.reservaTextoDCCs = "Reservado antigo"
$i43 = (Chamar POST "$api/create/draft" $c -perfil 2).Json.data
Conferir "Executivo grava ID do SRM e as duas descrições" ($i43 -and $i43.idSrm -eq "SRM-123" -and $i43.descricaoOportunidadePt -eq "Descrição em português" -and $i43.descricaoOportunidadeIngles -eq "English description") "'$($i43.idSrm)' '$($i43.descricaoOportunidadePt)'"
Conferir "Executivo não grava Ação a ser tomada nem Dados DCCS (só HUB)" ($i43 -and -not $i43.acaoASerTomada -and -not $i43.numeroDCCs -and -not $i43.analistaDCCs) "'$($i43.acaoASerTomada)' '$($i43.numeroDCCs)'"
Conferir "Executivo não grava o Link do DCCS (só a Central, 24/11)" ($i43 -and -not $i43.linkDccs) "'$($i43.linkDccs)'"
Conferir "Reservado para texto - DCCS continua no contrato (fora da tela)" ($i43 -and $i43.reservaTextoDCCs -eq "Reservado antigo") "'$($i43.reservaTextoDCCs)'"
if ($SqlBanco -and $i43) {
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunities SET NumeroDCCs = 77, AnalistaDCCs = N'antigo@teste.com' WHERE Id = $($i43.id)" | Out-Null
    $c.id = $i43.id; $c.numeroDCCs = 88; $c.analistaDCCs = "outro@teste.com"
    $r = Chamar POST "$api/update" $c -perfil 2
    Conferir "Dados DCCS gravados antes ficam quando o Executivo salva (valor antigo preservado)" ($r.Status -eq 200 -and $r.Json.data.numeroDCCs -eq 77 -and $r.Json.data.analistaDCCs -eq "antigo@teste.com") "status $($r.Status) '$($r.Json.data.numeroDCCs)' '$($r.Json.data.analistaDCCs)'"
}
$c2 = Completa "Independencia 2001" 1000 @((NovaSplit "Ana" 1000)); $c2.descricaoOportunidadePt = ("d" * 2001)
$r = Chamar POST "$api/create/draft" $c2 -perfil 2
Conferir "Descrição em português com 2001 caracteres -> 400" ($r.Status -eq 400) "status $($r.Status)"
if ($EmailHub) {
    $r = ComoHub43 $s43.id ([ordered]@{ acaoASerTomada = "Abrir SRM pelo Desk"; numeroDCCs = 123; dataInicioDCCs = "2026-11-12"; dataFimDCCs = "2026-11-20"; analistaDCCs = "hub.teste@deloitte.com"; linkDccs = "https://dccs/123"; idSrm = "SRM-9" })
    Conferir "HUB grava Ação a ser tomada, Dados DCCS e Link do DCCS na submetida" ($r.Status -eq 200 -and $r.Json.data.acaoASerTomada -eq "Abrir SRM pelo Desk" -and $r.Json.data.numeroDCCs -eq 123 -and $r.Json.data.linkDccs -eq "https://dccs/123" -and $r.Json.data.idSrm -eq "SRM-9") "status $($r.Status) $($r.Texto)"
}
# Risco-DRMS (12/11): comentário da validação do DRMS só do HUB; Analista DRMS fora da tela continua no contrato
$c = Completa "DRMS comentario" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-43"
$c.comentarioValidacaoDrms = "EXEC"; $c.analistaDrms = "analista.antigo@teste.com"
$d43 = (Chamar POST "$api/create/draft" $c -perfil 2).Json.data
Conferir "Executivo não grava o comentário da validação do DRMS (só HUB)" ($d43 -and -not $d43.comentarioValidacaoDrms) "'$($d43.comentarioValidacaoDrms)'"
Conferir "Analista DRMS continua no contrato (fora da tela)" ($d43 -and $d43.analistaDrms -eq "analista.antigo@teste.com") "'$($d43.analistaDrms)'"
if ($EmailHub) {
    $c = Completa "DRMS comentario HUB" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-44"
    $h43 = (Chamar POST "$api/create/submit" $c -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub43 $h43.id ([ordered]@{ validacaoDrmsHub = "Aprovado"; comentarioValidacaoDrms = "Escopo conferido no case D-44" })
    Conferir "HUB grava o comentário da validação do DRMS com a Validação do HUB" ($r.Status -eq 200 -and $r.Json.data.comentarioValidacaoDrms -eq "Escopo conferido no case D-44" -and $r.Json.data.validacaoDrmsHub -eq "Aprovado") "status $($r.Status) $($r.Texto)"
    $r = ComoHub43 $h43.id ([ordered]@{ comentarioValidacaoDrms = ("c" * 501) })
    Conferir "comentário da validação com 501 caracteres -> 400" ($r.Status -eq 400) "status $($r.Status)"
}
# Aditivo e Engagement filho com DRMS existente (12/11): KYC-BCK e Independência continuam aplicáveis
foreach ($caso in @(@{ tipo = "Aditivo"; campo = "numeroEngagementAditivo" }, @{ tipo = "Engagement filho"; campo = "numeroEngagementPai" })) {
    $c = Completa "$($caso.tipo) DRMS" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = $caso.tipo; $c[$caso.campo] = "ENG-43"; $c.oportunidadePredecessora = "OPP-PAI"   # Expand nos dois tipos (24/11)
    $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-43"
    $r = Chamar POST "$api/create/submit" $c
    $it = if ($r.Status -eq 200) { Etapas $r.Json.data.id } else { $null }
    Conferir "$($caso.tipo) com DRMS existente: KYC-BCK e Independência aplicáveis, etapa atual KYC-BCK" ($r.Status -eq 200 -and (NA $it) -eq "" -and $it.etapa -eq 1) "status $($r.Status) NA '$(NA $it)' etapa $($it.etapa) $($r.Texto)"
}
$c = Completa "Local DRMS 43" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-45"
$r = Chamar POST "$api/create/submit" $c
Conferir "Oportunidade Local com DRMS existente continua sem KYC-BCK e Independência" ($r.Status -eq 200 -and (NA (Etapas $r.Json.data.id)) -eq "1,2") "status $($r.Status) '$(NA (Etapas $r.Json.data.id))'"
if ($EmailHub) {
    $c = Completa "Aditivo DRMS HUB" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = "Aditivo"; $c.numeroEngagementAditivo = "ENG-46"; $c.oportunidadePredecessora = "OPP-PAI"
    $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-46"
    $a43 = (Chamar POST "$api/create/submit" $c -usuario $EmailHub -perfil 3).Json.data
    $r = ComoHub43 $a43.id ([ordered]@{ statusBck = "Finalizado" })
    Conferir "Aditivo com DRMS existente: Finalizado do BCK com o KYC vazio -> 422 (aba aplicável)" ($r.Status -eq 422) "status $($r.Status)"
}
Write-Host "44. Rodada 13/11: aba Não aplicável não recebe dados de quem não é HUB"
$anx = "$api/anexos"
$na = (Chamar POST "$api/create/draft" ([ordered]@{ tipoRequisicao = "Client retention"; tituloOportunidade = "$($Prefixo)NA executivo" })).Json.data
$corpoNa = [ordered]@{ id = $na.id; tipoRequisicao = "Client retention"; tituloOportunidade = "$($Prefixo)NA executivo"; reservadoTextoDESCSRM = "exec-ind"; reservadoTextoOrcamento = "exec-orc" }
$r = Chamar POST "$api/update" $corpoNa
Conferir "Executivo: campos de aba não aplicável (Independência e Orçamento no Client retention) não gravam" ($r.Status -eq 200 -and -not $r.Json.data.reservadoTextoDESCSRM -and -not $r.Json.data.reservadoTextoOrcamento) "status $($r.Status) '$($r.Json.data.reservadoTextoDESCSRM)' '$($r.Json.data.reservadoTextoOrcamento)'"
$r = Arquivo "$anx/upload?id=$($na.id)&categoriaId=$($dasAbas[0].id)" $pdf "na.pdf"
Conferir "Executivo: anexo em aba não aplicável -> 400 com mensagem" ($r.Status -eq 400 -and (Ids $r) -contains "categoriaId") "status $($r.Status) $($r.Texto)"
if ($EmailHub) {
    $r = Chamar POST "$api/update" $corpoNa -usuario $EmailHub -perfil 3
    Conferir "HUB: aba não aplicável continua recebendo dados" ($r.Status -eq 200 -and $r.Json.data.reservadoTextoDESCSRM -eq "exec-ind" -and $r.Json.data.reservadoTextoOrcamento -eq "exec-orc") "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $na.id; tipoRequisicao = "Client retention"; tituloOportunidade = "$($Prefixo)NA executivo" })
    Conferir "Executivo: dado gravado em aba não aplicável fica preservado (corpo sem o campo)" ($r.Status -eq 200 -and $r.Json.data.reservadoTextoDESCSRM -eq "exec-ind" -and $r.Json.data.reservadoTextoOrcamento -eq "exec-orc") "status $($r.Status) '$($r.Json.data.reservadoTextoDESCSRM)'"
    $r = Arquivo "$anx/upload?id=$($na.id)&categoriaId=$($dasAbas[0].id)" $pdf "na-hub.pdf" $EmailHub "3"
    Conferir "HUB: anexo em aba não aplicável -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
    if ($r.Status -eq 200) {
        $r = Chamar POST "$anx/remove?anexoId=$($r.Json.data.id)"
        Conferir "Executivo: remover anexo de aba não aplicável -> 400" ($r.Status -eq 400) "status $($r.Status)"
    }
}
$r = Chamar POST "$api/update" ([ordered]@{ id = $na.id; tipoRequisicao = "Oportunidade Local"; tituloOportunidade = "$($Prefixo)NA executivo"; reservadoTextoDESCSRM = "exec-ind-2"; reservadoTextoOrcamento = "exec-orc-2" })
Conferir "Executivo: troca o Tipo e a aba passa a aplicável no mesmo salvar -> grava" ($r.Status -eq 200 -and $r.Json.data.reservadoTextoDESCSRM -eq "exec-ind-2" -and $r.Json.data.reservadoTextoOrcamento -eq "exec-orc-2") "status $($r.Status) '$($r.Json.data.reservadoTextoDESCSRM)'"
$r = Arquivo "$anx/upload?id=$($na.id)&categoriaId=$($dasAbas[0].id)" $pdf "aplicavel.pdf"
Conferir "Executivo: anexo em aba aplicável -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
Write-Host "45. Sub-steps 2 a 4 Não aplicável (oportunidade já criada) não recebem dados de quem não é HUB"
# Rascunho gravado com "Não" e os sub-steps preenchidos; o Executivo troca para "Sim"
$cSub = Completa "SubNA" 1000 @((NovaSplit "Ana" 1000)); $cSub.grossMargin = 10
$sub = (Chamar POST "$api/create/draft" $cSub).Json.data
$numSub = "OPP-SUBNA-$(Get-Random)"
$corpoSub = Completa "SubNA alterado" 2000 @((NovaSplit "Ana" 1000), (NovaSplit "Bia" 1000)) $sub.id
$corpoSub.oportunidadeJaCriada = "Sim"; $corpoSub.numeroOportunidade = $numSub; $corpoSub.grossMargin = 55; $corpoSub.relationshipsQ5 = "rel-exec"
$r = Chamar POST "$api/update" $corpoSub
Conferir "Executivo: Basic Information, Split Information e Opportunity Details com já criada = Sim não gravam" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)SubNA" -and $r.Json.data.expectedAmountBRL -eq 1000 -and $r.Json.data.grossMargin -eq 10 -and @($r.Json.data.splits).Count -eq 1) "status $($r.Status) '$($r.Json.data.tituloOportunidade)' $($r.Json.data.expectedAmountBRL) $($r.Json.data.grossMargin) splits $(@($r.Json.data.splits).Count)"
Conferir "Executivo: Related Details (sub-step 5) continua gravando com já criada = Sim" ($r.Status -eq 200 -and $r.Json.data.relationshipsQ5 -eq "rel-exec") "'$($r.Json.data.relationshipsQ5)'"
if ($EmailHub) {
    $r = Chamar POST "$api/update" $corpoSub -usuario $EmailHub -perfil 3
    Conferir "HUB: sub-steps não aplicáveis continuam gravando" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)SubNA alterado" -and $r.Json.data.grossMargin -eq 55 -and @($r.Json.data.splits).Count -eq 2) "status $($r.Status) '$($r.Json.data.tituloOportunidade)' $($r.Json.data.grossMargin) splits $(@($r.Json.data.splits).Count)"
}
$corpoSub.oportunidadeJaCriada = "Não"; $corpoSub.tituloOportunidade = "$($Prefixo)SubNA reaberto"; $corpoSub.grossMargin = 77
$r = Chamar POST "$api/update" $corpoSub
Conferir "Executivo: já criada volta para Não no mesmo salvar -> sub-steps gravam" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)SubNA reaberto" -and $r.Json.data.grossMargin -eq 77) "status $($r.Status) '$($r.Json.data.tituloOportunidade)' $($r.Json.data.grossMargin)"
$cr = (Chamar POST "$api/create/draft" ([ordered]@{ tipoRequisicao = "Oportunidade Local"; tituloOportunidade = "$($Prefixo)SubNA CR" })).Json.data
$r = Chamar POST "$api/update" ([ordered]@{ id = $cr.id; tipoRequisicao = "Client retention"; tituloOportunidade = "$($Prefixo)SubNA CR alterado"; grossMargin = 33 })
Conferir "Executivo: troca para Client retention (sem a pergunta) e os sub-steps ficam com o gravado" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)SubNA CR" -and -not $r.Json.data.grossMargin) "status $($r.Status) '$($r.Json.data.tituloOportunidade)' $($r.Json.data.grossMargin)"
$c0 = Completa "SubNA criada com Sim" 1000 @((NovaSplit "Ana" 1000)); $c0.oportunidadeJaCriada = "Sim"; $c0.numeroOportunidade = "OPP-SUBNA0-$(Get-Random)"
$r = Chamar POST "$api/create/draft" $c0
Conferir "Executivo: rascunho criado já com Sim não grava os sub-steps 2 a 4 (não há gravado a manter)" ($r.Status -in 200, 201 -and -not $r.Json.data.tituloOportunidade -and @($r.Json.data.splits).Count -eq 0 -and $r.Json.data.oportunidadeJaCriada -eq "Sim") "status $($r.Status) '$($r.Json.data.tituloOportunidade)' splits $(@($r.Json.data.splits).Count)"
# GUP (12/11): cliente que é a própria controladora, sem Descrição do Controlador -> GUP = nome do cliente
if ($SqlBanco) {
    $docProprio = "12345678000195"
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "IF COL_LENGTH('Client.Client','StatusID') IS NULL ALTER TABLE Client.Client ADD StatusID INT NULL;" | Out-Null
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "DELETE FROM Client.Client WHERE TaxID = N'$docProprio'; INSERT Client.Client (TaxID, ControllerDescription, StatusID, EntityName, IsGlobalController) VALUES (N'$docProprio', NULL, 5, N'ZZ Cliente Controladora SA', 1);" | Out-Null
    $c = Completa "GUP propria controladora" 1000 @((NovaSplit "Ana" 1000)); $c.documento = $docProprio
    $g43 = (Chamar POST "$api/create/draft" $c -perfil 2).Json.data
    Conferir "cliente que é a própria controladora sem descrição: GUP = nome do cliente" ($g43 -and $g43.gup -eq "ZZ Cliente Controladora SA") "'$($g43.gup)'"
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE Client.Client SET IsGlobalController = 0 WHERE TaxID = N'$docProprio'" | Out-Null
    $c2 = Completa "GUP sem controladora" 1000 @((NovaSplit "Ana" 1000)); $c2.documento = $docProprio
    $g44 = (Chamar POST "$api/create/draft" $c2 -perfil 2).Json.data
    Conferir "cliente com controladora sem descrição: GUP continua vazio" ($g44 -and -not $g44.gup) "'$($g44.gup)'"
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "DELETE FROM Client.Client WHERE TaxID = N'$docProprio'" | Out-Null
}
Write-Host "46. Rodada 16/11: correções (Validação do HUB com corpo completo e valores antigos, IMO/SGO no fluxo reduzido, Referral em lista)"
$ref46 = @((Chamar GET "$api/choiceOptions/get/byField?nomeInterno=gCRM_Referral_Source_Category__c").Json.data)
if ($ref46.Count -gt 0) {
    $o = Completa "Referral lista" 1000 @((NovaSplit "Ana" 1000)); $o.origemOportunidade = "Referral - External"; $o.referralSourceCategory = "Categoria fora da lista"
    $r = Chamar POST "$api/create/submit" $o
    Conferir "Referral Source Category fora da lista da integração -> 422 id referralSourceCategory" ($r.Status -eq 422 -and (Ids $r) -contains "referralSourceCategory") "status $($r.Status) $((Ids $r) -join ', ')"
    $o.referralSourceCategory = "Bank"
    $r = Chamar POST "$api/create/submit" $o
    Conferir "Referral Source Category com opção da lista -> 200" ($r.Status -eq 200 -and $r.Json.data.referralSourceCategory -eq "Bank") "status $($r.Status) $((Ids $r) -join ', ')"
} else { Write-Host "  (lista gCRM_Referral_Source_Category__c vazia no banco: casos da lista não rodados)" }
if ($EmailHub) {
    $imo46 = @((Chamar GET "$api/choiceOptions/get/byField?nomeInterno=IMO_SGO").Json.data)
    if ($imo46.Count -gt 0) {
        $c = Completa "IMO antigo fluxo reduzido" 1000 @((NovaSplit "Ana" 1000)); $c.imoSgo = "Texto antigo; outro"; $c.oportunidadeJaCriada = "Sim"; $c.numeroOportunidade = "OPP-IMO46-$(Get-Random)"
        $r = Chamar POST "$api/create/submit" $c -usuario $EmailHub -perfil 3
        Conferir "IMO/SGO antigo fora da lista com a oportunidade já criada (fluxo reduzido) não barra o submit -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
    }
}
if ($EmailHub -and $SqlBanco) {
    $c = Completa "Validacao antiga" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-46"
    $v46 = (Chamar POST "$api/create/submit" $c -usuario $EmailHub -perfil 3).Json.data
    $r = $null
    foreach ($caso in @(@{ antigo = "Vinculado"; novo = "Aprovado" }, @{ antigo = "Pendente"; novo = "" })) {
        & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunities SET ValidacaoDrmsHub = N'$($caso.antigo)' WHERE Id = $($v46.id)" | Out-Null
        $g = (Chamar GET "$api/get?id=$($v46.id)" -usuario $EmailHub -perfil 3).Json.data
        $g | Add-Member -NotePropertyName versaoLida -NotePropertyValue $g.modifiedDate -Force
        $g.statusBck = "Hub"
        $r = Chamar POST "$api/update" $g -usuario $EmailHub -perfil 3
        Conferir "HUB salva pela tela (corpo completo) uma submetida com a validação antiga '$($caso.antigo)' -> 200 e grava '$($caso.novo)'" ($r.Status -eq 200 -and "$($r.Json.data.validacaoDrmsHub)" -eq $caso.novo) "status $($r.Status) '$($r.Json.data.validacaoDrmsHub)' $((Ids $r) -join ', ')"
    }
    if ($r -and $r.Status -eq 200) {
        $g = $r.Json.data; $g | Add-Member -NotePropertyName versaoLida -NotePropertyValue $g.modifiedDate -Force
        $g.validacaoDrmsHub = "Reprovado"
        $r = Chamar POST "$api/update" $g -usuario $EmailHub -perfil 3
        Conferir "HUB troca só a Validação do HUB numa submetida com o corpo completo da tela -> 200, sem cobrar a aba Dados" ($r.Status -eq 200 -and $r.Json.data.validacaoDrmsHub -eq "Reprovado" -and $r.Json.data.tituloOportunidade -eq $v46.tituloOportunidade -and $r.Json.data.statusBck -eq "Hub") "status $($r.Status) $((Ids $r) -join ', ')"
    }
}
Write-Host "50. Rodada 17/11: Dados do DRMS só Central"
$c = Completa "DRMS dados Exec" 1000 @((NovaSplit "Ana" 1000))
$c.numeroDMRs = 501; $c.dataInicioDRMs = "2026-11-01"; $c.dataFimDRMs = "2026-11-20"; $c.reservadoTextoDRMs = "EXEC"
$t2 = (Chamar POST "$api/create/draft" $c -perfil 2).Json.data
Conferir "T2: Executivo não grava Número, datas e Reservado para texto do DRMS (só Central)" ($t2 -and -not $t2.numeroDMRs -and -not $t2.dataInicioDRMs -and -not $t2.dataFimDRMs -and -not $t2.reservadoTextoDRMs) "'$($t2.numeroDMRs)' '$($t2.dataInicioDRMs)' '$($t2.reservadoTextoDRMs)'"
if ($SqlBanco -and $t2) {
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunities SET NumeroDMRs = 900, DataInicioDRMs = '2026-10-01', DataFimDRMs = '2026-10-31', ReservadoTextoDRMs = N'Central' WHERE Id = $($t2.id)" | Out-Null
    $c.id = $t2.id; $c.numeroDMRs = 901; $c.dataInicioDRMs = "2026-12-01"; $c.dataFimDRMs = $null; $c.reservadoTextoDRMs = ""
    $r = Chamar POST "$api/update" $c -perfil 2
    Conferir "T2: Executivo salva a aba sem apagar nem alterar os Dados do DRMS gravados pela Central" ($r.Status -eq 200 -and $r.Json.data.numeroDMRs -eq 900 -and "$($r.Json.data.dataInicioDRMs)" -like "2026-10-01*" -and "$($r.Json.data.dataFimDRMs)" -like "2026-10-31*" -and $r.Json.data.reservadoTextoDRMs -eq "Central") "status $($r.Status) '$($r.Json.data.numeroDMRs)' '$($r.Json.data.dataFimDRMs)' '$($r.Json.data.reservadoTextoDRMs)'"
}
if ($EmailHub) {
    $c = Completa "DRMS dados HUB" 1000 @((NovaSplit "Ana" 1000))
    $h2 = (Chamar POST "$api/create/submit" $c -usuario $EmailHub -perfil 3).Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $h2.id; numeroDMRs = 777; dataInicioDRMs = "2026-11-02"; dataFimDRMs = "2026-11-21"; reservadoTextoDRMs = "Texto da Central" }) -usuario $EmailHub -perfil 3
    Conferir "T2: Central grava os Dados do DRMS na submetida" ($r.Status -eq 200 -and $r.Json.data.numeroDMRs -eq 777 -and "$($r.Json.data.dataInicioDRMs)" -like "2026-11-02*" -and "$($r.Json.data.dataFimDRMs)" -like "2026-11-21*" -and $r.Json.data.reservadoTextoDRMs -eq "Texto da Central") "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $h2.id; numeroDMRs = 1; reservadoTextoDRMs = "Exec" }) -perfil 2
    $g = (Chamar GET "$api/get?id=$($h2.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "T2: Executivo chamando a API direto não altera os Dados do DRMS da Central" ($g.numeroDMRs -eq 777 -and $g.reservadoTextoDRMs -eq "Texto da Central") "status $($r.Status) '$($g.numeroDMRs)' '$($g.reservadoTextoDRMs)'"
}
Write-Host "51. Rodada 17/11: Excel em todos os anexos e limite de 15 MB"
$an51 = "$api/anexos"
$cfg = (Chamar GET "$an51/configuracao").Json.data
Conferir "T3: configuração aceita .xls e .xlsx e limita a 15 MB" ((@($cfg.extensoes) -contains ".xlsx") -and (@($cfg.extensoes) -contains ".xls") -and $cfg.tamanhoMaximoBytes -eq 15728640) "$(@($cfg.extensoes) -join ', ') $($cfg.tamanhoMaximoBytes)"
function Planilha([int]$bytes, [string]$tipo) {
    $b = New-Object byte[] $bytes; (New-Object Random 17).NextBytes($b)
    $ass = if ($tipo -eq "xls") { [byte[]](0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1) } else { [byte[]](0x50, 0x4B, 0x03, 0x04) }
    $ass.CopyTo($b, 0); , $b
}
function Hash([byte[]]$b) { [BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($b)).Replace("-", "") }
$t3 = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)T3 anexos Excel"; tipoRequisicao = "Oportunidade Local" }) -perfil 2).Json.data
$abas3 = @($cfg.tiposDasAbas)
# 23/11: o PAF draft aceita só .xlsm (passo 57); os casos de Excel e 15 MB usam o Proposta draft
$paf = @($abas3 | Where-Object { $_.codigo -eq "RSC_PROPOSTA_DRAFT" })[0]
$x14 = Planilha (14 * 1024 * 1024) "xlsx"
$r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($paf.id)" $x14 "Proposta draft 14MB.xlsx" $Email "2"
Conferir "T3: .xlsx de 14 MB no Proposta draft (Risco-DRMS) -> 200" ($r.Status -eq 200 -and $r.Json.data.id) "status $($r.Status) $($r.Texto)"
Write-Host "  Tamanho real da requisição do upload de 14 MB (multipart): $($r.Tamanho) bytes ($([math]::Round($r.Tamanho / 1MB, 3)) MB); arquivo: $($x14.Length) bytes"
if ($r.Status -eq 200) {
    $c = New-Object System.Net.Http.HttpClient; $c.DefaultRequestHeaders.Add("X-Debug-User-Email", $Email)
    $resp = $c.GetAsync("$an51/download?anexoId=$($r.Json.data.id)").Result; $baixado = $resp.Content.ReadAsByteArrayAsync().Result; $c.Dispose()
    Conferir "T3: download do .xlsx de 14 MB devolve o arquivo íntegro (SHA-256 igual) e o tipo do Excel" ([int]$resp.StatusCode -eq 200 -and (Hash $baixado) -eq (Hash $x14) -and "$($resp.Content.Headers.ContentType)" -like "*spreadsheetml*") "status $([int]$resp.StatusCode) $($baixado.Length) bytes $($resp.Content.Headers.ContentType)"
}
$r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($paf.id)" (Planilha 4096 "xls") "planilha antiga.xls" $Email "2"
Conferir "T3: .xls (formato antigo) -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$falso = [Text.Encoding]::UTF8.GetBytes("isto é um texto, não uma planilha. " * 20)
$r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($paf.id)" $falso "falso.xlsx" $Email "2"
Conferir "T3: texto renomeado para .xlsx -> 400 com a mensagem dos formatos" ($r.Status -eq 400 -and $r.Texto -match "Excel") "status $($r.Status) $($r.Texto)"
$r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($paf.id)" $falso "falso.xls" $Email "2"
Conferir "T3: texto renomeado para .xls -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($paf.id)" (Planilha (15 * 1024 * 1024) "xlsx") "limite 15MB.xlsx" $Email "2"
Conferir "T3: .xlsx de exatamente 15 MB -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($paf.id)" (Planilha (15 * 1024 * 1024 + 1) "xlsx") "acima 15MB.xlsx" $Email "2"
Conferir "T3: 15 MB + 1 byte -> 400 'O arquivo passa de 15 MB.'" ($r.Status -eq 400 -and $r.Texto -match "passa de 15 MB") "status $($r.Status) $($r.Texto)"
$r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($paf.id)" (Planilha (16 * 1024 * 1024) "xlsx") "16MB.xlsx" $Email "2"
Conferir "T3: .xlsx de 16 MB -> recusado (400, 413 ou conexão fechada)" ($r.Status -in 0, 400, 413) "status $($r.Status)"
foreach ($cod in @("IND_DCCS_RESULTADO", "ORC_PROPOSTA_FINAL", "RSC_MEMORANDO")) {
    $cat = @($abas3 | Where-Object { $_.codigo -eq $cod })[0]
    $r = Arquivo "$an51/upload?id=$($t3.id)&categoriaId=$($cat.id)" (Planilha 2048 "xlsx") "$cod.xlsx" $Email "2"
    Conferir "T3: Excel aceito no anexo $cod" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
}
if ($EmailHub) {
    $k3 = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)T3 KYC Excel"; tipoRequisicao = "Oportunidade Local" }) -usuario $EmailHub -perfil 3).Json.data
    foreach ($tp in $tipos) {
        $r = Arquivo "$an51/upload?id=$($k3.id)&categoriaId=$($tp.id)" (Planilha 2048 "xlsx") "kyc-$($tp.codigo).xlsx" $EmailHub "3"
        Conferir "T3: Excel aceito no KYC-BCK ($($tp.codigo))" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
    }
    $r = Arquivo "$an51/upload?id=$($k3.id)&categoriaId=$($tipos[0].id)" (Planilha 2048 "xls") "kyc.xls" $EmailHub "3"
    Conferir "T3: .xls aceito no KYC-BCK" ($r.Status -eq 200) "status $($r.Status)"
    $r = Arquivo "$an51/upload?id=$($k3.id)&categoriaId=$($tipos[0].id)" $falso "kyc-falso.xlsx" $EmailHub "3"
    Conferir "T3: falso .xlsx recusado no KYC-BCK" ($r.Status -eq 400) "status $($r.Status)"
}
Write-Host "52. Rodada 17/11: DCCS existente?"
$c = Completa "T5 DCCS Exec" 1000 @((NovaSplit "Ana" 1000)); $c.dccsExistente = "Não"
$t5 = (Chamar POST "$api/create/draft" $c -perfil 2).Json.data
Conferir "T5: Executivo responde DCCS existente? = Não (texto gravado)" ($t5 -and $t5.dccsExistente -eq "Não") "'$($t5.dccsExistente)'"
$r = Chamar POST "$api/update" ([ordered]@{ id = $t5.id; dccsExistente = "Sim" }) -perfil 2
Conferir "T5: Executivo troca para Sim" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Sim") "status $($r.Status) '$($r.Json.data.dccsExistente)'"
$r = Chamar POST "$api/update" ([ordered]@{ id = $t5.id; dccsExistente = "Talvez" }) -perfil 2
Conferir "T5: resposta fora de Sim/Não -> 400 id dccsExistente" ($r.Status -eq 400 -and (Ids $r) -contains "dccsExistente") "status $($r.Status) $((Ids $r) -join ', ')"
$lst5 = @((Chamar GET "$api/choiceOptions/get/byField?nomeInterno=DccsExistente").Json.data)
Conferir "T5: lista DccsExistente com Sim e Não (script 50)" ($lst5.Count -eq 2) "$($lst5.Count) opções"
$s5 = (Chamar POST "$api/create/submit" (Completa "T5 DCCS pos-submit" 1000 @((NovaSplit "Ana" 1000))) -perfil 2).Json.data
$r = Chamar POST "$api/update" ([ordered]@{ id = $s5.id; dccsExistente = "Sim" }) -perfil 2
Conferir "T5: Executivo responde a pergunta depois do submit (aba Independência)" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Sim") "status $($r.Status) $($r.Texto)"
if ($EmailHub) {
    $an52 = "$api/anexos"
    $cat52 = @((Chamar GET "$an52/configuracao").Json.data.tiposDasAbas | Where-Object { $_.codigo -eq "IND_DCCS_RESULTADO" })[0]
    $nenhuma = "Nenhuma das condições acima se aplica."
    $base52 = [ordered]@{ condicoesIndependencia = $nenhuma; statusDesc = "Finalizado"; statusSrm = "N/A"; clienteConstaDesc = $false }
    function Fim52($id, $extra) { $b = [ordered]@{ id = $id }; foreach ($k in $base52.Keys) { $b[$k] = $base52[$k] }; foreach ($k in $extra.Keys) { $b[$k] = $extra[$k] }; Chamar POST "$api/update" $b -usuario $EmailHub -perfil 3 }
    # Sim: Número DCCS e anexo DCCS - Resultado
    $h5 = (Chamar POST "$api/create/submit" (Completa "T5 Sim" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = Fim52 $h5.id ([ordered]@{ dccsExistente = "Sim"; statusDccs = "Finalizado" })
    Conferir "T5 Sim: finalizar sem Número DCCS e sem o anexo DCCS - Resultado -> 422 com os dois e, desde 27/11, com as descrições PT e EN" ($r.Status -eq 422 -and (Ids $r) -contains "numeroDCCs" -and (Ids $r) -contains "anexos" -and $r.Texto -match "DCCS - Resultado" -and (Ids $r) -contains "descricaoOportunidadePt" -and (Ids $r) -contains "descricaoOportunidadeIngles") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Fim52 $h5.id ([ordered]@{ dccsExistente = "Sim"; numeroDCCs = 5501; statusDccs = "Hub" })
    $r = Arquivo "$an52/upload?id=$($h5.id)&categoriaId=$($cat52.id)" $pdf "dccs-resultado.pdf" $EmailHub "3"
    Conferir "T5 Sim: anexo DCCS - Resultado enviado" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
    $r = Fim52 $h5.id ([ordered]@{ dccsExistente = "Sim"; numeroDCCs = 5501; statusDccs = "Finalizado" }); $i5 = Ids $r
    Conferir "T5 Sim (27/11): com Número DCCS e anexo, sem as descrições, Finalizado -> 422 só com as descrições PT e EN" ($r.Status -eq 422 -and $i5 -contains "descricaoOportunidadePt" -and $i5 -contains "descricaoOportunidadeIngles" -and -not ($i5 -contains "numeroDCCs")) "status $($r.Status) $($i5 -join ', ')"
    $r = Fim52 $h5.id ([ordered]@{ dccsExistente = "Sim"; numeroDCCs = 5501; descricaoOportunidadePt = "Serviço de consultoria"; descricaoOportunidadeIngles = "Consulting service"; statusDccs = "Finalizado" })
    Conferir "T5 Sim: com Número DCCS, anexo e as descrições, Finalizado -> 200 (sem exigir datas nem Analista)" ($r.Status -eq 200 -and $r.Json.data.statusDccs -eq "Finalizado") "status $($r.Status) $($r.Texto)"
    # Não: descrições PT e EN
    $n5 = (Chamar POST "$api/create/submit" (Completa "T5 Nao" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = Fim52 $n5.id ([ordered]@{ dccsExistente = "Não"; statusDccs = "Finalizado" })
    Conferir "T5 Não: finalizar sem as descrições -> 422 com PT e EN, sem Número DCCS nem anexo" ($r.Status -eq 422 -and (Ids $r) -contains "descricaoOportunidadePt" -and (Ids $r) -contains "descricaoOportunidadeIngles" -and -not ((Ids $r) -contains "numeroDCCs") -and -not ((Ids $r) -contains "anexos")) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Fim52 $n5.id ([ordered]@{ dccsExistente = "Não"; descricaoOportunidadePt = "Serviço de consultoria"; descricaoOportunidadeIngles = "Consulting service"; statusDccs = "Finalizado" })
    Conferir "T5 Não: com as duas descrições, Finalizado -> 200" ($r.Status -eq 200 -and $r.Json.data.statusDccs -eq "Finalizado") "status $($r.Status) $($r.Texto)"
    # Aba já Finalizada salva sem cobrar de novo (regra Finalizado só na passagem para Finalizado), também com a resposta trocada depois
    function Exec52($id, $extra) { $b = [ordered]@{ id = $id; condicoesIndependencia = $nenhuma; clienteConstaDesc = $false }; foreach ($k in $extra.Keys) { $b[$k] = $extra[$k] }; Chamar POST "$api/update" $b -perfil 2 }
    $r = Fim52 $s5.id ([ordered]@{ dccsExistente = "Não"; descricaoOportunidadePt = "Descrição PT"; descricaoOportunidadeIngles = "Description EN"; statusDccs = "Finalizado" })
    Conferir "T5: Central finaliza com Não a solicitação do Executivo" ($r.Status -eq 200 -and $r.Json.data.statusDccs -eq "Finalizado") "status $($r.Status) $($r.Texto)"
    $r = Exec52 $s5.id ([ordered]@{ dccsExistente = "não"; descricaoOportunidadePt = "Descrição PT ajustada"; descricaoOportunidadeIngles = "Description EN" })
    Conferir "T5: resposta em minúsculas é gravada como a opção da lista (Não)" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Não" -and $r.Json.data.descricaoOportunidadePt -eq "Descrição PT ajustada") "status $($r.Status) '$($r.Json.data.dccsExistente)' $($r.Texto)"
    $r = Exec52 $s5.id ([ordered]@{ dccsExistente = "SIM"; descricaoOportunidadePt = "Descrição PT ajustada"; descricaoOportunidadeIngles = "Description EN" })
    Conferir "T5: com a aba Finalizada, o Executivo troca a resposta e grava sem nova cobrança (resposta gravada como Sim)" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Sim" -and $r.Json.data.statusDccs -eq "Finalizado") "status $($r.Status) '$($r.Json.data.dccsExistente)' $($r.Texto)"
    # Condição marcada + Não: as duas regras
    $cn = (Chamar POST "$api/create/submit" (Completa "T5 condicao Nao" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = Fim52 $cn.id ([ordered]@{ condicoesIndependencia = "O serviço está relacionado a litígio ou disputa."; dccsExistente = "Não"; statusDccs = "Finalizado" })
    Conferir "T5 condição marcada + Não: 422 com as duas regras (dados do DCCS e descrições)" ($r.Status -eq 422 -and (Ids $r) -contains "numeroDCCs" -and (Ids $r) -contains "analistaDCCs" -and (Ids $r) -contains "descricaoOportunidadePt" -and (Ids $r) -contains "descricaoOportunidadeIngles") "status $($r.Status) $((Ids $r) -join ', ')"
    # Sem resposta (registro antigo): nada novo
    $sr = (Chamar POST "$api/create/submit" (Completa "T5 sem resposta" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = Fim52 $sr.id ([ordered]@{ statusDccs = "Finalizado" })
    Conferir "T5 sem resposta e sem condição: Finalizado -> 200 (nada novo exigido)" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
    # Trocar de Sim para Não e voltar não perde o que estava preenchido
    $tr = (Chamar POST "$api/create/submit" (Completa "T5 troca" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $tr.id; dccsExistente = "Sim"; numeroDCCs = 7788; dataInicioDCCs = "2026-11-03"; analistaDCCs = $PessoaValida; linkDccs = "https://dccs/7788" }) -usuario $EmailHub -perfil 3
    $r = Chamar POST "$api/update" ([ordered]@{ id = $tr.id; dccsExistente = "Não"; numeroDCCs = 7788; dataInicioDCCs = "2026-11-03"; analistaDCCs = $PessoaValida; linkDccs = "https://dccs/7788" }) -usuario $EmailHub -perfil 3
    Conferir "T5: trocar para Não mantém Número, data, Analista e Link do DCCS" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Não" -and $r.Json.data.numeroDCCs -eq 7788 -and $r.Json.data.analistaDCCs -eq $PessoaValida -and $r.Json.data.linkDccs -eq "https://dccs/7788") "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $tr.id; dccsExistente = "Sim"; numeroDCCs = 7788; dataInicioDCCs = "2026-11-03"; analistaDCCs = $PessoaValida; linkDccs = "https://dccs/7788" }) -usuario $EmailHub -perfil 3
    Conferir "T5: voltar para Sim encontra os dados do DCCS" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Sim" -and $r.Json.data.numeroDCCs -eq 7788) "status $($r.Status)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $tr.id; dccsExistente = "Não"; numeroDCCs = 1; analistaDCCs = "outro@teste.com" }) -perfil 2
    $g = (Chamar GET "$api/get?id=$($tr.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "T5: Número e Analista DCCS continuam só da Central (Executivo pela API não altera)" ($g.numeroDCCs -eq 7788 -and $g.analistaDCCs -eq $PessoaValida) "'$($g.numeroDCCs)' '$($g.analistaDCCs)'"
}
Write-Host "53. Rodada 17/11: Get to Green com Pricing e Orals"
$c = Completa "T6 Pricing Orals" 1000 @((NovaSplit "Ana" 1000))
$c.pricingQ1 = "Competitive"; $c.pricingQ2 = "Yes"; $c.pricingQ3 = "Not applicable or allowable"; $c.pricingQ4 = "No"; $c.pricingQ5 = "Yes"; $c.pricingQ6 = "Comentário do Pricing"; $c.pricingQ7 = "Ação do Pricing"
$c.oralsQ1 = "Not Yet Competitive"; $c.oralsQ2 = "No"; $c.oralsQ3 = "Yes"; $c.oralsQ4 = "No"; $c.oralsQ5 = "Comentário do Orals"; $c.oralsQ6 = "Ação do Orals"
$t6 = (Chamar POST "$api/create/draft" $c -perfil 2).Json.data
Conferir "T6: Pricing gravado e relido (Status, 4 respostas, Commentary e Action)" ($t6 -and $t6.pricingQ1 -eq "Competitive" -and $t6.pricingQ2 -eq "Yes" -and $t6.pricingQ3 -eq "Not applicable or allowable" -and $t6.pricingQ4 -eq "No" -and $t6.pricingQ5 -eq "Yes" -and $t6.pricingQ6 -eq "Comentário do Pricing" -and $t6.pricingQ7 -eq "Ação do Pricing") "$($t6.pricingQ1) $($t6.pricingQ3) $($t6.pricingQ7)"
Conferir "T6: Orals gravado e relido (Status, 3 respostas, Commentary e Action)" ($t6 -and $t6.oralsQ1 -eq "Not Yet Competitive" -and $t6.oralsQ2 -eq "No" -and $t6.oralsQ3 -eq "Yes" -and $t6.oralsQ4 -eq "No" -and $t6.oralsQ5 -eq "Comentário do Orals" -and $t6.oralsQ6 -eq "Ação do Orals") "$($t6.oralsQ1) $($t6.oralsQ6)"
$r = Chamar GET "$api/get?id=$($t6.id)"
Conferir "T6: reaberto pelo get, mesmos valores" ($r.Status -eq 200 -and $r.Json.data.pricingQ5 -eq "Yes" -and $r.Json.data.oralsQ4 -eq "No") "status $($r.Status)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $t6.id; pricingQ6 = ("x" * 1001) })
Conferir "T6: Commentary do Pricing com 1001 caracteres -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "pricingQ6") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/update" ([ordered]@{ id = $t6.id; oralsQ6 = ("á" * 1000) })
Conferir "T6: Action do Orals com 1000 caracteres acentuados grava" ($r.Status -eq 200 -and $r.Json.data.oralsQ6.Length -eq 1000) "status $($r.Status)"
$g6 = @((Chamar GET "$api/choiceOptions/get/byField?nomeInterno=G2G_Status").Json.data)
if ($g6.Count -gt 0) {
    $o = Completa "T6 status fora da lista" 1000 @((NovaSplit "Ana" 1000)); $o.oralsQ1 = "Status inventado"
    $r = Chamar POST "$api/create/submit" $o
    Conferir "T6: Status do Orals fora da lista G2G_Status -> 422 id oralsQ1" ($r.Status -eq 422 -and (Ids $r) -contains "oralsQ1") "status $($r.Status) $((Ids $r) -join ', ')"
}
$antigo = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)T6 registro antigo" })).Json.data
Conferir "T6: registro sem Pricing e Orals abre sem erro (campos vazios = Not Yet Evaluated na tela)" ($antigo -and -not $antigo.pricingQ1 -and -not $antigo.oralsQ1) "'$($antigo.pricingQ1)' '$($antigo.oralsQ1)'"
Write-Host "54. Rodada 17/11: Split Information, Assets e Growth Platforms"
$a7 = NovaSplit "Ana" 600; $a7.areAssetsInvolved = "Yes"; $a7.asset = @([ordered]@{ assetName = "Asset A"; directAssetServicesAmount = 100 })
$g7 = NovaSplit "Bia" 400; $g7.includesGrowthPlatforms = "Yes"; $g7.growthPlatforms = @([ordered]@{ growthPlatformsProduct = "Produto G" })
$r = Chamar POST "$api/create/submit" (Completa "T7 split" 1000 @($a7, $g7))
$ids7 = Ids $r
Conferir "T7: Asset sem Indirect Asset Services Amount -> 422 em splits[0].asset[0].indirectAssetServicesAmount" ($r.Status -eq 422 -and $ids7 -contains "splits[0].asset[0].indirectAssetServicesAmount") "status $($r.Status) $($ids7 -join ', ')"
Conferir "T7: Growth Platforms sem Percentage e sem Resell Deal -> 422 nos dois" ($ids7 -contains "splits[1].growthPlatforms[0].percentage" -and $ids7 -contains "splits[1].growthPlatforms[0].resellDeal") "$($ids7 -join ', ')"
$r = Chamar POST "$api/create/draft" (Completa "T7 split rascunho" 1000 @($a7, $g7))
Conferir "T7: rascunho com item incompleto salva (obrigatórios só no submit)" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$a7.asset = @([ordered]@{ assetName = "Asset A"; indirectAssetServicesAmount = 0; directAssetServicesAmount = 100 })
$g7.growthPlatforms = @([ordered]@{ growthPlatformsProduct = "Produto G"; percentage = 25; resellDeal = "No" })
$r = Chamar POST "$api/create/submit" (Completa "T7 split completa" 1000 @($a7, $g7))
Conferir "T7: com os obrigatórios do Júpiter (Indirect = 0 vale) -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$sp7 = @($r.Json.data.splits)
Conferir "T7: itens relidos (Indirect, Percentage e Resell Deal No relido como Not Resell, 23/11)" ($sp7[0].asset[0].indirectAssetServicesAmount -eq 0 -and $sp7[1].growthPlatforms[0].percentage -eq 25 -and $sp7[1].growthPlatforms[0].resellDeal -eq "Not Resell") "$($sp7[0].asset[0].indirectAssetServicesAmount) $($sp7[1].growthPlatforms[0].percentage) $($sp7[1].growthPlatforms[0].resellDeal)"
$g7.growthPlatforms = @([ordered]@{ growthPlatformsProduct = "Produto G"; percentage = 101; resellDeal = "No" })
$r = Chamar POST "$api/create/draft" (Completa "T7 percentual" 1000 @($a7, $g7))
Conferir "T7: Percentage acima de 100 -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "splits[1].growthPlatforms[0].percentage") "status $($r.Status) $((Ids $r) -join ', ')"
Write-Host "55. Rodada 17/11: Responsável Hub com leitura e escrita"
# Cria 3 usuários de teste (t8.*@teste.com) no banco: só no LocalDB; o -Limpar os retira
$usuariosT8 = @("t8.central.b@teste.com", "t8.central.c@teste.com", "t8.executivo.b@teste.com")
if ($EmailHub -and $SqlBanco -and $SqlServidor -like "(localdb)*") {
    $cB = $usuariosT8[0]; $cC = $usuariosT8[1]; $eB = $usuariosT8[2]
    $sqlU = "SET NOCOUNT ON; " + ((@(@($cB, 3), @($cC, 3), @($eB, 2)) | ForEach-Object {
        "IF NOT EXISTS (SELECT 1 FROM [Identity].[User] WHERE Email = N'$($_[0])') INSERT [Identity].[User] (Email, Name) VALUES (N'$($_[0])', N'$($_[0])'); " +
        "INSERT [Identity].[UserSystemProfile] (UserId, SystemProfileId) SELECT u.UserID, $($_[1]) FROM [Identity].[User] u WHERE u.Email = N'$($_[0])' AND NOT EXISTS (SELECT 1 FROM [Identity].[UserSystemProfile] p WHERE p.UserId = u.UserID AND p.SystemProfileId = $($_[1]));" }) -join " ")
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q $sqlU | Out-Null
    function Resp($id, $email) { Chamar POST "$api/update" ([ordered]@{ id = $id; analistaAtendimentoNome = $email; analistaAtendimentoEmail = $email }) -usuario $EmailHub -perfil 3 }
    function NaLista($email, $perfil, $id) { @((Chamar GET "$api/list/byUserAccess?termo=$id&pageSize=50" -usuario $email -perfil $perfil).Json.data | Where-Object { $_.id -eq $id })[0] }
    $x8 = (Chamar POST "$api/create/submit" (Completa "T8 responsavel" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    # Desde 05/12 a Central e o Administrador veem todas: o acesso pela solicitação (Responsável Hub) é conferido com o cabeçalho de perfil comum (2)
    Conferir "T8 antes: B sem relação e sem a visão total (perfil comum) não vê X (get 404 e fora da listagem)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cB -perfil 2).Status -eq 404 -and -not (NaLista $cB 2 $x8.id)) ""
    Conferir "T8 antes: B entrando como Central vê X sem relação (visão total, 05/12)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cB -perfil 3).Status -eq 200 -and (NaLista $cB 3 $x8.id)) ""
    $r = Resp $x8.id $cB
    Conferir "T8: Central A atribui X a B no Responsável Hub" ($r.Status -eq 200 -and $r.Json.data.analistaAtendimentoEmail -eq $cB) "status $($r.Status) $($r.Texto)"
    Conferir "T8: B vê e edita X como Responsável Hub também sem a visão total (perfil comum)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cB -perfil 2).Status -eq 200 -and (NaLista $cB 2 $x8.id).podeEditarAbas -eq $true) ""
    # Daqui até a troca do responsável, B entra como Central (3): os passos conferem o que a Central grava (com a visão total junto)
    $item = NaLista $cB 3 $x8.id
    Conferir "T8: B vê X na listagem, com o lápis (podeEditarAbas)" ($item -and $item.podeEditarAbas -eq $true) "$($item | ConvertTo-Json -Compress -Depth 2)"
    $r = Chamar GET "$api/get?id=$($x8.id)" -usuario $cB -perfil 3
    Conferir "T8: B abre X (Detalhes e Editar)" ($r.Status -eq 200) "status $($r.Status)"
    # A tela envia o corpo inteiro (inclusive o Responsável Hub); a API grava o que vier, então o corpo parcial também leva o responsável
    $r = Chamar POST "$api/update" ([ordered]@{ id = $x8.id; analistaAtendimentoNome = $cB; analistaAtendimentoEmail = $cB; solicitacaoBCK = "BCK-T8"; statusBck = "Hub"; statusAtendimento = "Em atendimento"; reservadoTextoDESCSRM = "Texto do responsável" }) -usuario $cB -perfil 3
    Conferir "T8: B (Central) salva campos e status só da Central" ($r.Status -eq 200 -and $r.Json.data.solicitacaoBCK -eq "BCK-T8" -and $r.Json.data.statusBck -eq "Hub" -and $r.Json.data.reservadoTextoDESCSRM -eq "Texto do responsável") "status $($r.Status) $($r.Texto)"
    $kyc8 = @((Chamar GET "$api/anexos/configuracao").Json.data.tipos)[0]
    $r = Arquivo "$api/anexos/upload?id=$($x8.id)&categoriaId=$($kyc8.id)" $pdf "t8-bck.pdf" $cB "3"
    Conferir "T8: B envia anexo do KYC-BCK" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
    $anexo8 = $r.Json.data.id
    $r = Chamar GET "$api/anexos/list?id=$($x8.id)" -usuario $cB -perfil 3
    Conferir "T8: B lista os anexos" ($r.Status -eq 200 -and @($r.Json.data).Count -ge 1) "status $($r.Status)"
    $r = Chamar POST "$api/comentarios/add?id=$($x8.id)" ([ordered]@{ comentario = "Comentário do Responsável Hub" }) -usuario $cB -perfil 3
    Conferir "T8: B comenta" ($r.Status -in 200, 201) "status $($r.Status) $($r.Texto)"
    $fim8 = [ordered]@{ id = $x8.id; analistaAtendimentoNome = $cB; analistaAtendimentoEmail = $cB; solicitacaoBCK = "BCK-T8"; statusBck = "Hub"; condicoesIndependencia = "Nenhuma das condições acima se aplica."; statusDesc = "Finalizado"; statusSrm = "N/A"; clienteConstaDesc = $false; statusDccs = "Finalizado" }
    $r = Chamar POST "$api/update" $fim8 -usuario $cB -perfil 3
    Conferir "T8: B finaliza a aba Independência (perfil Central)" ($r.Status -eq 200 -and $r.Json.data.statusDccs -eq "Finalizado") "status $($r.Status) $($r.Texto)"
    Conferir "T8: a lista de Team Member de X não ganhou linha" (@((Chamar GET "$api/get?id=$($x8.id)" -usuario $EmailHub -perfil 3).Json.data.teamMembers).Count -eq 0) ""
    $fn8 = { param($u) ((& sqlcmd -S $SqlServidor -E -d $SqlBanco -h -1 -W -Q "SET NOCOUNT ON; IF OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%AnalistaAtendimentoEmail%' SELECT COUNT(*) FROM HUB.fn_GetOpportunitiesByUserAccess(N'$u') WHERE Id = $($x8.id) ELSE SELECT -1") | Select-Object -First 1).Trim() }
    $fB = & $fn8 $cB
    if ($fB -ne "-1") { Conferir "T8: função do banco igual à API (B vê X como Responsável Hub)" ($fB -eq "1") "função: $fB" }
    # Troca do responsável de B para C
    $r = Resp $x8.id $cC
    Conferir "T8: troca do Responsável Hub de B para C" ($r.Status -eq 200 -and $r.Json.data.analistaAtendimentoEmail -eq $cC) "status $($r.Status)"
    Conferir "T8: C passa a ver e editar X (pela solicitação, sem a visão total)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cC -perfil 2).Status -eq 200 -and (NaLista $cC 2 $x8.id).podeEditarAbas -eq $true) ""
    Conferir "T8: B sem a visão total perde o acesso (get 404, fora da listagem, update 404, anexo e comentários 404)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cB -perfil 2).Status -eq 404 -and -not (NaLista $cB 2 $x8.id) -and (Chamar POST "$api/update" ([ordered]@{ id = $x8.id; solicitacaoBCK = "B-depois" }) -usuario $cB -perfil 2).Status -eq 404 -and (Chamar GET "$api/anexos/list?id=$($x8.id)" -usuario $cB -perfil 2).Status -eq 404 -and (Chamar GET "$api/comentarios/list?id=$($x8.id)" -usuario $cB -perfil 2).Status -eq 404) ""
    $r = Chamar GET "$api/anexos/download?anexoId=$anexo8" -usuario $cB -perfil 2
    Conferir "T8: B sem a visão total não baixa mais o anexo pelo id (404)" ($r.Status -eq 404) "status $($r.Status)"
    Conferir "T8: B entrando como Central continua vendo X e o anexo (visão total, 05/12)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cB -perfil 3).Status -eq 200 -and (Chamar GET "$api/anexos/download?anexoId=$anexo8" -usuario $cB -perfil 3).Status -eq 200) ""
    $fB2 = & $fn8 $cB; $fC = & $fn8 $cC
    if ($fB2 -ne "-1") { Conferir "T8: função do banco igual à API depois da troca (B 0, C 1)" ($fB2 -eq "0" -and $fC -eq "1") "B $fB2 C $fC" }
    # Responsável Hub que também é Team Member Read-Only: prevalece leitura e escrita
    $r = Chamar POST "$api/update" ([ordered]@{ id = $x8.id; analistaAtendimentoNome = $cB; analistaAtendimentoEmail = $cB; teamMembers = @([ordered]@{ usuarioEmail = $cB; usuarioNome = "B"; papelOportunidade = "None"; acessoOportunidade = "Read-Only" }) }) -usuario $EmailHub -perfil 3
    Conferir "T8 preparo: B volta a Responsável e entra como Team Member Read-Only" ($r.Status -eq 200 -and @($r.Json.data.teamMembers).Count -eq 1) "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $x8.id; reservadoTextoDESCSRM = "RW prevalece" }) -usuario $cB -perfil 2
    Conferir "T8: Responsável Hub + Team Member Read-Only, sem a visão total (perfil comum): prevalece leitura e escrita" ($r.Status -eq 200 -and $r.Json.data.reservadoTextoDESCSRM -eq "RW prevalece") "status $($r.Status) $($r.Texto)"
    $null = Resp $x8.id $cC
    $r = Chamar POST "$api/update" ([ordered]@{ id = $x8.id; reservadoTextoDESCSRM = "RO" }) -usuario $cB -perfil 2
    Conferir "T8: deixando de ser responsável, B sem a visão total fica só com o Team Member Read-Only (vê, não altera -> 409)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cB -perfil 2).Status -eq 200 -and $r.Status -eq 409) "status $($r.Status)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $x8.id; reservadoTextoDESCSRM = "RO com visão total" }) -usuario $cB -perfil 3
    Conferir "T8: B entrando como Central com Team Member Read-Only: a visão total prevalece, como as outras regras (altera -> 200)" ($r.Status -eq 200 -and $r.Json.data.reservadoTextoDESCSRM -eq "RO com visão total") "status $($r.Status) $($r.Texto)"
    # Responsável Hub com perfil Executivo: edita como Executivo
    $y8 = (Chamar POST "$api/create/submit" (Completa "T8 responsavel executivo" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $null = Resp $y8.id $eB
    $r = Chamar POST "$api/update" ([ordered]@{ id = $y8.id; solicitacaoBCK = "EXEC-T8"; statusBck = "Finalizado"; reservadoTextoDESCSRM = "Texto do executivo" }) -usuario $eB -perfil 2
    Conferir "T8: Responsável Hub Executivo edita como Executivo (campos só da Central mantidos)" ($r.Status -eq 200 -and -not $r.Json.data.solicitacaoBCK -and -not $r.Json.data.statusBck -and $r.Json.data.reservadoTextoDESCSRM -eq "Texto do executivo") "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $y8.id; analistaAtendimentoNome = "Outro"; analistaAtendimentoEmail = "outro.t8@teste.com" }) -usuario $eB -perfil 2
    $g8 = (Chamar GET "$api/get?id=$($y8.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "T8: Executivo não troca o Responsável Hub pela API (campo só da Central)" ($g8.analistaAtendimentoEmail -eq $eB) "'$($g8.analistaAtendimentoEmail)'"
    $r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)T8 auto atribuicao"; analistaAtendimentoNome = $cC; analistaAtendimentoEmail = $cC }) -perfil 2
    Conferir "T8: Executivo não grava Responsável Hub na criação (não dá acesso a outra pessoa; C conferido sem a visão total)" ($r.Status -eq 201 -and -not $r.Json.data.analistaAtendimentoEmail -and (Chamar GET "$api/get?id=$($r.Json.data.id)" -usuario $cC -perfil 2).Status -eq 404) "status $($r.Status) '$($r.Json.data.analistaAtendimentoEmail)'"
    # Exportação e contadores, Executivo no submit, KYC-BCK do Responsável Executivo, excluída, responsável limpo, maiúsculas
    $null = Resp $x8.id $cC
    $ex8 = @((Chamar GET "$api/list/byUserAccess/exportar?termo=$($x8.id)" -usuario $cC -perfil 2).Json.data | Where-Object { $_.id -eq $x8.id })
    $rs8 = (Chamar GET "$api/list/byUserAccess/resumo?termo=$($x8.id)" -usuario $cC -perfil 2).Json.data
    Conferir "T8: exportação e contadores do Responsável incluem X (sem a visão total)" ($ex8.Count -eq 1 -and $rs8.total -ge 1) "export $($ex8.Count) total $($rs8.total)"
    $cs = Completa "T8 submit executivo" 1000 @((NovaSplit "Ana" 1000)); $cs.analistaAtendimentoNome = $cC; $cs.analistaAtendimentoEmail = $cC
    $r = Chamar POST "$api/create/submit" $cs -perfil 2
    Conferir "T8: Executivo não grava Responsável Hub no create/submit (C sem a visão total não ganha acesso)" ($r.Status -eq 200 -and -not $r.Json.data.analistaAtendimentoEmail -and (Chamar GET "$api/get?id=$($r.Json.data.id)" -usuario $cC -perfil 2).Status -eq 404) "status $($r.Status) '$($r.Json.data.analistaAtendimentoEmail)'"
    $r = Arquivo "$api/anexos/upload?id=$($y8.id)&categoriaId=$($kyc8.id)" $pdf "t8-exec.pdf" $eB "2"
    Conferir "T8: Responsável Hub Executivo não envia anexo do KYC-BCK (403, só o HUB)" ($r.Status -eq 403) "status $($r.Status)"
    $z8 = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)T8 excluida"; analistaAtendimentoNome = $cB; analistaAtendimentoEmail = $cB }) -usuario $EmailHub -perfil 3).Json.data
    Conferir "T8 preparo: rascunho da Central com B como Responsável" ($z8 -and $z8.analistaAtendimentoEmail -eq $cB -and (Chamar GET "$api/get?id=$($z8.id)" -usuario $cB -perfil 3).Status -eq 200) ""
    $null = Chamar POST "$api/delete?id=$($z8.id)" -usuario $EmailHub -perfil 3
    Conferir "T8: solicitação excluída não abre para o Responsável (404)" ((Chamar GET "$api/get?id=$($z8.id)" -usuario $cB -perfil 3).Status -eq 404) ""
    $r = Chamar POST "$api/update" ([ordered]@{ id = $x8.id; analistaAtendimentoNome = $null; analistaAtendimentoEmail = $null }) -usuario $EmailHub -perfil 3
    Conferir "T8: Responsável Hub limpo: C sem a visão total perde o acesso e ninguém ganha" ($r.Status -eq 200 -and -not $r.Json.data.analistaAtendimentoEmail -and (Chamar GET "$api/get?id=$($x8.id)" -usuario $cC -perfil 2).Status -eq 404) "status $($r.Status)"
    $null = Resp $x8.id $cC.ToUpper()
    Conferir "T8: e-mail do Responsável com maiúsculas diferentes casa (collation sem diferença de maiúsculas; C sem a visão total)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $cC -perfil 2).Status -eq 200) ""
    $r = Resp $x8.id "  $cC "
    Conferir "T8: e-mail do Responsável com espaço nas pontas é gravado sem o espaço e casa (C sem a visão total)" ($r.Status -eq 200 -and $r.Json.data.analistaAtendimentoEmail -eq $cC -and (Chamar GET "$api/get?id=$($x8.id)" -usuario $cC -perfil 2).Status -eq 200) "'$($r.Json.data.analistaAtendimentoEmail)'"
    # Usuário sem relação, chamada direta à API
    $sem = $OutroEmail
    Conferir "T8: usuário sem relação continua sem acesso (get, update, anexos, comentários e listagem)" ((Chamar GET "$api/get?id=$($x8.id)" -usuario $sem).Status -eq 404 -and (Chamar POST "$api/update" ([ordered]@{ id = $x8.id; reservadoTextoDESCSRM = "x" }) -usuario $sem).Status -eq 404 -and (Chamar GET "$api/anexos/list?id=$($x8.id)" -usuario $sem).Status -eq 404 -and (Chamar GET "$api/comentarios/list?id=$($x8.id)" -usuario $sem).Status -eq 404 -and -not (NaLista $sem "" $x8.id)) ""
} else { Write-Host "  PULADO 55: informe -EmailHub e -SqlBanco no LocalDB (cria usuários de teste)" -ForegroundColor Yellow }
Write-Host "56. Rodada 23/11: IMO/SGO None (script 53) e anexo da calculadora de risco (script 54)"
$o = @((Chamar GET "$api/choiceOptions/get/byField?nomeInterno=IMO_SGO").Json.data | ForEach-Object { $_.opcao })
Conferir "IMO_SGO tem None e não tem one (script 53)" (($o -ccontains "None") -and -not ($o -ccontains "one")) ($o -join ", ")
$c56 = Completa "IMO None" 1000 @((NovaSplit "Ana" 1000)); $c56.imoSgo = "None"
$r = Chamar POST "$api/create/submit" $c56
Conferir "submit com IMO/SGO None -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$c56 = Completa "IMO one" 1000 @((NovaSplit "Ana" 1000)); $c56.imoSgo = "one"
$r = Chamar POST "$api/create/submit" $c56
Conferir "submit com IMO/SGO one (fora da lista) -> 422 id imoSgo" ($r.Status -eq 422 -and (Ids $r) -contains "imoSgo") "status $($r.Status) $((Ids $r) -join ', ')"
$cfg = (Chamar GET "$api/anexos/configuracao").Json.data
$calc = @($cfg.tiposDasAbas | Where-Object { $_.codigo -eq "RSC_CALCULADORA_RISCO" })
Conferir "tipo Calculadora de risco (aplicável T&T) na aba RISCO, opcional (script 54)" ($calc.Count -eq 1 -and $calc[0].aba -eq "RISCO" -and $calc[0].nome -eq "Calculadora de risco (aplicável T&T)") (($calc | ConvertTo-Json -Compress))
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Calculadora" })
$x56 = $r.Json.data
$r = Arquivo "$api/anexos/upload?id=$($x56.id)&categoriaId=$($calc[0].id)" (Planilha 2048 "xlsx") "calculadora.xlsx"
Conferir "anexo .xlsx na Calculadora de risco -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"

Write-Host "57. Rodada 23/11: PAF draft só em Excel com macros (.xlsm)"
$cfg57 = (Chamar GET "$api/anexos/configuracao").Json.data
$paf57 = @($cfg57.tiposDasAbas | Where-Object { $_.codigo -eq "RSC_PAF_DRAFT" })[0]
$prop57 = @($cfg57.tiposDasAbas | Where-Object { $_.codigo -eq "RSC_PROPOSTA_DRAFT" })[0]
Conferir "configuração: PAF draft só com .xlsm e a mensagem própria" ((@($paf57.extensoes) -join ",") -eq ".xlsm" -and $paf57.mensagemFormato -match "xlsm") "$(@($paf57.extensoes) -join ',') | $($paf57.mensagemFormato)"
Conferir "configuração: outros tipos e o KYC-BCK sem .xlsm" (-not (@($prop57.extensoes) -contains ".xlsm") -and (@($prop57.extensoes) -contains ".xlsx") -and -not (@($cfg57.extensoes) -contains ".xlsm")) "$(@($prop57.extensoes) -join ',') | $(@($cfg57.extensoes) -join ',')"
$x57 = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)PAF xlsm"; tipoRequisicao = "Oportunidade Local" }) -perfil 2).Json.data
$xlsm = Planilha 4096 "xlsx"
$r = Arquivo "$an51/upload?id=$($x57.id)&categoriaId=$($paf57.id)" $xlsm "PAF draft.xlsm" $Email "2"
Conferir "PAF draft: .xlsm -> 200 com o tipo do Excel com macros" ($r.Status -eq 200 -and $r.Json.data.contentType -match "macroEnabled") "status $($r.Status) $($r.Json.data.contentType) $($r.Texto)"
if ($r.Status -eq 200) {
    $c = New-Object System.Net.Http.HttpClient; $c.DefaultRequestHeaders.Add("X-Debug-User-Email", $Email)
    $resp = $c.GetAsync("$an51/download?anexoId=$($r.Json.data.id)").Result; $baixado = $resp.Content.ReadAsByteArrayAsync().Result; $c.Dispose()
    Conferir "PAF draft: download do .xlsm íntegro" ([int]$resp.StatusCode -eq 200 -and (Hash $baixado) -eq (Hash $xlsm)) "status $([int]$resp.StatusCode)"
}
$r = Arquivo "$an51/upload?id=$($x57.id)&categoriaId=$($paf57.id)" (Planilha 4096 "xlsx") "PAF draft.xlsx" $Email "2"
Conferir "PAF draft: .xlsx -> 400 'Envie a PAF draft em Excel com macros (.xlsm).'" ($r.Status -eq 400 -and $r.Texto -match "Excel com macros") "status $($r.Status) $($r.Texto)"
$r = Arquivo "$an51/upload?id=$($x57.id)&categoriaId=$($paf57.id)" (Planilha 4096 "xls") "PAF draft.xlsm" $Email "2"
Conferir "PAF draft: .xlsm com assinatura de .xls (falso) -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Arquivo "$an51/upload?id=$($x57.id)&categoriaId=$($paf57.id)" ([Text.Encoding]::UTF8.GetBytes("%PDF-1.4 teste")) "PAF draft.pdf" $Email "2"
Conferir "PAF draft: .pdf -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Arquivo "$an51/upload?id=$($x57.id)&categoriaId=$($prop57.id)" (Planilha 4096 "xlsx") "proposta.xlsm" $Email "2"
Conferir "Proposta draft: .xlsm -> 400 com a mensagem dos formatos padrão" ($r.Status -eq 400 -and $r.Texto -match "PDF, JPG, PNG") "status $($r.Status) $($r.Texto)"
$r = Chamar GET "$an51/list?id=$($x57.id)"
Conferir "lista traz o .xlsm do PAF draft" (@($r.Json.data | Where-Object { $_.nomeArquivo -eq "PAF draft.xlsm" }).Count -eq 1) ""

Write-Host "58. Rodada 23/11: DCCS existente? = Sim, o Executivo informa o Número DCCS (até a Central finalizar o DCCS)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 123; dataInicioDCCs = "2026-11-01"; analistaDCCs = "x@teste.com" }) -perfil 2
$d58 = $r.Json.data
Conferir "Executivo: Sim e Número no mesmo salvar grava o número; datas e Analista DCCS não" ($r.Status -eq 201 -and $d58.numeroDCCs -eq 123 -and -not $d58.dataInicioDCCs -and -not $d58.analistaDCCs) "status $($r.Status) num=$($d58.numeroDCCs) ini=$($d58.dataInicioDCCs) an=$($d58.analistaDCCs)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $d58.id; tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Não"; numeroDCCs = 456 }) -perfil 2
Conferir "Executivo: com Não o Número DCCS enviado é ignorado e o gravado fica" ($r.Status -eq 200 -and $r.Json.data.numeroDCCs -eq 123) "status $($r.Status) num=$($r.Json.data.numeroDCCs)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $d58.id; tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; numeroDCCs = 789 }) -perfil 2
Conferir "Executivo: com Não e o número gravado, a resposta e o número ficam (só a Central troca, 24/11)" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Não" -and $r.Json.data.numeroDCCs -eq 123) "status $($r.Status) resp=$($r.Json.data.dccsExistente) num=$($r.Json.data.numeroDCCs)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $d58.id; tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 321 }) -perfil 2
Conferir "Executivo: não volta para Sim nem troca o número (Não com número gravado, 24/11)" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Não" -and $r.Json.data.numeroDCCs -eq 123) "status $($r.Status) resp=$($r.Json.data.dccsExistente) num=$($r.Json.data.numeroDCCs)"
if ($SqlBanco) {
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunities SET StatusDccs = N'Finalizado' WHERE Id = $($d58.id)" | Out-Null
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d58.id; tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 999 }) -perfil 2
    Conferir "Executivo: DCCS Finalizado pela Central, o Número DCCS não muda" ($r.Status -eq 200 -and $r.Json.data.numeroDCCs -eq 123) "status $($r.Status) num=$($r.Json.data.numeroDCCs)"
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunities SET StatusDccs = N'N/A' WHERE Id = $($d58.id)" | Out-Null
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d58.id; tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 998 }) -perfil 2
    Conferir "Executivo: DCCS N/A, o Número DCCS não muda" ($r.Status -eq 200 -and $r.Json.data.numeroDCCs -eq 123) "status $($r.Status) num=$($r.Json.data.numeroDCCs)"
} else { Write-Host "  PULADO DCCS Finalizado: informe -SqlBanco" -ForegroundColor Yellow }
if ($EmailHub) {
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d58.id; tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Não"; numeroDCCs = 555; dataInicioDCCs = "2026-11-02"; analistaDCCs = "hub@teste.com"; statusDccs = "Hub" }) -usuario $EmailHub -perfil 3
    Conferir "Central: com Não grava Número, data e Analista DCCS" ($r.Status -eq 200 -and $r.Json.data.numeroDCCs -eq 555 -and $r.Json.data.analistaDCCs -eq "hub@teste.com") "status $($r.Status) num=$($r.Json.data.numeroDCCs) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d58.id; tituloOportunidade = "$($Prefixo)DCCS 23-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Não"; numeroDCCs = 0 }) -perfil 2
    $g = Chamar GET "$api/get?id=$($d58.id)"
    Conferir "Executivo: trocar a resposta não apaga o Número, as datas nem o Analista da Central" ($g.Json.data.numeroDCCs -eq 555 -and $g.Json.data.analistaDCCs -eq "hub@teste.com") "num=$($g.Json.data.numeroDCCs) an=$($g.Json.data.analistaDCCs)"
}

Write-Host "59. Rodada 23/11: Growth Platforms como no Júpiter (Resell e Not Resell, Commission/Referral Deal, Duration, Purchase Price)"
function Gp59($item) { $s = NovaSplit "Gabi" 1000; $s.includesGrowthPlatforms = "Yes"; $s.growthPlatforms = @($item); Completa "GP 23-11" 1000 @($s) }
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell" }))
Conferir "Resell sem Total Resell Contract Duration -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "splits[0].growthPlatforms[0].totalResellContractDuration") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell"; totalResellContractDuration = "3"; referralDeal = "Yes" }))
Conferir "Resell com Commission/Referral Deal = Yes sem o Fee -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "splits[0].growthPlatforms[0].referralFee") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell"; totalResellContractDuration = "One-time"; referralDeal = "No" }))
Conferir "Resell com Commission/Referral Deal = No sem o Purchase Price -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "splits[0].growthPlatforms[0].totalResellPurchasePrice") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell"; totalResellContractDuration = "10"; referralDeal = "No"; totalResellPurchasePrice = 0 }))
Conferir "Resell, No e Purchase Price 0 -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell"; totalResellContractDuration = "2"; referralDeal = "Yes"; referralFee = 15 }))
Conferir "Resell, Yes e Fee -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell"; totalResellContractDuration = "2" }))
Conferir "Resell sem resposta no Commission/Referral Deal -> 422 (obrigatória com Resell, 24/11)" ($r.Status -eq 422 -and (Ids $r) -contains "splits[0].growthPlatforms[0].referralDeal") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Not Resell" }))
Conferir "Not Resell só com Product e Percentage -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$n59 = $r.Json.data
$r = Chamar POST "$api/create/draft" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Talvez" }))
Conferir "Resell Deal fora da lista -> 400" ($r.Status -eq 400) "status $($r.Status)"
$r = Chamar POST "$api/create/draft" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Yes" }))
Conferir "Resell Deal Yes (texto antigo) aceito e relido como Resell" ($r.Status -eq 201 -and $r.Json.data.splits[0].growthPlatforms[0].resellDeal -eq "Resell") "status $($r.Status) $($r.Json.data.splits[0].growthPlatforms[0].resellDeal)"
if ($SqlBanco -and $EmailHub -and $n59) {
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunitySplit SET GrowthPlatformsJson = REPLACE(GrowthPlatformsJson, N'Not Resell', N'No') WHERE HUBOpportunityId = $($n59.id)" | Out-Null
    $g = (Chamar GET "$api/get?id=$($n59.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "gravado No (antigo) volta como Not Resell" ($g.splits[0].growthPlatforms[0].resellDeal -eq "Not Resell") "$($g.splits[0].growthPlatforms[0].resellDeal)"
    $g.reservadoTextoDESCSRM = "HUB salva outra aba"
    $r = Chamar POST "$api/update" $g -usuario $EmailHub -perfil 3
    Conferir "HUB salva outra aba da submetida com Growth Platforms antigo -> 200 (a conversão não conta como alteração da aba 1)" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
}

Write-Host "60. Rodada 23/11: GUP correta (se divergente), informada pelo Executivo (script 55)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)GUP informada"; tipoRequisicao = "Oportunidade Local"; gupInformada = ("G" * 255) }) -perfil 2
$g60 = $r.Json.data
Conferir "Executivo grava a GUP informada com 255 caracteres -> 201" ($r.Status -eq 201 -and $g60.gupInformada.Length -eq 255) "status $($r.Status)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $g60.id; tituloOportunidade = "$($Prefixo)GUP informada"; gupInformada = ("G" * 256) }) -perfil 2
Conferir "GUP informada com 256 caracteres -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "gupInformada") "status $($r.Status)"
$s60 = Completa "GUP informada submetida" 1000 @((NovaSplit "Ana" 1000)); $s60.gupInformada = "GUP Antiga SA"
$r = Chamar POST "$api/create/submit" $s60
$sub60 = $r.Json.data
Conferir "submit com a GUP informada -> 200" ($r.Status -eq 200 -and $sub60.gupInformada -eq "GUP Antiga SA") "status $($r.Status) $($r.Texto)"
$c60 = (Chamar GET "$api/get?id=$($sub60.id)").Json.data
$c60.gupInformada = "GUP Correta SA"
$r = Chamar POST "$api/update" $c60
Conferir "Executivo altera a GUP informada na submetida (aba KYC-BCK) -> 200" ($r.Status -eq 200 -and $r.Json.data.gupInformada -eq "GUP Correta SA") "status $($r.Status) $($r.Texto)"
Conferir "GUP do cadastro não muda com a GUP informada" ($r.Json.data.gup -eq $c60.gup) "$($r.Json.data.gup) / $($c60.gup)"
if ($EmailHub) {
    $h60 = (Chamar GET "$api/get?id=$($sub60.id)" -usuario $EmailHub -perfil 3).Json.data
    if ($h60) {
        $h60.gupInformada = "GUP validada pelo HUB"
        $r = Chamar POST "$api/update" $h60 -usuario $EmailHub -perfil 3
        Conferir "Central altera só a GUP informada da submetida -> 200 (não conta como alteração da aba 1)" ($r.Status -eq 200 -and $r.Json.data.gupInformada -eq "GUP validada pelo HUB") "status $($r.Status) $($r.Texto)"
    }
}

Write-Host "61. Rodada 24/11: DCCS: Link só da Central; com Não e o Número da Central, só a Central troca a resposta"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)DCCS 24-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Não"; linkDccs = "https://dccs/executivo" }) -perfil 2
$d61 = $r.Json.data
Conferir "Executivo: Link do DCCS enviado é ignorado (só a Central)" ($r.Status -eq 201 -and -not $d61.linkDccs) "status $($r.Status) link=$($d61.linkDccs)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $d61.id; tituloOportunidade = "$($Prefixo)DCCS 24-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 611 }) -perfil 2
Conferir "Executivo: com Não e sem o Número da Central, troca para Sim e informa o número" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Sim" -and $r.Json.data.numeroDCCs -eq 611) "status $($r.Status) resp=$($r.Json.data.dccsExistente) num=$($r.Json.data.numeroDCCs)"
if ($EmailHub) {
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d61.id; tituloOportunidade = "$($Prefixo)DCCS 24-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Não"; numeroDCCs = 612; linkDccs = "https://dccs/central" }) -usuario $EmailHub -perfil 3
    Conferir "Central: com Não grava o Número e o Link do DCCS" ($r.Status -eq 200 -and $r.Json.data.numeroDCCs -eq 612 -and $r.Json.data.linkDccs -eq "https://dccs/central") "status $($r.Status) num=$($r.Json.data.numeroDCCs) link=$($r.Json.data.linkDccs)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d61.id; tituloOportunidade = "$($Prefixo)DCCS 24-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 613; linkDccs = "https://dccs/outro" }) -perfil 2
    Conferir "Executivo: depois do Número da Central com Não, a resposta, o Número e o Link ficam como a Central gravou" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Não" -and $r.Json.data.numeroDCCs -eq 612 -and $r.Json.data.linkDccs -eq "https://dccs/central") "status $($r.Status) resp=$($r.Json.data.dccsExistente) num=$($r.Json.data.numeroDCCs) link=$($r.Json.data.linkDccs)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $d61.id; tituloOportunidade = "$($Prefixo)DCCS 24-11"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 612; linkDccs = "https://dccs/central" }) -usuario $EmailHub -perfil 3
    Conferir "Central: troca a resposta para Sim depois de gravar o Número" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Sim") "status $($r.Status) resp=$($r.Json.data.dccsExistente)"
}

# D-30 sem a trava da resposta (resposta Sim): Finalizado e N/A não deixam o Executivo trocar o número; em andamento, troca
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)DCCS 24-11 finalizado"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 621 }) -perfil 2
$f61 = $r.Json.data
if ($SqlBanco -and $f61) {
    foreach ($st61 in @("Finalizado", "N/A")) {
        & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunities SET StatusDccs = N'$st61' WHERE Id = $($f61.id)" | Out-Null
        $r = Chamar POST "$api/update" ([ordered]@{ id = $f61.id; tituloOportunidade = "$($Prefixo)DCCS 24-11 finalizado"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 622 }) -perfil 2
        Conferir "Executivo com Sim: DCCS $st61, o Número DCCS não muda" ($r.Status -eq 200 -and $r.Json.data.dccsExistente -eq "Sim" -and $r.Json.data.numeroDCCs -eq 621) "status $($r.Status) resp=$($r.Json.data.dccsExistente) num=$($r.Json.data.numeroDCCs)"
    }
    & sqlcmd -S $SqlServidor -E -d $SqlBanco -Q "UPDATE HUB.HUBOpportunities SET StatusDccs = N'Hub' WHERE Id = $($f61.id)" | Out-Null
    $r = Chamar POST "$api/update" ([ordered]@{ id = $f61.id; tituloOportunidade = "$($Prefixo)DCCS 24-11 finalizado"; tipoRequisicao = "Oportunidade Local"; dccsExistente = "Sim"; numeroDCCs = 623 }) -perfil 2
    Conferir "Executivo com Sim: DCCS em andamento (Hub), troca o número (controle)" ($r.Status -eq 200 -and $r.Json.data.numeroDCCs -eq 623) "status $($r.Status) num=$($r.Json.data.numeroDCCs)"
} else { Write-Host "  PULADO DCCS Finalizado e N/A com Sim: informe -SqlBanco" -ForegroundColor Yellow }
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)DCCS 24-11 sem resposta"; tipoRequisicao = "Oportunidade Local" }) -perfil 2
$v61 = $r.Json.data
$r = Chamar POST "$api/update" ([ordered]@{ id = $v61.id; tituloOportunidade = "$($Prefixo)DCCS 24-11 sem resposta"; tipoRequisicao = "Oportunidade Local"; numeroDCCs = 624 }) -perfil 2
Conferir "Executivo sem resposta: o Número DCCS enviado é ignorado" ($r.Status -eq 200 -and $null -eq $r.Json.data.numeroDCCs) "status $($r.Status) num=$($r.Json.data.numeroDCCs)"

Write-Host "62. Rodada 24/11: Calculadora de risco aceita também .xlsm"
$cfg62 = (Chamar GET "$an51/configuracao").Json.data
$calc62 = @($cfg62.tiposDasAbas | Where-Object { $_.codigo -eq "RSC_CALCULADORA_RISCO" })[0]
Conferir "configuração: Calculadora com os formatos padrão e .xlsm, mensagem própria" ((@($calc62.extensoes) -contains ".xlsm") -and (@($calc62.extensoes) -contains ".pdf") -and (@($calc62.extensoes) -contains ".xlsx") -and $calc62.mensagemFormato -match "xlsm") "$(@($calc62.extensoes) -join ',') | $($calc62.mensagemFormato)"
$x62 = (Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Calculadora xlsm"; tipoRequisicao = "Oportunidade Local" }) -perfil 2).Json.data
$r = Arquivo "$an51/upload?id=$($x62.id)&categoriaId=$($calc62.id)" (Planilha 4096 "xlsx") "calculadora.xlsm" $Email "2"
Conferir "Calculadora: .xlsm -> 200 com o tipo do Excel com macros" ($r.Status -eq 200 -and $r.Json.data.contentType -match "macroEnabled") "status $($r.Status) $($r.Json.data.contentType) $($r.Texto)"
$r = Arquivo "$an51/upload?id=$($x62.id)&categoriaId=$($calc62.id)" ([Text.Encoding]::UTF8.GetBytes("%PDF-1.4 teste")) "calculadora.pdf" $Email "2"
Conferir "Calculadora: .pdf continua aceito -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$r = Arquivo "$an51/upload?id=$($x62.id)&categoriaId=$($calc62.id)" ([Text.Encoding]::UTF8.GetBytes("texto")) "calculadora.txt" $Email "2"
Conferir "Calculadora: .txt -> 400 com a mensagem da Calculadora" ($r.Status -eq 400 -and $r.Texto -match "xls, \.xlsx, \.xlsm") "status $($r.Status) $($r.Texto)"
$r = Arquivo "$an51/upload?id=$($x62.id)&categoriaId=$($calc62.id)" (Planilha 4096 "xls") "calculadora.xlsm" $Email "2"
Conferir "Calculadora: .xlsm com assinatura de .xls (falso) -> 400" ($r.Status -eq 400) "status $($r.Status)"

Write-Host "63. Rodada 24/11: com Resell, Is this a Commission/Referral Deal? obrigatória no submit; rascunho salva"
$r = Chamar POST "$api/create/draft" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell"; totalResellContractDuration = "2" }))
Conferir "rascunho com Resell sem Commission/Referral Deal -> 201" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Resell"; totalResellContractDuration = "2" }))
Conferir "submit: mensagem 'Informe se é um Commission/Referral Deal (split 1).'" ($r.Status -eq 422 -and $r.Texto -match "Informe se é um Commission/Referral Deal \(split 1\)") "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/create/submit" (Gp59 ([ordered]@{ growthPlatformsProduct = "Prod"; percentage = 10; resellDeal = "Not Resell" }))
Conferir "Not Resell sem Commission/Referral Deal continua -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"

Write-Host "64. Rodada 25/11: Engagement filho e Aditivo com Opportunity Type Expand no rascunho; submetida mantém o gravado"
$c64 = [ordered]@{ tituloOportunidade = "$($Prefixo)Filho Expand"; tipoRequisicao = "Engagement filho"; opportunityType = "New" }
$r = Chamar POST "$api/create/draft" $c64
Conferir "rascunho de Engagement filho com New grava Expand" ($r.Status -eq 201 -and $r.Json.data.opportunityType -eq "Expand") "status $($r.Status) '$($r.Json.data.opportunityType)'"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Aditivo Expand"; tipoRequisicao = "Aditivo"; opportunityType = "Renew"; oportunidadePredecessora = "OPP-64" })
Conferir "rascunho de Aditivo com Renew grava Expand e mantém a Predecessor Opportunity" ($r.Status -eq 201 -and $r.Json.data.opportunityType -eq "Expand" -and $r.Json.data.oportunidadePredecessora -eq "OPP-64") "status $($r.Status) '$($r.Json.data.opportunityType)' '$($r.Json.data.oportunidadePredecessora)'"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Local New"; tipoRequisicao = "Oportunidade Local"; opportunityType = "New" })
Conferir "Oportunidade Local continua com o valor enviado (New)" ($r.Status -eq 201 -and $r.Json.data.opportunityType -eq "New") "status $($r.Status) '$($r.Json.data.opportunityType)'"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Aditivo ja criada"; tipoRequisicao = "Aditivo"; opportunityType = "New"; oportunidadeJaCriada = "Sim" })
Conferir "Aditivo com oportunidade já criada (fluxo reduzido): Expand não é gravado" ($r.Status -eq 201 -and $r.Json.data.opportunityType -ne "Expand") "status $($r.Status) '$($r.Json.data.opportunityType)'"
$c = Completa "Filho Expand submit" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = "Engagement filho"; $c.numeroEngagementPai = "E-64"; $c.oportunidadeJaCriada = $null
$r = Chamar POST "$api/create/submit" $c
Conferir "submit de Engagement filho sem a Predecessor Opportunity -> 422 (Expand)" ($r.Status -eq 422 -and (Ids $r) -contains "oportunidadePredecessora") "status $($r.Status) $((Ids $r) -join ', ')"
$c.oportunidadePredecessora = "OPP-PAI-64"
$r = Chamar POST "$api/create/submit" $c
Conferir "submit de Engagement filho com a Predecessor Opportunity -> 200 com Expand" ($r.Status -eq 200 -and $r.Json.data.opportunityType -eq "Expand") "status $($r.Status) '$($r.Json.data.opportunityType)' $($r.Texto)"
if ($EmailHub) {
    $c = Completa "Submetida tipo trocado" 1000 @((NovaSplit "Ana" 1000))
    $s64 = (Chamar POST "$api/create/submit" $c).Json.data
    $b = Completa "Submetida tipo trocado" 1000 @((NovaSplit "Ana" 1000)) $s64.id; $b.tipoRequisicao = "Engagement filho"; $b.numeroEngagementPai = "E-64"
    $r = Chamar POST "$api/update" $b -usuario $EmailHub -perfil 3
    Conferir "Central troca o tipo de uma submetida para Engagement filho: a API mantém o Opportunity Type enviado (New)" ($r.Status -eq 200 -and $r.Json.data.opportunityType -eq "New") "status $($r.Status) '$($r.Json.data.opportunityType)' $($r.Texto)"
}

Write-Host "65. Rodada 25/11: Engagement filho sem a pergunta 'A oportunidade já foi criada?' (opcional; fluxo completo)"
$c = Completa "Filho sem pergunta" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = "Engagement filho"; $c.numeroEngagementPai = "E-65"; $c.oportunidadePredecessora = "OPP-65"; $c.Remove("oportunidadeJaCriada")
$r = Chamar POST "$api/create/submit" $c
$it65 = if ($r.Status -eq 200) { Etapas $r.Json.data.id } else { $null }
Conferir "submit de Engagement filho sem a resposta -> 200, fluxo completo, Status da criação Inicial" ($r.Status -eq 200 -and -not $r.Json.data.oportunidadeJaCriada -and (NA $it65) -eq "" -and $r.Json.data.statusCriacaoOportunidade -eq "Inicial") "status $($r.Status) NA '$(NA $it65)' '$($r.Json.data.statusCriacaoOportunidade)' $($r.Texto)"
$c = Completa "Local sem pergunta" 1000 @((NovaSplit "Ana" 1000)); $c.Remove("oportunidadeJaCriada")
$r = Chamar POST "$api/create/submit" $c
Conferir "Oportunidade Local sem a resposta continua -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "oportunidadeJaCriada") "status $($r.Status) $((Ids $r) -join ', ')"
$c = Completa "Filho ja criada" 1000 @((NovaSplit "Ana" 1000)); $c.tipoRequisicao = "Engagement filho"; $c.numeroEngagementPai = "E-65"; $c.oportunidadeJaCriada = "Sim"
$r = Chamar POST "$api/create/submit" $c
Conferir "Engagement filho com Sim e sem o número -> 422 (regra de antes)" ($r.Status -eq 422 -and (Ids $r) -contains "numeroOportunidade") "status $($r.Status) $((Ids $r) -join ', ')"
$c.jupiterOpportunityId = "JO-65-$(Get-Random -Maximum 999999)"; $c.numeroOportunidade = $c.jupiterOpportunityId
$r = Chamar POST "$api/create/draft" $c
Conferir "rascunho de Engagement filho com Sim mantém a resposta gravada" ($r.Status -eq 201 -and $r.Json.data.oportunidadeJaCriada -eq "Sim") "status $($r.Status) '$($r.Json.data.oportunidadeJaCriada)'"

Write-Host "66. Rodada 25/11 (script 56): confirmação das pessoas envolvidas no KYC-BCK (Executivo e Central; opcional)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Confirmacao KYC"; tipoRequisicao = "Oportunidade Local"; confirmacaoEnvolvidosBck = "Yes" })
Conferir "rascunho grava a confirmação (Yes)" ($r.Status -eq 201 -and $r.Json.data.confirmacaoEnvolvidosBck -eq "Yes") "status $($r.Status) '$($r.Json.data.confirmacaoEnvolvidosBck)'"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Confirmacao invalida"; tipoRequisicao = "Oportunidade Local"; confirmacaoEnvolvidosBck = "Talvez" })
Conferir "confirmação com valor fora de Yes/No -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "confirmacaoEnvolvidosBck") "status $($r.Status) $((Ids $r) -join ', ')"
$c = Completa "Confirmacao submetida" 1000 @((NovaSplit "Ana" 1000))
$s66 = (Chamar POST "$api/create/submit" $c).Json.data
Conferir "submit sem a confirmação continua (não é obrigatória)" ($null -ne $s66 -and $s66.id -gt 0 -and -not $s66.confirmacaoEnvolvidosBck) "$($s66.id)"
$r = Chamar POST "$api/update" ([ordered]@{ id = $s66.id; confirmacaoEnvolvidosBck = "Yes" })
Conferir "Executivo marca a confirmação numa submetida (aba KYC-BCK) -> gravado" ($r.Status -eq 200 -and $r.Json.data.confirmacaoEnvolvidosBck -eq "Yes") "status $($r.Status) $($r.Texto)"
$c = Completa "Confirmacao KYC NA" 1000 @((NovaSplit "Ana" 1000)); $c.utilizarDrmsExistente = "Sim"; $c.numeroCaseDrms = "D-66"
$s66b = (Chamar POST "$api/create/submit" $c).Json.data
$r = Chamar POST "$api/update" ([ordered]@{ id = $s66b.id; confirmacaoEnvolvidosBck = "Yes" })
Conferir "KYC-BCK Não aplicável (DRMS existente): Executivo não grava a confirmação (mantém o gravado)" ($r.Status -eq 200 -and -not $r.Json.data.confirmacaoEnvolvidosBck) "status $($r.Status) '$($r.Json.data.confirmacaoEnvolvidosBck)'"

Write-Host "67. Rodada 25/11 (script 56): Case continuance? e Número do DRMS anterior no Risco-DRMS (opcionais; desde 27/11 também o Executivo)"
$r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Case continuance exec"; tipoRequisicao = "Oportunidade Local"; caseContinuanceDrms = $true; numeroDrmsAnterior = "DRMS-1" })
Conferir "Executivo envia Case continuance e número: a API grava (homologação de 27/11)" ($r.Status -eq 201 -and $r.Json.data.caseContinuanceDrms -eq $true -and $r.Json.data.numeroDrmsAnterior -eq "DRMS-1") "status $($r.Status) '$($r.Json.data.caseContinuanceDrms)' '$($r.Json.data.numeroDrmsAnterior)'"
if ($EmailHub) {
    $r = Chamar POST "$api/create/draft" ([ordered]@{ tituloOportunidade = "$($Prefixo)Case continuance hub"; tipoRequisicao = "Oportunidade Local"; caseContinuanceDrms = $true; numeroDrmsAnterior = "DRMS-67" }) -usuario $EmailHub -perfil 3
    $h67 = $r.Json.data
    Conferir "Central grava Case continuance = Sim e o Número do DRMS anterior" ($r.Status -eq 201 -and $h67.caseContinuanceDrms -eq $true -and $h67.numeroDrmsAnterior -eq "DRMS-67") "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $h67.id; tipoRequisicao = "Oportunidade Local"; tituloOportunidade = "$($Prefixo)Case continuance hub"; caseContinuanceDrms = $false; numeroDrmsAnterior = "DRMS-67" }) -usuario $EmailHub -perfil 3
    Conferir "Central troca para Não: o número continua gravado (nada é apagado)" ($r.Status -eq 200 -and $r.Json.data.caseContinuanceDrms -eq $false -and $r.Json.data.numeroDrmsAnterior -eq "DRMS-67") "status $($r.Status) '$($r.Json.data.caseContinuanceDrms)' '$($r.Json.data.numeroDrmsAnterior)'"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $h67.id; tipoRequisicao = "Oportunidade Local"; tituloOportunidade = "$($Prefixo)Case continuance hub"; numeroDrmsAnterior = ("9" * 51) }) -usuario $EmailHub -perfil 3
    Conferir "Número do DRMS anterior com 51 caracteres -> 400" ($r.Status -eq 400 -and (Ids $r) -contains "numeroDrmsAnterior") "status $($r.Status) $((Ids $r) -join ', ')"
    $c = Completa "Case continuance submetida" 1000 @((NovaSplit "Ana" 1000))
    $s67 = (Chamar POST "$api/create/submit" $c).Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s67.id; caseContinuanceDrms = $true; numeroDrmsAnterior = "DRMS-S67" }) -usuario $EmailHub -perfil 3
    Conferir "Central grava só o Case continuance numa submetida -> 200, sem cobrar a aba Dados para Oportunidade" ($r.Status -eq 200 -and $r.Json.data.caseContinuanceDrms -eq $true -and $r.Json.data.numeroDrmsAnterior -eq "DRMS-S67") "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s67.id; caseContinuanceDrms = $false; numeroDrmsAnterior = "OUTRO" })
    Conferir "Executivo numa submetida altera Case continuance e o número (homologação de 27/11)" ($r.Status -eq 200 -and $r.Json.data.caseContinuanceDrms -eq $false -and $r.Json.data.numeroDrmsAnterior -eq "OUTRO") "status $($r.Status) '$($r.Json.data.caseContinuanceDrms)' '$($r.Json.data.numeroDrmsAnterior)'"
}

Write-Host "68. Rodada 25/11: CPF das grades do KYC-BCK com a regra do CPF dos Dados Gerais (rascunho salva; submit recusa)"
$cpfMsg = "Número do documento inválido para CPF"
$c68 = Completa "CPF grade invalido" 1000 @((NovaSplit "Ana" 1000))
$c68.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Digito Errado"; funcao = "Sócia"; cpf = "529.982.247-24" })
$r = Chamar POST "$api/create/draft" $c68
$d68 = $r.Json.data
Conferir "rascunho com CPF de dígito errado nas Pesquisas adicionais -> 201 (como o documento dos Dados Gerais)" ($r.Status -eq 201) "status $($r.Status) $($r.Texto)"
$r = Chamar POST "$api/submit?id=$($d68.id)"
Conferir "submit por Id com CPF inválido na grade -> 422 com o id da linha e a mensagem do documento" ($r.Status -eq 422 -and (Ids $r) -contains "pesquisasAdicionais[0].cpf" -and $r.Texto -match $cpfMsg) "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" $c68
Conferir "submit do portal (create/submit) com CPF inválido na grade -> 422 com o id da linha" ($r.Status -eq 422 -and (Ids $r) -contains "pesquisasAdicionais[0].cpf" -and $r.Texto -match $cpfMsg) "status $($r.Status) $((Ids $r) -join ', ')"
$c68b = Completa "CPF grade valido" 1000 @((NovaSplit "Ana" 1000))
$c68b.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Valida"; funcao = "Sócia"; cpf = "529.982.247-25" }, [ordered]@{ nomeCompleto = "Pessoa Sem CPF"; funcao = "Diretor"; cpf = "" })
$r = Chamar POST "$api/create/submit" $c68b
Conferir "submit com CPF válido e com CPF vazio nas Pesquisas adicionais -> 200" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
$c68c = Completa "CPF grade e documento" 1000 @((NovaSplit "Ana" 1000))
$c68c.tipoDocumento = "CPF (Pes.Fis.)"; $c68c.documento = "123.456.789-00"
$c68c.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa A"; funcao = "F"; cpf = "529.982.247-25" }, [ordered]@{ nomeCompleto = "Pessoa B"; funcao = "F"; cpf = "111.111.111-11" })
$r = Chamar POST "$api/create/submit" $c68c
Conferir "submit com documento e grade inválidos: os dois erros juntos, a grade na linha 2" ($r.Status -eq 422 -and (Ids $r) -contains "documento" -and (Ids $r) -contains "pesquisasAdicionais[1].cpf" -and -not ((Ids $r) -contains "pesquisasAdicionais[0].cpf")) "status $($r.Status) $((Ids $r) -join ', ')"
$c68d = Completa "CPF grade client retention" 1000 @((NovaSplit "Ana" 1000))
$c68d.tipoRequisicao = "Client retention"
$c68d.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa CR"; funcao = "F"; cpf = "529.982.247-24" })
$r = Chamar POST "$api/create/submit" $c68d
Conferir "fluxo reduzido (Client retention) com CPF inválido na grade -> 422 (a regra vale em qualquer fluxo, como o documento)" ($r.Status -eq 422 -and (Ids $r) -contains "pesquisasAdicionais[0].cpf") "status $($r.Status) $((Ids $r) -join ', ')"
$c68e = Completa "CPF grade ja criada" 1000 @((NovaSplit "Ana" 1000))
$c68e.oportunidadeJaCriada = "Sim"; $c68e.numeroOportunidade = "$($Prefixo)OPP68-$(Get-Random -Maximum 999999)"
$c68e.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa JC"; funcao = "F"; cpf = "529.982.247-24" })
$r = Chamar POST "$api/create/submit" $c68e
Conferir "fluxo reduzido (já criada = Sim) com CPF inválido na grade -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "pesquisasAdicionais[0].cpf") "status $($r.Status) $((Ids $r) -join ', ')"
$c68f = Completa "CPF grade apagado" 1000 @((NovaSplit "Ana" 1000))
$c68f.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Apaga"; funcao = "Diretora"; cpf = "529.982.247-24" })
$f68 = (Chamar POST "$api/create/draft" $c68f).Json.data
$c68f.id = $f68.id; $c68f.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Apaga"; funcao = "Diretora"; cpf = "" })
$r = Chamar POST "$api/update" $c68f
Conferir "CPF inválido gravado e depois apagado (mesmo nome e função): o salvar não recoloca o inválido" ($r.Status -eq 200 -and -not $r.Json.data.pesquisasAdicionais[0].cpf) "status $($r.Status) '$($r.Json.data.pesquisasAdicionais[0].cpf)'"
$r = Chamar POST "$api/submit?id=$($f68.id)"
Conferir "submit depois de apagar o CPF inválido -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
$c68g = Completa "CPF grade mascarado" 1000 @((NovaSplit "Ana" 1000))
$c68g.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Mascara"; funcao = "F"; cpf = "529.982.247-24" })
$g68 = (Chamar POST "$api/create/draft" $c68g).Json.data
Conferir "Executivo vê o CPF inválido gravado mascarado" ("$($g68.pesquisasAdicionais[0].cpf)" -match '\*') "'$($g68.pesquisasAdicionais[0].cpf)'"
$c68g.id = $g68.id; $c68g.pesquisasAdicionais = $g68.pesquisasAdicionais
$r = Chamar POST "$api/create/submit" $c68g
Conferir "Executivo reenvia a linha mascarada de um CPF inválido gravado e submete -> 422 na linha" ($r.Status -eq 422 -and (Ids $r) -contains "pesquisasAdicionais[0].cpf") "status $($r.Status) $((Ids $r) -join ', ')"
$c68g.pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Pessoa Mascara"; funcao = "F"; cpf = "529.982.247-25" })
$r = Chamar POST "$api/create/submit" $c68g
Conferir "Executivo redigita um CPF válido e submete -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
if ($EmailHub) {
    $h68 = Completa "CPF QSA invalido" 1000 @((NovaSplit "Ana" 1000))
    $h68.pesquisasQsa = @([ordered]@{ nomeCompleto = "Socio Digito Errado"; funcao = "Sócio"; cpf = "529.982.247-24" })
    $r = Chamar POST "$api/create/draft" $h68 -usuario $EmailHub -perfil 3
    $hd68 = $r.Json.data
    Conferir "Central: rascunho com CPF de dígito errado na Pesquisa QSA -> 201" ($r.Status -eq 201 -and @($hd68.pesquisasQsa).Count -eq 1) "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/submit?id=$($hd68.id)" -usuario $EmailHub -perfil 3
    Conferir "Central: submit com CPF inválido na Pesquisa QSA -> 422 com o id da linha" ($r.Status -eq 422 -and (Ids $r) -contains "pesquisasQsa[0].cpf" -and $r.Texto -match $cpfMsg) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $hd68.id; tituloOportunidade = "$($Prefixo)CPF QSA letras"; pesquisasQsa = @([ordered]@{ nomeCompleto = "Letras"; funcao = "X"; cpf = "abc" }) }) -usuario $EmailHub -perfil 3
    Conferir "Central: Pesquisa QSA com CPF sem dígito ('abc') -> 400 Informe o CPF" ($r.Status -eq 400 -and (Ids $r) -contains "pesquisasQsa[0].cpf" -and $r.Texto -match "Informe o CPF") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $hd68.id; tituloOportunidade = "$($Prefixo)CPF QSA 14"; pesquisasQsa = @([ordered]@{ nomeCompleto = "Catorze"; funcao = "X"; cpf = "12345678901234" }) }) -usuario $EmailHub -perfil 3
    Conferir "Central: Pesquisa QSA com 14 dígitos -> 400 (não 500)" ($r.Status -eq 400 -and (Ids $r) -contains "pesquisasQsa[0].cpf") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Chamar POST "$api/submit?id=$($hd68.id)"
    Conferir "Executivo sem acesso a esse rascunho da Central não submete (sem efeito do CPF)" ($r.Status -in 403, 404, 409, 422) "status $($r.Status)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $hd68.id; tituloOportunidade = "$($Prefixo)CPF QSA vazio"; pesquisasQsa = @([ordered]@{ nomeCompleto = "Sem CPF"; funcao = "X" }) }) -usuario $EmailHub -perfil 3
    Conferir "Central: Pesquisa QSA sem CPF continua recusada ao salvar (Informe o CPF)" ($r.Status -eq 400 -and (Ids $r) -contains "pesquisasQsa[0].cpf") "status $($r.Status) $((Ids $r) -join ', ')"
    $s68 = (Chamar POST "$api/create/submit" (Completa "CPF grade submetida" 1000 @((NovaSplit "Ana" 1000)))).Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s68.id; pesquisasQsa = @([ordered]@{ nomeCompleto = "QSA Pos"; funcao = "Sócio"; cpf = "529.982.247-24" }) }) -usuario $EmailHub -perfil 3
    Conferir "Central numa submetida: CPF inválido na Pesquisa QSA recusado ao salvar (400), com a mensagem do documento" ($r.Status -eq 400 -and (Ids $r) -contains "pesquisasQsa[0].cpf" -and $r.Texto -match $cpfMsg) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s68.id; pesquisasAdicionais = @([ordered]@{ nomeCompleto = "Adicional Pos"; funcao = "F"; cpf = "111.111.111-11" }) }) -usuario $EmailHub -perfil 3
    Conferir "Central numa submetida: CPF inválido nas Pesquisas adicionais recusado ao salvar (400)" ($r.Status -eq 400 -and (Ids $r) -contains "pesquisasAdicionais[0].cpf" -and $r.Texto -match $cpfMsg) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s68.id; pesquisasQsa = @([ordered]@{ nomeCompleto = "QSA Pos"; funcao = "Sócio"; cpf = "529.982.247-25" }) }) -usuario $EmailHub -perfil 3
    Conferir "Central numa submetida: CPF válido na Pesquisa QSA grava (200)" ($r.Status -eq 200 -and @($r.Json.data.pesquisasQsa).Count -eq 1) "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s68.id; stage = "Identified"; pesquisasQsa = @([ordered]@{ nomeCompleto = "QSA Pos"; funcao = "Sócio"; cpf = "529.982.247-25" }) }) -usuario $EmailHub -perfil 3
    Conferir "Central numa submetida altera a aba Dados com as grades válidas -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
    $e68 = (Chamar GET "$api/get?id=$($s68.id)").Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s68.id; pesquisasAdicionais = $e68.pesquisasAdicionais; pesquisasQsa = $e68.pesquisasQsa })
    Conferir "Executivo salva a submetida reenviando as linhas mascaradas -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
}

Write-Host "69. Rodada 25/11: Engagement filho sem os Dados Gerais para o Executivo (Central sem mudança)"
function Filho69([string]$titulo) {
    $x = Completa $titulo 1000 @((NovaSplit "Ana" 1000)); $x.tipoRequisicao = "Engagement filho"; $x.oportunidadePredecessora = "OPP-69"
    foreach ($k in @("oportunidadeJaCriada", "tipoDocumento", "documento", "cliente", "utilizarDrmsExistente", "numeroCaseDrms", "numeroEngagementPai")) { $x.Remove($k) }
    $x
}
$r = Chamar POST "$api/create/submit" (Filho69 "Filho sem dados gerais")
Conferir "Executivo submete Engagement filho sem Tipo de documento, documento, cliente, DRMS existente e engagement pai -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
$d69 = (Chamar POST "$api/create/draft" (Filho69 "Filho por Id")).Json.data
$r = Chamar POST "$api/submit?id=$($d69.id)"
Conferir "Executivo: submit por Id do mesmo tipo de rascunho -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
$c69 = Filho69 "Filho com valores antigos"; $c69.tipoDocumento = "CPF (Pes.Fis.)"; $c69.documento = "123.456.789-00"; $c69.utilizarDrmsExistente = "Sim"
$r = Chamar POST "$api/create/submit" $c69
Conferir "Executivo: documento inválido e DRMS existente = Sim sem número num Engagement filho não barram o submit (campos ocultos)" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
$c69 = Filho69 "Filho lista antiga"; $c69.tipoDocumento = "Valor antigo fora da lista"; $c69.documento = "11222333000181"; $c69.cliente = "Cliente Teste"; $c69.utilizarDrmsExistente = "Não"
$r = Chamar POST "$api/create/submit" $c69
Conferir "Executivo: Tipo de documento antigo fora da lista num Engagement filho não barra o submit (campo oculto)" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
$c69 = Filho69 "Filho valores mantidos"; $c69.tipoDocumento = "CNPJ (Matriz)"; $c69.documento = "11222333000181"; $c69.cliente = "Cliente Teste"; $c69.numeroEngagementPai = "E-69"
$r = Chamar POST "$api/create/submit" $c69
Conferir "Executivo: valores enviados nos campos ocultos são gravados como vieram (nada é apagado)" ($r.Status -eq 200 -and $r.Json.data.documento -and $r.Json.data.cliente -eq "Cliente Teste" -and $r.Json.data.numeroEngagementPai -eq "E-69") "status $($r.Status) '$($r.Json.data.documento)' '$($r.Json.data.cliente)' '$($r.Json.data.numeroEngagementPai)'"
$j69 = Filho69 "Filho ja criada sem dados gerais"; $j69.oportunidadeJaCriada = "Sim"; $j69.numeroOportunidade = "$($Prefixo)OPP69-$(Get-Random -Maximum 999999)"
$r = Chamar POST "$api/create/submit" $j69
Conferir "Executivo: Engagement filho com já criada = Sim (fluxo reduzido) sem DRMS existente, cliente e engagement pai -> 200 (D-69)" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
$a69 = Filho69 "Aditivo pelo Executivo"; $a69.tipoRequisicao = "Aditivo"
$r = Chamar POST "$api/create/submit" $a69
Conferir "Executivo: Aditivo sem os mesmos campos continua recusado (a dispensa é só do Engagement filho)" ($r.Status -eq 422 -and (Ids $r) -contains "documento" -and (Ids $r) -contains "numeroEngagementAditivo") "status $($r.Status) $((Ids $r) -join ', ')"
if ($EmailHub) {
    $r = Chamar POST "$api/create/submit" (Filho69 "Filho pela Central") -usuario $EmailHub -perfil 3
    $i69 = Ids $r
    Conferir "Central: Engagement filho sem os campos -> 422 como antes (Tipo de documento, documento, cliente, DRMS existente, engagement pai)" ($r.Status -eq 422 -and $i69 -contains "tipoDocumento" -and $i69 -contains "documento" -and $i69 -contains "cliente" -and $i69 -contains "utilizarDrmsExistente" -and $i69 -contains "numeroEngagementPai") "status $($r.Status) $($i69 -join ', ')"
    $hd69 = (Chamar POST "$api/create/draft" (Filho69 "Filho Central por Id") -usuario $EmailHub -perfil 3).Json.data
    $r = Chamar POST "$api/submit?id=$($hd69.id)" -usuario $EmailHub -perfil 3
    Conferir "Central: submit por Id do Engagement filho sem os campos -> 422" ($r.Status -eq 422 -and (Ids $r) -contains "numeroEngagementPai") "status $($r.Status) $((Ids $r) -join ', ')"
    $s69 = (Chamar POST "$api/create/submit" (Filho69 "Filho submetido sem cliente")).Json.data
    $b69 = Filho69 "Filho submetido sem cliente"; $b69.id = $s69.id; $b69.tituloOportunidade = "$($Prefixo)Filho submetido alterado pela Central"
    $r = Chamar POST "$api/update" $b69 -usuario $EmailHub -perfil 3
    Conferir "Central altera a aba Dados de um filho submetido pelo Executivo sem os Dados Gerais -> 422 pedindo os campos (ela os vê)" ($r.Status -eq 422 -and (Ids $r) -contains "documento" -and (Ids $r) -contains "numeroEngagementPai") "status $($r.Status) $((Ids $r) -join ', ')"
    $b69.tipoDocumento = "CNPJ (Matriz)"; $b69.documento = "11222333000181"; $b69.cliente = "Cliente Teste"; $b69.utilizarDrmsExistente = "Não"; $b69.numeroEngagementPai = "E-69C"
    $r = Chamar POST "$api/update" $b69 -usuario $EmailHub -perfil 3
    Conferir "Central completa os Dados Gerais do filho submetido -> 200 e grava" ($r.Status -eq 200 -and $r.Json.data.numeroEngagementPai -eq "E-69C" -and $r.Json.data.cliente -eq "Cliente Teste") "status $($r.Status) $((Ids $r) -join ', ')"
}

# 25/11: grava lendo antes (o update grava todos os campos; o que não vier é apagado)
function Mesclar($id, $mudar, [string]$usuario = $Email, [string]$perfil = "2") {
    $g = Chamar GET "$api/get?id=$id" -usuario $usuario -perfil $perfil
    if ($g.Status -ne 200) { return $g }
    $d = $g.Json.data
    foreach ($k in $mudar.Keys) { $d | Add-Member -NotePropertyName $k -NotePropertyValue $mudar[$k] -Force }
    Chamar POST "$api/update" $d -usuario $usuario -perfil $perfil
}

Write-Host "70. Rodada 25->26/11 (final): DCCS com o cliente no DESC (descrições, dados do DCCS pelo Executivo, obrigatórios no envio e para finalizar)"
$cond70 = "O serviço está relacionado a litígio ou disputa."; $nenhuma70 = "Nenhuma das condições acima se aplica."
$dados70 = [ordered]@{ numeroDCCs = 770001; dataInicioDCCs = "2026-12-01T00:00:00"; dataFimDCCs = "2026-12-20T00:00:00"; analistaDCCs = $PessoaValida; linkDccs = "https://dccs.exemplo/770001" }
$ini70 = [ordered]@{ numeroDCCs = 770050; dataInicioDCCs = "2026-11-10T00:00:00"; dataFimDCCs = "2026-11-30T00:00:00"; analistaDCCs = $PessoaValida; linkDccs = "https://dccs.exemplo/770050"; descricaoOportunidadePt = "Serviço de consultoria"; descricaoOportunidadeIngles = "Consulting service" }
# 27/11: Número obrigatório exige as descrições PT e EN; Link do DCCS opcional
$ids70 = @("numeroDCCs", "dataInicioDCCs", "dataFimDCCs", "analistaDCCs", "descricaoOportunidadePt", "descricaoOportunidadeIngles")
function Ind70([string]$titulo, $desc, [string]$dccs, [string]$cond, [switch]$Submeter, [switch]$Dados) {
    $x = if ($Submeter) { Completa $titulo 1000 @((NovaSplit "Ana" 1000)) } else { [ordered]@{ tituloOportunidade = "$Prefixo$titulo"; tipoRequisicao = $TipoRequisicaoTeste } }
    $x.clienteConstaDesc = $desc; $x.dccsExistente = $dccs; $x.condicoesIndependencia = $cond
    if ($Dados) { foreach ($k in $ini70.Keys) { $x[$k] = $ini70[$k] } }
    $tm = @()
    if ($EmailTmRw) { $tm += [ordered]@{ usuarioEmail = $EmailTmRw; usuarioNome = "TM RW"; papelOportunidade = "None"; acessoOportunidade = "Read/Write" } }
    if ($EmailTmRo) { $tm += [ordered]@{ usuarioEmail = $EmailTmRo; usuarioNome = "TM RO"; papelOportunidade = "None"; acessoOportunidade = "Read-Only" } }
    if ($tm.Count) { $x.teamMembers = $tm }
    $r = Chamar POST "$api/create/$(if ($Submeter) { 'submit' } else { 'draft' })" $x
    $r.Json.data
}
function Dccs70($id) { if ($EmailHub) { (Chamar GET "$api/get?id=$id" -usuario $EmailHub -perfil 3).Json.data } else { (Chamar GET "$api/get?id=$id").Json.data } }
function Gravou70($d) { $d.numeroDCCs -eq 770001 -and "$($d.dataInicioDCCs)".StartsWith("2026-12-01") -and "$($d.dataFimDCCs)".StartsWith("2026-12-20") -and $d.analistaDCCs -eq $PessoaValida -and $d.linkDccs -eq "https://dccs.exemplo/770001" }
function Inicial70($d) { $d.numeroDCCs -eq 770050 -and "$($d.dataInicioDCCs)".StartsWith("2026-11-10") -and "$($d.dataFimDCCs)".StartsWith("2026-11-30") -and $d.linkDccs -eq "https://dccs.exemplo/770050" }
function Vazio70($d) { $null -eq $d.numeroDCCs -and -not $d.dataInicioDCCs -and -not $d.dataFimDCCs -and -not $d.analistaDCCs -and -not $d.linkDccs }
function Cinco70($r) { $i = Ids $r; @($ids70 | Where-Object { $i -contains $_ }).Count -eq 6 -and -not ($i -contains "linkDccs") }
# Edição no estado novo (rascunho)
$e70 = Ind70 "DCCS DESC Sim Nao condicao" $true "Não" $cond70
$r = Mesclar $e70.id $dados70
$d = Dccs70 $e70.id
Conferir "DESC Sim + Não + condição: o Executivo grava Número, datas, Analista e Link do DCCS" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.numeroDCCs) $($d.dataInicioDCCs) $($d.analistaDCCs) $($d.linkDccs)"
$r = Mesclar $e70.id ([ordered]@{ numeroDCCs = 770003; dataFimDCCs = "2026-12-31T00:00:00"; linkDccs = "https://corrigido" })
$d = Dccs70 $e70.id
Conferir "No mesmo estado, o Executivo corrige os dados já gravados (edita, não só os vazios)" ($r.Status -eq 200 -and $d.numeroDCCs -eq 770003 -and "$($d.dataFimDCCs)".StartsWith("2026-12-31") -and $d.linkDccs -eq "https://corrigido") "status $($r.Status) $($d.numeroDCCs) $($d.dataFimDCCs) $($d.linkDccs)"
$r = Mesclar $e70.id $dados70
$r = Mesclar $e70.id ([ordered]@{ linkDccs = $null; analistaDCCs = $null; dataInicioDCCs = $null })
$d = Dccs70 $e70.id
Conferir "Vazio enviado sobre dado gravado: a API mantém o gravado (nada é apagado)" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.linkDccs) $($d.analistaDCCs) $($d.dataInicioDCCs)"
$r = Mesclar $e70.id ([ordered]@{ clienteConstaDesc = $false; numeroDCCs = 770009; linkDccs = "https://outro" })
$d = Dccs70 $e70.id
Conferir "Trocando o DESC para Não: nada é apagado e o Executivo não altera mais os dados do DCCS (a API mantém)" ($r.Status -eq 200 -and (Gravou70 $d) -and $d.clienteConstaDesc -eq $false) "status $($r.Status) $($d.numeroDCCs) $($d.linkDccs)"
$r = Mesclar $e70.id ([ordered]@{ clienteConstaDesc = $true; dccsExistente = "Sim" })
$d = Dccs70 $e70.id
Conferir "Resposta Não com o Número gravado: o Executivo não troca para Sim (D-48 continua, também com o número dele)" ($r.Status -eq 200 -and $d.dccsExistente -eq "Não") "status $($r.Status) '$($d.dccsExistente)'"
$n70 = Ind70 "DCCS DESC Nao Nao condicao" $false "Não" $cond70
$r = Mesclar $n70.id $dados70; $d = Dccs70 $n70.id
Conferir "DESC Não + Não + condição: como antes, o Executivo não grava os dados do DCCS (a API mantém)" ($r.Status -eq 200 -and (Vazio70 $d)) "status $($r.Status) $($d.numeroDCCs) $($d.linkDccs)"
$v70 = Ind70 "DCCS DESC vazio Nao condicao" $null "Não" $cond70
$r = Mesclar $v70.id $dados70; $d = Dccs70 $v70.id
Conferir "DESC sem resposta + Não + condição: como antes (a API mantém)" ($r.Status -eq 200 -and (Vazio70 $d)) "status $($r.Status) $($d.numeroDCCs)"
$k70 = Ind70 "DCCS DESC Sim Nao nenhuma" $true "Não" $nenhuma70
$r = Mesclar $k70.id $dados70; $d = Dccs70 $k70.id
Conferir "DESC Sim + Não + Nenhuma: o Executivo não grava os dados do DCCS (sem condição, continuam da Central)" ($r.Status -eq 200 -and (Vazio70 $d)) "status $($r.Status) $($d.numeroDCCs)"
$s70 = Ind70 "DCCS DESC Sim Sim condicao" $true "Sim" $cond70
$r = Mesclar $s70.id $dados70; $d = Dccs70 $s70.id
Conferir "DESC Sim + Sim + condição: como antes, o Executivo grava só o Número" ($r.Status -eq 200 -and $d.numeroDCCs -eq 770001 -and -not $d.dataInicioDCCs -and -not $d.analistaDCCs -and -not $d.linkDccs) "status $($r.Status) $($d.numeroDCCs) $($d.dataInicioDCCs) $($d.linkDccs)"
$r = Mesclar $e70.id ([ordered]@{ clienteConstaDesc = $true; dccsExistente = "Não"; condicoesIndependencia = $cond70; numeroDCCs = 770001 })
$r = Mesclar $e70.id ([ordered]@{ condicoesIndependencia = $nenhuma70; numeroDCCs = 770004; linkDccs = "https://nenhuma" })
$d = Dccs70 $e70.id
Conferir "Depois de salvar no estado novo, o Executivo marca só Nenhuma: os dados do DCCS ficam como estavam (nada apagado nem trocado)" ($r.Status -eq 200 -and (Gravou70 $d) -and $d.condicoesIndependencia -eq $nenhuma70) "status $($r.Status) $($d.numeroDCCs) $($d.linkDccs)"
$m70 = Ind70 "DCCS DESC parcial" $true "Não" $cond70
$r = Mesclar $m70.id ([ordered]@{ numeroDCCs = 770098 })
$r = Mesclar $m70.id $dados70
$d = Dccs70 $m70.id
Conferir "Preenchendo em partes: o Executivo grava os vazios e troca o Número já gravado" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.numeroDCCs) $($d.linkDccs)"
if ($EmailHub) {
    $cc70 = Ind70 "DCCS Central antes do DESC" $false "Não" $cond70
    $r = Mesclar $cc70.id ([ordered]@{ numeroDCCs = 555070; dataInicioDCCs = "2026-11-02T00:00:00"; linkDccs = "https://central/555070" }) -usuario $EmailHub -perfil 3
    $r = Mesclar $cc70.id ([ordered]@{ clienteConstaDesc = $true; numeroDCCs = 770001; dataInicioDCCs = "2026-12-01T00:00:00"; dataFimDCCs = "2026-12-20T00:00:00"; analistaDCCs = $PessoaValida; linkDccs = "https://dccs.exemplo/770001" })
    $d = Dccs70 $cc70.id
    Conferir "Dados gravados pela Central e o Executivo marca DESC = Sim: no estado novo o Executivo edita os cinco (documento da gestão)" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.numeroDCCs) $($d.dataInicioDCCs) $($d.linkDccs)"
}
if ($EmailTmRw) {
    $t70 = Ind70 "DCCS TM RW" $true "Não" $cond70
    $r = Mesclar $t70.id $dados70 -usuario $EmailTmRw -perfil 2; $d = Dccs70 $t70.id
    Conferir "Team Member Read/Write no mesmo estado grava os cinco dados do DCCS" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.numeroDCCs)"
}
if ($EmailTmRo) {
    $o70 = Ind70 "DCCS TM RO" $true "Não" $cond70
    $r = Mesclar $o70.id $dados70 -usuario $EmailTmRo -perfil 2; $d = Dccs70 $o70.id
    Conferir "Team Member Read-Only no mesmo estado continua recusado" ($r.Status -in 403, 409 -and (Vazio70 $d)) "status $($r.Status) $($d.numeroDCCs)"
}
# Envio (submit): os cinco obrigatórios no estado novo
function Sub70([string]$titulo, $desc, [string]$dccs, [string]$cond, $extra = @{}) {
    $x = Completa $titulo 1000 @((NovaSplit "Ana" 1000)); $x.clienteConstaDesc = $desc; $x.dccsExistente = $dccs; $x.condicoesIndependencia = $cond
    foreach ($k in $extra.Keys) { $x[$k] = $extra[$k] }
    $x
}
$r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit sem dados" $true "Não" $cond70)
Conferir "Submit com DESC Sim + Não + condição e nada do DCCS -> 422 com Número, datas, Analista e as descrições PT e EN, sem o Link (mensagem do estado)" ($r.Status -eq 422 -and (Cinco70 $r) -and $r.Texto -match "cliente no DESC") "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit com dados" $true "Não" $cond70 $ini70)
Conferir "Submit no mesmo estado com Número, datas, Analista e as descrições -> 200" ($r.Status -in 200, 201) "status $($r.Status) $((Ids $r) -join ', ')"
$sd70 = [ordered]@{}; foreach ($k in $ini70.Keys) { if ($k -notmatch '^(descricao|linkDccs)') { $sd70[$k] = $ini70[$k] } }
$r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit sem descricoes" $true "Não" $cond70 $sd70); $i70s = Ids $r
Conferir "27/11: submit no estado novo com Número, datas e Analista, sem as descrições e sem o Link -> 422 só com as descrições PT e EN" ($r.Status -eq 422 -and $i70s -contains "descricaoOportunidadePt" -and $i70s -contains "descricaoOportunidadeIngles" -and -not ($i70s -contains "linkDccs") -and -not ($i70s -contains "numeroDCCs")) "status $($r.Status) $($i70s -join ', ')"
$r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit Nao" $false "Não" $cond70)
Conferir "Submit com DESC Não + Não + condição sem o DCCS: como antes, não barrado" ($r.Status -in 200, 201) "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit nenhuma" $true "Não" $nenhuma70)
Conferir "Submit com DESC Sim + Não + Nenhuma sem o DCCS: não barrado" ($r.Status -in 200, 201) "status $($r.Status) $((Ids $r) -join ', ')"
$r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit Sim" $true "Sim" $cond70)
Conferir "Submit com DESC Sim + Sim + condição sem o DCCS: como antes, não barrado" ($r.Status -in 200, 201) "status $($r.Status) $((Ids $r) -join ', ')"
$na70 = Ind70 "DCCS DESC aba NA por Id" $true "Não" $cond70
$na70x = Sub70 "DCCS DESC aba NA por Id" $true "Não" $cond70 @{ utilizarDrmsExistente = "Sim"; numeroCaseDrms = "DRMS-70" }; $na70x.id = $na70.id
$r = Chamar POST "$api/update" $na70x
$d = (Chamar GET "$api/get?id=$($na70.id)").Json.data
$r = Chamar POST "$api/submit?id=$($na70.id)"
Conferir "Rascunho no estado novo sem o DCCS, depois DRMS existente = Sim (aba Independência não aplicável): submit por Id -> 200" ($d.clienteConstaDesc -eq $true -and $d.dccsExistente -eq "Não" -and $d.utilizarDrmsExistente -eq "Sim" -and (Vazio70 $d) -and $r.Status -in 200, 201) "status $($r.Status) $((Ids $r) -join ', ') desc $($d.clienteConstaDesc) dccs $($d.dccsExistente) drms $($d.utilizarDrmsExistente)"
if ($EmailHub) {
    $r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit DRMS existente Central" $true "Não" $cond70 @{ utilizarDrmsExistente = "Sim"; numeroCaseDrms = "DRMS-70" }) -usuario $EmailHub -perfil 3
    Conferir "Central submetendo no estado novo sem o DCCS com a aba não aplicável (DRMS existente = Sim) -> 200" ($r.Status -in 200, 201) "status $($r.Status) $((Ids $r) -join ', ')"
}
$b70 = Ind70 "DCCS DESC submit por Id" $true "Não" $cond70
$b70x = Sub70 "DCCS DESC submit por Id" $true "Não" $cond70; $b70x.id = $b70.id
$r = Chamar POST "$api/update" $b70x
$r = Chamar POST "$api/submit?id=$($b70.id)"
Conferir "Submit por Id do rascunho no estado novo sem o DCCS -> 422 com os obrigatórios do estado" ($r.Status -eq 422 -and (Cinco70 $r)) "status $($r.Status) $((Ids $r) -join ', ')"
if ($EmailHub) {
    $r = Chamar POST "$api/create/submit" (Sub70 "DCCS DESC submit Central" $true "Não" $cond70) -usuario $EmailHub -perfil 3
    Conferir "Central submetendo no estado novo sem o DCCS -> 422 com os obrigatórios do estado (vale para qualquer perfil)" ($r.Status -eq 422 -and (Cinco70 $r)) "status $($r.Status) $((Ids $r) -join ', ')"
    $u70 = Ind70 "DCCS DESC NA no rascunho" $true "Não" $cond70
    $u70x = Sub70 "DCCS DESC NA no rascunho" $true "Não" $cond70; $u70x.id = $u70.id
    $r = Chamar POST "$api/update" $u70x
    $r = Mesclar $u70.id ([ordered]@{ statusDccs = "N/A" }) -usuario $EmailHub -perfil 3
    $r = Chamar POST "$api/submit?id=$($u70.id)"
    Conferir "Rascunho no estado novo com o DCCS marcado N/A pela Central: o envio não cobra o DCCS" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
}
# Submetida (abas 2 a 5) e finalização
$p70 = Ind70 "DCCS DESC submetida" $true "Não" $cond70 -Submeter -Dados
$r = Mesclar $p70.id $dados70; $d = Dccs70 $p70.id
Conferir "Submetida (aba Independência): o Executivo edita os cinco dados do DCCS no mesmo estado" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.numeroDCCs) $($d.linkDccs)"
if ($EmailHub) {
    function Fim70($id, $extra) { $b = [ordered]@{ statusDesc = "Finalizado"; statusSrm = "N/A" }; foreach ($k in $extra.Keys) { $b[$k] = $extra[$k] }; Mesclar $id $b -usuario $EmailHub -perfil 3 }
    $f70 = Ind70 "DCCS DESC finalizar sem dados" $false "Não" $cond70 -Submeter
    $r = Mesclar $f70.id ([ordered]@{ clienteConstaDesc = $true })
    $r = Mesclar $f70.id ([ordered]@{ tituloOportunidade = "$($Prefixo)DCCS DESC titulo pela Central" }) -usuario $EmailHub -perfil 3
    Conferir "Central altera a aba 1 de uma submetida no estado novo sem o DCCS: o envio é que cobra; a alteração grava" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Fim70 $f70.id ([ordered]@{ statusDccs = "Finalizado" })
    $i70 = Ids $r
    Conferir "Central finaliza o DCCS no estado novo sem os dados -> 422 com Número, datas, Analista e as descrições, sem o Link (27/11)" ($r.Status -eq 422 -and (Cinco70 $r)) "status $($r.Status) $($i70 -join ', ')"
    $r = Fim70 $p70.id ([ordered]@{ statusDccs = "Finalizado" })
    Conferir "Com os dados e as descrições, a Central finaliza -> 200" ($r.Status -eq 200 -and $r.Json.data.statusDccs -eq "Finalizado") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Mesclar $p70.id ([ordered]@{ numeroDCCs = 770002; linkDccs = "https://depois" }); $d = Dccs70 $p70.id
    Conferir "DCCS Finalizado: o Executivo não altera mais os dados do DCCS (a API mantém)" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.numeroDCCs) $($d.linkDccs)"
    $na70 = Ind70 "DCCS DESC NA" $true "Não" $cond70 -Submeter -Dados
    $r = Fim70 $na70.id ([ordered]@{ statusDccs = "N/A" })
    $r = Mesclar $na70.id $dados70; $d = Dccs70 $na70.id
    Conferir "DCCS N/A: o Executivo não altera os dados do DCCS no mesmo estado (a API mantém)" ($r.Status -eq 200 -and (Inicial70 $d)) "status $($r.Status) $($d.numeroDCCs)"
    $q70 = Ind70 "DCCS DESC Sim Nao nenhuma fim" $true "Não" $nenhuma70 -Submeter
    $r = Fim70 $q70.id ([ordered]@{ statusDccs = "Finalizado" })
    Conferir "DESC Sim + Não + Nenhuma: a Central finaliza sem as descrições e sem dados do DCCS -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
    $z70 = Ind70 "DCCS DESC Sim Nao sem condicao fim" $true "Não" $null -Submeter
    $r = Fim70 $z70.id ([ordered]@{ statusDccs = "Finalizado" })
    Conferir "DESC Sim + Não sem nada marcado: as descrições não são cobradas (só as condições, como sempre)" ($r.Status -eq 422 -and (Ids $r) -contains "condicoesIndependencia" -and -not ((Ids $r) -contains "descricaoOportunidadePt") -and -not ((Ids $r) -contains "linkDccs")) "status $($r.Status) $((Ids $r) -join ', ')"
    $w70 = Ind70 "DCCS DESC Nao Nao nenhuma fim" $false "Não" $nenhuma70 -Submeter
    $r = Fim70 $w70.id ([ordered]@{ statusDccs = "Finalizado" })
    Conferir "DESC Não + Não: como antes, finalizar sem as descrições -> 422 com PT e EN, sem o Link" ($r.Status -eq 422 -and (Ids $r) -contains "descricaoOportunidadePt" -and (Ids $r) -contains "descricaoOportunidadeIngles" -and -not ((Ids $r) -contains "linkDccs")) "status $($r.Status) $((Ids $r) -join ', ')"
    $c70 = Ind70 "DCCS DESC Nao Nao condicao fim" $false "Não" $cond70 -Submeter
    $r = Fim70 $c70.id ([ordered]@{ statusDccs = "Finalizado" })
    Conferir "DESC Não + Não + condição: como antes, 422 com Número, datas, Analista e as descrições, sem o Link" ($r.Status -eq 422 -and (Ids $r) -contains "numeroDCCs" -and (Ids $r) -contains "descricaoOportunidadePt" -and -not ((Ids $r) -contains "linkDccs")) "status $($r.Status) $((Ids $r) -join ', ')"
    $h70 = Ind70 "DCCS DESC Central" $true "Não" $cond70
    $r = Mesclar $h70.id $dados70 -usuario $EmailHub -perfil 3; $d = Dccs70 $h70.id
    Conferir "Central no mesmo estado grava os cinco dados do DCCS (sem mudança)" ($r.Status -eq 200 -and (Gravou70 $d)) "status $($r.Status) $($d.numeroDCCs)"
}

Write-Host "71. Rodada 25->26/11: Status da solicitação 'Pendente Engagement Team'"
$pet = "Pendente Engagement Team"
$lst71 = @((Chamar GET "$api/choiceOptions/get/byField?nomeInterno=StatusAtendimento").Json.data)
$txt71 = @($lst71 | ForEach-Object { if ($_.opcao) { $_.opcao } elseif ($_.texto) { $_.texto } else { "$_" } })
Conferir "Lista StatusAtendimento com '$pet' no fim, depois das 5 opções de antes (script 57)" ($txt71.Count -eq 6 -and $txt71[5] -eq $pet -and $txt71[1] -eq "Em atendimento") "$($txt71 -join ' | ')"
if ($EmailHub) {
    $s71 = (Chamar POST "$api/create/submit" (Completa "Status pendente ET" 1000 @((NovaSplit "Ana" 1000)))).Json.data
    $r = Mesclar $s71.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    Conferir "Central grava '$pet' numa submetida" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq $pet) "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
    $r = Mesclar $s71.id ([ordered]@{ statusAtendimento = "Em atendimento" })
    $d = Dccs70 $s71.id
    Conferir "Executivo envia outro status: a API mantém '$pet' (só a Central altera)" ($r.Status -eq 200 -and $d.statusAtendimento -eq $pet) "status $($r.Status) '$($d.statusAtendimento)'"
    $it = ItemLista $s71.id
    Conferir "Lista do Executivo traz a submetida com o status '$pet'" ($it -and $it.statusAtendimento -eq $pet) "'$($it.statusAtendimento)'"
    $f71 = @((Chamar GET "$api/list/byUserAccess?atendimento=$([uri]::EscapeDataString($pet))&pageSize=200" -usuario $EmailHub -perfil 3).Json.data)
    Conferir "Filtro da lista por '$pet' traz a submetida e só esse status" (@($f71 | Where-Object { $_.id -eq $s71.id }).Count -eq 1 -and @($f71 | Where-Object { $_.statusAtendimento -ne $pet }).Count -eq 0) "$($f71.Count) itens"
    $r = Mesclar $s71.id ([ordered]@{ statusAtendimento = "Pendente" }) -usuario $EmailHub -perfil 3
    Conferir "Valor fora da lista recusado (400, Escolha uma opção da lista)" ($r.Status -eq 400 -and (Ids $r) -contains "statusAtendimento") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Mesclar $s71.id ([ordered]@{ statusAtendimento = "Em atendimento" }) -usuario $EmailHub -perfil 3
    Conferir "Central volta o status para 'Em atendimento'" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq "Em atendimento") "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
    $d71 = (Chamar POST "$api/create/draft" (Completa "Rascunho pendente ET" 1000 @((NovaSplit "Ana" 1000)))).Json.data
    $r = Mesclar $d71.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    Conferir "Central grava '$pet' num rascunho do Executivo" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq $pet) "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
    $it = ItemLista $d71.id
    Conferir "Lista do Executivo traz o rascunho com o status '$pet' (situação Rascunho)" ($it -and $it.statusAtendimento -eq $pet -and $it.statusSolicitacao -eq 1) "'$($it.statusAtendimento)' $($it.statusSolicitacao)"
    $r = Mesclar $d71.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Rascunho pendente ET alterado" })
    Conferir "Executivo altera o rascunho marcado e o status continua (o salvar não exige comentário)" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq $pet) "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
    $v71 = (Chamar GET "$api/get?id=$($d71.id)" -usuario $EmailHub -perfil 3).Json.data
    $r = Mesclar $d71.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Rascunho pendente ET de novo" })
    $v71 | Add-Member -NotePropertyName versaoLida -NotePropertyValue "2020-01-01T00:00:00" -Force
    $v71.statusAtendimento = "Em atendimento"
    $r = Chamar POST "$api/update" $v71 -usuario $EmailHub -perfil 3
    $d = Dccs70 $d71.id
    Conferir "Central salva o rascunho com a tela desatualizada (o Executivo alterou depois) -> 409 e nada grava" ($r.Status -eq 409 -and $d.statusAtendimento -eq $pet -and $d.tituloOportunidade -eq "$($Prefixo)Rascunho pendente ET de novo") "status $($r.Status) '$($d.statusAtendimento)' '$($d.tituloOportunidade)'"
    $v71 = (Chamar GET "$api/get?id=$($d71.id)" -usuario $EmailHub -perfil 3).Json.data
    $v71 | Add-Member -NotePropertyName versaoLida -NotePropertyValue $v71.modifiedDate -Force
    $r = Chamar POST "$api/update" $v71 -usuario $EmailHub -perfil 3
    Conferir "Central salva o rascunho com a versão atual -> 200" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $rv.id; tituloOportunidade = "$($Prefixo)Versao 3"; versaoLida = "2020-01-01T00:00:00" })
    Conferir "Executivo no rascunho continua sem conferência da versão (igual a antes)" ($r.Status -eq 200) "status $($r.Status)"
    $x71 = Completa "Submeter desatualizado" 1000 @((NovaSplit "Ana" 1000))
    $b71 = (Chamar POST "$api/create/draft" $x71).Json.data
    $r = Mesclar $b71.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Submeter desatualizado alterado" })
    $x71.id = $b71.id; $x71.versaoLida = "2020-01-01T00:00:00"
    $r = Chamar POST "$api/create/submit" $x71 -usuario $EmailHub -perfil 3
    $d = Dccs70 $b71.id
    Conferir "Central salva e envia (Submeter) um rascunho com a tela desatualizada -> 409 e o rascunho continua como o Executivo deixou" ($r.Status -eq 409 -and $d.statusSolicitacao -eq 1 -and $d.tituloOportunidade -eq "$($Prefixo)Submeter desatualizado alterado") "status $($r.Status) $($d.statusSolicitacao) '$($d.tituloOportunidade)'"
    $x71.versaoLida = "2020-01-01T00:00:00"; $x71.tituloOportunidade = "$($Prefixo)Submeter do Executivo"
    $r = Chamar POST "$api/create/submit" $x71
    Conferir "Executivo salva e envia o próprio rascunho sem conferência da versão (igual a antes) -> 200" ($r.Status -in 200, 201) "status $($r.Status) $((Ids $r) -join ', ')"
    $n71 = Completa "Status na criacao" 1000 @((NovaSplit "Ana" 1000)); $n71.statusAtendimento = $pet
    $c71 = (Chamar POST "$api/create/draft" $n71).Json.data
    Conferir "Executivo cria o rascunho enviando o status novo: não grava (só a Central altera)" (-not $c71.statusAtendimento) "'$($c71.statusAtendimento)'"
    $r = Mesclar $c71.id ([ordered]@{ statusAtendimento = $pet })
    Conferir "Executivo envia o status novo no próprio rascunho: a API mantém vazio" ($r.Status -eq 200 -and -not $r.Json.data.statusAtendimento) "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
    $r = Chamar GET "$api/get?id=$($c71.id)" -usuario $OutroEmail -perfil 3
    $r2 = Chamar POST "$api/update" ([ordered]@{ id = $c71.id; statusAtendimento = $pet }) -usuario $OutroEmail -perfil 3
    Conferir "Cabeçalho Central sem o perfil no cadastro, sem projeto em comum e sem Team Member: 404 ao abrir e ao salvar (a visão total exige o perfil no cadastro)" ($r.Status -eq 404 -and $r2.Status -eq 404) "status $($r.Status) / $($r2.Status)"
    if ($EmailTmRw) {
        $t71 = Completa "Status Team Member" 1000 @((NovaSplit "Ana" 1000)); $t71.teamMembers = @([ordered]@{ usuarioEmail = $EmailTmRw; usuarioNome = "TM RW"; papelOportunidade = "None"; acessoOportunidade = "Read/Write" })
        $tm71 = (Chamar POST "$api/create/draft" $t71).Json.data
        $r = Mesclar $tm71.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailTmRw -perfil 2
        Conferir "Team Member Read/Write envia o status novo: a API mantém (só a Central altera)" ($r.Status -eq 200 -and -not $r.Json.data.statusAtendimento) "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
    }
    if ($EmailAdmin) {
        $a71 = Completa "Status Administrador" 1000 @((NovaSplit "Ana" 1000)); $a71.teamMembers = @([ordered]@{ usuarioEmail = $EmailAdmin; usuarioNome = "Admin"; papelOportunidade = "None"; acessoOportunidade = "Read/Write" })
        $ad71 = (Chamar POST "$api/create/draft" $a71).Json.data
        $r = Mesclar $ad71.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailAdmin -perfil 1
        Conferir "Administrador grava o status novo num rascunho (como a Central)" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq $pet) "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
        $v = (Chamar GET "$api/get?id=$($ad71.id)" -usuario $EmailAdmin -perfil 1).Json.data
        $v | Add-Member -NotePropertyName versaoLida -NotePropertyValue "2020-01-01T00:00:00" -Force
        $r = Chamar POST "$api/update" $v -usuario $EmailAdmin -perfil 1
        Conferir "Administrador com a tela desatualizada no rascunho -> 409" ($r.Status -eq 409) "status $($r.Status)"
        $v = (Chamar GET "$api/get?id=$($ad71.id)" -usuario $EmailAdmin -perfil 1).Json.data
        $v | Add-Member -NotePropertyName versaoLida -NotePropertyValue $v.modifiedDate -Force; $v.statusAtendimento = "Em atendimento"
        $r = Chamar POST "$api/update" $v -usuario $EmailAdmin -perfil 1
        Conferir "Administrador volta o status com a versão atual -> 200" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq "Em atendimento") "status $($r.Status) '$($r.Json.data.statusAtendimento)'"
    }
    $r = Chamar POST "$api/submit?id=$($d71.id)"
    $d = Dccs70 $d71.id
    Conferir "Executivo submete o rascunho marcado: o status continua '$pet' até a Central mudar" ($r.Status -eq 200 -and $d.statusSolicitacao -eq 2 -and $d.statusAtendimento -eq $pet) "status $($r.Status) $($d.statusSolicitacao) '$($d.statusAtendimento)'"
}

Write-Host "72. Rodada 26/11: com 'Pendente Engagement Team', criador e Team Member Read/Write alteram a aba Dados para Oportunidade da submetida"
if ($EmailHub) {
    $tm72 = @()
    if ($EmailTmRw) { $tm72 += [ordered]@{ usuarioEmail = $EmailTmRw; usuarioNome = "TM RW"; papelOportunidade = "None"; acessoOportunidade = "Read/Write" } }
    if ($EmailTmRo) { $tm72 += [ordered]@{ usuarioEmail = $EmailTmRo; usuarioNome = "TM RO"; papelOportunidade = "None"; acessoOportunidade = "Read-Only" } }
    function Sub72([string]$titulo) {
        $x = Completa $titulo 1000 @((NovaSplit "Ana" 1000)); $x.teamMembers = @($tm72)
        (Chamar POST "$api/create/submit" $x).Json.data
    }
    function Hub72($id) { (Chamar GET "$api/get?id=$id" -usuario $EmailHub -perfil 3).Json.data }
    $s72 = Sub72 "Aba1 pendente ET"
    $r = Mesclar $s72.id ([ordered]@{ statusAtendimento = "Em atendimento" }) -usuario $EmailHub -perfil 3
    $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Aba1 sem o status" })
    $d = Hub72 $s72.id
    Conferir "Submetida com outro status (Em atendimento): o Executivo envia a aba 1 e a API mantém (só abas 2 a 5), sem erro" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 pendente ET") "status $($r.Status) '$($d.tituloOportunidade)'"
    $r = Mesclar $s72.id ([ordered]@{ statusAtendimento = $pet; tituloOportunidade = "$($Prefixo)Aba1 com o status no corpo" })
    $d = Hub72 $s72.id
    Conferir "Executivo envia '$pet' junto com a aba 1 numa submetida com outro status: a regra lê o status gravado (aba 1 e status mantidos)" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 pendente ET" -and $d.statusAtendimento -eq "Em atendimento") "status $($r.Status) '$($d.tituloOportunidade)' '$($d.statusAtendimento)'"
    $r = Mesclar $s72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    Conferir "Central marca '$pet' na submetida" ($r.Status -eq 200 -and $r.Json.data.statusAtendimento -eq $pet) "status $($r.Status)"
    $g = (Chamar GET "$api/get?id=$($s72.id)").Json.data
    Conferir "GET do criador com o status ativo: podeEditarAbas = true e podeEditar = false (a tela libera a aba 1 pelo status)" ($g.podeEditarAbas -eq $true -and $g.podeEditar -eq $false -and $g.statusAtendimento -eq $pet) "$($g.podeEditar) $($g.podeEditarAbas)"
    $sp0 = NovaSplit "Ana" 600; $sp = NovaSplit "Bia" 400
    $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Aba1 alterada pelo criador"; descricaoOportunidade = "Ajuste pedido pela Central"; stage = "Contacted"; oralsAnticipated = "Yes"; splits = @($sp0, $sp) })
    $d = Hub72 $s72.id
    Conferir "Criador altera Dados Gerais, Basic Information, Opportunity Details e as splits com o status ativo -> 200 e grava" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 alterada pelo criador" -and $d.descricaoOportunidade -eq "Ajuste pedido pela Central" -and $d.stage -eq "Contacted" -and $d.oralsAnticipated -eq "Yes" -and @($d.splits).Count -eq 2) "status $($r.Status) $((Ids $r) -join ', ') '$($d.tituloOportunidade)' $($d.stage) $(@($d.splits).Count)"
    Conferir "Depois do salvar do criador: continua submetida e com '$pet'" ($d.statusSolicitacao -eq 2 -and $d.statusAtendimento -eq $pet) "$($d.statusSolicitacao) '$($d.statusAtendimento)'"
    $novoTm = @($tm72) + @([ordered]@{ usuarioEmail = $EmailHub; usuarioNome = "Central como membro"; papelOportunidade = "None"; acessoOportunidade = "Read-Only" })
    $r = Mesclar $s72.id ([ordered]@{ teamMembers = $novoTm })
    $d = Hub72 $s72.id
    Conferir "Criador inclui um Team Member (Related Details) com o status ativo -> 200 e grava" ($r.Status -eq 200 -and @($d.teamMembers | Where-Object { $_.usuarioEmail -eq $EmailHub }).Count -eq 1) "status $($r.Status) $((Ids $r) -join ', ') $(@($d.teamMembers).Count)"
    $trocado = @($novoTm | ForEach-Object { $m = [ordered]@{} + $_; if ($m.usuarioEmail -eq $EmailHub) { $m.acessoOportunidade = "Read/Write" }; $m })
    $r = Mesclar $s72.id ([ordered]@{ teamMembers = $trocado })
    $d = Hub72 $s72.id
    Conferir "Criador troca o acesso de um Team Member com o status ativo -> 200 e grava" ($r.Status -eq 200 -and @($d.teamMembers | Where-Object { $_.usuarioEmail -eq $EmailHub -and $_.acessoOportunidade -eq "Read/Write" }).Count -eq 1) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Mesclar $s72.id ([ordered]@{ teamMembers = @($tm72) })
    $d = Hub72 $s72.id
    Conferir "Criador remove o Team Member incluído com o status ativo -> 200 e grava" ($r.Status -eq 200 -and @($d.teamMembers | Where-Object { $_.usuarioEmail -eq $EmailHub }).Count -eq 0) "status $($r.Status) $(@($d.teamMembers).Count)"
    $r = Mesclar $s72.id ([ordered]@{ teamMembers = @($tm72) + @([ordered]@{ usuarioEmail = "naoexiste.72@empresa.com"; usuarioNome = "X"; papelOportunidade = "None"; acessoOportunidade = "Read-Only" }) })
    Conferir "Team Member fora do cadastro recusado com o status ativo (como no rascunho)" ($r.Status -eq 400 -and (Ids $r) -contains "teamMembers") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Mesclar $s72.id ([ordered]@{ teamMembers = @($tm72) + @([ordered]@{ usuarioEmail = $EmailHub; usuarioNome = "A"; papelOportunidade = "None"; acessoOportunidade = "Read-Only" }, [ordered]@{ usuarioEmail = $EmailHub; usuarioNome = "B"; papelOportunidade = "None"; acessoOportunidade = "Read/Write" }) })
    Conferir "Mesmo usuário duas vezes em Team Member recusado com o status ativo" ($r.Status -eq 400 -and (Ids $r) -contains "teamMembers") "status $($r.Status) $((Ids $r) -join ', ')"
    $antes = Hub72 $s72.id
    $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Aba1 com campos da Central"; statusAtendimento = "Em atendimento"; analistaAtendimentoEmail = $EmailHub; analistaAtendimentoNome = "Central"; statusCriacaoOportunidade = "Finalizado"; statusDesc = "Hub"; responsavelCelula = $EmailHub; statusBck = "Finalizado" })
    $d = Hub72 $s72.id
    Conferir "Criador envia campos da Central junto com a aba 1: a aba 1 grava e os da Central ficam como estavam" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 com campos da Central" -and $d.statusAtendimento -eq $pet -and "$($d.analistaAtendimentoEmail)" -eq "$($antes.analistaAtendimentoEmail)" -and "$($d.statusCriacaoOportunidade)" -eq "$($antes.statusCriacaoOportunidade)" -and "$($d.statusDesc)" -eq "$($antes.statusDesc)" -and "$($d.responsavelCelula)" -eq "$($antes.responsavelCelula)" -and "$($d.statusBck)" -eq "$($antes.statusBck)") "status $($r.Status) '$($d.statusAtendimento)' '$($d.analistaAtendimentoEmail)' '$($d.statusCriacaoOportunidade)' '$($d.statusBck)'"
    $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "" })
    $d = Hub72 $s72.id
    Conferir "Obrigatório da aba 1 vazio com o status ativo -> recusado (como no submit) e nada grava" ($r.Status -in 400, 422 -and (Ids $r) -contains "tituloOportunidade" -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 com campos da Central") "status $($r.Status) $((Ids $r) -join ', ') '$($d.tituloOportunidade)'"
    $r = Mesclar $s72.id ([ordered]@{ primaryGeography = "Atlantida 72"; tituloOportunidade = "$($Prefixo)Fora da lista" })
    $d = Hub72 $s72.id
    Conferir "Valor fora da lista na aba 1 com o status ativo -> recusado (listas do submit) e nada grava" ($r.Status -in 400, 422 -and (Ids $r) -contains "primaryGeography" -and $d.primaryGeography -eq "Brazil") "status $($r.Status) $((Ids $r) -join ', ') '$($d.primaryGeography)'"
    $r = Mesclar $s72.id ([ordered]@{ expectedStartDate = "2026-12-01"; expectedCloseDate = "2026-12-15" })
    Conferir "Datas invertidas na aba 1 com o status ativo -> recusado" ($r.Status -in 400, 422 -and (Ids $r) -contains "expectedStartDate") "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Mesclar $s72.id ([ordered]@{ oportunidadeJaCriada = "Sim"; numeroOportunidade = "OPP-72-CORPO" })
    $d = Hub72 $s72.id
    $msg = "$(@($r.Json.errors | Where-Object { $_.id -eq 'NumeroOportunidade' } | ForEach-Object { $_.message }))"
    Conferir "'Já foi criada?' = Sim sem ID Oportunidade com o status ativo: recusado, o número do corpo não grava e a mensagem manda pedir à Central" ($r.Status -in 400, 422 -and -not $d.jupiterOpportunityId -and $d.oportunidadeJaCriada -ne "Sim" -and $msg -match "Central de Cadastro") "status $($r.Status) $((Ids $r) -join ', ') '$($d.jupiterOpportunityId)' $msg"
    $r = Chamar POST "$api/idIntegracao" ([ordered]@{ id = $s72.id; jupiterOpportunityId = "OPP-72-$($s72.id)" }) -usuario $EmailHub -perfil 3
    $r = Mesclar $s72.id ([ordered]@{ oportunidadeJaCriada = "Sim"; numeroOportunidade = "OPP-72-OUTRO-$($s72.id)" })
    $d = Hub72 $s72.id
    Conferir "Com o ID gravado pela Central (Salvar ID), o criador responde 'Já foi criada?' = Sim -> 200; o número do corpo não troca o ID" ($r.Status -eq 200 -and $d.oportunidadeJaCriada -eq "Sim" -and $d.jupiterOpportunityId -eq "OPP-72-$($s72.id)") "status $($r.Status) $((Ids $r) -join ', ') '$($d.jupiterOpportunityId)'"
    $r = Mesclar $s72.id ([ordered]@{ oportunidadeJaCriada = "Não"; splits = @((NovaSplit "Ana" 1000)) })
    $d = Hub72 $s72.id
    Conferir "Criador volta 'Já foi criada?' para Não com o status ativo -> 200" ($r.Status -eq 200 -and $d.oportunidadeJaCriada -eq "Não") "status $($r.Status) $((Ids $r) -join ', ')"
    $v = (Chamar GET "$api/get?id=$($s72.id)").Json.data
    Start-Sleep -Milliseconds 1200   # a versão lida tem tolerância de 1 s
    $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Aba1 pela Central" }) -usuario $EmailHub -perfil 3
    $v.tituloOportunidade = "$($Prefixo)Aba1 tela desatualizada"
    $v | Add-Member -NotePropertyName versaoLida -NotePropertyValue $v.modifiedDate -Force
    $r = Chamar POST "$api/update" $v
    $d = Hub72 $s72.id
    Conferir "Criador com a tela desatualizada (a Central salvou depois) -> 409 e nada grava" ($r.Status -eq 409 -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 pela Central") "status $($r.Status) '$($d.tituloOportunidade)'"
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s72.id; tituloOportunidade = "$($Prefixo)Corpo sem o Tipo"; teamMembers = @($tm72); versaoLida = (Hub72 $s72.id).modifiedDate })
    $d = Hub72 $s72.id
    Conferir "Corpo sem o Tipo de solicitação com o status ativo: regra das abas, a aba 1 fica como estava" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 pela Central" -and $d.tipoRequisicao) "status $($r.Status) '$($d.tituloOportunidade)' '$($d.tipoRequisicao)'"
    if ($EmailTmRw) {
        $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Aba1 pelo TM RW"; splits = @((NovaSplit "Ana" 1000)) }) -usuario $EmailTmRw -perfil 2
        $d = Hub72 $s72.id
        Conferir "Team Member Read/Write altera a aba 1 com o status ativo -> 200 e grava" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Aba1 pelo TM RW" -and @($d.splits).Count -eq 1) "status $($r.Status) $((Ids $r) -join ', ') '$($d.tituloOportunidade)'"
    }
    if ($EmailTmRo) {
        $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Aba1 pelo TM RO" }) -usuario $EmailTmRo -perfil 2
        $d = Hub72 $s72.id
        Conferir "Team Member Read-Only com o status ativo continua recusado e nada grava" ($r.Status -in 403, 409 -and $d.tituloOportunidade -ne "$($Prefixo)Aba1 pelo TM RO") "status $($r.Status) '$($d.tituloOportunidade)'"
    }
    $atual = (Hub72 $s72.id).tituloOportunidade
    $r = Mesclar $s72.id ([ordered]@{ statusAtendimento = "Em atendimento" }) -usuario $EmailHub -perfil 3
    $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Depois do status"; descricaoOportunidade = $null })
    $d = Hub72 $s72.id
    Conferir "Central volta para 'Em atendimento': a aba 1 enviada pelo Executivo volta a ser mantida pela API; nada apagado" ($r.Status -eq 200 -and $d.tituloOportunidade -eq $atual -and $d.descricaoOportunidade -eq "Ajuste pedido pela Central" -and $d.stage -eq "Contacted") "status $($r.Status) '$($d.tituloOportunidade)' '$($d.descricaoOportunidade)'"
    $r = Mesclar $s72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Central sem o status" }) -usuario $EmailHub -perfil 3
    Conferir "Central continua alterando a aba 1 da submetida com outro status (sem mudança)" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)Central sem o status") "status $($r.Status)"
    # Engagement filho: os Dados Gerais que o Executivo não vê continuam só com a Central (D-75)
    $f72 = Filho69 "Filho pendente ET"; $f72.teamMembers = @($tm72)
    $f72 = (Chamar POST "$api/create/submit" $f72).Json.data
    $r = Mesclar $f72.id ([ordered]@{ tipoDocumento = "CNPJ (Matriz)"; documento = "11222333000181"; cliente = "Cliente Teste"; utilizarDrmsExistente = "Não"; numeroEngagementPai = "E-72"; statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    Conferir "Central completa os Dados Gerais do filho e marca '$pet'" ($r.Status -eq 200 -and $r.Json.data.numeroEngagementPai -eq "E-72" -and $r.Json.data.statusAtendimento -eq $pet) "status $($r.Status) $((Ids $r) -join ', ')"
    $r = Mesclar $f72.id ([ordered]@{ documento = "45723174000110"; cliente = "Outro Cliente"; numeroEngagementPai = "E-EXEC"; utilizarDrmsExistente = "Sim"; tituloOportunidade = "$($Prefixo)Filho alterado pelo criador" })
    $d = Hub72 $f72.id
    Conferir "Engagement filho com o status ativo: o criador altera a aba 1; Documento, Cliente, DRMS existente e engagement pai ficam como a Central gravou" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Filho alterado pelo criador" -and $d.documento -eq "11222333000181" -and $d.cliente -eq "Cliente Teste" -and $d.numeroEngagementPai -eq "E-72" -and $d.utilizarDrmsExistente -eq "Não") "status $($r.Status) $((Ids $r) -join ', ') '$($d.documento)' '$($d.cliente)' '$($d.numeroEngagementPai)' '$($d.utilizarDrmsExistente)'"
    $f72b = (Chamar POST "$api/create/submit" (Filho69 "Filho pendente ET sem dados gerais")).Json.data
    $r = Mesclar $f72b.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    $r = Mesclar $f72b.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Filho sem dados gerais alterado"; documento = "11222333000181"; tipoDocumento = "CNPJ (Matriz)"; cliente = "Pelo Executivo" })
    $d = Hub72 $f72b.id
    Conferir "Engagement filho sem os Dados Gerais da Central: o criador salva a aba 1 (os ocultos não são cobrados) e não preenche os da Central" ($r.Status -eq 200 -and $d.tituloOportunidade -eq "$($Prefixo)Filho sem dados gerais alterado" -and -not $d.documento -and -not $d.cliente) "status $($r.Status) $((Ids $r) -join ', ') '$($d.documento)' '$($d.cliente)'"
    $r = Mesclar $f72.id ([ordered]@{ tipoRequisicao = $TipoRequisicaoTeste; tituloOportunidade = "$($Prefixo)Filho trocado de tipo" })
    $d = Hub72 $f72.id
    Conferir "Engagement filho com o status ativo: o criador tenta trocar o Tipo; o Tipo continua Engagement filho e o engagement pai fica" ($r.Status -eq 200 -and $d.tipoRequisicao -eq "Engagement filho" -and $d.numeroEngagementPai -eq "E-72" -and $d.tituloOportunidade -eq "$($Prefixo)Filho trocado de tipo") "status $($r.Status) $((Ids $r) -join ', ') '$($d.tipoRequisicao)' '$($d.numeroEngagementPai)'"
    $r = Mesclar $f72.id ([ordered]@{ tipoRequisicao = "Client retention"; reservadoTextoDESCSRM = "Independencia do filho 72" })
    $d = Hub72 $f72.id
    Conferir "Engagement filho com o status ativo: corpo com outro Tipo e alteração na Independência; o Tipo continua filho e a Independência grava (aplicabilidade do Tipo final)" ($r.Status -eq 200 -and $d.tipoRequisicao -eq "Engagement filho" -and $d.reservadoTextoDESCSRM -eq "Independencia do filho 72") "status $($r.Status) $((Ids $r) -join ', ') '$($d.tipoRequisicao)' '$($d.reservadoTextoDESCSRM)'"
    $n72 = Sub72 "Local vira filho"
    $r = Mesclar $n72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    $r = Mesclar $n72.id ([ordered]@{ tipoRequisicao = "Engagement filho"; numeroEngagementPai = "E-PELO-EXEC"; oportunidadePredecessora = "OPP-72"; tituloOportunidade = "$($Prefixo)Local tentou virar filho" })
    $d = Hub72 $n72.id
    Conferir "Com o status ativo, o criador tenta trocar o Tipo para Engagement filho: o Tipo e o engagement pai ficam como estavam (troca da Central, D-95); o resto grava" ($r.Status -eq 200 -and $d.tipoRequisicao -eq $TipoRequisicaoTeste -and -not $d.numeroEngagementPai -and $d.tituloOportunidade -eq "$($Prefixo)Local tentou virar filho") "status $($r.Status) $((Ids $r) -join ', ') '$($d.tipoRequisicao)' '$($d.numeroEngagementPai)'"
    $r = Mesclar $n72.id ([ordered]@{ tipoRequisicao = "Aditivo"; numeroEngagementAditivo = "E-AD-72"; opportunityType = "New"; oportunidadePredecessora = "OPP-72" })
    $d = Hub72 $n72.id
    Conferir "Com o status ativo, o criador troca o Tipo para Aditivo: grava o Tipo e o Opportunity Type passa a Expand (como no rascunho)" ($r.Status -eq 200 -and $d.tipoRequisicao -eq "Aditivo" -and $d.opportunityType -eq "Expand" -and $d.numeroEngagementAditivo -eq "E-AD-72") "status $($r.Status) $((Ids $r) -join ', ') '$($d.tipoRequisicao)' '$($d.opportunityType)'"
    $c72 = Sub72 "Fluxo reduzido"
    $r = Mesclar $c72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    $r = Mesclar $c72.id ([ordered]@{ tipoRequisicao = "Client retention"; splits = @((NovaSplit "Bia" 300), (NovaSplit "Caio" 700)); tituloOportunidade = "$($Prefixo)Fluxo reduzido alterado" })
    $d = Hub72 $c72.id
    Conferir "Fluxo reduzido com o status ativo (Client retention): grava o Tipo; Basic Information, splits e Opportunity Details ficam como estavam" ($r.Status -eq 200 -and $d.tipoRequisicao -eq "Client retention" -and @($d.splits).Count -eq 1 -and $d.tituloOportunidade -eq "$($Prefixo)Fluxo reduzido") "status $($r.Status) $((Ids $r) -join ', ') '$($d.tipoRequisicao)' $(@($d.splits).Count) '$($d.tituloOportunidade)'"
    $i72 = Sub72 "DCCS com o status"
    $r = Mesclar $i72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    $m72 = [ordered]@{ clienteConstaDesc = $true; dccsExistente = "Não"; condicoesIndependencia = $cond70; tituloOportunidade = "$($Prefixo)DCCS e aba 1" }
    foreach ($k in $dados70.Keys) { $m72[$k] = $dados70[$k] }
    $r = Mesclar $i72.id $m72
    $d = Hub72 $i72.id
    Conferir "Com o status ativo e o estado da D-89 (DESC Sim, DCCS Não, condição): o criador grava a aba 1 e os cinco dados do DCCS no mesmo salvar" ($r.Status -eq 200 -and (Gravou70 $d) -and $d.tituloOportunidade -eq "$($Prefixo)DCCS e aba 1") "status $($r.Status) $((Ids $r) -join ', ') $($d.numeroDCCs)"
    if ($EmailAdmin) {
        $a72 = Completa "Admin pendente ET" 1000 @((NovaSplit "Ana" 1000)); $a72.teamMembers = @($tm72) + @([ordered]@{ usuarioEmail = $EmailAdmin; usuarioNome = "Admin"; papelOportunidade = "None"; acessoOportunidade = "Read/Write" })
        $a72 = (Chamar POST "$api/create/submit" $a72).Json.data
        $r = Mesclar $a72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailAdmin -perfil 1
        $r = Mesclar $a72.id ([ordered]@{ tituloOportunidade = "$($Prefixo)Admin altera a aba 1"; statusBck = "Hub" }) -usuario $EmailAdmin -perfil 1
        Conferir "Administrador com o status ativo altera a aba 1 e os campos da Central (sem mudança)" ($r.Status -eq 200 -and $r.Json.data.tituloOportunidade -eq "$($Prefixo)Admin altera a aba 1" -and $r.Json.data.statusBck -eq "Hub") "status $($r.Status) $((Ids $r) -join ', ')"
        $r = Mesclar $a72.id ([ordered]@{ tituloOportunidade = "" }) -usuario $EmailAdmin -perfil 1
        Conferir "Administrador com o status ativo: obrigatório da aba 1 vazio recusado (regra da Central, sem mudança)" ($r.Status -in 400, 422 -and (Ids $r) -contains "tituloOportunidade") "status $($r.Status) $((Ids $r) -join ', ')"
    }
    if ($EmailTmRw) {
        $x72 = Sub72 "TM RW se remove"
        $r = Mesclar $x72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
        $r = Mesclar $x72.id ([ordered]@{ teamMembers = @($tm72 | Where-Object { $_.usuarioEmail -ne $EmailTmRw }) }) -usuario $EmailTmRw -perfil 2
        $r2 = Chamar GET "$api/get?id=$($x72.id)" -usuario $EmailTmRw -perfil 2
        Conferir "Team Member Read/Write se remove com o status ativo: grava e perde o acesso (404 ao abrir), como no rascunho" ($r.Status -eq 200 -and $r2.Status -eq 404) "status $($r.Status) / $($r2.Status)"
    }
    # D-96: cada salvar nesse estado confere a aba 1; dado antigo fora da lista atual é cobrado também de quem só altera as abas 2 a 5
    if ($SqlBanco -and $SqlServidor -like "(localdb)*") {
        $l72 = Sub72 "Dado antigo na aba 1"
        $r = Mesclar $l72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
        & sqlcmd -S $SqlServidor -E -d $SqlBanco -b -Q "SET NOCOUNT ON; UPDATE HUB.HUBOpportunities SET PrimaryGeography = N'Geografia antiga 72' WHERE Id = $($l72.id)" | Out-Null
        $r = Mesclar $l72.id ([ordered]@{ reservadoTextoOrcamento = "So a aba 5" })
        $d = Hub72 $l72.id
        Conferir "Com o status ativo, dado antigo da aba 1 fora da lista atual é cobrado também no salvar só da aba 5 (D-96) e nada grava" ($r.Status -in 400, 422 -and (Ids $r) -contains "primaryGeography" -and $d.reservadoTextoOrcamento -ne "So a aba 5") "status $($r.Status) $((Ids $r) -join ', ')"
        $r = Mesclar $l72.id ([ordered]@{ statusAtendimento = "Em atendimento" }) -usuario $EmailHub -perfil 3
        $r = Mesclar $l72.id ([ordered]@{ reservadoTextoOrcamento = "So a aba 5" })
        Conferir "Com outro status, o mesmo dado antigo não barra o salvar das abas 2 a 5 (como antes)" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
        & sqlcmd -S $SqlServidor -E -d $SqlBanco -b -Q "SET NOCOUNT ON; UPDATE HUB.HUBOpportunities SET Stage = N'Stage antigo 72' WHERE Id = $($c72.id)" | Out-Null
        $r = Mesclar $c72.id ([ordered]@{ gupInformada = "GUP fluxo reduzido 72" })
        $d = Hub72 $c72.id
        Conferir "Fluxo reduzido com o status ativo: valor antigo num sub-step travado (Stage) não barra o salvar do Executivo; ele não altera esse campo (revisão B1)" ($r.Status -eq 200 -and $d.gupInformada -eq "GUP fluxo reduzido 72" -and $d.stage -eq "Stage antigo 72") "status $($r.Status) $((Ids $r) -join ', ') '$($d.stage)'"
    }
    # Rascunho com o status: sem mudança (o Executivo já altera tudo e o salvar não cobra obrigatórios)
    $d72 = (Chamar POST "$api/create/draft" (Completa "Rascunho aba1 pendente" 1000 @((NovaSplit "Ana" 1000)))).Json.data
    $r = Mesclar $d72.id ([ordered]@{ statusAtendimento = $pet }) -usuario $EmailHub -perfil 3
    $r = Mesclar $d72.id ([ordered]@{ tituloOportunidade = "" })
    Conferir "Rascunho com o status: o salvar continua sem cobrar obrigatórios (sem mudança)" ($r.Status -eq 200) "status $($r.Status) $((Ids $r) -join ', ')"
}

Write-Host "73. Rodada 27/11: Engagement filho com Proposta Final e Aceite do cliente opcionais para finalizar o Engagement"
if ($EmailHub) {
    $c73 = Completa "Filho Orcamento 27-11" 1000 @((NovaSplit "Ana" 1000)); $c73.tipoRequisicao = "Engagement filho"; $c73.numeroEngagementPai = "ENG-73"; $c73.oportunidadePredecessora = "OPP-73"
    $f73 = (Chamar POST "$api/create/submit" $c73 -usuario $EmailHub -perfil 3).Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $f73.id; reembolsoDespesas = $reemb; statusEngagement = "Finalizado" }) -usuario $EmailHub -perfil 3
    Conferir "Engagement filho: a Central finaliza o Engagement sem Proposta Final e sem Aceite do cliente -> 200" ($r.Status -eq 200 -and $r.Json.data.statusEngagement -eq "Finalizado") "status $($r.Status) $($r.Texto)"
    $l73 = (Chamar POST "$api/create/submit" (Completa "Local Orcamento 27-11" 1000 @((NovaSplit "Ana" 1000))) -usuario $EmailHub -perfil 3).Json.data
    $r = Chamar POST "$api/update" ([ordered]@{ id = $l73.id; reembolsoDespesas = $reemb; statusEngagement = "Finalizado" }) -usuario $EmailHub -perfil 3
    Conferir "Oportunidade Local: finalizar o Engagement sem os dois anexos continua -> 422 com Proposta Final e Aceite do cliente" ($r.Status -eq 422 -and $r.Texto -match "Proposta Final" -and $r.Texto -match "Aceite do cliente") "status $($r.Status) $($r.Texto)"
}

Write-Host "74. 05/12: Central de Cadastro e Administrador veem todas as solicitações"
if ($EmailHub) {
    function NaLista74($id, [string]$usuario, [string]$perfil) { @((Chamar GET "$api/list/byUserAccess?termo=$id&pageSize=50" -usuario $usuario -perfil $perfil).Json.data | Where-Object { $_.id -eq $id })[0] }
    # Criador novo a cada execução, sem projeto em comum com ninguém do roteiro: uma submetida e um rascunho
    # (a submetida não sai pela API; com o -OutroEmail, a conferência "exportação respeita a regra de acesso" falharia na execução seguinte)
    $criador74 = "visao.total.$([guid]::NewGuid().ToString('N').Substring(0, 8))@teste.com"
    $s74 = (Chamar POST "$api/create/submit" (Completa "Visao total submetida" 1000 @((NovaSplit "Ana" 1000))) -usuario $criador74 -perfil 2).Json.data
    $d74 = (Chamar POST "$api/create/draft" (Completa "Visao total rascunho" 1000 @((NovaSplit "Ana" 1000))) -usuario $criador74 -perfil 2).Json.data
    Conferir "74 preparo: submetida e rascunho de um criador de outro projeto" ($s74 -and $s74.statusSolicitacao -eq 2 -and $d74 -and $d74.statusSolicitacao -eq 1) ""
    Conferir "74: Executivo de outro projeto não vê a submetida (get 404 e fora da listagem)" ((Chamar GET "$api/get?id=$($s74.id)" -perfil 2).Status -eq 404 -and -not (NaLista74 $s74.id $Email "2")) ""
    Conferir "74: cabeçalho Central sem o perfil no cadastro continua restrito (Executivo entrando como Central -> 404)" ((Chamar GET "$api/get?id=$($s74.id)" -perfil 3).Status -eq 404 -and -not (NaLista74 $s74.id $Email "3")) ""
    Conferir "74: cabeçalho Administrador sem o perfil no cadastro continua restrito (Executivo entrando como Administrador -> 404)" ((Chamar GET "$api/get?id=$($s74.id)" -perfil 1).Status -eq 404) ""
    Conferir "74: Central sem cabeçalho de perfil (perfil comum) continua restrita (404)" ((Chamar GET "$api/get?id=$($s74.id)" -usuario $EmailHub).Status -eq 404) ""
    $r = Chamar GET "$api/get?id=$($s74.id)" -usuario $EmailHub -perfil 3
    Conferir "74: Central abre a submetida de outro projeto (get 200, abas editáveis)" ($r.Status -eq 200 -and $r.Json.data.podeEditarAbas -eq $true) "status $($r.Status)"
    $i74 = NaLista74 $s74.id $EmailHub "3"
    Conferir "74: Central vê a submetida na listagem, editável" ($i74 -and $i74.podeEditarAbas -eq $true) "$($i74 | ConvertTo-Json -Compress -Depth 2)"
    Conferir "74: Central vê o rascunho de outro projeto na listagem e abre" ((NaLista74 $d74.id $EmailHub "3") -and (Chamar GET "$api/get?id=$($d74.id)" -usuario $EmailHub -perfil 3).Status -eq 200) ""
    $ex74 = @((Chamar GET "$api/list/byUserAccess/exportar?termo=$($s74.id)" -usuario $EmailHub -perfil 3).Json.data | Where-Object { $_.id -eq $s74.id })
    $rs74 = (Chamar GET "$api/list/byUserAccess/resumo?termo=$($s74.id)" -usuario $EmailHub -perfil 3).Json.data
    Conferir "74: exportação e contadores da Central incluem a submetida" ($ex74.Count -eq 1 -and $rs74.total -ge 1) "export $($ex74.Count) total $($rs74.total)"
    Conferir "74: Central lista anexos e comentários da submetida" ((Chamar GET "$api/anexos/list?id=$($s74.id)" -usuario $EmailHub -perfil 3).Status -eq 200 -and (Chamar GET "$api/comentarios/list?id=$($s74.id)" -usuario $EmailHub -perfil 3).Status -eq 200) ""
    # Atendimento: a Central grava os campos dela numa solicitação que antes não via
    $r = Chamar POST "$api/update" ([ordered]@{ id = $s74.id; analistaAtendimentoNome = $EmailHub; analistaAtendimentoEmail = $EmailHub; solicitacaoBCK = "BCK-74"; statusBck = "Hub"; statusAtendimento = "Em atendimento" }) -usuario $EmailHub -perfil 3
    Conferir "74: Central atende a submetida (Responsável Hub, Solicitação e Status do BCK gravados)" ($r.Status -eq 200 -and $r.Json.data.solicitacaoBCK -eq "BCK-74" -and $r.Json.data.statusBck -eq "Hub" -and $r.Json.data.analistaAtendimentoEmail -eq $EmailHub) "status $($r.Status) $($r.Texto)"
    $kyc74 = @((Chamar GET "$api/anexos/configuracao").Json.data.tipos)[0]
    $r = Arquivo "$api/anexos/upload?id=$($s74.id)&categoriaId=$($kyc74.id)" $pdf "v74-bck.pdf" $EmailHub "3"
    Conferir "74: Central envia anexo do KYC-BCK na submetida" ($r.Status -eq 200) "status $($r.Status) $($r.Texto)"
    $r = Chamar POST "$api/comentarios/add?id=$($s74.id)" ([ordered]@{ comentario = "Comentário da Central (visão total)" }) -usuario $EmailHub -perfil 3
    Conferir "74: Central comenta" ($r.Status -in 200, 201) "status $($r.Status)"
    Conferir "74: Executivo de outro projeto continua sem ver depois do atendimento (404)" ((Chamar GET "$api/get?id=$($s74.id)" -perfil 2).Status -eq 404) ""
    if ($EmailAdmin) {
        Conferir "74: Administrador abre e vê na listagem a submetida e o rascunho de outro projeto" ((Chamar GET "$api/get?id=$($s74.id)" -usuario $EmailAdmin -perfil 1).Status -eq 200 -and (NaLista74 $s74.id $EmailAdmin "1") -and (NaLista74 $d74.id $EmailAdmin "1")) ""
        Conferir "74: Administrador sem cabeçalho de perfil continua restrito (404)" ((Chamar GET "$api/get?id=$($s74.id)" -usuario $EmailAdmin).Status -eq 404) ""
    } else { Write-Host "  PULADO 74 (Administrador): informe -EmailAdmin" -ForegroundColor Yellow }
    if ($EmailTmRo) {
        $t74 = Completa "Visao total read-only" 1000 @((NovaSplit "Ana" 1000)); $t74.teamMembers = @([ordered]@{ usuarioEmail = $EmailTmRo; usuarioNome = "TM RO"; papelOportunidade = "None"; acessoOportunidade = "Read-Only" })
        $o74 = (Chamar POST "$api/create/draft" $t74 -usuario $criador74 -perfil 2).Json.data
        $r = Chamar POST "$api/update" ([ordered]@{ id = $o74.id; tituloOportunidade = "$($Prefixo)RO 74" }) -usuario $EmailTmRo -perfil 2
        Conferir "74: Team Member Read-Only sem mudança (vê, não altera -> 409)" ($o74 -and (Chamar GET "$api/get?id=$($o74.id)" -usuario $EmailTmRo -perfil 2).Status -eq 200 -and $r.Status -eq 409) "status $($r.Status)"
    } else { Write-Host "  PULADO 74 (Read-Only): informe -EmailTmRo" -ForegroundColor Yellow }
    $r = Chamar POST "$api/delete?id=$($d74.id)" -usuario $criador74 -perfil 2
    Conferir "74: rascunho excluído pelo criador some também para a Central (get 404 e fora da listagem)" ($r.Status -eq 200 -and (Chamar GET "$api/get?id=$($d74.id)" -usuario $EmailHub -perfil 3).Status -eq 404 -and -not (NaLista74 $d74.id $EmailHub "3")) "status $($r.Status)"
} else { Write-Host "  PULADO 74: informe -EmailHub" -ForegroundColor Yellow }

if ($Limpar) {
    Write-Host "`nLimpeza (-Limpar)"
    $submetidas = @()
    foreach ($id in $criados) {
        $u = $Email
        $r = Chamar POST "$api/delete?id=$id" -usuario $u
        if ($r.Status -eq 404 -and $EmailHub) { $r = Chamar POST "$api/delete?id=$id" -usuario $EmailHub -perfil 3 }
        if ($r.Status -eq 404 -and $EmailAdmin) { $r = Chamar POST "$api/delete?id=$id" -usuario $EmailAdmin }
        if ($r.Status -eq 409) { $submetidas += $id }
    }
    Write-Host "  Rascunhos excluídos (exclusão lógica): $($criados.Count - $submetidas.Count)"
    if ($submetidas.Count) { Write-Host "  Submetidas (não saem pela API; use a limpeza do banco): $($submetidas -join ',')" -ForegroundColor Yellow }
    if ($SqlBanco -and $SqlServidor -like "(localdb)*") {
        $lista8 = ($usuariosT8 | ForEach-Object { "N'$_'" }) -join ","
        & sqlcmd -S $SqlServidor -E -d $SqlBanco -b -Q "SET NOCOUNT ON; BEGIN TRY DELETE p FROM [Identity].[UserSystemProfile] p JOIN [Identity].[User] u ON u.UserID = p.UserId WHERE u.Email IN ($lista8); DELETE FROM [Identity].[User] WHERE Email IN ($lista8); END TRY BEGIN CATCH PRINT ERROR_MESSAGE(); END CATCH" | Out-Null
        Write-Host "  Usuários de teste do passo 55 retirados do banco local"
    }
}

Write-Host "`nResultado: $ok OK, $($falhas.Count) falha(s)" -ForegroundColor $(if ($falhas.Count) { "Yellow" } else { "Green" })
$falhas | ForEach-Object { Write-Host " - $_" -ForegroundColor Red }
Write-Host "Solicitações criadas nesta execução (títulos $Prefixo): $($criados -join ',')"
