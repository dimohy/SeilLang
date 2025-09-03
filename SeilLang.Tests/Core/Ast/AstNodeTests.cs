using SeilLang.Core.Ast;
using SeilLang.Core.Interfaces;

namespace SeilLang.Tests.Core.Ast;

/// <summary>
/// AST 노드 단위 테스트
/// </summary>
public class AstNodeTests
{
    [Fact]
    public void LiteralNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange & Act
        var node = new LiteralNode(42, SeilType.Int) { Line = 1, Column = 5 };

        // Assert
        Assert.Equal(42, node.Value);
        Assert.Equal(SeilType.Int, node.Type);
        Assert.Equal(1, node.Line);
        Assert.Equal(5, node.Column);
    }

    [Fact]
    public void VariableNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange & Act
        var node = new VariableNode("myVariable") { Line = 2, Column = 10 };

        // Assert
        Assert.Equal("myVariable", node.Name);
        Assert.Equal(2, node.Line);
        Assert.Equal(10, node.Column);
    }

    [Fact]
    public void BinaryOperationNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var left = new LiteralNode(10, SeilType.Int);
        var right = new LiteralNode(5, SeilType.Int);

        // Act
        var node = new BinaryOperationNode(left, BinaryOperator.Add, right);

        // Assert
        Assert.Equal(left, node.Left);
        Assert.Equal(right, node.Right);
        Assert.Equal(BinaryOperator.Add, node.Operator);
    }

    [Fact]
    public void UnaryOperationNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var operand = new LiteralNode(42, SeilType.Int);

        // Act
        var node = new UnaryOperationNode(UnaryOperator.Minus, operand);

        // Assert
        Assert.Equal(UnaryOperator.Minus, node.Operator);
        Assert.Equal(operand, node.Operand);
    }

    [Fact]
    public void FunctionCallNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var args = new AstNode[]
        {
            new LiteralNode("Hello", SeilType.String),
            new LiteralNode(42, SeilType.Int)
        };

        // Act
        var node = new FunctionCallNode("myFunction", args);

        // Assert
        Assert.Equal("myFunction", node.FunctionName);
        Assert.Equal(2, node.Arguments.Length);
        Assert.Equal(args[0], node.Arguments[0]);
        Assert.Equal(args[1], node.Arguments[1]);
    }

    [Fact]
    public void FunctionDeclarationNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var parameters = new Parameter[]
        {
            new("a", SeilType.Int),
            new("b", SeilType.String)
        };
        var body = new BlockNode([]);

        // Act
        var node = new FunctionDeclarationNode("myFunc", parameters, SeilType.Void, body);

        // Assert
        Assert.Equal("myFunc", node.Name);
        Assert.Equal(2, node.Parameters.Length);
        Assert.Equal("a", node.Parameters[0].Name);
        Assert.Equal(SeilType.Int, node.Parameters[0].Type);
        Assert.Equal("b", node.Parameters[1].Name);
        Assert.Equal(SeilType.String, node.Parameters[1].Type);
        Assert.Equal(SeilType.Void, node.ReturnType);
        Assert.Equal(body, node.Body);
    }

    [Fact]
    public void IfStatementNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var condition = new LiteralNode(true, SeilType.Bool);
        var thenBlock = new BlockNode([]);
        var elseBlock = new BlockNode([]);

        // Act
        var node = new IfStatementNode(condition, thenBlock, elseBlock);

        // Assert
        Assert.Equal(condition, node.Condition);
        Assert.Equal(thenBlock, node.ThenBlock);
        Assert.Equal(elseBlock, node.ElseBlock);
    }

    [Fact]
    public void IfStatementNode_WithoutElse_SetsPropertiesCorrectly()
    {
        // Arrange
        var condition = new LiteralNode(true, SeilType.Bool);
        var thenBlock = new BlockNode([]);

        // Act
        var node = new IfStatementNode(condition, thenBlock);

        // Assert
        Assert.Equal(condition, node.Condition);
        Assert.Equal(thenBlock, node.ThenBlock);
        Assert.Null(node.ElseBlock);
    }

    [Fact]
    public void ForLoopNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var start = new LiteralNode(0, SeilType.Int);
        var end = new LiteralNode(10, SeilType.Int);
        var body = new BlockNode([]);

        // Act
        var node = new ForLoopNode("i", start, end, body);

        // Assert
        Assert.Equal("i", node.Variable);
        Assert.Equal(start, node.Start);
        Assert.Equal(end, node.End);
        Assert.Equal(body, node.Body);
    }

    [Fact]
    public void MatchExpressionNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var value = new VariableNode("x");
        var cases = new MatchCase[]
        {
            new(new ValuePattern(new LiteralNode(1, SeilType.Int)), new LiteralNode("one", SeilType.String)),
            new(new ValuePattern(new LiteralNode(2, SeilType.Int)), new LiteralNode("two", SeilType.String))
        };

        // Act
        var node = new MatchExpressionNode(value, cases);

        // Assert
        Assert.Equal(value, node.Value);
        Assert.Equal(2, node.Cases.Length);
        Assert.Equal(cases[0], node.Cases[0]);
        Assert.Equal(cases[1], node.Cases[1]);
    }

    [Fact]
    public void BlockNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var statements = new AstNode[]
        {
            new LiteralNode(42, SeilType.Int),
            new VariableNode("x")
        };

        // Act
        var node = new BlockNode(statements);

        // Assert
        Assert.Equal(2, node.Statements.Length);
        Assert.Equal(statements[0], node.Statements[0]);
        Assert.Equal(statements[1], node.Statements[1]);
    }

    [Fact]
    public void ReturnNode_WithValue_SetsPropertiesCorrectly()
    {
        // Arrange
        var value = new LiteralNode(42, SeilType.Int);

        // Act
        var node = new ReturnNode(value);

        // Assert
        Assert.Equal(value, node.Value);
    }

    [Fact]
    public void ReturnNode_WithoutValue_SetsPropertiesCorrectly()
    {
        // Act
        var node = new ReturnNode();

        // Assert
        Assert.Null(node.Value);
    }

    [Fact]
    public void VariableDeclarationNode_WithTypeAndValue_SetsPropertiesCorrectly()
    {
        // Arrange
        var initialValue = new LiteralNode(42, SeilType.Int);

        // Act
        var node = new VariableDeclarationNode("x", SeilType.Int, initialValue);

        // Assert
        Assert.Equal("x", node.Name);
        Assert.Equal(SeilType.Int, node.Type);
        Assert.Equal(initialValue, node.InitialValue);
    }

    [Fact]
    public void VariableDeclarationNode_WithoutType_SetsPropertiesCorrectly()
    {
        // Arrange
        var initialValue = new LiteralNode(42, SeilType.Int);

        // Act
        var node = new VariableDeclarationNode("x", null, initialValue);

        // Assert
        Assert.Equal("x", node.Name);
        Assert.Null(node.Type);
        Assert.Equal(initialValue, node.InitialValue);
    }

    [Fact]
    public void VariableDeclarationNode_WithoutValue_SetsPropertiesCorrectly()
    {
        // Act
        var node = new VariableDeclarationNode("x", SeilType.Int, null);

        // Assert
        Assert.Equal("x", node.Name);
        Assert.Equal(SeilType.Int, node.Type);
        Assert.Null(node.InitialValue);
    }

    [Fact]
    public void AssignmentNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var value = new LiteralNode(42, SeilType.Int);

        // Act
        var node = new AssignmentNode("x", value);

        // Assert
        Assert.Equal("x", node.VariableName);
        Assert.Equal(value, node.Value);
    }

    [Fact]
    public void Parameter_Constructor_SetsPropertiesCorrectly()
    {
        // Act
        var parameter = new Parameter("paramName", SeilType.String);

        // Assert
        Assert.Equal("paramName", parameter.Name);
        Assert.Equal(SeilType.String, parameter.Type);
    }

    [Fact]
    public void MatchCase_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var pattern = new ValuePattern(new LiteralNode(1, SeilType.Int));
        var body = new LiteralNode("one", SeilType.String);

        // Act
        var matchCase = new MatchCase(pattern, body);

        // Assert
        Assert.Equal(pattern, matchCase.Pattern);
        Assert.Equal(body, matchCase.Body);
    }

    [Theory]
    [InlineData(BinaryOperator.Add)]
    [InlineData(BinaryOperator.Subtract)]
    [InlineData(BinaryOperator.Multiply)]
    [InlineData(BinaryOperator.Divide)]
    [InlineData(BinaryOperator.Modulo)]
    [InlineData(BinaryOperator.Equal)]
    [InlineData(BinaryOperator.NotEqual)]
    [InlineData(BinaryOperator.LessThan)]
    [InlineData(BinaryOperator.LessThanOrEqual)]
    [InlineData(BinaryOperator.GreaterThan)]
    [InlineData(BinaryOperator.GreaterThanOrEqual)]
    [InlineData(BinaryOperator.And)]
    [InlineData(BinaryOperator.Or)]
    public void BinaryOperator_AllValuesAreValid(BinaryOperator op)
    {
        // Arrange
        var left = new LiteralNode(1, SeilType.Int);
        var right = new LiteralNode(2, SeilType.Int);

        // Act & Assert (should not throw)
        var node = new BinaryOperationNode(left, op, right);
        Assert.Equal(op, node.Operator);
    }

    [Theory]
    [InlineData(UnaryOperator.Minus)]
    [InlineData(UnaryOperator.Not)]
    public void UnaryOperator_AllValuesAreValid(UnaryOperator op)
    {
        // Arrange
        var operand = new LiteralNode(1, SeilType.Int);

        // Act & Assert (should not throw)
        var node = new UnaryOperationNode(op, operand);
        Assert.Equal(op, node.Operator);
    }

    [Theory]
    [InlineData(SeilType.Int)]
    [InlineData(SeilType.Float)]
    [InlineData(SeilType.String)]
    [InlineData(SeilType.Bool)]
    [InlineData(SeilType.Array)]
    [InlineData(SeilType.List)]
    [InlineData(SeilType.Map)]
    [InlineData(SeilType.Function)]
    [InlineData(SeilType.Void)]
    public void SeilType_AllValuesAreValid(SeilType type)
    {
        // Act & Assert (should not throw)
        var node = new LiteralNode(type == SeilType.String ? "test" : 42, type);
        Assert.Equal(type, node.Type);
    }

    [Fact]
    public void ArrayLiteralNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var elements = new AstNode[]
        {
            new LiteralNode(1, SeilType.Int),
            new LiteralNode(2, SeilType.Int),
            new LiteralNode(3, SeilType.Int)
        };

        // Act
        var node = new ArrayLiteralNode(elements);

        // Assert
        Assert.Equal(3, node.Elements.Length);
        // 다중 타입 지원으로 타입 체크 제거
        Assert.Equal(elements[0], node.Elements[0]);
        Assert.Equal(elements[1], node.Elements[1]);
        Assert.Equal(elements[2], node.Elements[2]);
    }

    [Fact]
    public void DictionaryLiteralNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var entries = new DictionaryEntry[]
        {
            new(new LiteralNode("key1", SeilType.String), new LiteralNode(100, SeilType.Int)),
            new(new LiteralNode("key2", SeilType.String), new LiteralNode(200, SeilType.Int))
        };

        // Act
        var node = new DictionaryLiteralNode(entries);

        // Assert
        Assert.Equal(2, node.Entries.Length);
        // 다중 타입 지원으로 타입 체크 제거
        Assert.Equal(entries[0], node.Entries[0]);
        Assert.Equal(entries[1], node.Entries[1]);
    }

    [Fact]
    public void DictionaryEntry_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var key = new LiteralNode("myKey", SeilType.String);
        var value = new LiteralNode(42, SeilType.Int);

        // Act
        var entry = new DictionaryEntry(key, value);

        // Assert
        Assert.Equal(key, entry.Key);
        Assert.Equal(value, entry.Value);
    }

    [Fact]
    public void IndexAccessNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var arrayObject = new VariableNode("myArray");
        var index = new LiteralNode(0, SeilType.Int);

        // Act
        var node = new IndexAccessNode(arrayObject, index);

        // Assert
        Assert.Equal(arrayObject, node.Object);
        Assert.Equal(index, node.Index);
    }

    [Fact]
    public void IndexAssignmentNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var arrayObject = new VariableNode("myArray");
        var index = new LiteralNode(0, SeilType.Int);
        var value = new LiteralNode(42, SeilType.Int);

        // Act
        var node = new IndexAssignmentNode(arrayObject, index, value);

        // Assert
        Assert.Equal(arrayObject, node.Object);
        Assert.Equal(index, node.Index);
        Assert.Equal(value, node.Value);
    }

    [Fact]
    public void SliceNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var arrayObject = new VariableNode("myArray");
        var start = new LiteralNode(1, SeilType.Int);
        var end = new LiteralNode(5, SeilType.Int);

        // Act
        var node = new SliceNode(arrayObject, start, end);

        // Assert
        Assert.Equal(arrayObject, node.Object);
        Assert.Equal(start, node.Start);
        Assert.Equal(end, node.End);
    }

    [Fact]
    public void SliceNode_WithNullStartAndEnd_SetsPropertiesCorrectly()
    {
        // Arrange
        var arrayObject = new VariableNode("myArray");

        // Act
        var node = new SliceNode(arrayObject, null, null);

        // Assert
        Assert.Equal(arrayObject, node.Object);
        Assert.Null(node.Start);
        Assert.Null(node.End);
    }

    [Fact]
    public void SliceNode_WithNullStart_SetsPropertiesCorrectly()
    {
        // Arrange
        var arrayObject = new VariableNode("myArray");
        var end = new LiteralNode(5, SeilType.Int);

        // Act
        var node = new SliceNode(arrayObject, null, end);

        // Assert
        Assert.Equal(arrayObject, node.Object);
        Assert.Null(node.Start);
        Assert.Equal(end, node.End);
    }

    [Fact]
    public void SliceNode_WithNullEnd_SetsPropertiesCorrectly()
    {
        // Arrange
        var arrayObject = new VariableNode("myArray");
        var start = new LiteralNode(1, SeilType.Int);

        // Act
        var node = new SliceNode(arrayObject, start, null);

        // Assert
        Assert.Equal(arrayObject, node.Object);
        Assert.Equal(start, node.Start);
        Assert.Null(node.End);
    }

    [Fact]
    public void MemberAccessNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var obj = new VariableNode("myObject");
        var memberName = "propertyName";

        // Act
        var node = new MemberAccessNode(obj, memberName);

        // Assert
        Assert.Equal(obj, node.Object);
        Assert.Equal(memberName, node.MemberName);
    }

    [Fact]
    public void MethodCallNode_Constructor_SetsPropertiesCorrectly()
    {
        // Arrange
        var obj = new VariableNode("myObject");
        var methodName = "methodName";
        var args = new AstNode[]
        {
            new LiteralNode("arg1", SeilType.String),
            new LiteralNode(42, SeilType.Int)
        };

        // Act
        var node = new MethodCallNode(obj, methodName, args);

        // Assert
        Assert.Equal(obj, node.Object);
        Assert.Equal(methodName, node.MethodName);
        Assert.Equal(2, node.Arguments.Length);
        Assert.Equal(args[0], node.Arguments[0]);
        Assert.Equal(args[1], node.Arguments[1]);
    }
}

