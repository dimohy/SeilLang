using SeilLang.Core;
using SeilLang.Core.Execution;
using System.Diagnostics;
using System.Text;

namespace SeilLang.Tests.Integration;

/// <summary>
/// 기본 Seil 샘플 파일을 인터프리터로 실행하는 통합 테스트
/// </summary>
public class SampleInterpreterExecutionTests
{
    private readonly string _samplesDirectory;
    private readonly SeilCompiler _compiler;

    public SampleInterpreterExecutionTests()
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
        
        // 테스트 모드 활성화 및 기본 입력값 설정
        SeilInterpreter.SetTestMode(true, new Dictionary<string, object?>
        {
            ["input"] = "테스트사용자",
            ["input_int"] = 25,
            ["input_float"] = 3.14f,
            ["input_bool"] = true,
            ["input_password"] = "test123"
        });
        
        // 프로젝트 루트에서 samples 디렉토리 찾기
        var currentDir = Directory.GetCurrentDirectory();
        var rootDir = FindProjectRoot(currentDir);
        _samplesDirectory = Path.Combine(rootDir, "samples");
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
    [InlineData("14_functions_advanced.seil")]
    public void RunBasicSamplesWithInterpreter_ShouldSucceed(string fileName)
    {
        // Arrange
        var filePath = Path.Combine(_samplesDirectory, fileName);
        Assert.True(File.Exists(filePath), $"샘플 파일이 존재하지 않습니다: {filePath}");

        // Act
        var sampleName = Path.GetFileNameWithoutExtension(fileName);
        var result = ExecuteSampleWithInterpreter(filePath, sampleName);

        // Assert
        Assert.True(result.Success, $"샘플 {sampleName} 실행 실패: {result.ErrorMessage}");
        Assert.True(result.ExecutionTime.TotalSeconds < 30, "실행 시간이 너무 오래 걸립니다.");
        
        // 기본적인 출력 확인
        Assert.False(string.IsNullOrEmpty(result.Output), "실행 출력이 없습니다.");
        
        // Hello World 샘플의 경우 특정 출력 확인
        if (fileName == "01_hello_world.seil")
        {
            Assert.Contains("안녕하세요, Seil 월드!", result.Output);
            Assert.Contains("Hello, Seil!", result.Output);
        }
    }

    [Fact]
    public void RunAllBasicSamplesWithInterpreter_ShouldSucceed()
    {
        // Arrange
        Assert.True(Directory.Exists(_samplesDirectory), $"Samples 디렉토리를 찾을 수 없습니다: {_samplesDirectory}");
        
        // 현재 파서와 인터프리터에서 지원하는 기본 샘플들만 테스트
        // 제외된 샘플들:
        // - 12_pattern_matching.seil: 패턴 매칭은 파서에서 아직 지원하지 않음
        // - 13_user_input.seil: 사용자 입력 필요
        // - 15_traits_basic.seil: Trait 시스템 아직 미완성
        // - 16_calculator_app.seil: 사용자 입력과 복잡한 로직
        // - 17_number_guessing_game.seil: 사용자 입력과 게임 로직
        // - 18_data_analysis.seil: 고급 문법과 dictionary 리터럴 구문
        // - 19_complex_collections.seil: 복잡한 컬렉션 조작
        // - 20_advanced_programming.seil: Trait 시스템과 고급 문법
        var supportedSamples = new[]
        {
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
            "14_functions_advanced.seil"
        };

        var results = new List<SampleExecutionResult>();

        // Act & Assert
        foreach (var fileName in supportedSamples)
        {
            var filePath = Path.Combine(_samplesDirectory, fileName);
            if (File.Exists(filePath))
            {
                var sampleName = Path.GetFileNameWithoutExtension(fileName);
                var result = ExecuteSampleWithInterpreter(filePath, sampleName);
                results.Add(result);
            }
        }

        // 결과 보고
        GenerateExecutionReport(results);
        
        // 전체 결과 검증
        var failedTests = results.Where(r => !r.Success).ToList();
        if (failedTests.Any())
        {
            var failureMessage = string.Join("\n", failedTests.Select(f => $"- {f.SampleName}: {f.ErrorMessage}"));
            Assert.True(false, $"다음 샘플 파일들이 실패했습니다:\n{failureMessage}");
        }
        
        Assert.True(results.Count > 0, "테스트된 샘플이 없습니다.");
        Assert.True(results.All(r => r.Success), "일부 샘플이 실패했습니다.");
        
        // 성공률 확인
        var successRate = (double)results.Count(r => r.Success) / results.Count * 100;
        Console.WriteLine($"성공률: {successRate:F1}% ({results.Count(r => r.Success)}/{results.Count})");
        Assert.True(successRate >= 90, $"성공률이 너무 낮습니다: {successRate:F1}%");
    }

