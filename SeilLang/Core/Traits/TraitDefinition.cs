using SeilLang.Core.Ast;

namespace SeilLang.Core.Traits;

/// <summary>
/// Trait 정의를 나타내는 클래스
/// </summary>
public sealed class TraitDefinition
{
    public string Name { get; }
    public string[] SuperTraits { get; }
    public Dictionary<string, TraitMethod> Methods { get; }
    public WhereClause[] WhereConstraints { get; }
    
    public TraitDefinition(
        string name,
        string[] superTraits,
        Dictionary<string, TraitMethod> methods,
        WhereClause[] whereConstraints)
    {
        Name = name;
        SuperTraits = superTraits;
        Methods = methods;
        WhereConstraints = whereConstraints;
    }
    
    /// <summary>
    /// 특정 메서드가 기본 구현을 가지는지 확인
    /// </summary>
    public bool HasDefaultImplementation(string methodName)
    {
        return Methods.TryGetValue(methodName, out var method) && method.HasDefaultImplementation;
    }
    
    /// <summary>
    /// 모든 필수 메서드들을 반환 (기본 구현이 없는 메서드들)
    /// </summary>
    public IEnumerable<TraitMethod> GetRequiredMethods()
    {
        return Methods.Values.Where(m => !m.HasDefaultImplementation);
    }
    
    /// <summary>
    /// 기본 구현이 있는 메서드들을 반환
    /// </summary>
    public IEnumerable<TraitMethod> GetDefaultMethods()
    {
        return Methods.Values.Where(m => m.HasDefaultImplementation);
    }
}

/// <summary>
/// Trait의 메서드 정의
/// </summary>
public sealed class TraitMethod
{
    public string Name { get; }
    public Parameter[] Parameters { get; }
    public SeilType ReturnType { get; }
    public BlockNode? DefaultImplementation { get; }
    public bool IsStatic { get; }
    
    public bool HasDefaultImplementation => DefaultImplementation != null;
    
    public TraitMethod(
        string name,
        Parameter[] parameters,
        SeilType returnType,
        BlockNode? defaultImplementation = null,
        bool isStatic = false)
    {
        Name = name;
        Parameters = parameters;
        ReturnType = returnType;
        DefaultImplementation = defaultImplementation;
        IsStatic = isStatic;
    }
    
    /// <summary>
    /// 메서드 시그니처를 문자열로 반환
    /// </summary>
    public string GetSignature()
    {
        var parameterTypes = string.Join(", ", Parameters.Select(p => $"{p.Name}: {p.Type}"));
        var staticPrefix = IsStatic ? "static " : "";
        return $"{staticPrefix}func {Name}({parameterTypes}) -> {ReturnType}";
    }
}

/// <summary>
/// Trait 구현 정보
/// </summary>
public sealed class TraitImplementation
{
    public string TraitName { get; }
    public string TargetType { get; }
    public Dictionary<string, BlockNode> MethodImplementations { get; }
    public WhereClause[] WhereConstraints { get; }
    
    public TraitImplementation(
        string traitName,
        string targetType,
        Dictionary<string, BlockNode> methodImplementations,
        WhereClause[] whereConstraints)
    {
        TraitName = traitName;
        TargetType = targetType;
        MethodImplementations = methodImplementations;
        WhereConstraints = whereConstraints;
    }
}