/// <summary>
/// AST 방문자 패턴 테스트
/// </summary>
public class AstVisitorTests
{
    private class TestVisitor : IAstVisitor<string>
    {
        public string Visit(AstNode node) => node.Accept(this);

        public string VisitLiteral(LiteralNode node) => $"Literal({node.Value})";

        public string VisitVariable(VariableNode node) => $"Variable({node.Name})";

        public string VisitBinaryOperation(BinaryOperationNode node) =>
            $"Binary({Visit(node.Left)} {node.Operator} {Visit(node.Right)})";

        public string VisitUnaryOperation(UnaryOperationNode node) =>
            $"Unary({node.Operator} {Visit(node.Operand)})";

        public string VisitFunctionCall(FunctionCallNode node) =>
            $"Call({node.FunctionName}({string.Join(", ", node.Arguments.Select(Visit))}))";

        public string VisitMemberAccess(MemberAccessNode node) =>
            $"Member({Visit(node.Object)}.{node.MemberName})";

        public string VisitMethodCall(MethodCallNode node) =>
            $"Method({Visit(node.Object)}.{node.MethodName}({string.Join(", ", node.Arguments.Select(Visit))}))";

        public string VisitFunctionDeclaration(FunctionDeclarationNode node) =>
            $"Func({node.Name})";

