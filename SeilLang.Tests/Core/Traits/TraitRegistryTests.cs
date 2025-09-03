using SeilLang.Core.Ast;
using SeilLang.Core.Traits;

namespace SeilLang.Tests.Core.Traits;

public class TraitRegistryTests
{
    private readonly TraitRegistry _registry;

    public TraitRegistryTests()
    {
        _registry = new TraitRegistry();
    }

    [Fact]
    public void RegisterTrait_ShouldAddTraitToRegistry()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>
        {
            ["display"] = new TraitMethod("display", [], SeilType.String)
        };
        var trait = new TraitDefinition("Display", [], methods, []);

        // Act
        _registry.RegisterTrait(trait);

        // Assert
        Assert.True(_registry.HasTrait("Display"));
        var retrievedTrait = _registry.GetTrait("Display");
        Assert.NotNull(retrievedTrait);
        Assert.Equal("Display", retrievedTrait.Name);
    }

    [Fact]
    public void RegisterTrait_WithSuperTrait_ShouldSucceed()
    {
        // Arrange
        var baseMethods = new Dictionary<string, TraitMethod>
        {
            ["base_method"] = new TraitMethod("base_method", [], SeilType.Void)
        };
        var baseTrait = new TraitDefinition("Base", [], baseMethods, []);

        var derivedMethods = new Dictionary<string, TraitMethod>
        {
            ["derived_method"] = new TraitMethod("derived_method", [], SeilType.Void)
        };
        var derivedTrait = new TraitDefinition("Derived", ["Base"], derivedMethods, []);

        // Act
        _registry.RegisterTrait(baseTrait);
        _registry.RegisterTrait(derivedTrait);

        // Assert
        Assert.True(_registry.HasTrait("Base"));
        Assert.True(_registry.HasTrait("Derived"));

        var retrieved = _registry.GetTrait("Derived");
        Assert.NotNull(retrieved);
        Assert.Contains("Base", retrieved.SuperTraits);
    }

    [Fact]
    public void RegisterTrait_WithNonExistentSuperTrait_ShouldSucceedButValidationFails()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>
        {
            ["method"] = new TraitMethod("method", [], SeilType.Void)
        };
        var trait = new TraitDefinition("Test", ["NonExistent"], methods, []);

        // Act - 등록은 성공해야 함 (검증은 나중에)
        _registry.RegisterTrait(trait);

        // Assert - 검증시 ValidateTraitHierarchy에서 실패해야 함
        Assert.False(_registry.ValidateTraitHierarchy());
    }

    [Fact]
    public void RegisterTrait_Duplicate_ShouldThrow()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>();
        var trait1 = new TraitDefinition("Duplicate", [], methods, []);
        var trait2 = new TraitDefinition("Duplicate", [], methods, []);

        // Act & Assert
        _registry.RegisterTrait(trait1);
        Assert.Throws<InvalidOperationException>(() => _registry.RegisterTrait(trait2));
    }

    [Fact]
    public void RegisterImplementation_ShouldSucceed()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>
        {
            ["display"] = new TraitMethod("display", [], SeilType.String)
        };
        var trait = new TraitDefinition("Display", [], methods, []);
        _registry.RegisterTrait(trait);

        var impl = new TraitImplementation(
            "Display", 
            "User", 
            new Dictionary<string, BlockNode> 
            {
                ["display"] = new BlockNode([])
            }, 
            []);

        // Act
        _registry.RegisterImplementation(impl);

        // Assert
        Assert.True(_registry.ImplementsTrait("User", "Display"));
    }

    [Fact]
    public void RegisterImplementation_MissingRequiredMethod_ShouldThrow()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>
        {
            ["required_method"] = new TraitMethod("required_method", [], SeilType.String),
            ["optional_method"] = new TraitMethod("optional_method", [], SeilType.String, new BlockNode([]))
        };
        var trait = new TraitDefinition("TestTrait", [], methods, []);
        _registry.RegisterTrait(trait);

        var impl = new TraitImplementation(
            "TestTrait", 
            "TestType", 
            new Dictionary<string, BlockNode>(), // Missing required_method
            []);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _registry.RegisterImplementation(impl));
    }

    [Fact]
    public void RegisterStruct_ShouldSucceed()
    {
        // Arrange
        var trait = new TraitDefinition("Display", [], new Dictionary<string, TraitMethod>(), []);
        _registry.RegisterTrait(trait);

        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var structDef = new StructDefinition("User", fields, ["Display"], new Dictionary<string, BlockNode>());

        // Act
        _registry.RegisterStruct(structDef);

        // Assert
        var retrieved = _registry.GetStruct("User");
        Assert.NotNull(retrieved);
        Assert.Equal("User", retrieved.Name);
        Assert.Equal(2, retrieved.Fields.Length);
    }

    [Fact]
    public void ValidateTraitHierarchy_NoCycle_ShouldReturnTrue()
    {
        // Arrange
        var trait1 = new TraitDefinition("A", [], new Dictionary<string, TraitMethod>(), []);
        var trait2 = new TraitDefinition("B", ["A"], new Dictionary<string, TraitMethod>(), []);
        var trait3 = new TraitDefinition("C", ["B"], new Dictionary<string, TraitMethod>(), []);

        _registry.RegisterTrait(trait1);
        _registry.RegisterTrait(trait2);
        _registry.RegisterTrait(trait3);

        // Act & Assert
        Assert.True(_registry.ValidateTraitHierarchy());
    }

    [Fact]
    public void ValidateTraitHierarchy_WithCycle_ShouldReturnFalse()
    {
        // Arrange
        var trait1 = new TraitDefinition("A", ["B"], new Dictionary<string, TraitMethod>(), []);
        var trait2 = new TraitDefinition("B", ["A"], new Dictionary<string, TraitMethod>(), []);

        _registry.RegisterTrait(trait1);
        _registry.RegisterTrait(trait2);

        // Act & Assert
        Assert.False(_registry.ValidateTraitHierarchy());
    }
}

