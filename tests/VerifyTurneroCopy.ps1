$ErrorActionPreference = 'Stop'
# Working Turnero from Buscador-Autosur-Objetivos commit a316e4e81087106f36791d90f73183b969b8ee83.
# Only the existing standalone theme adapter is excluded from this comparison.
$path = Join-Path (Split-Path -Parent $PSScriptRoot) 'Buscador_VIN_Instalable/Turnero.cs'
$text = [IO.File]::ReadAllText($path).Replace("`r`n","`n")
$text = [regex]::Replace($text,'(?s)static class TurneroTheme \{.*?\n\}\s*(?=class AgendaWord)','')
$text = $text.Replace('TurneroTheme','DashboardTheme').Trim() + "`n"
$hash = [Security.Cryptography.SHA256]::Create()
try { $actual = ([BitConverter]::ToString($hash.ComputeHash([Text.Encoding]::UTF8.GetBytes($text)))).Replace('-','').ToLowerInvariant() }
finally { $hash.Dispose() }
if ($actual -ne '99ce32d886e3294902eebeba920e0373ea897bfc89e980106e09d148b8273acc') { throw 'La pestaña Turnero difiere de la copia validada de App repuestos.' }
Write-Output 'OK Turnero coincide exactamente con App repuestos: lector, columnas, vista previa, impresion, fuentes, margenes y altura.'