        public string VisitIfStatement(IfStatementNode node) =>
            $"If({Visit(node.Condition)})";

        public string VisitForLoop(ForLoopNode node) =>
            $"For({node.Variable})";
            
        public string VisitForInLoop(ForInLoopNode node) =>
            $"ForIn({node.Variable} in {Visit(node.Iterable)})";
            
        public string VisitWhileLoop(WhileLoopNode node) =>
            $"While({Visit(node.Condition)})";

        public string VisitMatchExpression(MatchExpressionNode node) =>
            $"Match({Visit(node.Value)})";
            
        public string VisitRangePattern(RangePatternNode node) =>
            $"Range({Visit(node.Start)}..{Visit(node.End)})";

        public string VisitBlock(BlockNode node) =>
            $"Block({node.Statements.Length})";

        public string VisitReturn(ReturnNode node) =>
            node.Value != null ? $"Return({Visit(node.Value)})" : "Return()";

        public string VisitVariableDeclaration(VariableDeclarationNode node) =>
            $"VarDecl({node.Name})";

        public string VisitAssignment(AssignmentNode node) =>
            $"Assign({node.VariableName} = {Visit(node.Value)})";

        public string VisitConditionalExpression(ConditionalExpressionNode node) =>
            $"Conditional(if {Visit(node.Condition)} then {Visit(node.ThenExpression)} else {Visit(node.ElseExpression)})";

