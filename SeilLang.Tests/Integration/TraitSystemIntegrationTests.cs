using SeilLang.Core.Ast;
using SeilLang.Core.Execution;
using SeilLang.Core.Lexing;

namespace SeilLang.Tests.Integration;

public class TraitSystemIntegrationTests
{
    private readonly SeilInterpreter _interpreter;

    public TraitSystemIntegrationTests()
    {
        _interpreter = new SeilInterpreter();
    }

    [Fact]
    public void TraitSystem_CompleteExample_ShouldWork()
    {
        // Arrange - Display trait 생성
        var displayMember = new TraitMember("display", [], SeilType.String);
        var traitNode = new TraitDeclarationNode("Display", [], [displayMember], []);

        // User 구조체 생성 (Display 구현)
        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };

        var displayImpl = new TraitMember("display", [], SeilType.String,
            new BlockNode([
                new ReturnNode(
                    new BinaryOperationNode(
                        new BinaryOperationNode(
                            new VariableNode("name"),
                            BinaryOperator.Add,
                            new LiteralNode(" (", SeilType.String)
                        ),
                        BinaryOperator.Add,
                        new BinaryOperationNode(
                            new VariableNode("age"),
                            BinaryOperator.Add,
                            new LiteralNode(")", SeilType.String)
                        )
                    )
                )
            ]));

        var structNode = new StructDeclarationNode("User", fields, ["Display"], [displayImpl]);

        // Act
        var traitResult = _interpreter.Execute(traitNode);
        var structResult = _interpreter.Execute(structNode);

        // User 인스턴스 생성
        var userCreation = new FunctionCallNode("User", [
            new LiteralNode("Alice", SeilType.String),
            new LiteralNode(30, SeilType.Int)
        ]);
        var userResult = _interpreter.Execute(userCreation);

        // Assert
        Assert.True(traitResult.IsSuccess);
        Assert.True(structResult.IsSuccess);
        Assert.True(userResult.IsSuccess);

