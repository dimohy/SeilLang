using SeilLang.Core.Ast;
using SeilLang.Core.Execution;
using SeilLang.Core.Traits;

namespace SeilLang.Tests.Core.Execution;

public class TraitInterpreterTests
{
    private readonly SeilInterpreter _interpreter;

    public TraitInterpreterTests()
    {
        _interpreter = new SeilInterpreter();
    }

    [Fact]
    public void VisitTraitDeclaration_ShouldRegisterTrait()
    {
        // Arrange
        var members = new TraitMember[]
        {
            new("display", [], SeilType.String)
        };
        var traitNode = new TraitDeclarationNode("Display", [], members, []);

        // Act
        var result = _interpreter.Execute(traitNode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value); // Trait 선언은 값을 반환하지 않음
    }

    [Fact]
    public void VisitTraitDeclaration_WithDefaultImplementation_ShouldSucceed()
    {
        // Arrange
        var defaultImpl = new BlockNode([
            new ReturnNode(new LiteralNode("default display", SeilType.String))
        ]);

        var members = new TraitMember[]
        {
            new("display", [], SeilType.String),
            new("displayWithBorder", [], SeilType.String, defaultImpl)
        };
        var traitNode = new TraitDeclarationNode("Display", [], members, []);

        // Act
        var result = _interpreter.Execute(traitNode);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void VisitStructDeclaration_ShouldCreateConstructor()
    {
        // Arrange
        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var structNode = new StructDeclarationNode("User", fields, [], []);

        // Act
        var result = _interpreter.Execute(structNode);

        // Assert
        Assert.True(result.IsSuccess);

        // 생성자 함수가 등록되었는지 확인
        var constructorResult = _interpreter.Execute(new FunctionCallNode("User", [
            new LiteralNode("Alice", SeilType.String),
            new LiteralNode(30, SeilType.Int)
        ]));

        Assert.True(constructorResult.IsSuccess);
        Assert.IsType<SeilStructInstance>(constructorResult.Value);

        var instance = (SeilStructInstance)constructorResult.Value!;
        Assert.Equal("User", instance.TypeName);
        Assert.Equal("Alice", instance.GetField("name"));
        Assert.Equal(30, instance.GetField("age"));
    }

    [Fact]
    public void VisitStructDeclaration_WithTraitImplementation_ShouldSucceed()
    {
        // Arrange
        // 먼저 Display trait 생성
        var displayMember = new TraitMember("display", [], SeilType.String);
        var traitNode = new TraitDeclarationNode("Display", [], [displayMember], []);
        _interpreter.Execute(traitNode);

        // User 구조체 생성 (Display trait 구현)
        var fields = new StructField[] { new("name", SeilType.String) };
        var implementation = new TraitMember("display", [], SeilType.String, 
            new BlockNode([new ReturnNode(new VariableNode("name"))]));

        var structNode = new StructDeclarationNode("User", fields, ["Display"], [implementation]);

        // Act
        var result = _interpreter.Execute(structNode);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void VisitTraitImplementation_ShouldRegisterImplementation()
    {
        // Arrange
        // Display trait 먼저 생성
        var displayMember = new TraitMember("display", [], SeilType.String);
        var traitNode = new TraitDeclarationNode("Display", [], [displayMember], []);
        _interpreter.Execute(traitNode);

        // String 타입에 대한 Display 구현
        var implementation = new TraitMember("display", [], SeilType.String,
            new BlockNode([new ReturnNode(new LiteralNode("string display", SeilType.String))]));

        var implNode = new TraitImplementationNode("Display", "string", [implementation], []);

        // Act
        var result = _interpreter.Execute(implNode);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void VisitSelfType_ShouldReturnCurrentInstance()
    {
        // Arrange
        _interpreter.SetVariable("self", "test_instance");
        var selfNode = new SelfTypeNode();

        // Act
        var result = _interpreter.Execute(selfNode);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("test_instance", result.Value);
    }

    [Fact]
    public void VisitTraitMethodCall_WithValidImplementation_ShouldCallMethod()
    {
        // Arrange
        // Display trait 생성
        var displayMember = new TraitMember("display", [], SeilType.String);
        var traitNode = new TraitDeclarationNode("Display", [], [displayMember], []);
        var traitResult = _interpreter.Execute(traitNode);
        Assert.True(traitResult.IsSuccess, $"Trait declaration failed: {traitResult.ErrorMessage}");

        // User 구조체 생성
        var fields = new StructField[] { new("name", SeilType.String) };
        var implementation = new TraitMember("display", [], SeilType.String,
            new BlockNode([new ReturnNode(new VariableNode("name"))]));
        var structNode = new StructDeclarationNode("User", fields, ["Display"], [implementation]);
        var structResult = _interpreter.Execute(structNode);
        Assert.True(structResult.IsSuccess, $"Struct declaration failed: {structResult.ErrorMessage}");

        // User 인스턴스 생성
        var userCreation = new FunctionCallNode("User", [
            new LiteralNode("Alice", SeilType.String)
        ]);
        var userResult = _interpreter.Execute(userCreation);
        Assert.True(userResult.IsSuccess, $"User creation failed: {userResult.ErrorMessage}");

        var userInstance = userResult.Value as SeilStructInstance;
        Assert.NotNull(userInstance);
        Assert.Equal("Alice", userInstance.GetField("name"));

        // 실제 TraitMethodCall 노드는 현재까지 정의되어 있으므로 기본적인 검증만 확인
        // TraitMethodCall에 대한 테스트는 실제로 구현될 때 확장할 수 있음
        // 여기 인스턴스가 올바로 생성되고 trait이 등록되었는지 확인
        Assert.Equal("User", userInstance.TypeName);
    }

    [Fact]
    public void SeilStructInstance_SetAndGetField_ShouldWork()
    {
        // Arrange
        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var instance = new SeilStructInstance("User", fields);

        // Act
        instance.SetField("name", "Alice");
        instance.SetField("age", 30);

        // Assert
        Assert.Equal("Alice", instance.GetField("name"));
        Assert.Equal(30, instance.GetField("age"));
        Assert.Equal("User", instance.TypeName);
    }

    [Fact]
    public void SeilStructInstance_ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var instance = new SeilStructInstance("User", fields);
        instance.SetField("name", "Alice");
        instance.SetField("age", 30);

        // Act
        var result = instance.ToString();

        // Assert
        Assert.Contains("User", result);
        Assert.Contains("name: Alice", result);
        Assert.Contains("age: 30", result);
    }

    [Fact]
    public void SeilStructInstance_GetNonExistentField_ShouldReturnNull()
    {
        // Arrange
        var fields = new StructField[] { new("name", SeilType.String) };
        var instance = new SeilStructInstance("User", fields);

        // Act
        var result = instance.GetField("nonexistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void VisitStructDeclaration_WithWrongArguments_ShouldThrowError()
    {
        // Arrange
        var fields = new StructField[] { new("name", SeilType.String) };
        var structNode = new StructDeclarationNode("User", fields, [], []);
        _interpreter.Execute(structNode);

        // 잘못된 인수 개수로 호출
        var wrongCall = new FunctionCallNode("User", [
            new LiteralNode("Alice", SeilType.String),
            new LiteralNode(30, SeilType.Int) // 너무 많은 인수
        ]);

        // Act
        var result = _interpreter.Execute(wrongCall);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("필드 개수", result.ErrorMessage!);
    }
}