        // 배열 및 사전 방문자 메서드
        public string VisitArrayLiteral(ArrayLiteralNode node) =>
            $"Array([{string.Join(", ", node.Elements.Select(Visit))}])";

        public string VisitDictionaryLiteral(DictionaryLiteralNode node) =>
            "Dict({" + string.Join(", ", node.Entries.Select(entry => $"{Visit(entry.Key)}:{Visit(entry.Value)}")) + "})";

        public string VisitIndexAccess(IndexAccessNode node) =>
            $"Index({Visit(node.Object)}[{Visit(node.Index)}])";

        public string VisitIndexAssignment(IndexAssignmentNode node) =>
            $"IndexAssign({Visit(node.Object)}[{Visit(node.Index)}] = {Visit(node.Value)})";

        public string VisitSlice(SliceNode node)
        {
            var start = node.Start != null ? Visit(node.Start) : "";
            var end = node.End != null ? Visit(node.End) : "";
            
            // 시작과 끝이 모두 null일 때는 [::]로 표현
            if (node.Start == null && node.End == null)
                return $"Slice({Visit(node.Object)}[::])";
            
            return $"Slice({Visit(node.Object)}[{start}:{end}])";
        }

        // 보간 문자열 방문자 메서드
        public string VisitInterpolatedString(InterpolatedStringNode node) =>
            $"InterpolatedString({node.Parts.Length} parts)";

