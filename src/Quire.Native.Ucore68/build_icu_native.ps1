param(
    [Parameter(Mandatory = $true)][ValidateSet("common", "i18n")][string]$Component,
    [Parameter(Mandatory = $true)][string]$MSBuildBinPath,
    [Parameter(Mandatory = $true)][string]$OutDir,
    [Parameter(Mandatory = $true)][string]$IntDir
)

$ErrorActionPreference = "Stop"
$repository = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$sourceRoot = (& python (Join-Path $repository "tools\native\extract_third_party.py") ICU).Trim()
$source = Join-Path $sourceRoot "icu\source"
$icuRoot = Split-Path $source -Parent
$bin = Join-Path $icuRoot "bin64"
$lib = Join-Path $icuRoot "lib64"
$dependencyRoot = Join-Path $repository ".mirror-cache\icu-build\dependencies"
$dependencyBin = Join-Path $dependencyRoot "bin"
$dependencyObj = Join-Path $dependencyRoot "obj"
$msbuild = Join-Path $MSBuildBinPath "MSBuild.exe"
$dataProject = Join-Path $repository "src\Quire.Native.Udata68\Quire.Native.Udata68.vcxproj"
$commonDefPath = Join-Path $repository "src\Quire.Native.Ucore68\Quire.Native.Ucore68.def"
$i18nDefPath = Join-Path $repository "src\Quire.Native.Ui18n68\Quire.Native.Ui18n68.def"
$defPath = if ($Component -eq "common") { $commonDefPath } else { $i18nDefPath }

function Set-IcuReleaseFlags([string]$ProjectText) {
    if (-not $ProjectText.Contains("<LinkTimeCodeGeneration>Default</LinkTimeCodeGeneration>")) {
        $releaseOverrides = "<ItemDefinitionGroup Condition=`"'`$(Configuration)'=='Release'`"><ClCompile><WholeProgramOptimization>false</WholeProgramOptimization></ClCompile><Link><LinkTimeCodeGeneration>Default</LinkTimeCodeGeneration></Link></ItemDefinitionGroup>"
        $ProjectText = $ProjectText.Replace("</Project>", "$releaseOverrides</Project>")
    }
    if (-not $ProjectText.Contains("<BufferSecurityCheck>false</BufferSecurityCheck>")) {
        $securityOverrides = "<ItemDefinitionGroup Condition=`"'`$(Configuration)'=='Release'`"><ClCompile><BufferSecurityCheck>false</BufferSecurityCheck></ClCompile></ItemDefinitionGroup>"
        $ProjectText = $ProjectText.Replace("</Project>", "$securityOverrides</Project>")
    }
    return $ProjectText
}

