$ErrorActionPreference = 'Stop'

$generator = "d:\Code Repository\Lua\EmmyLuaDocxgen\src\EmmyLuaDocxgen\EmmyLuaDocxgen.csproj"
$repo = "D:\Code Repository\FakeFish\Mods\Barotrauma-Lua-Annotations"
$exe = "$env:USERPROFILE\.vscode\extensions\sumneko.lua-3.19.2-win32-x64\server\bin\lua-language-server.exe"

Write-Host "== build ==" -ForegroundColor Cyan
dotnet build $generator -v q --nologo
if ($LASTEXITCODE -ne 0) { throw "build failed" }

foreach ($profile in @("client", "server")) {
    Write-Host "== regenerate $profile ==" -ForegroundColor Cyan
    $out = Join-Path $repo "Library\$(if ($profile -eq 'client') {'Client'} else {'Server'})\Auto"
    if (Test-Path $out) { Remove-Item -Recurse -Force $out }
    Push-Location $repo
    try {
        dotnet run --project $generator -- config.jsonc --profile $profile 2>&1 | Select-Object -Last 2
        if ($LASTEXITCODE -ne 0) { throw "generation failed for $profile" }
    }
    finally { Pop-Location }
}

Write-Host "== luals check ==" -ForegroundColor Cyan
$report = @()
foreach ($profile in @("client", "server")) {
    $dir = Join-Path $repo "Library\$(if ($profile -eq 'client') {'Client'} else {'Server'})\Auto"
    $work = Join-Path $env:TEMP "luals_$profile"
    if (Test-Path $work) { Remove-Item -Recurse -Force $work }
    New-Item -ItemType Directory -Force -Path $work | Out-Null
    $checkFile = Join-Path $work "check.json"

    & $exe "--check=$dir" "--check_format=json" "--check_out_path=$checkFile" "--logpath=$work" | Out-Null

    if (-not (Test-Path $checkFile)) { throw "luals produced no report for $profile" }

    $doc = [System.Text.Json.JsonDocument]::Parse([System.IO.File]::ReadAllText($checkFile))
    $counts = @{}
    $samples = @{}
    foreach ($file in $doc.RootElement.EnumerateObject()) {
        foreach ($diag in $file.Value.EnumerateArray()) {
            $code = $diag.GetProperty("code").GetString()
            if (-not $counts.ContainsKey($code)) { $counts[$code] = 0; $samples[$code] = @() }
            $counts[$code]++
            if ($samples[$code].Count -lt 2) {
                $line = $diag.GetProperty("range").GetProperty("start").GetProperty("line").GetInt32()
                $samples[$code] += ("{0}:{1} {2}" -f (Split-Path $file.Name -Leaf), ($line + 1), $diag.GetProperty("message").GetString())
            }
        }
    }
    $doc.Dispose()

    Write-Host "-- $profile --" -ForegroundColor Yellow
    $annotationCodes = @("undefined-doc-name", "undefined-doc-class", "undefined-doc-param", "circle-doc-class", "duplicate-doc-field", "duplicate-doc-param", "doc-field-no-class", "unknown-operator", "luadoc-miss-symbol", "luadoc-miss-type-name", "luadoc-miss-sign-name", "luadoc-miss-arg-name", "miss-name")
    $annotationTotal = 0
    foreach ($key in ($counts.Keys | Sort-Object)) {
        $isAnnotation = $annotationCodes -contains $key
        if ($isAnnotation) { $annotationTotal += $counts[$key] }
        Write-Host ("  {0,6}  {1}{2}" -f $counts[$key], $key, $(if ($isAnnotation) { "  <-- annotation" } else { "" }))
        foreach ($sample in $samples[$key]) { Write-Host ("          $sample") }
    }
    $report += [pscustomobject]@{ Profile = $profile; AnnotationProblems = $annotationTotal }
}

Write-Host "== summary ==" -ForegroundColor Cyan
$report | Format-Table -AutoSize | Out-String -Width 120 | Write-Host