        // Trait 시스템 방문자 메서드
        public string VisitTraitDeclaration(TraitDeclarationNode node) =>
            $"TraitDecl({node.Name})";

        public string VisitTraitImplementation(TraitImplementationNode node) =>
            $"TraitImpl({node.TraitName} for {node.TargetType})";

        public string VisitStructDeclaration(StructDeclarationNode node) =>
            $"StructDecl({node.Name})";

        public string VisitSelfType(SelfTypeNode node) =>
            "Self";

        public string VisitTraitMethodCall(TraitMethodCallNode node) =>
            $"TraitCall({node.TraitName}.{node.MethodName})";
    }

    [Fact]
    public void Accept_LiteralNode_CallsVisitLiteral()
    {
        // Arrange
        var visitor = new TestVisitor();
        var node = new LiteralNode(42, SeilType.Int);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Literal(42)", result);
    }

    [Fact]
    public void Accept_VariableNode_CallsVisitVariable()
    {
        // Arrange
        var visitor = new TestVisitor();
        var node = new VariableNode("myVar");

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Variable(myVar)", result);
    }

    [Fact]
    public void Accept_BinaryOperationNode_CallsVisitBinaryOperation()
    {
        // Arrange
        var visitor = new TestVisitor();
        var left = new LiteralNode(10, SeilType.Int);
        var right = new LiteralNode(5, SeilType.Int);
        var node = new BinaryOperationNode(left, BinaryOperator.Add, right);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Binary(Literal(10) Add Literal(5))", result);
    }