function Set-IcuExportFilter([string]$ProjectText, [string]$CommonProject, [string]$DefPath) {
    $ProjectText = $ProjectText.Replace("<PreprocessorDefinitions>U_EXPORT=;", "<PreprocessorDefinitions>")
    $ProjectText = [regex]::Replace($ProjectText, '<Target Name="FilterIcuExportDirectives"[\s\S]*?</Target>', '')
    $filterScript = Join-Path $PSScriptRoot "filter_icu_exports.py"
    $filterTarget = "<Target Name=`"FilterIcuExportDirectives`" BeforeTargets=`"Link`"><Exec Command=`"python &quot;$filterScript&quot; &quot;`$(OutDir).&quot; &quot;$CommonProject&quot; &quot;$DefPath&quot;`" /></Target>"
    $ProjectText = $ProjectText.Replace("</Project>", "$filterTarget</Project>")
    return $ProjectText
}

function Set-IcuModuleDefinition([string]$ProjectText, [string]$DefPath) {
    $ProjectText = [regex]::Replace($ProjectText, '<ModuleDefinitionFile>[^<]*</ModuleDefinitionFile>', '')
    return $ProjectText.Replace('<Link>', "<Link><ModuleDefinitionFile>$DefPath</ModuleDefinitionFile>")
}

New-Item -ItemType Directory -Force -Path $bin, $lib, $dependencyBin, $dependencyObj, $OutDir, $IntDir | Out-Null
& $msbuild $dataProject -t:Rebuild -p:Configuration=Release -p:Platform=x64 -p:PlatformToolset=v142 -p:VCToolsVersion=14.24.28314 -p:TargetFrameworkVersion=v4.8 `
    "-p:OutDir=$dependencyBin" "-p:IntDir=$dependencyObj" -nologo -v:m
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
Copy-Item -LiteralPath (Join-Path $dependencyBin "udata68.lib") -Destination (Join-Path $lib "icudt.lib") -Force

$projectFile = if ($Component -eq "common") {
    Join-Path $source "common\common.vcxproj"
} else {
    $commonProject = Join-Path $source "common\common.vcxproj"
    $commonText = [IO.File]::ReadAllText($commonProject)
    $commonText = $commonText.Replace("icuuc68.dll", "ucore68.dll").Replace("icuuc.lib", "ucore68.lib")
    $commonText = Set-IcuModuleDefinition $commonText $commonDefPath
    $commonText = [regex]::Replace($commonText, '<ItemGroup><ClCompile Include="[^"]*icu_atomic_exports\.cpp" /></ItemGroup>', '')
    $commonText = Set-IcuReleaseFlags $commonText
    $commonText = Set-IcuExportFilter $commonText $commonProject $commonDefPath
    [IO.File]::WriteAllText($commonProject, $commonText, [Text.Encoding]::UTF8)
    & $msbuild $commonProject -t:Rebuild -p:Configuration=Release -p:Platform=x64 -p:PlatformToolset=v142 -p:VCToolsVersion=14.24.28314 -p:TargetFrameworkVersion=v4.8 "-p:SolutionDir=$(Join-Path $source 'allinone')" -nologo -v:m | Out-Host
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    Join-Path $source "i18n\i18n.vcxproj"
}

if ($Component -eq "common") {
    $commonText = [IO.File]::ReadAllText($projectFile)
    $commonText = $commonText.Replace("icuuc68.dll", "ucore68.dll").Replace("icuuc.lib", "ucore68.lib")
    $commonText = Set-IcuModuleDefinition $commonText $defPath
    $commonText = [regex]::Replace($commonText, '<ItemGroup><ClCompile Include="[^"]*icu_atomic_exports\.cpp" /></ItemGroup>', '')
    $commonText = Set-IcuReleaseFlags $commonText
    $commonText = Set-IcuExportFilter $commonText $projectFile $defPath
    [IO.File]::WriteAllText($projectFile, $commonText, [Text.Encoding]::UTF8)
}

$projectText = [IO.File]::ReadAllText($projectFile)
if ($Component -eq "common") {
    $projectText = $projectText.Replace("icuuc68.dll", "ucore68.dll").Replace("icuuc.lib", "ucore68.lib")
    $targetDll = "ucore68.dll"
    $projectText = Set-IcuModuleDefinition $projectText $defPath
} else {
    $projectText = $projectText.Replace("icuin68.dll", "ui18n68.dll").Replace("icuuc.lib", "ucore68.lib").Replace("icuin.lib", "ui18n68.lib")
    $targetDll = "ui18n68.dll"
    $projectText = Set-IcuModuleDefinition $projectText $defPath
}
[IO.File]::WriteAllText($projectFile, $projectText, [Text.Encoding]::UTF8)

& $msbuild $projectFile -t:Rebuild -p:Configuration=Release -p:Platform=x64 -p:PlatformToolset=v142 -p:VCToolsVersion=14.24.28314 -p:TargetFrameworkVersion=v4.8 `
    "-p:OutDir=$dependencyBin" "-p:IntDir=$dependencyObj" "-p:SolutionDir=$(Join-Path $source 'allinone')" -nologo -v:m
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
Copy-Item -LiteralPath (Join-Path $bin $targetDll) -Destination (Join-Path $OutDir $targetDll) -Force
