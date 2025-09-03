using SeilLang.Core.Ast;
using SeilLang.Core.Execution;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;

namespace SeilLang.Tests.Core.Traits;

/// <summary>
/// 간단한 trait 기본 기능 테스트
/// </summary>
public class BasicTraitTests
{
    private readonly SeilInterpreter _interpreter;

    public BasicTraitTests()
    {
        _interpreter = new SeilInterpreter();
    }

    [Fact]
    public void BasicTrait_ShouldParseSuccessfully()
    {
        // Arrange
        const string code = """
            trait Display {
                func display() -> string;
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
        
        if (result.RootNode is BlockNode block && block.Statements.Length > 0 && 
            block.Statements[0] is TraitDeclarationNode trait)
        {
            Assert.Equal("Display", trait.Name);
            Assert.Single(trait.Members);
            Assert.Equal("display", trait.Members[0].Name);
        }
        else
        {
            Assert.True(false, "올바른 trait AST가 생성되지 않았습니다");
        }
    }

    [Fact]
    public void BasicStruct_ShouldParseSuccessfully()
    {
        // Arrange
        const string code = """
            struct User {
                let name: string;
                let age: int;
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
        
        if (result.RootNode is BlockNode block && block.Statements.Length > 0 && 
            block.Statements[0] is StructDeclarationNode structDecl)
        {
            Assert.Equal("User", structDecl.Name);
            Assert.Equal(2, structDecl.Fields.Length);
            Assert.Equal("name", structDecl.Fields[0].Name);
            Assert.Equal("age", structDecl.Fields[1].Name);
        }
        else
        {
            Assert.True(false, "올바른 struct AST가 생성되지 않았습니다");
        }
    }

    [Fact]
    public void StructWithTraitImplementation_ShouldParseSuccessfully()
    {
        // Arrange
        const string code = """
            trait Display {
                func display() -> string;
            }

            struct User implements Display {
                let name: string;
                let age: int;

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
        
        if (result.RootNode is BlockNode block && block.Statements.Length >= 2)
        {
            var traitDecl = block.Statements[0] as TraitDeclarationNode;
            var structDecl = block.Statements[1] as StructDeclarationNode;
            
            Assert.NotNull(traitDecl);
            Assert.NotNull(structDecl);
            Assert.Equal("Display", traitDecl.Name);
            Assert.Equal("User", structDecl.Name);
            Assert.Contains("Display", structDecl.ImplementedTraits);
            Assert.Single(structDecl.TraitImplementations);
        }
        else
        {
            Assert.True(false, "올바른 trait + struct AST가 생성되지 않았습니다");
        }
    }

    [Fact]
    public void BasicTraitExecution_ShouldWork()
    {
        // Arrange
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

            let user = User("Alice");
            """;

        // Act
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();
        var parser = new SeilParser(tokens);
        var parseResult = parser.Parse();
        
        Assert.True(parseResult.IsSuccess, $"파싱 실패: {parseResult.ErrorMessage}");
        
        var executionResult = _interpreter.Execute(parseResult.RootNode!);

        // Assert
        Assert.True(executionResult.IsSuccess, $"실행 실패: {executionResult.ErrorMessage}");
    }

    [Fact]
    public void TraitWithDefaultImplementation_ShouldParseSuccessfully()
    {
        // Arrange
        const string code = """
            trait Debug {
                func debug() -> string {
                    return "Debug info";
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
        
        if (result.RootNode is BlockNode block && block.Statements.Length > 0 && 
            block.Statements[0] is TraitDeclarationNode trait)
        {
            Assert.Equal("Debug", trait.Name);
            Assert.Single(trait.Members);
            Assert.Equal("debug", trait.Members[0].Name);
            Assert.NotNull(trait.Members[0].DefaultImplementation);
        }
        else
        {
            Assert.True(false, "올바른 trait AST가 생성되지 않았습니다");
        }
    }

    [Fact]
    public void TokenizationTest_TraitKeywords()
    {
        // Arrange
        const string code = "trait impl implements where Self static struct";

        // Act
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();

        // Assert
        Assert.Equal(8, tokens.Length); // 7 keywords + EOF
        Assert.Equal(TokenType.Trait, tokens[0].Type);
        Assert.Equal(TokenType.Impl, tokens[1].Type);
        Assert.Equal(TokenType.Implements, tokens[2].Type);
        Assert.Equal(TokenType.Where, tokens[3].Type);
        Assert.Equal(TokenType.Self, tokens[4].Type);
        Assert.Equal(TokenType.Static, tokens[5].Type);
        Assert.Equal(TokenType.Struct, tokens[6].Type);
        Assert.Equal(TokenType.EOF, tokens[7].Type);
    }
}