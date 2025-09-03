using SeilLang.Core;
using System.Text;

namespace SeilLang.Tests.Integration;

/// <summary>
/// C# 코드 생성 디버깅 테스트
/// </summary>
public class CSharpCodeGenerationDebugTests
{
    private readonly SeilCompiler _compiler;

    public CSharpCodeGenerationDebugTests()
    {
        _compiler = new SeilCompiler();
    }

    [Fact]
    public void GenerateSimpleHelloWorld_ShouldProduceValidCSharp()
    {
        // Arrange
        const string seilCode = """
            print("Hello, World!")
            """;

        // Act
        var result = _compiler.CompileToExecutable(seilCode, "SimpleTest");

        // Assert
        Assert.True(result.IsSuccess, $"컴파일 실패: {result.ErrorMessage}");
        Assert.NotNull(result.GeneratedCode);
        
        // 생성된 C# 코드 출력
        Console.WriteLine("=== 생성된 C# 코드 ===");
        Console.WriteLine(result.GeneratedCode);
        Console.WriteLine("=== 코드 끝 ===");

        // 기본적인 C# 구조 확인
        Assert.Contains("namespace SimpleTest", result.GeneratedCode);
        Assert.Contains("public class Program", result.GeneratedCode);
        Assert.Contains("public static void Main", result.GeneratedCode);
        Assert.Contains("Console.WriteLine", result.GeneratedCode);
    }

    [Fact]
    public void GenerateSimpleVariableDeclaration_ShouldProduceValidCSharp()
    {
        // Arrange
        const string seilCode = """
            let name = "Test"
            print(name)
            """;

        // Act
        var result = _compiler.CompileToExecutable(seilCode, "VariableTest");

        // Assert
        Assert.True(result.IsSuccess, $"컴파일 실패: {result.ErrorMessage}");
        Assert.NotNull(result.GeneratedCode);
        
        // 생성된 C# 코드 출력
        Console.WriteLine("=== 생성된 C# 코드 ===");
        Console.WriteLine(result.GeneratedCode);
        Console.WriteLine("=== 코드 끝 ===");

        // 변수 관련 코드 확인
        Assert.Contains("_variables[\"name\"]", result.GeneratedCode);
    }

    [Fact]
    public void GenerateSimpleArithmetic_ShouldProduceValidCSharp()
    {
        // Arrange
        const string seilCode = """
            let x = 10
            let y = 20
            let sum = x + y
            print(sum)
            """;

        // Act
        var result = _compiler.CompileToExecutable(seilCode, "ArithmeticTest");

        // Assert
        Assert.True(result.IsSuccess, $"컴파일 실패: {result.ErrorMessage}");
        Assert.NotNull(result.GeneratedCode);
        
        // 생성된 C# 코드 출력
        Console.WriteLine("=== 생성된 C# 코드 ===");
        Console.WriteLine(result.GeneratedCode);
        Console.WriteLine("=== 코드 끝 ===");
    }

    [Fact]
    public void ParseHelloWorldAst_ShouldSucceed()
    {
        // Arrange
        const string seilCode = """
            print("Hello, World!")
            """;

        // Act
        var parseResult = _compiler.ParseToAst(seilCode);

        // Assert
        Assert.True(parseResult.IsSuccess, $"파싱 실패: {parseResult.ErrorMessage}");
        Assert.NotNull(parseResult.RootNode);
        
        Console.WriteLine($"파싱 성공. 루트 노드 타입: {parseResult.RootNode.GetType().Name}");
    }
}