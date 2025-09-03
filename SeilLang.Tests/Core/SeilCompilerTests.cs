using SeilLang.Core;
using Xunit;

namespace SeilLang.Tests.Core;

/// <summary>
/// SeilCompiler 단위 테스트
/// </summary>
public class SeilCompilerTests
{
    private readonly SeilCompiler _compiler;

    public SeilCompilerTests()
    {
        _compiler = new SeilCompiler();
    }

    [Fact]
    public void Execute_SimpleVariableDeclaration_WorksCorrectly()
    {
        // Arrange
        var sourceCode = "let x = 42";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Execute_SimpleArithmetic_ReturnsCorrectResult()
    {
        // Arrange
        var sourceCode = "10 + 20";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(30, result.Value);
    }

    [Fact]
    public void Execute_VariableReference_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            let x = 42
            x
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Execute_FunctionDefinitionAndCall_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func add(a: int, b: int) -> int {
                return a + b
            }
            add(10, 20)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(30, result.Value);
    }

    [Fact]
    public void Execute_IfStatement_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            let x = 10
            if x > 5 {
                x * 2
            } else {
                x
            }
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(20, result.Value);
    }

    [Fact]
    public void Execute_ForLoop_WorksCorrectly()
    {
        // Arrange - 할당문을 사용하지 않는 방식으로 수정
        var sourceCode = @"
            func sumNumbers() -> int {
                let sum = 0
                for i in 1..4 {
                    let newSum = sum + i
                    sum = newSum
                }
                return sum
            }
            sumNumbers()
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(6, Convert.ToInt32(result.Value)); // 1 + 2 + 3 = 6
    }

    [Fact]
    public void Execute_NestedFunctions_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func multiply(a: int, b: int) -> int {
                return a * b
            }

            func square(x: int) -> int {
                return multiply(x, x)
            }

            square(5)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(25, result.Value);
    }

    [Fact]
    public void Execute_StringOperations_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            let greeting = ""Hello""
            let name = ""World""
            greeting + "", "" + name + ""!""
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Hello, World!", result.Value);
    }

    [Fact]
    public void Execute_BooleanOperations_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            let a = true
            let b = false
            a and not b
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(true, result.Value);
    }

    [Fact]
    public void Execute_ComplexExpression_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            let x = 5
            let y = 10
            (x + y) * 2 - x
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(25, Convert.ToInt32(result.Value)); // (5 + 10) * 2 - 5 = 30 - 5 = 25
    }

    [Fact]
    public void Execute_SyntaxError_ReturnsError()
    {
        // Arrange
        var sourceCode = "let x ="; // Incomplete statement

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public void Execute_RuntimeError_ReturnsError()
    {
        // Arrange
        var sourceCode = "undefined_variable"; // Undefined variable

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("정의되지 않은 변수", result.ErrorMessage);
    }

    [Fact]
    public void ParseToAst_ValidCode_ReturnsAst()
    {
        // Arrange
        var sourceCode = "let x = 42";

        // Act
        var result = _compiler.ParseToAst(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.RootNode);
    }

    [Fact]
    public void ParseToAst_InvalidCode_ReturnsError()
    {
        // Arrange
        var sourceCode = "let x ="; // Incomplete

        // Act
        var result = _compiler.ParseToAst(sourceCode);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
    }

    [Fact]
    public void Tokenize_ValidCode_ReturnsTokens()
    {
        // Arrange
        var sourceCode = "let x = 42";

        // Act
        var tokens = _compiler.Tokenize(sourceCode);

        // Assert
        Assert.NotEmpty(tokens);
        Assert.Contains(tokens, t => t.Type == SeilLang.Core.Lexing.TokenType.Let);
        Assert.Contains(tokens, t => t.Type == SeilLang.Core.Lexing.TokenType.Identifier);
        Assert.Contains(tokens, t => t.Type == SeilLang.Core.Lexing.TokenType.Assign);
        Assert.Contains(tokens, t => t.Type == SeilLang.Core.Lexing.TokenType.IntegerLiteral);
    }

    [Fact]
    public void Execute_RecursiveFunction_WorksCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func factorial(n: int) -> int {
                if n <= 1 {
                    return 1
                } else {
                    return n * factorial(n - 1)
                }
            }
            factorial(5)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(120, Convert.ToInt32(result.Value)); // 5! = 120
    }

    [Fact]
    public void Execute_ComplexProgram_WorksCorrectly()
    {
        // Arrange - 할당문 제거
        var sourceCode = @"
            func fibonacci(n: int) -> int {
                if n <= 1 {
                    return n
                } else {
                    return fibonacci(n - 1) + fibonacci(n - 2)
                }
            }

            func sumFibonacci(limit: int) -> int {
                let result = 0
                for i in 0..limit {
                    let fib = fibonacci(i)
                    let newResult = result + fib
                    result = newResult
                }
                return result
            }

            sumFibonacci(6)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        // fib(0) + fib(1) + fib(2) + fib(3) + fib(4) + fib(5) = 0 + 1 + 1 + 2 + 3 + 5 = 12
        Assert.Equal(12, Convert.ToInt32(result.Value));
    }
}