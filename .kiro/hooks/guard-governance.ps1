# Hook PreToolUse de Kiro: pide confirmacion al humano antes de modificar
# archivos de gobierno del proceso (CI, scripts del CI, configuracion de GitHub y de Kiro).
# Reglas: docs/01-pipeline-desarrollo.md, seccion 12.
#
# Entrada: JSON por stdin con el contexto de la herramienta.
# Salida:
#   - Si la accion apunta a un archivo de gobierno: JSON con permissionDecision "ask".
#   - Si no: nada. Siempre exit 0.

$ErrorActionPreference = "Stop"

$governance = '(^|[\\/\s"''=:])(scripts[\\/]ci([\\/]|$|\s|"|'')|\.github[\\/]|\.kiro[\\/])'

# Campos que indican a donde apunta la accion: rutas y comandos.
# El contenido que se escribe (text, newStr, etc.) no se analiza, para no avisar
# cuando un documento solo menciona estos archivos.
$targetKeys = '(?i)^(path|paths|file|files|filePath|targetFile|sourcePath|destinationPath|target|destination|source|command|cmd|cwd)$'

function Get-Strings($node) {
  if ($null -eq $node) { return }
  if ($node -is [string]) { $node; return }
  if ($node -is [System.Collections.IEnumerable]) {
    foreach ($item in $node) { Get-Strings $item }
    return
  }
  if ($node -is [psobject]) {
    foreach ($prop in $node.PSObject.Properties) { Get-Strings $prop.Value }
  }
}

function Get-TargetStrings($node) {
  if ($null -eq $node -or $node -is [string]) { return }
  if ($node -is [System.Collections.IEnumerable]) {
    foreach ($item in $node) { Get-TargetStrings $item }
    return
  }
  if ($node -is [psobject]) {
    foreach ($prop in $node.PSObject.Properties) {
      if ($prop.Name -match $targetKeys) { Get-Strings $prop.Value }
      else { Get-TargetStrings $prop.Value }
    }
  }
}

$raw = [Console]::In.ReadToEnd()
$texts = @()
$toolName = ""

try {
  $data = $raw | ConvertFrom-Json
  foreach ($name in @("tool_name", "toolName", "tool", "name")) {
    if ($data.PSObject.Properties.Name -contains $name -and $data.$name -is [string]) {
      $toolName = $data.$name
      break
    }
  }
  # Solo se analiza la entrada de la herramienta, no el resto del contexto de la sesion.
  $toolInput = $null
  foreach ($name in @("tool_input", "toolInput", "input", "arguments", "parameters", "args")) {
    if ($data.PSObject.Properties.Name -contains $name) {
      $toolInput = $data.$name
      break
    }
  }
  if ($null -ne $toolInput) {
    $texts = @(Get-TargetStrings $toolInput)
    # Si no se reconoce ningun campo de ruta o comando, se analiza toda la entrada.
    if ($texts.Count -eq 0) { $texts = @(Get-Strings $toolInput) }
  } else {
    $texts = @($raw)
  }
} catch {
  # Si el JSON no se puede leer, se analiza el texto completo.
  $texts = @($raw)
}

$hits = @()
foreach ($text in $texts) {
  foreach ($m in [regex]::Matches($text, $governance, "IgnoreCase")) {
    $hits += $m.Groups[2].Value.Trim(" `"'")
  }
}

if ($hits.Count -eq 0) { exit 0 }

$files = ($hits | Sort-Object -Unique) -join ", "
$tool = if ($toolName) { " ($toolName)" } else { "" }
$reason = "Accion sobre archivos de gobierno$tool`: $files. Solo se modifican a pedido explicito del humano. Confirma si lo pediste tu."

@{ hookSpecificOutput = @{ permissionDecision = "ask"; permissionDecisionReason = $reason } } | ConvertTo-Json -Compress -Depth 4
exit 0
