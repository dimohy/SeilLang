using SeilLang.Core.Execution;
using SeilLang.Core.Interfaces;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;

namespace SeilLang.Tests.Core.Features;

/// <summary>
/// 배열 슬라이스 기능 테스트
/// </summary>
public class ArraySliceTests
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
    public void BasicSlice_ShouldWork()
    {
        // Arrange
        const string code = """
            let arr = [10, 20, 30, 40, 50]
            arr[1:4]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"기본 슬라이스 실행 실패: {result.ErrorMessage}");
        var resultArray = result.Value as SeilArray;
        Assert.NotNull(resultArray);
        Assert.Equal(3, resultArray.Length); // [20, 30, 40]
        Assert.Equal(20, resultArray.Get(0));
        Assert.Equal(30, resultArray.Get(1));
        Assert.Equal(40, resultArray.Get(2));
    }

    [Fact]
    public void SliceFromStart_ShouldWork()
    {
        // Arrange - [:3] 형태 테스트
        const string code = """
            let arr = [10, 20, 30, 40, 50]
            arr[:3]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"처음부터 슬라이스 (:end) 실행 실패: {result.ErrorMessage}");
        var resultArray = result.Value as SeilArray;
        Assert.NotNull(resultArray);
        Assert.Equal(3, resultArray.Length); // [10, 20, 30]
        Assert.Equal(10, resultArray.Get(0));
        Assert.Equal(20, resultArray.Get(1));
        Assert.Equal(30, resultArray.Get(2));
    }

    [Fact]
    public void SliceToEnd_ShouldWork()
    {
        // Arrange
        const string code = """
            let arr = [10, 20, 30, 40, 50]
            arr[2:]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"끝까지 슬라이스 실행 실패: {result.ErrorMessage}");
        var resultArray = result.Value as SeilArray;
        Assert.NotNull(resultArray);
        Assert.Equal(3, resultArray.Length); // [30, 40, 50]
        Assert.Equal(30, resultArray.Get(0));
        Assert.Equal(40, resultArray.Get(1));
        Assert.Equal(50, resultArray.Get(2));
    }

    [Fact]
    public void SliceFullArray_ShouldWork()
    {
        // Arrange
        const string code = """
            let arr = [1, 2, 3, 4, 5]
            arr[:]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"전체 배열 슬라이스 실행 실패: {result.ErrorMessage}");
        var resultArray = result.Value as SeilArray;
        Assert.NotNull(resultArray);
        Assert.Equal(5, resultArray.Length);
        for (int i = 0; i < 5; i++)
        {
            Assert.Equal(i + 1, resultArray.Get(i));
        }
    }

    [Fact]
    public void SliceWithNegativeIndices_ShouldWork()
    {
        // Arrange
        const string code = """
            let arr = [10, 20, 30, 40, 50]
            arr[-3:-1]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"음수 인덱스 슬라이스 실행 실패: {result.ErrorMessage}");
        var resultArray = result.Value as SeilArray;
        Assert.NotNull(resultArray);
        Assert.Equal(2, resultArray.Length); // [30, 40]
        Assert.Equal(30, resultArray.Get(0));
        Assert.Equal(40, resultArray.Get(1));
    }

    [Fact]
    public void StringSlice_ShouldWork()
    {
        // Arrange
        const string code = """
            let str = "Hello World"
            str[0:5]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"문자열 슬라이스 실행 실패: {result.ErrorMessage}");
        Assert.Equal("Hello", result.Value);
    }

    [Fact]
    public void StringSliceFromStart_ShouldWork()
    {
        // Arrange
        const string code = """
            let str = "Hello World"
            str[:5]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"문자열 처음부터 슬라이스 실행 실패: {result.ErrorMessage}");
        Assert.Equal("Hello", result.Value);
    }

    [Fact]
    public void SliceInInterpolatedString_ShouldWork()
    {
        // Arrange
        const string code = """
            let numbers = [10, 20, 30, 40, 50]
            let text = "Hello World"
            $"배열 일부: {numbers[1:4]}, 문자열 일부: '{text[:5]}'"
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"보간 문자열 내 슬라이스 실행 실패: {result.ErrorMessage}");
        Assert.Equal("배열 일부: [20, 30, 40], 문자열 일부: 'Hello'", result.Value);
    }
}