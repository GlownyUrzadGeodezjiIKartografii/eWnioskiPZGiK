#Requires -Version 5.1

param(
    [switch]$VerifyOnly
)

$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$manifest = Join-Path $root 'SHA256SUMS.txt'

if (-not (Test-Path -LiteralPath $manifest -PathType Leaf)) {
    throw "Missing SHA256SUMS.txt"
}

$entries = @(Get-Content -LiteralPath $manifest |
    Where-Object { $_.Trim() -ne '' })

if ($entries.Count -ne 56) {
    throw "Expected 56 entries in SHA256SUMS.txt; found $($entries.Count)."
}

$paths = [System.Collections.Generic.HashSet[string]]::new(
    [System.StringComparer]::OrdinalIgnoreCase)

$schemas = foreach ($entry in $entries) {
    if ($entry -cnotmatch '^([a-fA-F0-9]{64})  ((schemas\.opengis\.net|www\.w3\.org)/(?:[a-zA-Z0-9_-]+(?:\.[a-zA-Z0-9_-]+)*/)+[a-zA-Z0-9_-]+\.xsd)$') {
        throw "Invalid manifest entry: $entry"
    }

    $relative = $Matches[2]
    if (-not $paths.Add($relative)) {
        throw "Duplicate schema path: $relative"
    }

    [PSCustomObject]@{ Hash = $Matches[1]; Path = $relative }
}

$verified = 0
$downloaded = 0

foreach ($schema in $schemas) {
    $expected = $schema.Hash
    $relative = $schema.Path

    $path = $root
    foreach ($segment in $relative.Split('/')) {
        $path = Join-Path $path $segment
        $item = Get-Item -LiteralPath $path -Force -ErrorAction SilentlyContinue
        if ($null -ne $item -and ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "Schema path contains a symbolic link or reparse point: $path"
        }
    }

    $destination = Join-Path $root $relative

    if (Test-Path -LiteralPath $destination -PathType Leaf) {
        $actual = (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash

        if ($actual -eq $expected) {
            Write-Host "[OK] $relative" -ForegroundColor Green
            $verified++
            continue
        }
    }

    if ($VerifyOnly) {
        throw "Missing or invalid schema: $relative. Run Download-Schemas.ps1 without -VerifyOnly."
    }

    $url = "https://$relative"
    $directory = Split-Path $destination -Parent

    New-Item -ItemType Directory -Path $directory -Force |
        Out-Null

    $temporary = "$destination.$([Guid]::NewGuid()).download"

    try {
        Write-Host "[DOWNLOAD] $url" -ForegroundColor Cyan

        Invoke-WebRequest `
            -Uri $url `
            -OutFile $temporary `
            -UseBasicParsing `
            -MaximumRedirection 0 `
            -TimeoutSec 60

        $actual = (Get-FileHash -LiteralPath $temporary -Algorithm SHA256).Hash

        if ($actual -ne $expected) {
            throw "SHA-256 mismatch: $relative"
        }

        Move-Item -LiteralPath $temporary -Destination $destination -Force

        $downloaded++
        $verified++
    }
    finally {
        if (Test-Path -LiteralPath $temporary) {
            Remove-Item -LiteralPath $temporary -Force
        }
    }
}

Write-Host ""
Write-Host "Verified: $verified/$($entries.Count)" -ForegroundColor Green
Write-Host "Downloaded: $downloaded"
Write-Host "All schemas are ready." -ForegroundColor Green
