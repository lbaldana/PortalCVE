<#
  Compara dois inventários do formulário (saída do 07_inventario_ambiente_hub.sql) ou um inventário com o inventario-esperado.txt.
  Aceita a grade salva pelo SSMS (Save Results As > CSV ou TXT) ou o texto copiado da grade: usa só a coluna Linha (linhas "##").
  Linhas "#i" (informativas: datas, contagens de solicitações) não entram na comparação.

  Windows PowerShell 5.1 (ou 7):
    powershell -ExecutionPolicy Bypass -File .\comparar_inventario.ps1 -Antes .\inventario-antes.csv -Depois .\inventario-depois.csv
    powershell -ExecutionPolicy Bypass -File .\comparar_inventario.ps1 -Antes .\inventario-esperado.txt -Depois .\inventario-hml.csv -Explicadas .\diferencas-explicadas.txt -Saida .\comparacao.txt

  -Explicadas: arquivo com uma regra por linha, "expressão regular<TAB>motivo" (linhas com # no início são comentário). Diferença que
  casa com a regra aparece como EXPLICADA e não conta no resultado.
  Resultado: lista do que está só no Antes, só no Depois e o que mudou (mesma Seção | Item | Detalhe, valor diferente).
  Código de saída: quantidade de diferenças não explicadas (0 = iguais).
#>
param(
    [Parameter(Mandatory = $true)][string]$Antes,
    [Parameter(Mandatory = $true)][string]$Depois,
    [string]$Explicadas = "",
    [string]$Saida = ""
)
$ErrorActionPreference = "Stop"

function LerTexto([string]$caminho) {
    if (-not (Test-Path -LiteralPath $caminho)) { throw "Arquivo não encontrado: $caminho" }
    $bytes = [System.IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $caminho).Path)
    $ini = 0
    if ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) { $ini = 3 }
    if ($bytes.Length -ge 2 -and $bytes[0] -eq 0xFF -and $bytes[1] -eq 0xFE) { return [System.Text.Encoding]::Unicode.GetString($bytes, 2, $bytes.Length - 2) }
    try { return (New-Object System.Text.UTF8Encoding($false, $true)).GetString($bytes, $ini, $bytes.Length - $ini) }
    catch { return [System.Text.Encoding]::Default.GetString($bytes) }
}

function LerInventario([string]$caminho) {
    $mapa = New-Object 'System.Collections.Generic.Dictionary[string,string]'
    $repetidas = 0
    foreach ($l in ((LerTexto $caminho) -split "`r?`n")) {
        $i = $l.IndexOf("##")
        if ($i -lt 0) { continue }
        $linha = $l.Substring($i + 2).Trim().TrimEnd('"', ',', ';', "`t").Trim()
        $partes = $linha -split ' \| ', 4
        while ($partes.Count -lt 4) { $partes += "" }
        $chave = ($partes[0..2] | ForEach-Object { $_.Trim() }) -join " | "
        $valor = $partes[3].Trim()
        if ($mapa.ContainsKey($chave)) {
            $repetidas++
            $chave = "$chave #$repetidas"
        }
        $mapa[$chave] = $valor
    }
    if ($mapa.Count -eq 0) { throw "Nenhuma linha '##' em $caminho. Salve a grade inteira do inventário (com a coluna Linha)." }
    return $mapa
}

$regras = @()
if ($Explicadas) {
    foreach ($l in ((LerTexto $Explicadas) -split "`r?`n")) {
        if (-not $l.Trim() -or $l.TrimStart().StartsWith("#")) { continue }
        $p = $l -split "`t", 2
        $regras += [pscustomobject]@{ Padrao = $p[0].Trim(); Motivo = $(if ($p.Count -gt 1) { $p[1].Trim() } else { "" }) }
    }
}
function Motivo([string]$texto) {
    foreach ($r in $regras) { if ($texto -match $r.Padrao) { return $r.Motivo } }
    return $null
}

$a = LerInventario $Antes
$b = LerInventario $Depois
$saidaLinhas = New-Object System.Collections.Generic.List[string]
$qtdNaoExplicadas = 0; $qtdExplicadas = 0

function Registrar([string]$tipo, [string]$texto) {
    $m = Motivo "$tipo | $texto"
    if ($null -ne $m) { $script:qtdExplicadas++; $script:saidaLinhas.Add("EXPLICADA  $tipo  $texto  ($m)") }
    else { $script:qtdNaoExplicadas++; $script:saidaLinhas.Add("DIFERENTE  $tipo  $texto") }
}

foreach ($k in ($a.Keys | Sort-Object)) {
    if (-not $b.ContainsKey($k)) { Registrar "SO_NO_ANTES" "$k | $($a[$k])" }
    elseif ($a[$k] -ne $b[$k]) { Registrar "MUDOU" "$k | antes: $($a[$k]) | depois: $($b[$k])" }
}
foreach ($k in ($b.Keys | Sort-Object)) {
    if (-not $a.ContainsKey($k)) { Registrar "SO_NO_DEPOIS" "$k | $($b[$k])" }
}

$cab = @("Comparação de inventários", "Antes : $Antes ($($a.Count) linhas)", "Depois: $Depois ($($b.Count) linhas)",
         "Diferenças não explicadas: $qtdNaoExplicadas | explicadas: $qtdExplicadas", "")
$tudo = $cab + ($saidaLinhas | Sort-Object)
$tudo | ForEach-Object { if ($_ -like "DIFERENTE*") { Write-Host $_ -ForegroundColor Yellow } else { Write-Host $_ } }
if ($Saida) { [System.IO.File]::WriteAllLines($Saida, [string[]]$tudo, (New-Object System.Text.UTF8Encoding($true))) }
if ($qtdNaoExplicadas -eq 0) { Write-Host "`nRESULTADO: iguais (sem diferença não explicada)." -ForegroundColor Green }
else { Write-Host "`nRESULTADO: $qtdNaoExplicadas diferença(s) não explicada(s)." -ForegroundColor Yellow }
exit $qtdNaoExplicadas