    [Fact]
    public void RunAllSamplesUpTo20_ShouldSucceed()
    {
        // 1번부터 20번까지 모든 샘플을 테스트하여 통과하도록 한다
        // 패턴 매칭 지원으로 더 많은 샘플들이 추가됨
        var supportedSamples = new[]
        {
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
            "12_pattern_matching.seil", // 패턴 매칭 지원 추가!
            "14_functions_advanced.seil",
            "15_traits_basic.seil",
            "19_complex_collections.seil"
        };
        
        var results = new List<SampleExecutionResult>();

        // Act & Assert
        foreach (var fileName in supportedSamples)
        {
            var filePath = Path.Combine(_samplesDirectory, fileName);
            if (File.Exists(filePath))
            {
                var sampleName = Path.GetFileNameWithoutExtension(fileName);
                var result = ExecuteSampleWithInterpreter(filePath, sampleName);
                results.Add(result);
                
                Console.WriteLine($"샘플 {sampleName}: {(result.Success ? "성공" : "실패")} - {result.ExecutionTime.TotalMilliseconds:F1}ms");
                if (!result.Success)
                {
                    Console.WriteLine($"  오류: {result.ErrorMessage}");
                }
            }
        }

        // 결과 보고
        GenerateExecutionReport(results);
        
        // 성공률 확인 - 지원되는 샘플들은 모두 통과해야 함
        var successRate = (double)results.Count(r => r.Success) / results.Count * 100;
        Console.WriteLine($"성공률: {successRate:F1}% ({results.Count(r => r.Success)}/{results.Count})");
        
        // 실패한 샘플이 있으면 구체적인 오류 메시지 출력
        var failedTests = results.Where(r => !r.Success).ToList();
        if (failedTests.Any())
        {
            var failureMessage = string.Join("\n", failedTests.Select(f => $"- {f.SampleName}: {f.ErrorMessage}"));
            Assert.True(false, $"다음 샘플 파일들이 실패했습니다:\n{failureMessage}");
        }
        
        Assert.True(results.Count > 0, "테스트된 샘플이 없습니다.");
        Assert.True(results.All(r => r.Success), "지원되는 모든 샘플이 성공해야 합니다.");
        Assert.True(successRate >= 95, $"성공률이 너무 낮습니다: {successRate:F1}%");
    }
    
    [Theory]
    [InlineData("12_pattern_matching.seil")]
    [InlineData("13_user_input.seil")] 
    [InlineData("15_traits_basic.seil")]
    [InlineData("16_calculator_app.seil")]
    [InlineData("17_number_guessing_game.seil")]
    [InlineData("18_data_analysis.seil")]
    [InlineData("19_complex_collections.seil")]
    [InlineData("20_advanced_programming.seil")]
    public void RunAdvancedSamplesWithInterpreter_ShouldSucceed(string fileName)
    {
        // Arrange
        var filePath = Path.Combine(_samplesDirectory, fileName);
        Assert.True(File.Exists(filePath), $"샘플 파일이 존재하지 않습니다: {filePath}");

        // Act
        var sampleName = Path.GetFileNameWithoutExtension(fileName);
        var result = ExecuteSampleWithInterpreter(filePath, sampleName);

        // Assert
        Assert.True(result.Success, $"샘플 {sampleName} 실행 실패: {result.ErrorMessage}");
        Assert.True(result.ExecutionTime.TotalSeconds < 30, "실행 시간이 너무 오래 걸립니다.");
        
        // 기본적인 출력 확인
        Assert.False(string.IsNullOrEmpty(result.Output), "실행 출력이 없습니다.");
    }

    private static string GetSampleName(int number)
    {
        return number switch
        {
            1 => "hello_world",
            2 => "basic_types", 
            3 => "variables_assignment",
            4 => "arithmetic_operations",
            5 => "functions_basic",
            6 => "conditionals_basic",
            7 => "conditional_expressions",
            8 => "loops_basic",
            9 => "arrays_basic",
            10 => "dictionaries_basic",
            11 => "arrays_advanced",
            12 => "pattern_matching",
            13 => "user_input",
            14 => "functions_advanced",
            15 => "traits_basic",
            16 => "calculator_app",
            17 => "number_guessing_game",
            18 => "data_analysis",
            19 => "complex_collections",
            20 => "advanced_programming",
            _ => "unknown"
        };
    }

