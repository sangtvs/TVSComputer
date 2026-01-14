param(
    [string]$ManifestPath = "$PSScriptRoot\..\assets\seed-image-map.json"
)

if (-not (Test-Path $ManifestPath)) {
    Write-Error "Manifest file not found at $ManifestPath"
    exit 1
}

$manifest = Get-Content $ManifestPath | ConvertFrom-Json
$projectRoot = Split-Path -Parent $PSScriptRoot

foreach ($item in $manifest) {
    $outputPath = Join-Path $projectRoot $item.path
    $directory = Split-Path $outputPath -Parent

    if (-not (Test-Path $directory)) {
        New-Item -ItemType Directory -Path $directory -Force | Out-Null
    }

    if (Test-Path $outputPath) {
        Write-Host "Skipping existing asset: $($item.path)"
        continue
    }

    Write-Host "Downloading $($item.url)`n -> $($item.path)"
    Invoke-WebRequest -Uri $item.url -OutFile $outputPath -UseBasicParsing
}

Write-Host "Asset download completed."