    [Fact]
    public void Accept_ComplexExpression_VisitsAllNodes()
    {
        // Arrange
        var visitor = new TestVisitor();
        var inner = new BinaryOperationNode(
            new LiteralNode(2, SeilType.Int),
            BinaryOperator.Multiply,
            new LiteralNode(3, SeilType.Int)
        );
        var outer = new BinaryOperationNode(
            new LiteralNode(1, SeilType.Int),
            BinaryOperator.Add,
            inner
        );

        // Act
        var result = outer.Accept(visitor);

        // Assert
        Assert.Equal("Binary(Literal(1) Add Binary(Literal(2) Multiply Literal(3)))", result);
    }

    [Fact]
    public void Accept_AssignmentNode_CallsVisitAssignment()
    {
        // Arrange
        var visitor = new TestVisitor();
        var value = new LiteralNode(42, SeilType.Int);
        var node = new AssignmentNode("x", value);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Assign(x = Literal(42))", result);
    }

    [Fact]
    public void Accept_TraitDeclarationNode_CallsVisitTraitDeclaration()
    {
        // Arrange
        var visitor = new TestVisitor();
        var members = new TraitMember[] { new("display", [], SeilType.String) };
        var node = new TraitDeclarationNode("Display", [], members, []);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("TraitDecl(Display)", result);
    }

    [Fact]
    public void Accept_SelfTypeNode_CallsVisitSelfType()
    {
        // Arrange
        var visitor = new TestVisitor();
        var node = new SelfTypeNode();

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Self", result);
    }

    [Fact]
    public void Accept_ArrayLiteralNode_CallsVisitArrayLiteral()
    {
        // Arrange
        var visitor = new TestVisitor();
        var elements = new AstNode[]
        {
            new LiteralNode(1, SeilType.Int),
            new LiteralNode(2, SeilType.Int),
            new LiteralNode(3, SeilType.Int)
        };
        var node = new ArrayLiteralNode(elements);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Array([Literal(1), Literal(2), Literal(3)])", result);
    }

