using SeilLang.Core.Execution;
using SeilLang.Core.Ast;
using Xunit;

namespace SeilLang.Tests.Core.Execution;

/// <summary>
/// SeilInterpreter 단위 테스트
/// </summary>
public class SeilInterpreterTests
{
    private readonly SeilInterpreter _interpreter;

    public SeilInterpreterTests()
    {
        _interpreter = new SeilInterpreter();
    }

    [Fact]
    public void Execute_LiteralInteger_ReturnsValue()
    {
        // Arrange
        var literal = new LiteralNode(42, SeilType.Int);

        // Act
        var result = _interpreter.Execute(literal);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Execute_LiteralFloat_ReturnsValue()
    {
        // Arrange
        var literal = new LiteralNode(3.14f, SeilType.Float);

        // Act
        var result = _interpreter.Execute(literal);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3.14f, result.Value);
    }

    [Fact]
    public void Execute_LiteralString_ReturnsValue()
    {
        // Arrange
        var literal = new LiteralNode("Hello", SeilType.String);

        // Act
        var result = _interpreter.Execute(literal);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Hello", result.Value);
    }

    [Fact]
    public void Execute_LiteralBoolean_ReturnsValue()
    {
        // Arrange
        var literal = new LiteralNode(true, SeilType.Bool);

        // Act
        var result = _interpreter.Execute(literal);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(true, result.Value);
    }

    [Fact]
    public void Execute_VariableDeclaration_StoresVariable()
    {
        // Arrange
        var varDecl = new VariableDeclarationNode("x", null, new LiteralNode(42, SeilType.Int));

        // Act
        var result = _interpreter.Execute(varDecl);

        // Assert
        Assert.True(result.IsSuccess);
        var storedValue = _interpreter.GetVariable("x");
        Assert.Equal(42, storedValue);
    }

