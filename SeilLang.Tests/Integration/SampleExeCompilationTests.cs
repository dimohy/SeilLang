using SeilLang.Core;
using System.Diagnostics;
using System.Text;

namespace SeilLang.Tests.Integration;

/// <summary>
/// 기본 Seil 샘플 파일을 EXE로 컴파일하고 실행하는 통합 테스트
/// </summary>
public class SampleExeCompilationTests
{
    private readonly string _samplesDirectory;
    private readonly string _outputDirectory;
    private readonly SeilCompiler _compiler;

    public SampleExeCompilationTests()
    {
        // 테스트 환경에서 UTF-8 인코딩 설정
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
        }
        catch
        {
            // 인코딩 설정 실패 시 무시
        }

        _compiler = new SeilCompiler();
        
        // 프로젝트 루트에서 samples 디렉토리 찾기
        var currentDir = Directory.GetCurrentDirectory();
        var rootDir = FindProjectRoot(currentDir);
        _samplesDirectory = Path.Combine(rootDir, "samples");
        _outputDirectory = Path.Combine(rootDir, "test_output");
        
        // 출력 디렉토리 생성
        if (Directory.Exists(_outputDirectory))
        {
            Directory.Delete(_outputDirectory, true);
        }
        Directory.CreateDirectory(_outputDirectory);
    }

    private static string FindProjectRoot(string startPath)
    {
        var current = new DirectoryInfo(startPath);
        while (current != null)
        {
            if (current.GetFiles("*.sln").Length > 0 || 
                current.GetDirectories("samples").Length > 0)
            {
                return current.FullName;
            }
            current = current.Parent;
        }
        return startPath;
    }

    [Theory]
    [InlineData("01_hello_world.seil")]
    [InlineData("02_basic_types.seil")]
    [InlineData("03_variables_assignment.seil")]
    [InlineData("04_arithmetic_operations.seil")]
    [InlineData("05_functions_basic.seil")]
    [InlineData("06_conditionals_basic.seil")]
    [InlineData("07_conditional_expressions.seil")]
    [InlineData("08_loops_basic.seil")]
    [InlineData("09_arrays_basic.seil")]
    [InlineData("10_dictionaries_basic.seil")]
    [InlineData("11_arrays_advanced.seil")]
    public void CompileAndRunBasicSamples_ShouldSucceed(string fileName)
    {
        // Arrange
        var filePath = Path.Combine(_samplesDirectory, fileName);
        Assert.True(File.Exists(filePath), $"샘플 파일이 존재하지 않습니다: {filePath}");

        // Act
        var sampleName = Path.GetFileNameWithoutExtension(fileName);
        var result = CompileAndRunSampleFile(filePath, sampleName);

        // Assert
        Assert.True(result.Success, $"샘플 {sampleName} 실행 실패: {result.ErrorMessage}");
        Assert.True(result.TotalTime.TotalSeconds < 60, "실행 시간이 너무 오래 걸립니다.");
        
        // 출력 확인
        Assert.False(string.IsNullOrEmpty(result.ExecutionOutput), "실행 출력이 없습니다.");
    }

    [Theory]
    [InlineData("12_pattern_matching.seil")]
    [InlineData("13_user_input.seil")]
    [InlineData("14_functions_advanced.seil")]
    [InlineData("15_traits_basic.seil")]
    [InlineData("16_calculator_app.seil")]
    [InlineData("17_number_guessing_game.seil")]
    [InlineData("18_data_analysis.seil")]
    [InlineData("19_complex_collections.seil")]
    [InlineData("20_advanced_programming.seil")]
    public void CompileAndRunAdvancedSamples_ShouldActuallySucceed(string fileName)
    {
        // Arrange
        var filePath = Path.Combine(_samplesDirectory, fileName);
        Assert.True(File.Exists(filePath), $"샘플 파일이 존재하지 않습니다: {filePath}");

        // Act
        var sampleName = Path.GetFileNameWithoutExtension(fileName);
        var result = CompileAndRunSampleFile(filePath, sampleName);

        // 정확한 성공/실패 로깅
        Console.WriteLine($"고급 샘플 {sampleName}: {(result.Success ? "✅ 성공" : "❌ 실패")}");
        if (!result.Success)
        {
            Console.WriteLine($"  오류: {result.ErrorMessage}");
        }
        else
        {
            Console.WriteLine($"  실행 시간: {result.TotalTime.TotalMilliseconds:F1}ms");
            Console.WriteLine($"  exe 생성: ✅");
        }
        
        // Assert - 이제 실제로 성공해야 함
        Assert.True(result.Success, $"고급 샘플 {sampleName} 실행 실패: {result.ErrorMessage}");
        Assert.True(result.TotalTime.TotalSeconds < 60, "실행 시간이 너무 오래 걸립니다.");
        
        // 출력 확인
        Assert.False(string.IsNullOrEmpty(result.ExecutionOutput), "실행 출력이 없습니다.");
    }

    private SampleTestResult CompileAndRunSampleFile(string seilFilePath, string sampleName)
    {
        var result = new SampleTestResult { SampleName = sampleName };
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // 1. Seil 파일 읽기
            var seilCode = File.ReadAllText(seilFilePath, Encoding.UTF8);
            result.SeilCodeLength = seilCode.Length;

            // 2. C# 코드로 컴파일
            var compileResult = _compiler.CompileToExecutable(seilCode, sampleName);
            if (!compileResult.IsSuccess)
            {
                result.Success = false;
                result.ErrorMessage = $"Seil 컴파일 실패: {compileResult.ErrorMessage}";
                result.CompilationTime = stopwatch.Elapsed;
                
                // 컴파일 오류 시 자세한 정보 로그
                Console.WriteLine($"[{sampleName}] 컴파일 오류 - 라인 {compileResult.ErrorLine}, 열 {compileResult.ErrorColumn}: {compileResult.ErrorMessage}");
                
                return result;
            }

            result.CSharpCodeLength = compileResult.GeneratedCode?.Length ?? 0;
            result.CompilationTime = stopwatch.Elapsed;

            // 3. 출력 디렉토리에 C# 프로젝트 생성
            var projectDir = Path.Combine(_outputDirectory, sampleName);
            Directory.CreateDirectory(projectDir);

            var programPath = Path.Combine(projectDir, "Program.cs");
            var csprojPath = Path.Combine(projectDir, $"{sampleName}.csproj");

            File.WriteAllText(programPath, compileResult.GeneratedCode, Encoding.UTF8);
            File.WriteAllText(csprojPath, CreateCsprojContent(), Encoding.UTF8);

            // 4. dotnet build 실행
            var buildStopwatch = Stopwatch.StartNew();
            var buildResult = RunDotnetCommand("build", projectDir);
            result.BuildTime = buildStopwatch.Elapsed;

            if (!buildResult.Success)
            {
                result.Success = false;
                result.ErrorMessage = $"dotnet build 실패: {buildResult.Output}";
                
                // 빌드 오류 시 자세한 정보 로그
                Console.WriteLine($"[{sampleName}] 빌드 오류: {buildResult.Output}");
                
                return result;
            }

            // 4.5. exe 파일 생성 확인
            var exePath = Path.Combine(projectDir, "bin", "Debug", "net10.0", $"{sampleName}.exe");
            var dllPath = Path.Combine(projectDir, "bin", "Debug", "net10.0", $"{sampleName}.dll");
            
            bool exeExists = File.Exists(exePath);
            bool dllExists = File.Exists(dllPath);
            result.ExeGenerated = exeExists || dllExists;
            
            if (!exeExists && !dllExists)
            {
                result.Success = false;
                result.ErrorMessage = $"실행 파일 생성 실패: {exePath} 또는 {dllPath}가 생성되지 않았습니다.";
                Console.WriteLine($"[{sampleName}] exe/dll 생성 실패");
                return result;
            }
            
            Console.WriteLine($"[{sampleName}] 실행 파일 생성 성공: {(exeExists ? "exe" : "dll")}");

            // 5. dotnet run 실행 (타임아웃 설정 및 테스트 입력 데이터 사용)
            var runStopwatch = Stopwatch.StartNew();
            var testInputData = GetTestInputData(sampleName);
            var runResult = RunDotnetCommand("run", projectDir, timeoutSeconds: 30, inputData: testInputData);
            result.ExecutionTime = runStopwatch.Elapsed;

            if (!runResult.Success)
            {
                result.Success = false;
                result.ErrorMessage = $"dotnet run 실패: {runResult.Output}";
                
                // 실행 오류 시 자세한 정보 로그
                Console.WriteLine($"[{sampleName}] 실행 오류: {runResult.Output}");
                
                return result;
            }

            result.Success = true;
            result.ExecutionOutput = runResult.Output;
            result.TotalTime = stopwatch.Elapsed;
            
            Console.WriteLine($"[{sampleName}] ✅ 전체 성공 - 컴파일({result.CompilationTime.TotalMilliseconds:F1}ms) + 빌드({result.BuildTime.TotalMilliseconds:F1}ms) + 실행({result.ExecutionTime.TotalMilliseconds:F1}ms)");

        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = $"예외 발생: {ex.Message}";
            result.TotalTime = stopwatch.Elapsed;
            
            // 예외 발생 시 자세한 정보 로그
            Console.WriteLine($"[{sampleName}] 예외 발생: {ex}");
        }

        return result;
    }

    private static string CreateCsprojContent()
    {
        return """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <PublishAot>false</PublishAot>
                <InvariantGlobalization>false</InvariantGlobalization>
                <WarningLevel>0</WarningLevel>
                <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
              </PropertyGroup>
            </Project>
            """;
    }

    private static CommandResult RunDotnetCommand(string command, string workingDirectory, int timeoutSeconds = 60, string? inputData = null)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = command,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true, // 표준 입력 리다이렉션 추가
            UseShellExecute = false,
            CreateNoWindow = true
        };

        var output = new StringBuilder();
        var error = new StringBuilder();

        using var process = new Process { StartInfo = startInfo };
        
        process.OutputDataReceived += (_, e) => { if (e.Data != null) output.AppendLine(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) error.AppendLine(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        // 표준 입력으로 테스트 데이터 전송
        if (!string.IsNullOrEmpty(inputData))
        {
            try
            {
                using var stdin = process.StandardInput;
                stdin.WriteLine(inputData);
                stdin.Close(); // 입력 스트림 닫기
            }
            catch (Exception ex)
            {
                // 입력 전송 실패 시 로그 (프로세스가 입력을 기다리지 않을 수도 있음)
                Console.WriteLine($"입력 전송 실패: {ex.Message}");
            }
        }

        var completed = process.WaitForExit(timeoutSeconds * 1000);
        
        if (!completed)
        {
            try { process.Kill(); } catch { }
            return new CommandResult 
            { 
                Success = false, 
                Output = $"명령이 {timeoutSeconds}초 내에 완료되지 않아 종료되었습니다." 
            };
        }

        var combinedOutput = output.ToString();
        if (error.Length > 0)
        {
            combinedOutput += "\nErrors:\n" + error.ToString();
        }

        return new CommandResult 
        { 
            Success = process.ExitCode == 0, 
            Output = combinedOutput,
            ExitCode = process.ExitCode
        };
    }

    private void GenerateTestReport(List<SampleTestResult> results, string testType = "all")
    {
        var reportPath = Path.Combine(_outputDirectory, $"test_report_{testType}.txt");
        var report = new StringBuilder();

        report.AppendLine("=== Seil 샘플 파일 EXE 컴파일 및 실행 테스트 보고서 ===");
        report.AppendLine($"테스트 유형: {testType}");
        report.AppendLine($"테스트 실행 시간: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine($"총 샘플 수: {results.Count}");
        report.AppendLine($"성공: {results.Count(r => r.Success)}");
        report.AppendLine($"실패: {results.Count(r => !r.Success)}");
        
        if (results.Count > 0)
        {
            var successRate = (double)results.Count(r => r.Success) / results.Count;
            report.AppendLine($"성공률: {successRate:P1}");
        }
        
        report.AppendLine();

        report.AppendLine("=== 개별 결과 ===");
        foreach (var result in results.OrderBy(r => r.SampleName))
        {
            report.AppendLine($"샘플: {result.SampleName}");
            report.AppendLine($"  상태: {(result.Success ? "✅ 성공" : "❌ 실패")}");
            report.AppendLine($"  exe 생성: {(result.ExeGenerated ? "✅" : "❌")}");
            report.AppendLine($"  Seil 코드 크기: {result.SeilCodeLength:N0} 문자");
            report.AppendLine($"  C# 코드 크기: {result.CSharpCodeLength:N0} 문자");
            report.AppendLine($"  컴파일 시간: {result.CompilationTime.TotalMilliseconds:F1}ms");
            report.AppendLine($"  빌드 시간: {result.BuildTime.TotalMilliseconds:F1}ms");
            report.AppendLine($"  실행 시간: {result.ExecutionTime.TotalMilliseconds:F1}ms");
            report.AppendLine($"  총 시간: {result.TotalTime.TotalMilliseconds:F1}ms");
            
            if (!result.Success)
            {
                report.AppendLine($"  오류: {result.ErrorMessage}");
            }
            else if (!string.IsNullOrEmpty(result.ExecutionOutput))
            {
                var outputLines = result.ExecutionOutput.Split('\n').Take(3);
                report.AppendLine($"  출력 (처음 3줄): {string.Join(" | ", outputLines)}");
            }
            
            report.AppendLine();
        }

        File.WriteAllText(reportPath, report.ToString(), Encoding.UTF8);
        
        // 콘솔에도 요약 출력
        Console.WriteLine($"\n=== {testType.ToUpper()} 테스트 요약 ===");
        Console.WriteLine($"총 {results.Count}개 샘플 중 {results.Count(r => r.Success)}개 성공");
        Console.WriteLine($"상세 보고서: {reportPath}");
    }

    private class SampleTestResult
    {
        public string SampleName { get; set; } = "";
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
        public int SeilCodeLength { get; set; }
        public int CSharpCodeLength { get; set; }
        public TimeSpan CompilationTime { get; set; }
        public TimeSpan BuildTime { get; set; }
        public TimeSpan ExecutionTime { get; set; }
        public TimeSpan TotalTime { get; set; }
        public string ExecutionOutput { get; set; } = "";
        public bool ExeGenerated { get; set; } // exe 파일 생성 여부 추가
    }

    private class CommandResult
    {
        public bool Success { get; set; }
        public string Output { get; set; } = "";
        public int ExitCode { get; set; }
    }

    /// <summary>
    /// 샘플별 테스트 입력 데이터 가져오기
    /// </summary>
    private static string? GetTestInputData(string sampleName)
    {
        return sampleName switch
        {
            // 사용자 입력이 필요한 샘플들에 대한 테스트 데이터
            "13_user_input" => string.Join(Environment.NewLine, [
                "김철수",        // 이름 입력
                "25",           // 나이 입력  
                "3.14",         // 좋아하는 수 입력
                "true",         // 프로그래밍 좋아하는지
                "1",            // 선택지 (첫 번째 선택)
                "password123",  // 비밀번호
                "첫 번째 줄",    // 여러줄 입력 시작
                "두 번째 줄",
                "END"           // 여러줄 입력 종료
            ]),
            
            "16_calculator_app" => string.Join(Environment.NewLine, [
                "1",            // 덧셈 선택
                "10",           // 첫 번째 숫자
                "5",            // 두 번째 숫자
                "5"             // 종료 선택
            ]),
            
            "17_number_guessing_game" => string.Join(Environment.NewLine, [
                "50",           // 첫 번째 추측
                "25",           // 두 번째 추측
                "37",           // 세 번째 추측
                "43",           // 네 번째 추측
                "40",           // 다섯 번째 추측
                "42"            // 정답 (예시)
            ]),
            
            // 다른 샘플들은 입력이 필요 없음
            _ => null
        };
    }

    [Fact]
    public void RunAllSamplesTotalSummary_ShowActualResults()
    {
        // 모든 샘플을 테스트하고 정확한 성공/실패 카운트 제공
        var allSamples = new[]
        {
            // 기본 샘플들
            "01_hello_world.seil", "02_basic_types.seil", "03_variables_assignment.seil",
            "04_arithmetic_operations.seil", "05_functions_basic.seil", "06_conditionals_basic.seil",
            "07_conditional_expressions.seil", "08_loops_basic.seil", "09_arrays_basic.seil",
            "10_dictionaries_basic.seil", "11_arrays_advanced.seil",
            
            // 고급 샘플들  
            "12_pattern_matching.seil", "13_user_input.seil", "14_functions_advanced.seil",
            "15_traits_basic.seil", "16_calculator_app.seil", "17_number_guessing_game.seil",
            "18_data_analysis.seil", "19_complex_collections.seil", "20_advanced_programming.seil"
        };

        var results = new List<SampleTestResult>();
        var successCount = 0;
        var failCount = 0;

        Console.WriteLine("\n=== 전체 샘플 EXE 생성 테스트 시작 ===");

        foreach (var fileName in allSamples)
        {
            var filePath = Path.Combine(_samplesDirectory, fileName);
            if (File.Exists(filePath))
            {
                var sampleName = Path.GetFileNameWithoutExtension(fileName);
                var inputData = GetTestInputData(sampleName); // 샘플별 입력 데이터 가져오기
                var result = CompileAndRunSampleFile(filePath, sampleName);

                // 입력 데이터가 필요한 샘플인 경우, 테스트 데이터를 표준 입력으로 전송
                if (inputData != null)
                {
                    Console.WriteLine($"샘플 {sampleName}에 대한 테스트 데이터 전송: {inputData}");
                    var commandResult = RunDotnetCommand("run", Path.Combine(_outputDirectory, sampleName), inputData: inputData);
                    
                    if (!commandResult.Success)
                    {
                        result.Success = false;
                        result.ErrorMessage += $"\ndotnet run 실패: {commandResult.Output}";
                    }
                    else
                    {
                        result.ExecutionOutput = commandResult.Output;
                    }
                }

                results.Add(result);

                if (result.Success)
                {
                    successCount++;
                }
                else
                {
                    failCount++;
                }
            }
            else
            {
                Console.WriteLine($"파일 없음: {filePath}");
            }
        }

        // 최종 결과 출력
        Console.WriteLine($"\n=== 최종 결과 ===");
        Console.WriteLine($"성공: {successCount}");
        Console.WriteLine($"실패: {failCount}");
        Console.WriteLine($"총 샘플 수: {results.Count}");

        // 실패한 샘플 상세 정보 출력
        if (failCount > 0)
        {
            Console.WriteLine($"\n=== 실패한 샘플들 ({failCount}개) ===");
            foreach (var result in results.Where(r => !r.Success).OrderBy(r => r.SampleName))
            {
                Console.WriteLine($"샘플: {result.SampleName}, 오류: {result.ErrorMessage}");
            }
        }

        // 테스트 리포트 생성
        GenerateTestReport(results, "all");
    }
}