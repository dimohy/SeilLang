using SeilLang.Core.Ast;
using SeilLang.Core.Traits;

namespace SeilLang.Core;

/// <summary>
/// SeilCompiler의 Trait 시스템 관련 기능
/// </summary>
public partial class SeilCompiler
{
    /// <summary>
    /// AST에서 Trait과 Struct 정의를 찾아서 TraitRegistry에 등록
    /// </summary>
    private void RegisterTraitsAndStructsFromAst(AstNode rootNode)
    {
        VisitNodeForTraitRegistration(rootNode);
    }
    
    private void VisitNodeForTraitRegistration(AstNode node)
    {
        switch (node)
        {
            case BlockNode block:
                foreach (var statement in block.Statements)
                {
                    VisitNodeForTraitRegistration(statement);
                }
                break;
                
            case TraitDeclarationNode traitDecl:
                RegisterTraitDeclaration(traitDecl);
                break;
            
            case StructDeclarationNode structDecl:
                RegisterStructDeclaration(structDecl);
                break;
            
            case TraitImplementationNode traitImpl:
                RegisterTraitImplementation(traitImpl);
                break;
        }
    }
    
    private void RegisterTraitDeclaration(TraitDeclarationNode traitDecl)
    {
        var methods = traitDecl.Members.ToDictionary(
            member => member.Name,
            member => new TraitMethod(
                member.Name,
                member.Parameters,
                member.ReturnType,
                member.DefaultImplementation,
                member.IsStatic));
        
        var trait = new TraitDefinition(
            traitDecl.Name,
            traitDecl.SuperTraits,
            methods,
            traitDecl.WhereConstraints);
        
        _traitRegistry.RegisterTrait(trait);
    }
    
    private void RegisterStructDeclaration(StructDeclarationNode structDecl)
    {
        var fields = structDecl.Fields
            .Select(f => new StructField(f.Name, f.Type, f.IsPublic))
            .ToArray();
        
        // 구조체 내부의 Trait 구현들 수집
        var traitImplementations = structDecl.TraitImplementations
            .ToDictionary(
                impl => impl.Name,
                impl => impl.DefaultImplementation ?? new BlockNode([]));
        
        var structDef = new StructDefinition(
            structDecl.Name,
            fields,
            structDecl.ImplementedTraits,
            traitImplementations);
        
        _traitRegistry.RegisterStruct(structDef);
        
        // 구조체가 구현하는 각 Trait에 대해 TraitImplementation 등록
        RegisterStructTraitImplementations(structDecl);
    }
    
    private void RegisterStructTraitImplementations(StructDeclarationNode structDecl)
    {
        foreach (var traitName in structDecl.ImplementedTraits)
        {
            var implementations = structDecl.TraitImplementations
                .ToDictionary(
                    impl => impl.Name,
                    impl => impl.DefaultImplementation ?? new BlockNode([]));
            
            var traitImpl = new TraitImplementation(
                traitName,
                structDecl.Name,
                implementations,
                []);
            
            _traitRegistry.RegisterImplementation(traitImpl);
        }
    }
    
    private void RegisterTraitImplementation(TraitImplementationNode traitImpl)
    {
        var implementations = traitImpl.Members
            .Where(member => member.DefaultImplementation != null)
            .ToDictionary(
                member => member.Name,
                member => member.DefaultImplementation!);
        
        var implementation = new TraitImplementation(
            traitImpl.TraitName,
            traitImpl.TargetType,
            implementations,
            traitImpl.WhereConstraints);
        
        _traitRegistry.RegisterImplementation(implementation);
    }
}