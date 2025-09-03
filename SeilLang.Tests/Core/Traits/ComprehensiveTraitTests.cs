using SeilLang.Core;
using SeilLang.Core.Ast;
using SeilLang.Core.Execution;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;
using SeilLang.Core.Traits;
using SeilLang.Core.Interfaces;

namespace SeilLang.Tests.Core.Traits;

/// <summary>
/// Trait 시스템의 종합적인 테스트 - 인터프리터 검증
/// </summary>
public class ComprehensiveTraitTests
{
    private readonly SeilCompiler _compiler;
    private readonly SeilInterpreter _interpreter;
    private readonly TraitRegistry _registry;

    public ComprehensiveTraitTests()
    {
        _compiler = new SeilCompiler();
        _interpreter = new SeilInterpreter();
        _registry = new TraitRegistry();
    }

    [Fact]
    public void TraitSystem_BasicDefinitionAndImplementation_Interpreter()
    {
        // Arrange - 기본적인 trait 정의와 구현
        const string code = """
            trait Display {
                func display() -> string;
            }

            struct User implements Display {
                let name: string;
                let age: int;

                func display() -> string {
                    return name + " (나이: " + age + ")";
                }
            }

            let user = User("김철수", 30);
            let result = user.display();
            print(result);
            """;

        // Act & Assert
        var interpretResult = TestInterpreter(code);

        Assert.True(interpretResult.IsSuccess, $"인터프리터 실행 실패: {interpretResult.ErrorMessage}");
    }

    [Fact]
    public void TraitSystem_InheritanceChain_ShouldWork()
    {
        // Arrange - trait 상속 체계 테스트
        const string code = """
            trait Base {
                func baseMethod() -> string;
            }

            trait Advanced implements Base {
                func advancedMethod() -> string;
            }

            trait Expert implements Advanced {
                func expertMethod() -> string;
            }

            struct Programmer implements Expert {
                let name: string;
                let level: int;

                func baseMethod() -> string {
                    return "기본 프로그래밍";
                }

                func advancedMethod() -> string {
                    return "고급 프로그래밍";
                }

                func expertMethod() -> string {
                    return name + "는 전문가 레벨 " + level.toString();
                }
            }

            let programmer = Programmer("앨리스", 10);
            print(programmer.baseMethod());
            print(programmer.advancedMethod());
            print(programmer.expertMethod());
            """;

        // Act & Assert
        var interpretResult = TestInterpreter(code);

        Assert.True(interpretResult.IsSuccess, $"인터프리터 실행 실패: {interpretResult.ErrorMessage}");
    }

    [Fact]
    public void TraitSystem_MultipleTraits_ShouldWork()
    {
        // Arrange - 여러 trait 동시 구현
        const string code = """
            trait Display {
                func display() -> string;
            }

            trait Serializable {
                func serialize() -> string;
            }

            trait Comparable {
                func compare(other: int) -> int;
            }

            struct Product implements Display, Serializable, Comparable {
                let name: string;
                let price: int;

                func display() -> string {
                    return name + ": " + price.toString() + "원";
                }

                func serialize() -> string {
                    return name + " - " + price.toString();
                }

                func compare(other: int) -> int {
                    if price < other {
                        return -1;
                    }
                    if price > other {
                        return 1;
                    }
                    return 0;
                }
            }

            let product = Product("노트북", 1500000);
            print(product.display());
            print(product.serialize());
            print(product.compare(1000000).toString());
            """;

        // Act & Assert
        var interpretResult = TestInterpreter(code);

        Assert.True(interpretResult.IsSuccess, $"인터프리터 실행 실패: {interpretResult.ErrorMessage}");
    }

