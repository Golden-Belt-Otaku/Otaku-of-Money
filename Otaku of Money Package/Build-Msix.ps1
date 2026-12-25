<#
.SYNOPSIS
    Builds the MSIX package of Otaku of Money and signs it.

.DESCRIPTION
    Builds "Otaku of Money Package.wapproj" in Release and writes
    AppPackages\OtakuOfMoney_<version>_<platform>.msix next to this script.

    Without a certificate the package is not signed. Windows only installs a signed package.

.PARAMETER TestCertificate
    Signs with a self-signed certificate for testing on this computer. The certificate is made
    the first time (in the certificate store of the current user) and its public half is written
    to AppPackages\OtakuOfMoney-Test.cer. A computer must trust that file before it installs the
    package; see README.md.

.PARAMETER CertificateThumbprint
    Signs with the code-signing certificate that has this thumbprint, from the certificate store
    of the current user or of the computer. Its subject must be the Publisher of
    Package.appxmanifest. The signature gets a timestamp, so that it stays valid after the
    certificate has expired.

.PARAMETER DownloadBaseUri
    The address of the folder on the web site that the package is downloaded from, for example
    https://example.com/downloads. Writes AppPackages\OtakuOfMoney.appinstaller for that folder.

.EXAMPLE
    .\Build-Msix.ps1 -TestCertificate

.EXAMPLE
    .\Build-Msix.ps1 -CertificateThumbprint 0123456789ABCDEF0123456789ABCDEF01234567 -DownloadBaseUri https://example.com/downloads
#>
[CmdletBinding(DefaultParameterSetName = 'Unsigned')]
param(
    [Parameter(ParameterSetName = 'Test', Mandatory = $true)]
    [switch] $TestCertificate,

    [Parameter(ParameterSetName = 'Real', Mandatory = $true)]
    [string] $CertificateThumbprint,

    [Parameter(ParameterSetName = 'Real')]
    [string] $TimestampUrl = 'http://timestamp.digicert.com',

    [ValidateSet('x64', 'x86')]
    [string] $Platform = 'x64',

    [string] $DownloadBaseUri
)

Set-StrictMode -Version 2
$ErrorActionPreference = 'Stop'

$project = Join-Path $PSScriptRoot 'Otaku of Money Package.wapproj'
$outputDir = Join-Path $PSScriptRoot 'AppPackages'
$buildDir = Join-Path $outputDir 'build'

# --- What is being built: name, publisher and version come from the manifest -----------------

