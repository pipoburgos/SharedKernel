
param(
    [string]$Solution = ".\SharedKernel.slnx",
    [string]$OutputFile = ".\paquetes-desactualizados.csv"
)

$ErrorActionPreference = "Stop"

# ------------------------------------------------------------
# CONFIGURACION
# ------------------------------------------------------------

$Root = (Get-Location).Path
$Solution = (Resolve-Path $Solution).Path

if (![IO.Path]::IsPathRooted($OutputFile)) {
    $OutputFile = Join-Path $Root $OutputFile
}

$ExcludedProjects = @(
    "SharedKernel.Infrastructure.Reporting",
    "SharedKernel.Integration.Tests"
)

$NuGetBase = "https://api.nuget.org/v3-flatcontainer"

# ------------------------------------------------------------
# CARGAR LIBRERIAS NUGET DEL SDK
# ------------------------------------------------------------

$DotnetPath = (Get-Command dotnet).Source
$DotnetRoot = Split-Path $DotnetPath
$SdkDirectory = Join-Path $DotnetRoot "sdk"

$Sdk = Get-ChildItem $SdkDirectory -Directory |
    Sort-Object {
        try { [version]$_.Name }
        catch { [version]"0.0" }
    } -Descending |
    Select-Object -First 1

$FrameworksDll = Join-Path $Sdk.FullName "NuGet.Frameworks.dll"
$VersioningDll = Join-Path $Sdk.FullName "NuGet.Versioning.dll"

if (!(Test-Path $FrameworksDll) -or !(Test-Path $VersioningDll)) {
    throw "No se encuentran las librerias NuGet.Frameworks o NuGet.Versioning."
}

Add-Type -Path $VersioningDll
Add-Type -Path $FrameworksDll

$Reducer = [NuGet.Frameworks.FrameworkReducer]::new()
$FrameworkProvider = [NuGet.Frameworks.DefaultFrameworkNameProvider]::Instance

# ------------------------------------------------------------
# CACHE
# ------------------------------------------------------------

$VersionCache = @{}
$MetadataCache = @{}

# ------------------------------------------------------------
# CONVERTIR FRAMEWORK
# ------------------------------------------------------------

function ConvertTo-NuGetFramework([string]$Framework) {

    if ($Framework.Contains(",")) {
        return [NuGet.Frameworks.NuGetFramework]::ParseFrameworkName(
            $Framework,
            $FrameworkProvider
        )
    }

    return [NuGet.Frameworks.NuGetFramework]::ParseFolder($Framework)
}

# ------------------------------------------------------------
# OBTENER METADATOS DEL PAQUETE
# ------------------------------------------------------------

function Get-PackageMetadata(
    [string]$Package,
    [string]$Version
) {
    $Key = "$Package/$Version"

    if ($MetadataCache.ContainsKey($Key)) {
        return $MetadataCache[$Key]
    }

    $Id = $Package.ToLowerInvariant()
    $Ver = $Version.ToLowerInvariant()

    $Url = "$NuGetBase/$Id/$Ver/$Id.nuspec"

    try {
        $Xml = Invoke-RestMethod -Uri $Url -TimeoutSec 30
        [xml]$Nuspec = $Xml

        $Dependencies = $Nuspec.SelectSingleNode(
            "//*[local-name()='dependencies']"
        )

        $Groups = @()

        if ($null -ne $Dependencies) {
            $Groups = @(
                $Dependencies.SelectNodes(
                    "./*[local-name()='group']"
                )
            )
        }

        $Metadata = [PSCustomObject]@{
            Groups = $Groups
            HasGroups = ($Groups.Count -gt 0)
        }

        $MetadataCache[$Key] = $Metadata

        return $Metadata
    }
    catch {
        return $null
    }
}

# ------------------------------------------------------------
# COMPROBAR COMPATIBILIDAD
# ------------------------------------------------------------

function Test-PackageCompatibility(
    [string]$Package,
    [string]$Version,
    [NuGet.Frameworks.NuGetFramework]$TargetFramework
) {
    $Metadata = Get-PackageMetadata $Package $Version

    if ($null -eq $Metadata) {
        return $false
    }

    # Sin grupos específicos: dependencias aplicables a todos.
    if (!$Metadata.HasGroups) {
        return $true
    }

    $Frameworks = @()

    foreach ($Group in $Metadata.Groups) {

        $FrameworkName = $Group.GetAttribute("targetFramework")

        if ([string]::IsNullOrWhiteSpace($FrameworkName)) {
            $Frameworks += [NuGet.Frameworks.NuGetFramework]::AnyFramework
            continue
        }

        try {
            $Frameworks += ConvertTo-NuGetFramework $FrameworkName
        }
        catch {
            continue
        }
    }

    if ($Frameworks.Count -eq 0) {
        return $false
    }

    $Nearest = $Reducer.GetNearest(
        $TargetFramework,
        [NuGet.Frameworks.NuGetFramework[]]$Frameworks
    )

    return ($null -ne $Nearest)
}

# ------------------------------------------------------------
# OBTENER ULTIMA VERSION ESTABLE COMPATIBLE
# ------------------------------------------------------------

