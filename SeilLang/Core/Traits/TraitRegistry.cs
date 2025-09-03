using SeilLang.Core.Ast;

namespace SeilLang.Core.Traits;

/// <summary>
/// Trait 시스템의 중앙 레지스트리 - 모든 trait을 관리하는 핵심
/// </summary>
public sealed class TraitRegistry
{
    private readonly Dictionary<string, TraitDefinition> _traits = new();
    private readonly Dictionary<string, List<TraitImplementation>> _implementations = new();
    private readonly Dictionary<string, StructDefinition> _structs = new();
    
    /// <summary>
    /// 새로운 trait을 등록
    /// </summary>
    public void RegisterTrait(TraitDefinition trait)
    {
        if (_traits.ContainsKey(trait.Name))
        {
            throw new InvalidOperationException($"Trait '{trait.Name}'이 이미 등록되어 있습니다.");
        }
        
        _traits[trait.Name] = trait;
    }
    
    /// <summary>
    /// 새로운 trait 구현을 등록
    /// </summary>
    public void RegisterImplementation(TraitImplementation implementation)
    {
        // Trait이 존재하는지 확인
        if (!_traits.TryGetValue(implementation.TraitName, out var trait))
        {
            throw new InvalidOperationException($"Trait '{implementation.TraitName}'이 존재하지 않습니다.");
        }
        
        // 필수 메서드가 모두 구현되었는지 확인
        var requiredMethods = trait.GetRequiredMethods().ToList();
        foreach (var required in requiredMethods)
        {
            if (!implementation.MethodImplementations.ContainsKey(required.Name))
            {
                throw new InvalidOperationException(
                    $"필수 메서드 '{required.Name}'이 구현되지 않았습니다.");
            }
        }
        
        if (!_implementations.ContainsKey(implementation.TargetType))
        {
            _implementations[implementation.TargetType] = new List<TraitImplementation>();
        }
        
        _implementations[implementation.TargetType].Add(implementation);
    }
    
    /// <summary>
    /// 새로운 구조체를 등록
    /// </summary>
    public void RegisterStruct(StructDefinition structDef)
    {
        if (_structs.ContainsKey(structDef.Name))
        {
            throw new InvalidOperationException($"구조체 '{structDef.Name}'이 이미 등록되어 있습니다.");
        }
        
        // 구현하는 trait들이 존재하는지 확인
        foreach (var traitName in structDef.ImplementedTraits)
        {
            if (!_traits.ContainsKey(traitName))
            {
                throw new InvalidOperationException($"Trait '{traitName}'이 존재하지 않습니다.");
            }
        }
        
        _structs[structDef.Name] = structDef;
    }
    
    /// <summary>
    /// 특정 타입의 trait 메서드 구현을 찾기
    /// </summary>
    public BlockNode? GetMethodImplementation(string typeName, string traitName, string methodName)
    {
        if (!_implementations.TryGetValue(typeName, out var implementations))
            return null;
        
        var implementation = implementations.FirstOrDefault(impl => impl.TraitName == traitName);
        if (implementation?.MethodImplementations.TryGetValue(methodName, out var methodImpl) == true)
        {
            return methodImpl;
        }
        
        // 기본 구현이 있는지 확인
        if (_traits.TryGetValue(traitName, out var trait) &&
            trait.Methods.TryGetValue(methodName, out var traitMethod))
        {
            return traitMethod.DefaultImplementation;
        }
        
        return null;
    }
    
    /// <summary>
    /// 특정 trait 정보 가져오기
    /// </summary>
    public TraitDefinition? GetTrait(string traitName) => _traits.GetValueOrDefault(traitName);
    
    /// <summary>
    /// 특정 구조체 정보 가져오기
    /// </summary>
    public StructDefinition? GetStruct(string structName) => _structs.GetValueOrDefault(structName);
    
    /// <summary>
    /// 등록된 모든 Trait 가져오기
    /// </summary>
    public IReadOnlyDictionary<string, TraitDefinition> GetAllTraits() => _traits;
    
    /// <summary>
    /// 등록된 모든 구조체 가져오기
    /// </summary>
    public IReadOnlyDictionary<string, StructDefinition> GetAllStructs() => _structs;
    
    /// <summary>
    /// 등록된 모든 Trait 구현 가져오기
    /// </summary>
    public IReadOnlyDictionary<string, List<TraitImplementation>> GetAllImplementations() => _implementations;
    
    /// <summary>
    /// 특정 타입의 모든 Trait 구현 가져오기
    /// </summary>
    public IEnumerable<TraitImplementation> GetImplementationsForType(string typeName)
    {
        return _implementations.GetValueOrDefault(typeName) ?? Enumerable.Empty<TraitImplementation>();
    }
    
