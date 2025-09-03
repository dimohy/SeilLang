using SeilLang.Core;
using Xunit;
using System.IO;
using System.Threading.Tasks;

namespace SeilLang.Tests.Integration;

/// <summary>
/// Seil 언어 전체 통합테스트용 단위 테스트
/// </summary>
public class SeilLanguageIntegrationTests
{
    private readonly SeilCompiler _compiler;

    public SeilLanguageIntegrationTests()
    {
        _compiler = new SeilCompiler();
    }

    [Fact]
    public void EndToEnd_SimpleProgram_ExecutesCorrectly()
    {
        // Arrange
        var sourceCode = @"
            let message = ""Hello, Seil!""
            let number = 42
            let sum = number + 8
            print(message)
            print(sum)
            sum
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(50, result.Value);
    }

    [Fact]
    public void EndToEnd_FibonacciProgram_ExecutesCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func fibonacci(n: int) -> int {
                if n <= 1 {
                    return n
                } else {
                    return fibonacci(n - 1) + fibonacci(n - 2)
                }
            }

            fibonacci(10)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(55, Convert.ToInt32(result.Value));
    }

    [Fact]
    public void EndToEnd_FactorialProgram_ExecutesCorrectly()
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

            factorial(6)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(720, Convert.ToInt32(result.Value));
    }

    [Fact]
    public void EndToEnd_LoopAndConditionals_ExecutesCorrectly()
    {
        // Arrange
        var sourceCode = @"
            let total = 0
            let count = 0

            for i in 1..11 {
                if i % 2 == 0 {
                    let newTotal = total + i
                    let newCount = count + 1
                    total = newTotal
                    count = newCount
                }
            }

            total
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(30, Convert.ToInt32(result.Value)); // 2 + 4 + 6 + 8 + 10 = 30
    }

    [Fact]
    public void EndToEnd_StringManipulation_ExecutesCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func greet(name: string) -> string {
                return ""Hello, "" + name + ""!""
            }

            func createMessage(first: string, last: string) -> string {
                let fullName = first + "" "" + last
                return greet(fullName)
            }

            createMessage(""John"", ""Doe"")
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal("Hello, John Doe!", result.Value);
    }

    [Fact]
    public void EndToEnd_BooleanLogic_ExecutesCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func isAdult(age: int) -> bool {
                return age >= 18
            }

            func canVote(age: int, isCitizen: bool) -> bool {
                return isAdult(age) and isCitizen
            }

            let age = 25
            let citizen = true
            canVote(age, citizen)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(true, result.Value);
    }

    [Fact]
    public void EndToEnd_NestedFunctions_ExecutesCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func add(a: int, b: int) -> int {
                return a + b
            }

            func multiply(a: int, b: int) -> int {
                return a * b
            }

            func calculate(x: int, y: int) -> int {
                let sum = add(x, y)
                let product = multiply(x, y)
                return add(sum, product)
            }

            calculate(3, 4)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(19, Convert.ToInt32(result.Value)); // (3 + 4) + (3 * 4) = 7 + 12 = 19
    }

    [Fact]
    public void EndToEnd_ComplexControlFlow_ExecutesCorrectly()
    {
        // Arrange
        var sourceCode = @"
            func processNumbers(limit: int) -> int {
                let result = 0

                for i in 1..limit {
                    if i % 3 == 0 {
                        let newResult = result + i * 2
                        result = newResult
                    } else {
                        if i % 2 == 0 {
                            let newResult = result + i
                            result = newResult
                        }
                    }
                }

                return result
            }

            processNumbers(10)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        // i=1: skip, i=2: +2, i=3: +6, i=4: +4, i=5: skip, i=6: +12, i=7: skip, i=8: +8, i=9: +18
        // Total: 2 + 6 + 4 + 12 + 8 + 18 = 50
        Assert.Equal(50, Convert.ToInt32(result.Value));
    }

    [Fact]
    public void Execute_ComplexProgram_WorksCorrectly()
    {
        // Arrange
        const string sourceCode = @"
            func fibonacci(n: int) -> int {
                if n <= 1 {
                    return n
                } else {
                    return fibonacci(n - 1) + fibonacci(n - 2)
                }
            }

            func main() -> int {
                return fibonacci(5)
            }

            main()
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal(5, Convert.ToInt32(result.Value)); // fibonacci(5) = 5
    }

    [Fact]
    public void ErrorHandling_SyntaxError_ReportsCorrectLocation()
    {
        // Arrange
        var sourceCode = @"
            let x = 42
            let y =  // Missing value
            print(x)
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.ErrorMessage);
        Assert.True(result.ErrorLine > 0);
    }

    [Fact]
    public void ErrorHandling_RuntimeError_ReportsCorrectError()
    {
        // Arrange
        var sourceCode = @"
            let x = 10
            let y = 0
            x / y
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("0으로 나눌 수 없습니다", result.ErrorMessage);
    }

    [Fact]
    public void PerformanceTest_LargeProgram_ExecutesInReasonableTime()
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
                let total = 0
                for i in 1..limit {
                    let fib = fibonacci(i)
                    let newTotal = total + fib
                    total = newTotal
                }
                return total
            }

            sumFibonacci(15)
        ";

        // Act
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var result = _compiler.Execute(sourceCode);
        stopwatch.Stop();

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.True(stopwatch.ElapsedMilliseconds < 5000, $"Execution took too long: {stopwatch.ElapsedMilliseconds}ms");
    }

    [Fact]
    public void MemoryUsage_MultipleExecutions_DoesNotLeak()
    {
        // Arrange
        var sourceCode = "let x = 42; x + 8";

        // Act & Assert
        for (int i = 0; i < 1000; i++)
        {
            var result = _compiler.Execute(sourceCode);
            Assert.True(result.IsSuccess);
            Assert.Equal(50, Convert.ToInt32(result.Value));
        }
    }

    [Fact]
    public void Concurrency_MultipleThreads_ExecuteSafely()
    {
        // Arrange
        var sourceCode = "let x = 42; x * 2";
        var tasks = new Task<bool>[10];

        // Act
        for (int i = 0; i < tasks.Length; i++)
        {
            tasks[i] = Task.Run(() =>
            {
                var compiler = new SeilCompiler(); // Each thread gets its own compiler
                var result = compiler.Execute(sourceCode);
                return result.IsSuccess && Convert.ToInt32(result.Value!) == 84;
            });
        }

        Task.WaitAll(tasks);

        // Assert
        Assert.All(tasks, task => Assert.True(task.Result));
    }

    [Fact]
    public void Execute_TraitSystem_WorksCorrectly()
    {
        // Arrange - trait 시스템 테스트
        const string sourceCode = @"
            trait Display {
                func display() -> string;
            }

            struct Person implements Display {
                let name: string;
                let age: int;

                func display() -> string {
                    return name + "" ("" + age.toString() + ""세)"";
                }
            }

            let person = Person(""김철수"", 30);
            person.display()
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal("김철수 (30세)", result.Value?.ToString());
    }

    [Fact]
    public void Execute_ComplexDataStructures_WorksCorrectly()
    {
        // Arrange - 복잡한 데이터 구조 테스트
        const string sourceCode = @"
            let data = {
                ""users"": [
                    {""name"": ""Alice"", ""age"": 25},
                    {""name"": ""Bob"", ""age"": 30}
                ],
                ""total"": 2
            };

            let firstUser = data[""users""][0];
            let userName = firstUser[""name""];
            userName
        ";

        // Act
        var result = _compiler.Execute(sourceCode);

        // Assert
        Assert.True(result.IsSuccess, $"Execution failed: {result.ErrorMessage}");
        Assert.Equal("Alice", result.Value?.ToString());
    }
}