public class TraitDefinitionTests
{
    [Fact]
    public void HasDefaultImplementation_WithDefaultImpl_ShouldReturnTrue()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>
        {
            ["with_default"] = new TraitMethod("with_default", [], SeilType.String, new BlockNode([])),
            ["without_default"] = new TraitMethod("without_default", [], SeilType.String)
        };
        var trait = new TraitDefinition("TestTrait", [], methods, []);

        // Act & Assert
        Assert.True(trait.HasDefaultImplementation("with_default"));
        Assert.False(trait.HasDefaultImplementation("without_default"));
    }

    [Fact]
    public void GetRequiredMethods_ShouldReturnOnlyMethodsWithoutDefault()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>
        {
            ["required"] = new TraitMethod("required", [], SeilType.String),
            ["optional"] = new TraitMethod("optional", [], SeilType.String, new BlockNode([]))
        };
        var trait = new TraitDefinition("TestTrait", [], methods, []);

        // Act
        var required = trait.GetRequiredMethods().ToList();

        // Assert
        Assert.Single(required);
        Assert.Equal("required", required[0].Name);
    }

    [Fact]
    public void GetDefaultMethods_ShouldReturnOnlyMethodsWithDefault()
    {
        // Arrange
        var methods = new Dictionary<string, TraitMethod>
        {
            ["required"] = new TraitMethod("required", [], SeilType.String),
            ["optional"] = new TraitMethod("optional", [], SeilType.String, new BlockNode([]))
        };
        var trait = new TraitDefinition("TestTrait", [], methods, []);

        // Act
        var defaultMethods = trait.GetDefaultMethods().ToList();

        // Assert
        Assert.Single(defaultMethods);
        Assert.Equal("optional", defaultMethods[0].Name);
    }
}

public class TraitMethodTests
{
    [Fact]
    public void HasDefaultImplementation_WithImplementation_ShouldReturnTrue()
    {
        // Arrange
        var method = new TraitMethod("test", [], SeilType.Void, new BlockNode([]));

        // Act & Assert
        Assert.True(method.HasDefaultImplementation);
    }

    [Fact]
    public void HasDefaultImplementation_WithoutImplementation_ShouldReturnFalse()
    {
        // Arrange
        var method = new TraitMethod("test", [], SeilType.Void);

        // Act & Assert
        Assert.False(method.HasDefaultImplementation);
    }

    [Fact]
    public void GetSignature_ShouldReturnCorrectFormat()
    {
        // Arrange
        var parameters = new Parameter[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var method = new TraitMethod("greet", parameters, SeilType.String);

        // Act
        var signature = method.GetSignature();

        // Assert
        Assert.Equal("func greet(name: String, age: Int) -> String", signature);
    }

    [Fact]
    public void GetSignature_StaticMethod_ShouldIncludeStaticPrefix()
    {
        // Arrange
        var method = new TraitMethod("create", [], SeilType.String, isStatic: true);

        // Act
        var signature = method.GetSignature();

        // Assert
        Assert.Equal("static func create() -> String", signature);
    }
}

public class StructDefinitionTests
{
    [Fact]
    public void HasField_ExistingField_ShouldReturnTrue()
    {
        // Arrange
        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var structDef = new StructDefinition("User", fields, [], new Dictionary<string, BlockNode>());

        // Act & Assert
        Assert.True(structDef.HasField("name"));
        Assert.True(structDef.HasField("age"));
        Assert.False(structDef.HasField("nonexistent"));
    }

    [Fact]
    public void GetFieldType_ExistingField_ShouldReturnCorrectType()
    {
        // Arrange
        var fields = new StructField[]
        {
            new("name", SeilType.String),
            new("age", SeilType.Int)
        };
        var structDef = new StructDefinition("User", fields, [], new Dictionary<string, BlockNode>());

        // Act & Assert
        Assert.Equal(SeilType.String, structDef.GetFieldType("name"));
        Assert.Equal(SeilType.Int, structDef.GetFieldType("age"));
        Assert.Null(structDef.GetFieldType("nonexistent"));
    }
}