    /// <summary>
    /// trait이 등록되어 있는지 확인
    /// </summary>
    public bool HasTrait(string traitName) => _traits.ContainsKey(traitName);
    
    /// <summary>
    /// 특정 타입이 특정 trait을 구현하는지 확인
    /// </summary>
    public bool ImplementsTrait(string typeName, string traitName)
    {
        // 구조체가 직접 구현하는 경우
        if (_structs.TryGetValue(typeName, out var structDef))
        {
            return structDef.ImplementedTraits.Contains(traitName);
        }
        
        // 별도로 등록된 구현이 있는 경우
        if (_implementations.TryGetValue(typeName, out var implementations))
        {
            return implementations.Any(impl => impl.TraitName == traitName);
        }
        
        return false;
    }
    
    /// <summary>
    /// trait 상속 계층의 순환 참조를 검증
    /// </summary>
    public bool ValidateTraitHierarchy()
    {
        var visited = new HashSet<string>();
        var visiting = new HashSet<string>();
        
        foreach (var traitName in _traits.Keys)
        {
            if (!ValidateTraitHierarchyRecursive(traitName, visited, visiting))
            {
                return false;
            }
        }
        
        return true;
    }
    
    private bool ValidateTraitHierarchyRecursive(string traitName, HashSet<string> visited, HashSet<string> visiting)
    {
        if (visiting.Contains(traitName))
        {
            return false; // 순환 참조 발견
        }
        
        if (visited.Contains(traitName))
        {
            return true;
        }
        
        if (!_traits.TryGetValue(traitName, out var trait))
        {
            return false; // 존재하지 않는 trait
        }
        
        visiting.Add(traitName);
        
        foreach (var superTrait in trait.SuperTraits)
        {
            if (!ValidateTraitHierarchyRecursive(superTrait, visited, visiting))
            {
                return false;
            }
        }
        
        visiting.Remove(traitName);
        visited.Add(traitName);
        
        return true;
    }
    
    /// <summary>
    /// 특정 trait의 모든 상위 trait들을 가져오기 (재귀적)
    /// </summary>
    public IEnumerable<string> GetAllSuperTraits(string traitName)
    {
        if (!_traits.TryGetValue(traitName, out var trait))
        {
            yield break;
        }
        
        foreach (var superTrait in trait.SuperTraits)
        {
            yield return superTrait;
            
            foreach (var inheritedTrait in GetAllSuperTraits(superTrait))
            {
                yield return inheritedTrait;
            }
        }
    }
    
    /// <summary>
    /// 특정 타입이 구현해야 하는 모든 메서드들을 가져오기
    /// </summary>
    public IEnumerable<TraitMethod> GetRequiredMethodsForType(string typeName)
    {
        if (!_structs.TryGetValue(typeName, out var structDef))
        {
            yield break;
        }
        
        foreach (var traitName in structDef.ImplementedTraits)
        {
            if (_traits.TryGetValue(traitName, out var trait))
            {
                foreach (var method in trait.GetRequiredMethods())
                {
                    yield return method;
                }
                
                // 상위 trait들의 필수 메서드들도 포함
                foreach (var superTraitName in GetAllSuperTraits(traitName))
                {
                    if (_traits.TryGetValue(superTraitName, out var superTrait))
                    {
                        foreach (var method in superTrait.GetRequiredMethods())
                        {
                            yield return method;
                        }
                    }
                }
            }
        }
    }
}

/// <summary>
/// 구조체 정의
/// </summary>
public sealed class StructDefinition
{
    public string Name { get; }
    public StructField[] Fields { get; }
    public string[] ImplementedTraits { get; }
    public Dictionary<string, BlockNode> TraitImplementations { get; }
    
    public StructDefinition(
        string name,
        StructField[] fields,
        string[] implementedTraits,
        Dictionary<string, BlockNode> traitImplementations)
    {
        Name = name;
        Fields = fields;
        ImplementedTraits = implementedTraits;
        TraitImplementations = traitImplementations;
    }
    
    /// <summary>
    /// 특정 필드가 있는지 확인
    /// </summary>
    public bool HasField(string fieldName)
    {
        return Fields.Any(f => f.Name == fieldName);
    }
    
    /// <summary>
    /// 특정 필드의 타입을 가져오기
    /// </summary>
    public SeilType? GetFieldType(string fieldName)
    {
        var field = Fields.FirstOrDefault(f => f.Name == fieldName);
        return field?.Type;
    }
}