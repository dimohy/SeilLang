using SeilLang.Core.Ast;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;
using Xunit;

namespace SeilLang.Tests.Core.Parsing;

/// <summary>
/// SeilParser 단위 테스트
/// </summary>
public class SeilParserTests
{
    private static Token[] TokenizeSource(string source)
    {
        var lexer = new SeilLexer(source.AsSpan());
        return lexer.ScanTokens();
    }

    [Fact]
    public void Parse_EmptySource_ReturnsEmptyBlock()
    {
        // Arrange
        var tokens = TokenizeSource("");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.IsType<BlockNode>(result.RootNode);
        var block = (BlockNode)result.RootNode!;
        Assert.Empty(block.Statements);
    }

    [Fact]
    public void Parse_VariableDeclaration_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("let x = 42");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        Assert.Single(block.Statements);

        var varDecl = Assert.IsType<VariableDeclarationNode>(block.Statements[0]);
        Assert.Equal("x", varDecl.Name);
        Assert.Null(varDecl.Type);

        var literal = Assert.IsType<LiteralNode>(varDecl.InitialValue);
        Assert.Equal(42, literal.Value);
        Assert.Equal(SeilType.Int, literal.Type);
    }

    [Fact]
    public void Parse_VariableDeclarationWithType_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("let x: int = 42");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var varDecl = Assert.IsType<VariableDeclarationNode>(block.Statements[0]);

        Assert.Equal("x", varDecl.Name);
        Assert.Equal(SeilType.Int, varDecl.Type);
    }

    [Fact]
    public void Parse_FunctionDeclaration_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("func add(a: int, b: int) -> int { return a + b }");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var funcDecl = Assert.IsType<FunctionDeclarationNode>(block.Statements[0]);

        Assert.Equal("add", funcDecl.Name);
        Assert.Equal(2, funcDecl.Parameters.Length);
        Assert.Equal("a", funcDecl.Parameters[0].Name);
        Assert.Equal(SeilType.Int, funcDecl.Parameters[0].Type);
        Assert.Equal("b", funcDecl.Parameters[1].Name);
        Assert.Equal(SeilType.Int, funcDecl.Parameters[1].Type);
        Assert.Equal(SeilType.Int, funcDecl.ReturnType);
    }

    [Fact]
    public void Parse_ArrayLiteral_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("[1, 2, 3]");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var arrayLiteral = Assert.IsType<ArrayLiteralNode>(block.Statements[0]);
        Assert.Equal(3, arrayLiteral.Elements.Length);
        // 다중 타입 지원으로 타입 체크 제거
    }

    [Fact]
    public void Parse_DictionaryLiteral_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("{\"key1\": \"value1\", \"key2\": \"value2\"}");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var dictLiteral = Assert.IsType<DictionaryLiteralNode>(block.Statements[0]);
        Assert.Equal(2, dictLiteral.Entries.Length);
        // 다중 타입 지원으로 타입 체크 제거
    }

    [Fact]
    public void Parse_EmptyDictionary_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("let dict = {}");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var varDecl = Assert.IsType<VariableDeclarationNode>(block.Statements[0]);
        var dictLiteral = Assert.IsType<DictionaryLiteralNode>(varDecl.InitialValue);

        Assert.Empty(dictLiteral.Entries);
        // 다중 타입 지원으로 타입 체크 제거
    }

    [Fact]
    public void Parse_MultiLineDictionary_ReturnsCorrectAST()
    {
        // Arrange
        var source = """
            let dict = {
                "name": "김철수",
                "age": 30,
                "city": "서울"
            }
            """;
        var tokens = TokenizeSource(source);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var varDecl = Assert.IsType<VariableDeclarationNode>(block.Statements[0]);
        var dictLiteral = Assert.IsType<DictionaryLiteralNode>(varDecl.InitialValue);

        Assert.Equal(3, dictLiteral.Entries.Length);
    }

    [Fact]
    public void Parse_MultiLineArray_ReturnsCorrectAST()
    {
        // Arrange
        var source = """
            [
                1,
                2,
                3
            ]
            """;
        var tokens = TokenizeSource(source);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var arrayLiteral = Assert.IsType<ArrayLiteralNode>(block.Statements[0]);
        Assert.Equal(3, arrayLiteral.Elements.Length);
    }

    [Fact]
    public void Parse_NestedDataStructures_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("let data = {\"users\": [{\"name\": \"김철수\", \"age\": 30}]}");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var varDecl = Assert.IsType<VariableDeclarationNode>(block.Statements[0]);
        var dictLiteral = Assert.IsType<DictionaryLiteralNode>(varDecl.InitialValue);

        Assert.Single(dictLiteral.Entries);
        var userEntry = dictLiteral.Entries[0];
        Assert.IsType<ArrayLiteralNode>(userEntry.Value);
    }

    [Fact]
    public void Parse_TraitDeclaration_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("trait Display { func display() -> string; }");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var traitDecl = Assert.IsType<TraitDeclarationNode>(block.Statements[0]);

        Assert.Equal("Display", traitDecl.Name);
        Assert.Empty(traitDecl.SuperTraits);
        Assert.Single(traitDecl.Members);
        Assert.Equal("display", traitDecl.Members[0].Name);
    }

    [Fact]
    public void Parse_StructDeclaration_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("""
            struct User implements Display {
                let name: string;
                let age: int;
                
                func display() -> string {
                    return name;
                }
            }
            """);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var structDecl = Assert.IsType<StructDeclarationNode>(block.Statements[0]);

        Assert.Equal("User", structDecl.Name);
        Assert.Single(structDecl.ImplementedTraits);
        Assert.Equal("Display", structDecl.ImplementedTraits[0]);
        Assert.Equal(2, structDecl.Fields.Length);
        Assert.Single(structDecl.TraitImplementations);
    }

    [Fact]
    public void Parse_IndexAccess_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("let value = arr[0]");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var varDecl = Assert.IsType<VariableDeclarationNode>(block.Statements[0]);
        var indexAccess = Assert.IsType<IndexAccessNode>(varDecl.InitialValue);

        var obj = Assert.IsType<VariableNode>(indexAccess.Object);
        Assert.Equal("arr", obj.Name);
        
        var index = Assert.IsType<LiteralNode>(indexAccess.Index);
        Assert.Equal(0, index.Value);
    }

    [Fact]
    public void Parse_IndexAssignment_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("arr[0] = 42");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var indexAssign = Assert.IsType<IndexAssignmentNode>(block.Statements[0]);

        var obj = Assert.IsType<VariableNode>(indexAssign.Object);
        Assert.Equal("arr", obj.Name);
        
        var index = Assert.IsType<LiteralNode>(indexAssign.Index);
        Assert.Equal(0, index.Value);
        
        var value = Assert.IsType<LiteralNode>(indexAssign.Value);
        Assert.Equal(42, value.Value);
    }

    [Fact]
    public void Parse_MatchExpression_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("""
            match x {
                1 -> "one"
                2 -> "two"
                _ -> "other"
            }
            """);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var matchExpr = Assert.IsType<MatchExpressionNode>(block.Statements[0]);

        var value = Assert.IsType<VariableNode>(matchExpr.Value);
        Assert.Equal("x", value.Name);
        Assert.Equal(3, matchExpr.Cases.Length);
    }

    [Fact]
    public void Parse_ComplexExpression_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("let result = (a + b) * c / d - e");
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess);
        var block = (BlockNode)result.RootNode!;
        var varDecl = Assert.IsType<VariableDeclarationNode>(block.Statements[0]);
        Assert.IsType<BinaryOperationNode>(varDecl.InitialValue);
    }

    [Fact]
    public void Parse_IfStatement_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("""
            if x > 0 {
                print("positive")
            }
            """);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var ifStmt = Assert.IsType<IfStatementNode>(block.Statements[0]);

        Assert.IsType<BinaryOperationNode>(ifStmt.Condition);
        Assert.IsType<BlockNode>(ifStmt.ThenBlock);
        Assert.Null(ifStmt.ElseBlock);
    }

    [Fact]
    public void Parse_IfElseStatement_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("""
            if x > 0 {
                print("positive")
            } else {
                print("not positive")
            }
            """);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var ifStmt = Assert.IsType<IfStatementNode>(block.Statements[0]);

        Assert.IsType<BinaryOperationNode>(ifStmt.Condition);
        Assert.IsType<BlockNode>(ifStmt.ThenBlock);
        Assert.NotNull(ifStmt.ElseBlock);
        Assert.IsType<BlockNode>(ifStmt.ElseBlock);
    }

    [Fact]
    public void Parse_ElseIfStatement_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("""
            if x > 0 {
                print("positive")
            } else if x < 0 {
                print("negative")
            } else {
                print("zero")
            }
            """);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var outerIfStmt = Assert.IsType<IfStatementNode>(block.Statements[0]);

        // 첫 번째 if문
        Assert.IsType<BinaryOperationNode>(outerIfStmt.Condition);
        Assert.IsType<BlockNode>(outerIfStmt.ThenBlock);
        Assert.NotNull(outerIfStmt.ElseBlock);

        // else if가 중첩된 if문으로 처리되는지 확인
        Assert.IsType<BlockNode>(outerIfStmt.ElseBlock);
        var elseBlock = (BlockNode)outerIfStmt.ElseBlock;
        Assert.Single(elseBlock.Statements);
        
        var nestedIfStmt = Assert.IsType<IfStatementNode>(elseBlock.Statements[0]);
        Assert.IsType<BinaryOperationNode>(nestedIfStmt.Condition);
        Assert.IsType<BlockNode>(nestedIfStmt.ThenBlock);
        Assert.NotNull(nestedIfStmt.ElseBlock);
        Assert.IsType<BlockNode>(nestedIfStmt.ElseBlock);
    }

    [Fact]
    public void Parse_MultipleElseIfStatements_ReturnsCorrectAST()
    {
        // Arrange
        var tokens = TokenizeSource("""
            if grade >= 90 {
                print("A")
            } else if grade >= 80 {
                print("B")
            } else if grade >= 70 {
                print("C")
            } else {
                print("F")
            }
            """);
        var parser = new SeilParser(tokens);

        // Act
        var result = parser.Parse();

        // Assert
        Assert.True(result.IsSuccess, $"파싱 실패: {result.ErrorMessage}");
        var block = (BlockNode)result.RootNode!;
        var outerIfStmt = Assert.IsType<IfStatementNode>(block.Statements[0]);

        // 첫 번째 조건: grade >= 90
        Assert.NotNull(outerIfStmt.ElseBlock);
        var firstElseBlock = (BlockNode)outerIfStmt.ElseBlock;
        var firstNestedIf = Assert.IsType<IfStatementNode>(firstElseBlock.Statements[0]);

        // 두 번째 조건: grade >= 80  
        Assert.NotNull(firstNestedIf.ElseBlock);
        var secondElseBlock = (BlockNode)firstNestedIf.ElseBlock;
        var secondNestedIf = Assert.IsType<IfStatementNode>(secondElseBlock.Statements[0]);

        // 세 번째 조건: grade >= 70
        Assert.NotNull(secondNestedIf.ElseBlock);
        var finalElseBlock = (BlockNode)secondNestedIf.ElseBlock;
        
        // 최종 else 블록은 중첩된 if문이 아닌 직접적인 블록이어야 함
        Assert.Single(finalElseBlock.Statements);
        Assert.IsType<FunctionCallNode>(finalElseBlock.Statements[0]);
    }
}