$manifest = [xml](Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Package.appxmanifest') -Raw)
$identity = $manifest.Package.Identity
$name = $identity.Name
$publisher = $identity.Publisher
$version = $identity.Version
$packageFile = "OtakuOfMoney_${version}_${Platform}.msix"
$package = Join-Path $outputDir $packageFile

Write-Host "Otaku of Money $version ($Platform), publisher: $publisher"

# --- The tools ------------------------------------------------------------------------------

function Find-MSBuild {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (-not (Test-Path $vswhere)) { throw 'Visual Studio is not installed (vswhere.exe was not found).' }

    $candidates = & $vswhere -all -prerelease -products * -find 'MSBuild\**\Bin\MSBuild.exe'
    foreach ($candidate in $candidates) {
        # ...\MSBuild\Current\Bin\MSBuild.exe -> ...\MSBuild\Microsoft\DesktopBridge
        $msbuildRoot = Split-Path (Split-Path (Split-Path $candidate))
        if (Test-Path (Join-Path $msbuildRoot 'Microsoft\DesktopBridge\Microsoft.DesktopBridge.targets')) {
            return $candidate
        }
    }
    throw 'No Visual Studio with the packaging project tools was found. Install the "MSIX Packaging Tools" component (it is part of the WinUI / Universal Windows Platform workloads).'
}

function Find-SignTool {
    $kits = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\bin'
    $tool = Get-ChildItem -Path $kits -Filter signtool.exe -Recurse -ErrorAction SilentlyContinue |
        Where-Object { $_.Directory.Name -eq 'x64' } |
        Sort-Object { try { [version] $_.Directory.Parent.Name } catch { [version] '0.0' } } -Descending |
        Select-Object -First 1
    if (-not $tool) { throw 'signtool.exe of the Windows SDK was not found.' }
    return $tool.FullName
}

function Get-TestCertificate {
    $codeSigning = '1.3.6.1.5.5.7.3.3'
    $existing = Get-ChildItem Cert:\CurrentUser\My |
        Where-Object {
            $_.Subject -eq $publisher -and $_.HasPrivateKey -and $_.NotAfter -gt (Get-Date).AddDays(1) -and
            ($_.EnhancedKeyUsageList | Where-Object { $_.ObjectId -eq $codeSigning })
        } |
        Sort-Object NotAfter -Descending |
        Select-Object -First 1
    if ($existing) { return $existing }

    Write-Host "Making a self-signed test certificate for $publisher"
    return New-SelfSignedCertificate -Type Custom -Subject $publisher -KeyUsage DigitalSignature `
        -FriendlyName 'Otaku of Money test signing' -CertStoreLocation Cert:\CurrentUser\My `
        -NotAfter (Get-Date).AddYears(3) `
        -TextExtension @("2.5.29.37={text}$codeSigning", '2.5.29.19={text}')
}

# --- Build ----------------------------------------------------------------------------------

$msbuild = Find-MSBuild
if (Test-Path $buildDir) { Remove-Item -LiteralPath $buildDir -Recurse -Force }

# The doubled backslash keeps the closing quote of the argument from being escaped.
& $msbuild $project /restore /nologo /verbosity:minimal `
    /p:Configuration=Release "/p:Platform=$Platform" `
    /p:GenerateAppxPackageOnBuild=true /p:UapAppxPackageBuildMode=SideloadOnly `
    /p:AppxBundle=Never /p:AppxPackageSigningEnabled=false `
    "/p:AppxPackageDir=$buildDir\\"
if ($LASTEXITCODE -ne 0) { throw "The build failed (MSBuild exit code $LASTEXITCODE)." }

$built = @(Get-ChildItem -Path $buildDir -Filter *.msix -Recurse |
    Where-Object { $_.FullName -notmatch '\\Dependencies\\' })
if ($built.Count -ne 1) { throw "Expected one .msix under $buildDir, found $($built.Count)." }
Copy-Item -LiteralPath $built[0].FullName -Destination $package -Force

# --- Sign -----------------------------------------------------------------------------------

if ($PSCmdlet.ParameterSetName -eq 'Test') {
    $certificate = Get-TestCertificate
    $cer = Join-Path $outputDir 'OtakuOfMoney-Test.cer'
    Export-Certificate -Cert $certificate -FilePath $cer | Out-Null

    & (Find-SignTool) sign /fd SHA256 /sha1 $certificate.Thumbprint $package
    if ($LASTEXITCODE -ne 0) { throw "Signing failed (signtool exit code $LASTEXITCODE)." }
    Write-Host "Signed with the test certificate. Computers must trust $cer before they install the package."
}
elseif ($PSCmdlet.ParameterSetName -eq 'Real') {
    $thumbprint = $CertificateThumbprint -replace '[^0-9A-Fa-f]', ''

    & (Find-SignTool) sign /fd SHA256 /sha1 $thumbprint /tr $TimestampUrl /td SHA256 $package
    if ($LASTEXITCODE -ne 0) {
        throw "Signing failed (signtool exit code $LASTEXITCODE). The subject of the certificate must be the Publisher of Package.appxmanifest, letter for letter: $publisher"
    }
}
else {
    Write-Warning 'The package is not signed, so Windows will not install it. Use -TestCertificate or -CertificateThumbprint.'
}

# --- The .appinstaller file for the web site --------------------------------------------------

if ($DownloadBaseUri) {
    $template = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Otaku of Money.appinstaller.template') -Raw
    $values = @{
        '{Version}'      = $version
        '{Name}'         = $name
        '{Publisher}'    = [System.Security.SecurityElement]::Escape($publisher)
        '{Architecture}' = $Platform
        '{PackageFile}'  = $packageFile
        '{BaseUri}'      = $DownloadBaseUri.TrimEnd('/')
    }
    foreach ($key in $values.Keys) { $template = $template.Replace($key, $values[$key]) }

    $appInstaller = Join-Path $outputDir 'OtakuOfMoney.appinstaller'
    [System.IO.File]::WriteAllText($appInstaller, $template, (New-Object System.Text.UTF8Encoding($false)))
    Write-Host "Wrote $appInstaller"
}

Write-Host "Package: $package"
