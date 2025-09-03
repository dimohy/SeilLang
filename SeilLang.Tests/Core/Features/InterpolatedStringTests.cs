using SeilLang.Core.Execution;
using SeilLang.Core.Interfaces;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;

namespace SeilLang.Tests.Core.Features;

/// <summary>
/// 보간 문자열 기능 종합 테스트
/// </summary>
public class InterpolatedStringTests
{
    private static ExecutionResult ExecuteCode(string code)
    {
        var interpreter = new SeilInterpreter();
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();
        var parser = new SeilParser(tokens);
        var parseResult = parser.Parse();
        
        if (!parseResult.IsSuccess)
        {
            return ExecutionResult.Error($"파싱 오류: {parseResult.ErrorMessage}");
        }
        
        return interpreter.Execute(parseResult.RootNode!);
    }

    [Fact]
    public void BasicVariableInterpolation_ShouldWork()
    {
        // Arrange
        const string code = """
            let name = "김철수"
            let age = 30
            $"안녕하세요, {name}님! 나이는 {age}세입니다."
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"기본 변수 보간 실행 실패: {result.ErrorMessage}");
        Assert.Equal("안녕하세요, 김철수님! 나이는 30세입니다.", result.Value);
    }

    [Fact]
    public void ArithmeticExpressionInterpolation_ShouldWork()
    {
        // Arrange
        const string code = """
            let a = 10
            let b = 20
            $"덧셈: {a + b}, 곱셈: {a * b}"
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"산술 연산 보간 실행 실패: {result.ErrorMessage}");
        Assert.Equal("덧셈: 30, 곱셈: 200", result.Value);
    }

    [Fact]
    public void ConditionalExpressionInterpolation_ShouldWork()
    {
        // Arrange
        const string code = """
            let age = 25
            $"나이 상태: {if age >= 18 { "성인" } else { "미성년자" }}"
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"조건부 표현식 보간 실행 실패: {result.ErrorMessage}");
        Assert.Equal("나이 상태: 성인", result.Value);
    }

    [Fact]
    public void ArraySliceInterpolation_ShouldWork()
    {
        // Arrange
        const string code = """
            let numbers = [10, 20, 30, 40, 50]
            $"전체: {numbers}, 일부분: {numbers[1:4]}, 처음부터: {numbers[:3]}, 끝까지: {numbers[2:]}
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"배열 슬라이스 보간 실행 실패: {result.ErrorMessage}");
        Assert.Equal("전체: [10, 20, 30, 40, 50], 일부분: [20, 30, 40], 처음부터: [10, 20, 30], 끝까지: [30, 40, 50]", result.Value);
    }

    [Fact]
    public void FunctionCallInterpolation_ShouldWork()
    {
        // Arrange
        const string code = """
            func greet(name: string) -> string {
                return "안녕하세요, " + name + "님!"
            }
            
            $"인사: {greet("박민수")}
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"함수 호출 보간 실행 실패: {result.ErrorMessage}");
        Assert.Equal("인사: 안녕하세요, 박민수님!", result.Value);
    }

    [Fact]
    public void ForInLoopWithInterpolation_ShouldWork()
    {
        // Arrange - test_complete_part4.seil 스타일
        const string code = """
            let result = ""
            let fruits = ["사과", "바나나", "오렌지"]
            
            for fruit in fruits {
                result = result + $"- {fruit} ({len(fruit)}글자) "
            }
            
            result
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"for-in 루프 내 보간 문자열 실행 실패: {result.ErrorMessage}");
        Assert.Equal("- 사과 (2글자) - 바나나 (3글자) - 오렌지 (3글자) ", result.Value);
    }

    [Fact]
    public void RangeLoopWithInterpolation_ShouldWork()
    {
        // Arrange - test_complete_part4.seil 스타일
        const string code = """
            let result = ""
            
            for i in 1..4 {
                result = result + $"숫자 {i}: {i * i} = {i}의 제곱 "
            }
            
            result
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"범위 루프 내 보간 문자열 실행 실패: {result.ErrorMessage}");
        Assert.Equal("숫자 1: 1 = 1의 제곱 숫자 2: 4 = 2의 제곱 숫자 3: 9 = 3의 제곱 ", result.Value);
    }

    [Fact]
    public void DictionaryIterationWithInterpolation_ShouldWork()
    {
        // Arrange - test_complete_part4.seil 스타일
        const string code = """
            let person = {"name": "이영희", "age": 25}
            let result = ""
            
            for entry in person {
                let key = entry[0]
                let value = entry[1]
                result = result + $"{key}: {value} "
            }
            
            result
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"사전 순회 내 보간 문자열 실행 실패: {result.ErrorMessage}");
        // 사전 순회 순서는 보장되지 않으므로 내용만 확인
        Assert.Contains("name: 이영희", result.Value?.ToString());
        Assert.Contains("age: 25", result.Value?.ToString());
    }
}