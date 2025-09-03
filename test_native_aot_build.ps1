$samples = @(
    "01_hello_world.seil",
    "02_basic_types.seil", 
    "03_variables_assignment.seil",
    "04_arithmetic_operations.seil",
    "05_functions_basic.seil",
    "06_conditionals_basic.seil",
    "07_conditional_expressions.seil",
    "08_loops_basic.seil",
    "09_arrays_basic.seil",
    "10_dictionaries_basic.seil",
    "11_arrays_advanced.seil",
    "12_pattern_matching.seil",
    "13_user_input.seil",
    "14_functions_advanced.seil",
    "15_traits_basic.seil",
    "16_calculator_app.seil",
    "17_number_guessing_game.seil",
    "18_data_analysis.seil",
    "19_complex_collections.seil",
    "20_advanced_programming.seil"
)

$results = @()
$successCount = 0
$totalCount = $samples.Count

Write-Host "=== Seil 언어 Native AOT 빌드 테스트 ===" -ForegroundColor Cyan
Write-Host "총 $totalCount 개 샘플 빌드 중..." -ForegroundColor Yellow
Write-Host

foreach ($sample in $samples) {
    $sampleName = [System.IO.Path]::GetFileNameWithoutExtension($sample)
    $outputDir = "aot_test_output\$sampleName"
    
    Write-Host "빌드 중: $sample" -ForegroundColor White
    
    try {
        # Seil 컴파일러로 Native AOT 빌드
        $buildResult = & dotnet run --project SeilLang -- build "samples\$sample" -o $outputDir 2>&1
        
        if ($LASTEXITCODE -eq 0) {
            # 실행 파일 존재 확인
            $exePath = "$outputDir\$sampleName\bin\Release\net10.0\win-x64\publish\$sampleName.exe"
            
            if (Test-Path $exePath) {
                Write-Host "  ✓ 빌드 성공: $exePath" -ForegroundColor Green
                $successCount++
                $results += @{
                    Sample = $sample
                    Status = "Success"
                    ExecutablePath = $exePath
                    Error = $null
                }
            } else {
                Write-Host "  ✗ 실행 파일 없음: $exePath" -ForegroundColor Red
                $results += @{
                    Sample = $sample
                    Status = "Failed"
                    ExecutablePath = $null
                    Error = "실행 파일이 생성되지 않음"
                }
            }
        } else {
            Write-Host "  ✗ 빌드 실패" -ForegroundColor Red
            $results += @{
                Sample = $sample
                Status = "Failed" 
                ExecutablePath = $null
                Error = "빌드 실패: $buildResult"
            }
        }
    }
    catch {
        Write-Host "  ✗ 예외 발생: $($_.Exception.Message)" -ForegroundColor Red
        $results += @{
            Sample = $sample
            Status = "Failed"
            ExecutablePath = $null
            Error = $_.Exception.Message
        }
    }
    
    Write-Host
}

# 결과 요약
Write-Host "=== 빌드 결과 요약 ===" -ForegroundColor Cyan
Write-Host "성공: $successCount/$totalCount" -ForegroundColor Green
Write-Host "실패: $($totalCount - $successCount)/$totalCount" -ForegroundColor Red
Write-Host

# 성공한 샘플들
$successful = $results | Where-Object { $_.Status -eq "Success" }
if ($successful.Count -gt 0) {
    Write-Host "✓ 성공한 샘플들:" -ForegroundColor Green
    foreach ($result in $successful) {
        Write-Host "  - $($result.Sample)" -ForegroundColor Green
    }
    Write-Host
}

# 실패한 샘플들
$failed = $results | Where-Object { $_.Status -eq "Failed" }
if ($failed.Count -gt 0) {
    Write-Host "✗ 실패한 샘플들:" -ForegroundColor Red
    foreach ($result in $failed) {
        Write-Host "  - $($result.Sample): $($result.Error)" -ForegroundColor Red
    }
    Write-Host
}

# 성공률 계산
$successRate = [math]::Round(($successCount / $totalCount) * 100, 1)
Write-Host "성공률: $successRate%" -ForegroundColor Yellow

if ($successRate -eq 100) {
    Write-Host "🎉 모든 샘플이 성공적으로 Native AOT 실행 파일로 빌드되었습니다!" -ForegroundColor Green
} elseif ($successRate -ge 90) {
    Write-Host "🔶 대부분의 샘플이 성공했습니다." -ForegroundColor Yellow
} else {
    Write-Host "🔴 더 많은 작업이 필요합니다." -ForegroundColor Red
}