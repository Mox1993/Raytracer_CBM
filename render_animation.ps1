# Rendert alle Einzelbilder der Sonnensystem-Animation.
# Aufruf im Repo-Ordner (dort, wo der Ordner "Raytracer" liegt):
#   powershell -ExecutionPolicy Bypass -File .\render_animation.ps1
# Abbrechen mit Strg+C ist kein Problem: beim nächsten Start werden fertige Bilder übersprungen.
param(
    [string]$Szenen = "Raytracer\Scenes\JSON_Files\sonnensystem_anim",
    [string]$Ziel   = "Raytracer\renders\sonnensystem_anim",
    [int]$Bilder    = 720    # 720 Bilder bei 24 fps = 30 s
)
$ErrorActionPreference = "Stop"

# 1x im Release-Modus bauen, danach direkt die .exe starten (spart pro Bild den Build-Check von dotnet run)
dotnet build Raytracer -c Release | Out-Null
$exe = Get-ChildItem "Raytracer\bin\Release" -Recurse -Filter "Raytracer.exe" | Select-Object -First 1
if (-not $exe) { throw "Raytracer.exe nicht gefunden - hat der Build geklappt?" }

New-Item -ItemType Directory -Force -Path $Ziel | Out-Null
$dateien = Get-ChildItem $Szenen -Filter "frame_*.json" | Sort-Object Name | Select-Object -First $Bilder
$gesamt = @($dateien).Count
if ($gesamt -lt $Bilder) { throw "Nur $gesamt von $Bilder Szenen in $Szenen. Fehlende erzeugen mit: python anim.py $Szenen 0 $Bilder" }
$uhr = [System.Diagnostics.Stopwatch]::StartNew()
$fertigInDiesemLauf = 0

for ($i = 0; $i -lt $gesamt; $i++) {
    $json = $dateien[$i]
    $png  = Join-Path $Ziel ($json.BaseName + ".png")
    if (Test-Path $png) { continue }                 # schon gerendert -> überspringen
    & $exe.FullName $json.FullName $png | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Fehler bei $($json.Name)" }
    $fertigInDiesemLauf++
    $proBild = $uhr.Elapsed.TotalSeconds / $fertigInDiesemLauf
    $rest = ($gesamt - $i - 1) * $proBild
    Write-Host ("{0}/{1}  {2}  {3:F1} s pro Bild, noch ca. {4:F0} min" -f ($i + 1), $gesamt, $json.BaseName, $proBild, ($rest / 60))
}

Write-Host ""
Write-Host "Fertig nach $([math]::Round($uhr.Elapsed.TotalMinutes, 1)) min. Video bauen mit:"
Write-Host "ffmpeg -framerate 24 -i $Ziel\frame_%03d.png -c:v libx264 -pix_fmt yuv420p -crf 18 sonnensystem.mp4"