function Get-LatestCompatibleVersion(
    [string]$Package,
    [string]$Framework
) {
    $CacheKey = "$Framework|$Package".ToLowerInvariant()

    if ($VersionCache.ContainsKey($CacheKey)) {
        return $VersionCache[$CacheKey]
    }

    $PackageId = $Package.ToLowerInvariant()

    $VersionsUrl = "$NuGetBase/$PackageId/index.json"

    try {
        $Response = Invoke-RestMethod `
            -Uri $VersionsUrl `
            -TimeoutSec 30

        # NuGet devuelve las versiones ordenadas.
        # Excluimos prereleases.
        $Versions = @(
            $Response.versions |
                Where-Object {
                    $_ -notmatch '-'
                }
        )

        $Versions = @($Versions | Select-Object -Last 500)

        $Target = ConvertTo-NuGetFramework $Framework

        # Buscar desde la version mas reciente hacia atras.
        for ($i = $Versions.Count - 1; $i -ge 0; $i--) {

            $Version = $Versions[$i]

            if (Test-PackageCompatibility `
                -Package $Package `
                -Version $Version `
                -TargetFramework $Target) {

                $VersionCache[$CacheKey] = $Version
                return $Version
            }
        }
    }
    catch {
        Write-Warning "Error consultando $Package ($Framework): $_"
    }

    $VersionCache[$CacheKey] = $null
    return $null
}

# ------------------------------------------------------------
# RESTAURAR SOLUCION
# ------------------------------------------------------------

Write-Host "`nRestaurando solucion..." -ForegroundColor Cyan

dotnet restore $Solution

if ($LASTEXITCODE -ne 0) {
    throw "Error restaurando la solucion."
}

# ------------------------------------------------------------
# OBTENER PROYECTOS
# ------------------------------------------------------------

$Projects = @(
    dotnet sln $Solution list |
        Where-Object {
            $_.Trim() -match '\.csproj$'
        } |
        ForEach-Object {
            Join-Path $Root $_.Trim()
        }
)

$Results = [System.Collections.Generic.List[object]]::new()

# ------------------------------------------------------------
# ANALIZAR PROYECTOS
# ------------------------------------------------------------

foreach ($Project in $Projects) {

    $ProjectName = [IO.Path]::GetFileNameWithoutExtension($Project)

    if ($ExcludedProjects -contains $ProjectName) {
        Write-Host "EXCLUIDO: $ProjectName" -ForegroundColor DarkGray
        continue
    }

    $AssetsFile = Join-Path `
        (Split-Path $Project) `
        "obj\project.assets.json"

    if (!(Test-Path $AssetsFile)) {
        Write-Warning "Sin project.assets.json: $ProjectName"
        continue
    }

    Write-Host "`nPROYECTO: $ProjectName" -ForegroundColor Cyan

    $Assets = Get-Content $AssetsFile -Raw |
        ConvertFrom-Json -AsHashtable

    $DirectPackages = @{}

    foreach ($FrameworkKey in $Assets.project.frameworks.Keys) {
        foreach ($PackageName in $Assets.project.frameworks[$FrameworkKey].dependencies.Keys) {
            $DirectPackages[$PackageName.ToLowerInvariant()] = $true
        }
    }

    # Analizar cada target restaurado.
    foreach ($TargetKey in $Assets.targets.Keys) {

        $FrameworkName = ($TargetKey -split '/')[0]

        try {
            $TargetFramework = ConvertTo-NuGetFramework $FrameworkName
            $Framework = $TargetFramework.GetShortFolderName()
        }
        catch {
            Write-Warning "Framework no reconocido: $TargetKey"
            continue
        }

        Write-Host "  $Framework" -ForegroundColor Yellow

        $Target = $Assets.targets[$TargetKey]

        foreach ($Library in $Target.Keys) {

            $LibraryInfo = $Assets.libraries[$Library]

            if ($null -eq $LibraryInfo -or
                $LibraryInfo.type -ne "package") {
                continue
            }

            $Parts = $Library.Split('/', 2)

            if ($Parts.Count -ne 2) {
                continue
            }

            $Package = $Parts[0]
            $CurrentVersion = $Parts[1]

            $LatestVersion = Get-LatestCompatibleVersion `
                -Package $Package `
                -Framework $Framework

            if ([string]::IsNullOrWhiteSpace($LatestVersion)) {
                continue
            }

            $Current = [NuGet.Versioning.NuGetVersion]::Parse($CurrentVersion)
            $Latest = [NuGet.Versioning.NuGetVersion]::Parse($LatestVersion)

            if ($Latest.CompareTo($Current) -le 0) {
                continue
            }

            $Type = if ($DirectPackages.ContainsKey($Package.ToLowerInvariant())) {
                "Direct"
            }
            else {
                "Transitive"
            }

            $Results.Add([PSCustomObject]@{
                Project = $ProjectName
                Framework = $Framework
                Package = $Package
                CurrentVersion = $CurrentVersion
                LatestCompatible = $LatestVersion
                Type = $Type
            })

            Write-Host "    $Package : $CurrentVersion -> $LatestVersion [$Type]" `
                -ForegroundColor Green
        }
    }
}

# ------------------------------------------------------------
# EXPORTAR RESULTADOS
# ------------------------------------------------------------

$SortedResults = @(
    $Results |
        Sort-Object Project, Framework, Package -Unique
)

$SortedResults |
    Export-Csv -Path $OutputFile -NoTypeInformation -Encoding UTF8

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "Proyectos: $($Projects.Count)"
Write-Host "Paquetes desactualizados: $($SortedResults.Count)"
Write-Host "Resultado: $OutputFile" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