    [Fact]
    public void Accept_DictionaryLiteralNode_CallsVisitDictionaryLiteral()
    {
        // Arrange
        var visitor = new TestVisitor();
        var entries = new DictionaryEntry[]
        {
            new(new LiteralNode("key1", SeilType.String), new LiteralNode(100, SeilType.Int)),
            new(new LiteralNode("key2", SeilType.String), new LiteralNode(200, SeilType.Int))
        };
        var node = new DictionaryLiteralNode(entries);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Dict({Literal(key1):Literal(100), Literal(key2):Literal(200)})", result);
    }

    [Fact]
    public void Accept_IndexAccessNode_CallsVisitIndexAccess()
    {
        // Arrange
        var visitor = new TestVisitor();
        var arrayObject = new VariableNode("myArray");
        var index = new LiteralNode(0, SeilType.Int);
        var node = new IndexAccessNode(arrayObject, index);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Index(Variable(myArray)[Literal(0)])", result);
    }

    [Fact]
    public void Accept_IndexAssignmentNode_CallsVisitIndexAssignment()
    {
        // Arrange
        var visitor = new TestVisitor();
        var arrayObject = new VariableNode("myArray");
        var index = new LiteralNode(0, SeilType.Int);
        var value = new LiteralNode(42, SeilType.Int);
        var node = new IndexAssignmentNode(arrayObject, index, value);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("IndexAssign(Variable(myArray)[Literal(0)] = Literal(42))", result);
    }

    [Fact]
    public void Accept_SliceNode_CallsVisitSlice()
    {
        // Arrange
        var visitor = new TestVisitor();
        var arrayObject = new VariableNode("myArray");
        var start = new LiteralNode(1, SeilType.Int);
        var end = new LiteralNode(5, SeilType.Int);
        var node = new SliceNode(arrayObject, start, end);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Slice(Variable(myArray)[Literal(1):Literal(5)])", result);
    }

    [Fact]
    public void Accept_SliceNode_WithNullValues_CallsVisitSlice()
    {
        // Arrange
        var visitor = new TestVisitor();
        var arrayObject = new VariableNode("myArray");
        var node = new SliceNode(arrayObject, null, null);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Slice(Variable(myArray)[::])", result);
    }

    [Fact]
    public void Accept_MemberAccessNode_CallsVisitMemberAccess()
    {
        // Arrange
        var visitor = new TestVisitor();
        var obj = new VariableNode("myObject");
        var node = new MemberAccessNode(obj, "propertyName");

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Member(Variable(myObject).propertyName)", result);
    }

    [Fact]
    public void Accept_MethodCallNode_CallsVisitMethodCall()
    {
        // Arrange
        var visitor = new TestVisitor();
        var obj = new VariableNode("myObject");
        var args = new AstNode[]
        {
            new LiteralNode("arg1", SeilType.String),
            new LiteralNode(42, SeilType.Int)
        };
        var node = new MethodCallNode(obj, "methodName", args);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("Method(Variable(myObject).methodName(Literal(arg1), Literal(42)))", result);
    }

    [Fact]
    public void Accept_StructDeclarationNode_CallsVisitStructDeclaration()
    {
        // Arrange
        var visitor = new TestVisitor();
        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var node = new StructDeclarationNode("Person", fields, [], []);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("StructDecl(Person)", result);
    }

    [Fact]
    public void Accept_TraitImplementationNode_CallsVisitTraitImplementation()
    {
        // Arrange
        var visitor = new TestVisitor();
        var members = new TraitMember[] { new("display", [], SeilType.String) };
        var node = new TraitImplementationNode("Display", "Person", members, []);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("TraitImpl(Display for Person)", result);
    }

    [Fact]
    public void Accept_TraitMethodCallNode_CallsVisitTraitMethodCall()
    {
        // Arrange
        var visitor = new TestVisitor();
        var target = new VariableNode("person");
        var args = new AstNode[] { new LiteralNode("format", SeilType.String) };
        var node = new TraitMethodCallNode(target, "Display", "display", args);

        // Act
        var result = node.Accept(visitor);

        // Assert
        Assert.Equal("TraitCall(Display.display)", result);
    }
}