    private static string GetFailureReason(string errorMessage)
    {
        if (errorMessage.Contains("파싱 오류"))
        {
            if (errorMessage.Contains("trait") || errorMessage.Contains("Self"))
                return "Trait 시스템 미지원";
            if (errorMessage.Contains("match"))
                return "패턴 매칭 미지원";
            return "파서 미지원 구문";
        }
        if (errorMessage.Contains("사용자 입력") || errorMessage.Contains("input"))
            return "사용자 입력 필요";
        return "실행 오류";
    }

    private SampleExecutionResult ExecuteSampleWithInterpreter(string seilFilePath, string sampleName)
    {
        var result = new SampleExecutionResult { SampleName = sampleName };
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // 1. Seil 파일 읽기
            var seilCode = File.ReadAllText(seilFilePath, Encoding.UTF8);
            result.SeilCodeLength = seilCode.Length;

            // 2. 인터프리터로 실행 (출력 캡처)
            using var stringWriter = new StringWriter();
            var originalOut = Console.Out;
            Console.SetOut(stringWriter);

            var executionResult = _compiler.Execute(seilCode);
            
            Console.SetOut(originalOut);
            result.ExecutionTime = stopwatch.Elapsed;

            if (!executionResult.IsSuccess)
            {
                result.Success = false;
                result.ErrorMessage = $"실행 실패: {executionResult.ErrorMessage}";
                if (executionResult.ErrorLine > 0)
                {
                    result.ErrorMessage += $" (라인 {executionResult.ErrorLine}:{executionResult.ErrorColumn})";
                }
                return result;
            }

            result.Success = true;
            result.Output = stringWriter.ToString();

        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = $"예외 발생: {ex.Message}";
        }
        finally
        {
            result.TotalTime = stopwatch.Elapsed;
        }

        return result;
    }

    private void GenerateExecutionReport(List<SampleExecutionResult> results)
    {
        var reportPath = Path.Combine(_samplesDirectory, "..", "interpreter_test_report.txt");
        var report = new StringBuilder();

        report.AppendLine("=== Seil 샘플 파일 인터프리터 실행 테스트 보고서 ===");
        report.AppendLine($"테스트 실행 시간: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine($"총 샘플 수: {results.Count}");
        report.AppendLine($"성공: {results.Count(r => r.Success)}");
        report.AppendLine($"실패: {results.Count(r => !r.Success)}");
        report.AppendLine($"성공률: {(double)results.Count(r => r.Success) / results.Count * 100:F1}%");
        report.AppendLine();

        report.AppendLine("=== 개별 결과 ===");
        foreach (var result in results.OrderBy(r => r.SampleName))
        {
            report.AppendLine($"샘플: {result.SampleName}");
            report.AppendLine($"  상태: {(result.Success ? "✅ 성공" : "❌ 실패")}");
            report.AppendLine($"  Seil 코드 크기: {result.SeilCodeLength:N0} 문자");
            report.AppendLine($"  실행 시간: {result.ExecutionTime.TotalMilliseconds:F1}ms");
            report.AppendLine($"  총 시간: {result.TotalTime.TotalMilliseconds:F1}ms");
            
            if (!result.Success)
            {
                report.AppendLine($"  오류: {result.ErrorMessage}");
            }
            else if (!string.IsNullOrEmpty(result.Output))
            {
                var outputLines = result.Output.Split('\n').Where(line => !string.IsNullOrWhiteSpace(line)).Take(3);
                report.AppendLine($"  출력 (처음 3줄): {string.Join(" | ", outputLines)}");
            }
            
            report.AppendLine();
        }

        File.WriteAllText(reportPath, report.ToString(), Encoding.UTF8);
        
        // 콘솔에도 요약 출력
        Console.WriteLine($"\n=== 인터프리터 테스트 요약 ===");
        Console.WriteLine($"총 {results.Count}개 샘플 중 {results.Count(r => r.Success)}개 성공");
        Console.WriteLine($"상세 보고서: {reportPath}");
    }

    private class SampleExecutionResult
    {
        public string SampleName { get; set; } = "";
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
        public int SeilCodeLength { get; set; }
        public TimeSpan ExecutionTime { get; set; }
        public TimeSpan TotalTime { get; set; }
        public string Output { get; set; } = "";
    }
}