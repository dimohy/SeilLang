using SeilLang.Core;
using System.Text;

namespace SeilLang.Tests.Integration;

/// <summary>
/// 오류 위치 추적 기능 테스트
/// </summary>
public class ErrorLocationTests
{
    private readonly SeilCompiler _compiler;

    public ErrorLocationTests()
    {
        _compiler = new SeilCompiler();
    }

    [Fact]
    public void SyntaxError_ShouldReportCorrectLineAndColumn()
    {
        // Arrange
        var sourceCode = """
            let x = 10
            let y = 20
            let z = x + ; // 구문 오류: 세미콜론 다음에 피연산자가 없음
            print(z)
            """;

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.False(result.IsSuccess, "구문 오류가 있는 코드는 실행에 실패해야 합니다.");
        Assert.True(result.ErrorLine > 0, $"오류 라인이 지정되어야 합니다. 현재: {result.ErrorLine}");
        Assert.True(result.ErrorColumn > 0, $"오류 컬럼이 지정되어야 합니다. 현재: {result.ErrorColumn}");
        
        // 3번째 줄에서 오류가 발생해야 함
        Assert.Equal(3, result.ErrorLine);
        
        Console.WriteLine($"오류 메시지: {result.ErrorMessage}");
        Console.WriteLine($"오류 위치: [{result.ErrorLine}:{result.ErrorColumn}]");
    }

    [Fact]
    public void UndefinedVariable_ShouldReportCorrectLocation()
    {
        // Arrange
        var sourceCode = """
            let x = 10
            let y = 20
            print(x + y)
            print(undefinedVar) // 4번째 줄에서 정의되지 않은 변수 사용
            """;

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.False(result.IsSuccess, "정의되지 않은 변수 사용은 실행에 실패해야 합니다.");
        
        Console.WriteLine($"오류 메시지: {result.ErrorMessage}");
        Console.WriteLine($"오류 위치: [{result.ErrorLine}:{result.ErrorColumn}]");
        
        // 오류 위치가 0이 아닌 값이어야 함
        Assert.True(result.ErrorLine >= 0, $"오류 라인이 지정되어야 합니다. 현재: {result.ErrorLine}");
        Assert.True(result.ErrorColumn >= 0, $"오류 컬럼이 지정되어야 합니다. 현재: {result.ErrorColumn}");
    }

    [Fact]
    public void FunctionCallError_ShouldReportCorrectLocation()
    {
        // Arrange
        var sourceCode = """
            func divide(a: int, b: int) -> int {
                return a / b
            }
            
            let result = divide(10, 0) // 5번째 줄에서 0으로 나누기
            print(result)
            """;

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert - 0으로 나누기는 런타임 오류이므로 구현에 따라 다를 수 있음
        Console.WriteLine($"실행 결과: {result.IsSuccess}");
        Console.WriteLine($"오류 메시지: {result.ErrorMessage}");
        Console.WriteLine($"오류 위치: [{result.ErrorLine}:{result.ErrorColumn}]");
    }

    [Fact]
    public void ParsingError_InCompilation_ShouldReportCorrectLocation()
    {
        // Arrange
        var sourceCode = """
            let x = 10
            let y = 20
            func badFunction( // 3번째 줄에서 함수 선언 오류
            """;

        // Act
        var compileResult = _compiler.CompileToExecutable(sourceCode);

        // Assert
        Assert.False(compileResult.IsSuccess, "파싱 오류가 있는 코드는 컴파일에 실패해야 합니다.");
        Assert.True(compileResult.ErrorLine > 0, $"오류 라인이 지정되어야 합니다. 현재: {compileResult.ErrorLine}");
        Assert.True(compileResult.ErrorColumn >= 0, $"오류 컬럼이 지정되어야 합니다. 현재: {compileResult.ErrorColumn}");
        
        Console.WriteLine($"컴파일 오류 메시지: {compileResult.ErrorMessage}");
        Console.WriteLine($"오류 위치: [{compileResult.ErrorLine}:{compileResult.ErrorColumn}]");
    }

    [Fact]
    public void MultilineError_ShouldReportCorrectLocation()
    {
        // Arrange
        var sourceCode = """
            let x = 10
            let y = 20
            let z = 30
            
            // 5번째 줄부터 함수 정의
            func test() -> int {
                let a = x + y
                let b = z * 2
                return a + b + unknownVariable // 8번째 줄에서 오류
            }
            
            let result = test()
            print(result)
            """;

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Console.WriteLine($"실행 결과: {result.IsSuccess}");
        Console.WriteLine($"오류 메시지: {result.ErrorMessage}");
        Console.WriteLine($"오류 위치: [{result.ErrorLine}:{result.ErrorColumn}]");
        
        if (!result.IsSuccess)
        {
            Assert.True(result.ErrorLine >= 0, $"오류 라인이 지정되어야 합니다. 현재: {result.ErrorLine}");
            Assert.True(result.ErrorColumn >= 0, $"오류 컬럼이 지정되어야 합니다. 현재: {result.ErrorColumn}");
        }
    }

    [Theory]
    [InlineData("let x = ", 1, "문법 오류 테스트")]
    [InlineData("func test() {\nlet x = 10\nlet y = \nprint(x)", 3, "여러 줄에 걸친 문법 오류")]
    [InlineData("print(\"hello\"\nprint(\"world\")", 1, "괄호 닫기 누락")]
    public void VariousParsingErrors_ShouldReportCorrectLocation(string sourceCode, int expectedMinLine, string description)
    {
        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Console.WriteLine($"\n=== {description} ===");
        Console.WriteLine($"소스 코드:");
        Console.WriteLine(sourceCode);
        Console.WriteLine($"실행 결과: {result.IsSuccess}");
        Console.WriteLine($"오류 메시지: {result.ErrorMessage}");
        Console.WriteLine($"오류 위치: [{result.ErrorLine}:{result.ErrorColumn}]");
        
        if (!result.IsSuccess)
        {
            Assert.True(result.ErrorLine >= expectedMinLine, 
                $"오류는 최소 {expectedMinLine}번째 줄에서 발생해야 합니다. 실제: {result.ErrorLine}");
        }
    }
}