    [Fact]
    public void TraitSystem_ParametersAndReturnValues_ShouldWork()
    {
        // Arrange - 복잡한 매개변수와 반환값
        const string code = """
            trait Calculator {
                func add(a: int, b: int) -> int;
                func multiply(a: int, b: int) -> int;
                func getDescription() -> string;
            }

            struct AdvancedCalculator implements Calculator {
                let model: string;
                let version: int;

                func add(a: int, b: int) -> int {
                    return a + b;
                }

                func multiply(a: int, b: int) -> int {
                    return a * b;
                }

                func getDescription() -> string {
                    return model + " v" + version.toString() + " 계산기";
                }
            }

            let calc = AdvancedCalculator("Scientific", 2);
            let sum = calc.add(15, 25);
            let product = calc.multiply(6, 7);
            
            print(calc.getDescription());
            print("15 + 25 = " + sum.toString());
            print("6 * 7 = " + product.toString());
            """;

        // Act & Assert
        var interpretResult = TestInterpreter(code);

        Assert.True(interpretResult.IsSuccess, $"인터프리터 실행 실패: {interpretResult.ErrorMessage}");
    }

    [Fact]
    public void TraitSystem_ComplexBusinessLogic_ShouldWork()
    {
        // Arrange - 복잡한 비즈니스 로직 시뮬레이션
        const string code = """
            trait Drawable {
                func draw() -> string;
                func getArea() -> int;
            }

            trait Movable {
                func move(newX: int, newY: int) -> string;
            }

            struct Rectangle implements Drawable, Movable {
                let width: int;
                let height: int;
                let x: int;
                let y: int;

                func draw() -> string {
                    return "사각형 그리기: " + width.toString() + "x" + height.toString();
                }

                func getArea() -> int {
                    return width * height;
                }

                func move(newX: int, newY: int) -> string {
                    return "사각형 이동: " + x.toString() + " -> " + newX.toString();
                }
            }

            struct Circle implements Drawable, Movable {
                let radius: int;
                let centerX: int;
                let centerY: int;

                func draw() -> string {
                    return "원 그리기: 반지름 " + radius.toString();
                }

                func getArea() -> int {
                    return 3 * radius * radius;
                }

                func move(newX: int, newY: int) -> string {
                    return "원 이동: " + centerX.toString() + " -> " + newX.toString();
                }
            }

            let rect = Rectangle(10, 20, 5, 5);
            let circle = Circle(7, 15, 25);

            print(rect.draw());
            print("사각형 넓이: " + rect.getArea().toString());
            print(rect.move(10, 15));

            print(circle.draw());
            print("원 넓이: " + circle.getArea().toString());
            print(circle.move(20, 30));
            """;

        // Act & Assert
        var interpretResult = TestInterpreter(code);

        Assert.True(interpretResult.IsSuccess, $"인터프리터 실행 실패: {interpretResult.ErrorMessage}");
    }

    [Fact]
    public void TraitSystem_ErrorCases_ShouldHandleGracefully()
    {
        // Arrange - 다양한 오류 상황들
        var testCases = new[]
        {
            // 1. 필수 메서드 미구현
            """
            trait Display {
                func display() -> string;
                func format() -> string;
            }

            struct User implements Display {
                let name: string;
                
                func display() -> string {
                    return name;
                }
            }
            """,

            // 2. 존재하지 않는 trait 구현
            """
            struct User implements NonExistentTrait {
                let name: string;
            }
            """
        };

        // Act & Assert
        foreach (var testCase in testCases)
        {
            var interpretResult = TestInterpreter(testCase);

            // 오류가 발생해야 함
            Assert.False(interpretResult.IsSuccess, $"오류를 감지하지 못했습니다: {testCase[..30]}...");
        }
    }

    [Fact]
    public void TraitSystem_BasicParsingTest()
    {
        // Arrange - 파싱 기능 검증
        const string code = """
            trait Display {
                func display() -> string;
            }

            struct User implements Display {
                let name: string;

                func display() -> string {
                    return name;
                }
            }
            """;

        // Act
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();
        var parser = new SeilParser(tokens);
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        Assert.NotNull(result.RootNode);
    }

    private ExecutionResult TestInterpreter(string code)
    {
        try
        {
            var lexer = new SeilLexer(code);
            var tokens = lexer.ScanTokens();
            
            var parser = new SeilParser(tokens);
            var parseResult = parser.Parse();
            
            if (!parseResult.IsSuccess)
            {
                return ExecutionResult.Error(parseResult.ErrorMessage ?? "파싱 실패");
            }
            
            return _interpreter.Execute(parseResult.RootNode!);
        }
        catch (Exception ex)
        {
            return ExecutionResult.Error(ex.Message);
        }
    }
}