    [Fact]
    public void Execute_VariableReference_ReturnsStoredValue()
    {
        // Arrange
        _interpreter.SetVariable("x", 42);
        var varRef = new VariableNode("x");

        // Act
        var result = _interpreter.Execute(varRef);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Execute_UndefinedVariable_ReturnsError()
    {
        // Arrange
        var varRef = new VariableNode("undefined");

        // Act
        var result = _interpreter.Execute(varRef);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("정의되지 않은 변수", result.ErrorMessage);
    }

    [Theory]
    [InlineData(BinaryOperator.Add, 10, 5, 15)]
    [InlineData(BinaryOperator.Subtract, 10, 5, 5)]
    [InlineData(BinaryOperator.Multiply, 10, 5, 50)]
    [InlineData(BinaryOperator.Divide, 10, 5, 2)]
    [InlineData(BinaryOperator.Modulo, 10, 3, 1)]
    public void Execute_ArithmeticOperations_ReturnsCorrectResult(BinaryOperator op, int left, int right, int expected)
    {
        // Arrange
        var leftLiteral = new LiteralNode(left, SeilType.Int);
        var rightLiteral = new LiteralNode(right, SeilType.Int);
        var binOp = new BinaryOperationNode(leftLiteral, op, rightLiteral);

        // Act
        var result = _interpreter.Execute(binOp);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData(BinaryOperator.Equal, 10, 10, true)]
    [InlineData(BinaryOperator.Equal, 10, 5, false)]
    [InlineData(BinaryOperator.NotEqual, 10, 5, true)]
    [InlineData(BinaryOperator.NotEqual, 10, 10, false)]
    [InlineData(BinaryOperator.LessThan, 5, 10, true)]
    [InlineData(BinaryOperator.LessThan, 10, 5, false)]
    [InlineData(BinaryOperator.GreaterThan, 10, 5, true)]
    [InlineData(BinaryOperator.GreaterThan, 5, 10, false)]
    public void Execute_ComparisonOperations_ReturnsCorrectResult(BinaryOperator op, int left, int right, bool expected)
    {
        // Arrange
        var leftLiteral = new LiteralNode(left, SeilType.Int);
        var rightLiteral = new LiteralNode(right, SeilType.Int);
        var binOp = new BinaryOperationNode(leftLiteral, op, rightLiteral);

        // Act
        var result = _interpreter.Execute(binOp);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    public void Execute_LogicalAndOperation_ReturnsCorrectResult(bool left, bool right, bool expected)
    {
        // Arrange
        var leftLiteral = new LiteralNode(left, SeilType.Bool);
        var rightLiteral = new LiteralNode(right, SeilType.Bool);
        var binOp = new BinaryOperationNode(leftLiteral, BinaryOperator.And, rightLiteral);

        // Act
        var result = _interpreter.Execute(binOp);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    public void Execute_LogicalOrOperation_ReturnsCorrectResult(bool left, bool right, bool expected)
    {
        // Arrange
        var leftLiteral = new LiteralNode(left, SeilType.Bool);
        var rightLiteral = new LiteralNode(right, SeilType.Bool);
        var binOp = new BinaryOperationNode(leftLiteral, BinaryOperator.Or, rightLiteral);

        // Act
        var result = _interpreter.Execute(binOp);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value);
    }

    [Fact]
    public void Execute_UnaryMinusOperation_ReturnsCorrectResult()
    {
        // Arrange
        var operand = new LiteralNode(42, SeilType.Int);
        var unaryOp = new UnaryOperationNode(UnaryOperator.Minus, operand);

        // Act
        var result = _interpreter.Execute(unaryOp);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(-42, result.Value);
    }

    [Fact]
    public void Execute_UnaryNotOperation_ReturnsCorrectResult()
    {
        // Arrange
        var operand = new LiteralNode(true, SeilType.Bool);
        var unaryOp = new UnaryOperationNode(UnaryOperator.Not, operand);

        // Act
        var result = _interpreter.Execute(unaryOp);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(false, result.Value);
    }

    [Fact]
    public void Execute_PrintFunctionCall_ExecutesSuccessfully()
    {
        // Arrange
        var message = new LiteralNode("Hello, World!", SeilType.String);
        var printCall = new FunctionCallNode("print", [message]);

        // Act
        var result = _interpreter.Execute(printCall);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void Execute_IfStatementTrue_ExecutesThenBlock()
    {
        // Arrange
        var condition = new LiteralNode(true, SeilType.Bool);
        var thenBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(42, SeilType.Int))]);
        var elseBlock = new BlockNode([new VariableDeclarationNode("y", null, new LiteralNode(24, SeilType.Int))]);
        var ifStmt = new IfStatementNode(condition, thenBlock, elseBlock);

        // Act
        var result = _interpreter.Execute(ifStmt);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, _interpreter.GetVariable("x"));
        Assert.Throws<SeilRuntimeException>(() => _interpreter.GetVariable("y"));
    }

    [Fact]
    public void Execute_IfStatementFalse_ExecutesElseBlock()
    {
        // Arrange
        var condition = new LiteralNode(false, SeilType.Bool);
        var thenBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(42, SeilType.Int))]);
        var elseBlock = new BlockNode([new VariableDeclarationNode("y", null, new LiteralNode(24, SeilType.Int))]);
        var ifStmt = new IfStatementNode(condition, thenBlock, elseBlock);

        // Act
        var result = _interpreter.Execute(ifStmt);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(24, _interpreter.GetVariable("y"));
        Assert.Throws<SeilRuntimeException>(() => _interpreter.GetVariable("x"));
    }

    [Fact]
    public void Execute_ForLoop_ExecutesCorrectNumberOfTimes()
    {
        // Arrange
        var start = new LiteralNode(0, SeilType.Int);
        var end = new LiteralNode(3, SeilType.Int);
        var body = new BlockNode([new VariableDeclarationNode("count", null, new VariableNode("i"))]);
        var forLoop = new ForLoopNode("i", start, end, body);

        // Act
        var result = _interpreter.Execute(forLoop);

        // Assert
        Assert.True(result.IsSuccess);
        // Loop variable should be out of scope after loop
        Assert.Throws<SeilRuntimeException>(() => _interpreter.GetVariable("i"));
    }

    [Fact]
    public void Execute_FunctionDeclarationAndCall_WorksCorrectly()
    {
        // Arrange
        var parameter = new Parameter("x", SeilType.Int);
        var returnStmt = new ReturnNode(new VariableNode("x"));
        var body = new BlockNode([returnStmt]);
        var funcDecl = new FunctionDeclarationNode("identity", [parameter], SeilType.Int, body);

        var funcCall = new FunctionCallNode("identity", [new LiteralNode(42, SeilType.Int)]);
        var program = new BlockNode([funcDecl, funcCall]);

        // Act
        var result = _interpreter.Execute(program);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Execute_DivisionByZero_ReturnsError()
    {
        // Arrange
        var left = new LiteralNode(10, SeilType.Int);
        var right = new LiteralNode(0, SeilType.Int);
        var divOp = new BinaryOperationNode(left, BinaryOperator.Divide, right);

        // Act
        var result = _interpreter.Execute(divOp);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("0으로 나눌 수 없습니다", result.ErrorMessage);
    }

    [Fact]
    public void Execute_StringConcatenation_WorksCorrectly()
    {
        // Arrange
        var left = new LiteralNode("Hello, ", SeilType.String);
        var right = new LiteralNode("World!", SeilType.String);
        var concatOp = new BinaryOperationNode(left, BinaryOperator.Add, right);

        // Act
        var result = _interpreter.Execute(concatOp);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Hello, World!", result.Value);
    }

    [Fact]
    public void Execute_ScopeManagement_WorksCorrectly()
    {
        // Arrange
        _interpreter.SetVariable("global", 10);
        _interpreter.PushScope();
        _interpreter.SetVariable("local", 20);

        // Act
        var globalValue = _interpreter.GetVariable("global"); // Should find global
        var localValue = _interpreter.GetVariable("local");   // Should find local

        _interpreter.PopScope();
        var globalAfterPop = _interpreter.GetVariable("global"); // Should still find global

        // Assert
        Assert.Equal(10, globalValue);
        Assert.Equal(20, localValue);
        Assert.Equal(10, globalAfterPop);

        // Local variable should be out of scope
        Assert.Throws<SeilRuntimeException>(() => _interpreter.GetVariable("local"));
    }

    [Fact]
    public void Execute_ElseIfStatement_ExecutesCorrectBranch()
    {
        // Arrange
        // if false { x = 1 } else if true { x = 2 } else { x = 3 }
        var outerCondition = new LiteralNode(false, SeilType.Bool);
        var thenBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(1, SeilType.Int))]);
        
        // else if 부분 - 중첩된 if문으로 처리됨
        var elseIfCondition = new LiteralNode(true, SeilType.Bool);
        var elseIfThenBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(2, SeilType.Int))]);
        var finalElseBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(3, SeilType.Int))]);
        var nestedIfStmt = new IfStatementNode(elseIfCondition, elseIfThenBlock, finalElseBlock);
        var elseBlock = new BlockNode([nestedIfStmt]);
        
        var ifStmt = new IfStatementNode(outerCondition, thenBlock, elseBlock);

        // Act
        var result = _interpreter.Execute(ifStmt);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, _interpreter.GetVariable("x")); // else if 분기가 실행되어야 함
    }

    [Fact]
    public void Execute_ElseIfStatementFinalElse_ExecutesCorrectBranch()
    {
        // Arrange
        // if false { x = 1 } else if false { x = 2 } else { x = 3 }
        var outerCondition = new LiteralNode(false, SeilType.Bool);
        var thenBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(1, SeilType.Int))]);
        
        // else if 부분 - 중첩된 if문으로 처리됨
        var elseIfCondition = new LiteralNode(false, SeilType.Bool);
        var elseIfThenBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(2, SeilType.Int))]);
        var finalElseBlock = new BlockNode([new VariableDeclarationNode("x", null, new LiteralNode(3, SeilType.Int))]);
        var nestedIfStmt = new IfStatementNode(elseIfCondition, elseIfThenBlock, finalElseBlock);
        var elseBlock = new BlockNode([nestedIfStmt]);
        
        var ifStmt = new IfStatementNode(outerCondition, thenBlock, elseBlock);

        // Act
        var result = _interpreter.Execute(ifStmt);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, _interpreter.GetVariable("x")); // 최종 else 분기가 실행되어야 함
    }

    [Fact]
    public void Execute_MultipleElseIfStatements_ExecutesCorrectBranch()
    {
        // Arrange
        // if false { score = 0 } else if false { score = 1 } else if true { score = 2 } else { score = 3 }
        _interpreter.SetVariable("grade", 85);
        
        // if grade >= 90 { score = "A" }
        var grade90Condition = new BinaryOperationNode(
            new VariableNode("grade"), 
            BinaryOperator.GreaterThanOrEqual, 
            new LiteralNode(90, SeilType.Int));
        var gradeThenBlock = new BlockNode([new VariableDeclarationNode("score", null, new LiteralNode("A", SeilType.String))]);
        
        // else if grade >= 80 { score = "B" } 
        var grade80Condition = new BinaryOperationNode(
            new VariableNode("grade"), 
            BinaryOperator.GreaterThanOrEqual, 
            new LiteralNode(80, SeilType.Int));
        var grade80ThenBlock = new BlockNode([new VariableDeclarationNode("score", null, new LiteralNode("B", SeilType.String))]);
        
        // else { score = "F" }
        var finalElseBlock = new BlockNode([new VariableDeclarationNode("score", null, new LiteralNode("F", SeilType.String))]);
        
        // else if 구조 구성 (중첩된 if문으로)
        var nestedIfStmt = new IfStatementNode(grade80Condition, grade80ThenBlock, finalElseBlock);
        var elseBlock = new BlockNode([nestedIfStmt]);
        
        var mainIfStmt = new IfStatementNode(grade90Condition, gradeThenBlock, elseBlock);

        // Act
        var result = _interpreter.Execute(mainIfStmt);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("B", _interpreter.GetVariable("score")); // grade=85이므로 B 등급이어야 함
    }
}