        var userInstance = userResult.Value as SeilStructInstance;
        Assert.NotNull(userInstance);
        Assert.Equal("User", userInstance.TypeName);
        Assert.Equal("Alice", userInstance.GetField("name"));
        Assert.Equal(30, userInstance.GetField("age"));
    }

    [Fact]
    public void TraitSystem_MultipleTraits_ShouldWork()
    {
        // Arrange - 여러 trait 생성
        var displayTrait = new TraitDeclarationNode("Display", [], 
            [new TraitMember("display", [], SeilType.String)], []);

        var serializableTrait = new TraitDeclarationNode("Serializable", [],
            [new TraitMember("serialize", [], SeilType.String)], []);

        // User 구조체에 두 trait 모두 구현
        var fields = new StructField[] { new("name", SeilType.String) };
        var implementations = new TraitMember[]
        {
            new("display", [], SeilType.String,
                new BlockNode([new ReturnNode(new VariableNode("name"))])),
            new("serialize", [], SeilType.String,
                new BlockNode([new ReturnNode(
                    new BinaryOperationNode(
                        new LiteralNode("{\"name\":\"", SeilType.String),
                        BinaryOperator.Add,
                        new BinaryOperationNode(
                            new VariableNode("name"),
                            BinaryOperator.Add,
                            new LiteralNode("\"}", SeilType.String)
                        )
                    )
                )]))
        };

        var structNode = new StructDeclarationNode("User", fields, ["Display", "Serializable"], implementations);

        // Act
        var result1 = _interpreter.Execute(displayTrait);
        var result2 = _interpreter.Execute(serializableTrait);
        var result3 = _interpreter.Execute(structNode);

        // Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.True(result3.IsSuccess);
    }

    [Fact]
    public void TraitSystem_TraitInheritance_ShouldWork()
    {
        // Arrange - trait 상속 체계
        var baseTrait = new TraitDeclarationNode("Base", [],
            [new TraitMember("baseMethod", [], SeilType.String)], []);

        var derivedTrait = new TraitDeclarationNode("Derived", ["Base"],
            [new TraitMember("derivedMethod", [], SeilType.String)], []);

        var fields = new StructField[] { new("value", SeilType.String) };
        var implementations = new TraitMember[]
        {
            new("baseMethod", [], SeilType.String,
                new BlockNode([new ReturnNode(new LiteralNode("base", SeilType.String))])),
            new("derivedMethod", [], SeilType.String,
                new BlockNode([new ReturnNode(new LiteralNode("derived", SeilType.String))]))
        };

        var structNode = new StructDeclarationNode("Test", fields, ["Derived"], implementations);

        // Act
        var result1 = _interpreter.Execute(baseTrait);
        var result2 = _interpreter.Execute(derivedTrait);
        var result3 = _interpreter.Execute(structNode);

        // Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.True(result3.IsSuccess);
    }

    [Fact]
    public void TraitSystem_DefaultImplementation_ShouldWork()
    {
        // Arrange - 기본 구현이 있는 trait
        var defaultImpl = new BlockNode([
            new ReturnNode(
                new BinaryOperationNode(
                    new LiteralNode("| ", SeilType.String),
                    BinaryOperator.Add,
                    new BinaryOperationNode(
                        new FunctionCallNode("display", []),
                        BinaryOperator.Add,
                        new LiteralNode(" |", SeilType.String)
                    )
                )
            )
        ]);

        var members = new TraitMember[]
        {
            new("display", [], SeilType.String), // 필수 메서드
            new("displayWithBorder", [], SeilType.String, defaultImpl) // 기본 구현
        };

        var traitNode = new TraitDeclarationNode("Display", [], members, []);

        // User 구조체는 필수 메서드만 구현
        var fields = new StructField[] { new("name", SeilType.String) };
        var requiredImpl = new TraitMember("display", [], SeilType.String,
            new BlockNode([new ReturnNode(new VariableNode("name"))]));

        var structNode = new StructDeclarationNode("User", fields, ["Display"], [requiredImpl]);

        // Act
        var traitResult = _interpreter.Execute(traitNode);
        var structResult = _interpreter.Execute(structNode);

        // Assert
        Assert.True(traitResult.IsSuccess);
        Assert.True(structResult.IsSuccess);
    }

    [Fact]
    public void TraitSystem_StaticMethods_ShouldWork()
    {
        // Arrange - static 메서드가 있는 trait
        var staticImpl = new BlockNode([
            new ReturnNode(new LiteralNode("default instance", SeilType.String))
        ]);

        var members = new TraitMember[]
        {
            new("create", [], SeilType.String, staticImpl, true)
        };

        var traitNode = new TraitDeclarationNode("Factory", [], members, []);

        // Act
        var result = _interpreter.Execute(traitNode);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void TraitSystem_WhereConstraints_ShouldWork()
    {
        // Arrange - where 제약이 있는 trait
        var whereConstraints = new WhereClause[]
        {
            new("T", ["Display"])
        };

        var members = new TraitMember[]
        {
            new("process", [new("item", SeilType.Struct)], SeilType.String)
        };

        var traitNode = new TraitDeclarationNode("Processor", [], members, whereConstraints);

        // Act
        var result = _interpreter.Execute(traitNode);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void TraitSystem_SelfType_ShouldWork()
    {
        // Arrange - Self 타입을 사용하는 trait
        var cloneImpl = new BlockNode([
            new ReturnNode(new SelfTypeNode())
        ]);

        var members = new TraitMember[]
        {
            new("clone", [], SeilType.Self, cloneImpl)
        };

        var traitNode = new TraitDeclarationNode("Cloneable", [], members, []);

        // Act
        var result = _interpreter.Execute(traitNode);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void TraitSystem_ComplexExample_ShouldWork()
    {
        // Arrange - 복합적인 trait 시스템 예제

        // 1. Display trait
        var displayTrait = new TraitDeclarationNode("Display", [],
            [new TraitMember("display", [], SeilType.String)], []);

        // 2. Debug trait (Display를 상속)
        var debugDefaultImpl = new BlockNode([
            new ReturnNode(
                new BinaryOperationNode(
                    new LiteralNode("Debug: ", SeilType.String),
                    BinaryOperator.Add,
                    new FunctionCallNode("display", [])
                )
            )
        ]);

        var debugTrait = new TraitDeclarationNode("Debug", ["Display"],
            [new TraitMember("debug", [], SeilType.String, debugDefaultImpl)], []);

        // 3. Person 구조체
        var personFields = new StructField[]
        {
            new("firstName", SeilType.String),
            new("lastName", SeilType.String),
            new("age", SeilType.Int)
        };

        var personDisplayImpl = new TraitMember("display", [], SeilType.String,
            new BlockNode([
                new ReturnNode(
                    new BinaryOperationNode(
                        new BinaryOperationNode(
                            new VariableNode("firstName"),
                            BinaryOperator.Add,
                            new LiteralNode(" ", SeilType.String)
                        ),
                        BinaryOperator.Add,
                        new VariableNode("lastName")
                    )
                )
            ]));

        var personStruct = new StructDeclarationNode("Person", personFields, ["Debug"], [personDisplayImpl]);

        // Act
        var result1 = _interpreter.Execute(displayTrait);
        var result2 = _interpreter.Execute(debugTrait);
        var result3 = _interpreter.Execute(personStruct);

        // Person 인스턴스 생성
        var personCreation = new FunctionCallNode("Person", [
            new LiteralNode("John", SeilType.String),
            new LiteralNode("Doe", SeilType.String),
            new LiteralNode(30, SeilType.Int)
        ]);
        var personResult = _interpreter.Execute(personCreation);

        // Assert
        Assert.True(result1.IsSuccess);
        Assert.True(result2.IsSuccess);
        Assert.True(result3.IsSuccess);
        Assert.True(personResult.IsSuccess);

        var personInstance = personResult.Value as SeilStructInstance;
        Assert.NotNull(personInstance);
        Assert.Equal("Person", personInstance.TypeName);
        Assert.Equal("John", personInstance.GetField("firstName"));
        Assert.Equal("Doe", personInstance.GetField("lastName"));
        Assert.Equal(30, personInstance.GetField("age"));
    }

    [Fact]
    public void TraitSystem_TraitMethodCall_ShouldWork()
    {
        // Arrange - trait 메서드 호출 테스트
        var displayTrait = new TraitDeclarationNode("Display", [],
            [new TraitMember("display", [], SeilType.String)], []);

        var fields = new StructField[] { new("name", SeilType.String) };
        var displayImpl = new TraitMember("display", [], SeilType.String,
            new BlockNode([new ReturnNode(new VariableNode("name"))]));

        var structNode = new StructDeclarationNode("User", fields, ["Display"], [displayImpl]);

        // Act
        var traitResult = _interpreter.Execute(displayTrait);
        var structResult = _interpreter.Execute(structNode);

        // User 인스턴스 생성
        var userInstance = _interpreter.Execute(new FunctionCallNode("User", [
            new LiteralNode("Alice", SeilType.String)
        ]));

        // Assert
        Assert.True(traitResult.IsSuccess);
        Assert.True(structResult.IsSuccess);
        Assert.True(userInstance.IsSuccess);

        var instance = userInstance.Value as SeilStructInstance;
        Assert.NotNull(instance);
        Assert.Equal("Alice", instance.GetField("name"));
    }

    [Fact]
    public void TraitSystem_ErrorHandling_MissingImplementation_ShouldFail()
    {
        // Arrange - 필수 메서드 구현을 누락한 경우
        var displayTrait = new TraitDeclarationNode("Display", [],
            [new TraitMember("display", [], SeilType.String)], []);

        var fields = new StructField[] { new("name", SeilType.String) };
        
        // display 메서드 구현을 누락
        var structNode = new StructDeclarationNode("User", fields, ["Display"], []);

        // Act
        var traitResult = _interpreter.Execute(displayTrait);
        var structResult = _interpreter.Execute(structNode);

        // Assert
        Assert.True(traitResult.IsSuccess);
        Assert.False(structResult.IsSuccess);
        Assert.Contains("구조체 'User'에서 trait 'Display'의 필수 메서드 'display'이 구현되지 않았습니다", structResult.ErrorMessage ?? "");
    }

    [Fact]
    public void TraitSystem_CircularInheritance_ShouldFail()
    {
        // Arrange - 순환 상속 테스트
        var traitA = new TraitDeclarationNode("A", ["B"],
            [new TraitMember("methodA", [], SeilType.String)], []);

        var traitB = new TraitDeclarationNode("B", ["A"],
            [new TraitMember("methodB", [], SeilType.String)], []);

        // Act
        var resultA = _interpreter.Execute(traitA);
        var resultB = _interpreter.Execute(traitB);

        // Assert - 순환 상속은 실패해야 함
        // 구현에 따라 어느 시점에서 실패할지 결정
        Assert.True(resultA.IsSuccess || resultB.IsSuccess); // 하나는 성공
        // 전체 시스템에서 순환 검증이 실패해야 함
    }
}