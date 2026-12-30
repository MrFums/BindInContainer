param(
    [ValidateSet('5.0', '4.1')] [string[]] $Spt = @('5.0', '4.1'),
    [string] $SPTPath,
    [switch] $Install
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$project = Join-Path $root 'BindInContainer.csproj'
if ($SPTPath -and $Spt.Count -gt 1) { throw '-SPTPath is one version''s folder: say which with -Spt 5.0 or -Spt 4.1.' }

$version = ([xml](Get-Content $project)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$pluginVersion = Select-String -Path (Join-Path $root 'Plugin.cs') -Pattern 'BepInPlugin\(.+"([\d.]+)"\)' | ForEach-Object { $_.Matches[0].Groups[1].Value }
if (-not $version -or $pluginVersion -ne $version) { throw "Version mismatch: BindInContainer.csproj '$version', Plugin.cs '$pluginVersion'." }

$userDotnet = if ($env:LOCALAPPDATA) { Join-Path $env:LOCALAPPDATA 'Microsoft\dotnet\dotnet.exe' }
$machineDotnet = 'C:\Program Files\dotnet\dotnet.exe'
$dotnet = if (Test-Path $machineDotnet) { $machineDotnet } elseif ($userDotnet -and (Test-Path $userDotnet)) { $userDotnet } else { 'dotnet' }

Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem

foreach ($one in $Spt) {
    $pathName = if ($one -eq '5.0') { 'spt-path.txt' } else { 'spt41-path.txt' }
    $folder = $SPTPath
    if (-not $folder) {
        $pathFile = Join-Path $root $pathName
        if (-not (Test-Path $pathFile)) { throw "Put your SPT $one folder in $pathName, or pass -Spt $one -SPTPath." }
        $folder = (Get-Content $pathFile -Raw).Trim()
    }
    if (-not (Test-Path (Join-Path $folder 'BepInEx/core'))) { throw "$folder has no BepInEx." }
    $isFive = Test-Path (Join-Path $folder 'BepInEx/core/BepInEx.Unity.IL2CPP.dll')
    if ($isFive -ne ($one -eq '5.0')) { throw "$folder isn't an SPT $one folder." }
    if ($isFive -and -not (Test-Path (Join-Path $folder 'BepInEx/interop/Assembly-CSharp.dll'))) {
        throw "$folder has no BepInEx\interop yet. Start the game once so BepInEx can make it."
    }

    & $dotnet build $project -c Release "-p:Spt=$one" "-p:SPTPath=$folder" --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw "The build for SPT $one failed." }
    $dll = Join-Path $root "bin/$one/BindInContainer.dll"

    $dist = Join-Path $root "dist/$one"
    New-Item -ItemType Directory -Force $dist | Out-Null
    $suffix = if ($isFive) { '-spt5' } else { '' }
    $zip = Join-Path $dist "BindInContainer-$version$suffix.zip"
    if (Test-Path $zip) { Remove-Item $zip }
    $archive = [System.IO.Compression.ZipFile]::Open($zip, 'Create')
    try {
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $dll, 'BepInEx/plugins/BindInContainer.dll') | Out-Null
    }
    finally {
        $archive.Dispose()
    }
    Write-Host "Packed $zip"
    Write-Host "SHA-256 BindInContainer.dll (SPT $one): $((Get-FileHash $dll -Algorithm SHA256).Hash)"

    if ($Install) {
        Copy-Item $dll (Join-Path $folder 'BepInEx/plugins') -Force
        Write-Host "Installed to $folder"
    }
}
