using SeilLang.Core.Ast;
using SeilLang.Core.Traits;

namespace SeilLang.Core.Interfaces;

/// <summary>
/// 다양한 언어 코드를 생성하는 인터페이스
/// </summary>
public interface ICodeGenerator
{
    /// <summary>
    /// AST를 타겟 언어 코드로 변환
    /// </summary>
    string GenerateCode(AstNode rootNode);
    
    /// <summary>
    /// 타겟 언어 이름
    /// </summary>
    string TargetLanguage { get; }
    
    /// <summary>
    /// 생성된 코드의 파일 확장자
    /// </summary>
    string FileExtension { get; }
    
    /// <summary>
    /// 코드 생성 옵션 설정
    /// </summary>
    void Configure(CodeGenerationOptions options);

    /// <summary>
    /// Trait 정의를 타겟 언어로 변환
    /// </summary>
    string GenerateTraitDefinition(TraitDefinition trait);

    /// <summary>
    /// 구조체 정의를 타겟 언어로 변환
    /// </summary>
    string GenerateStructDefinition(StructDefinition structDef);

    /// <summary>
    /// Trait 구현을 타겟 언어로 변환
    /// </summary>
    string GenerateTraitImplementation(TraitImplementation implementation);

    /// <summary>
    /// 전체 프로젝트 코드 생성 (모든 Trait과 구조체 포함)
    /// </summary>
    IDictionary<string, string> GenerateProject(TraitRegistry registry, AstNode? mainCode = null);
}

/// <summary>
/// 코드 생성 옵션
/// </summary>
public record CodeGenerationOptions
{
    public bool EnableOptimization { get; init; } = true;
    public bool GenerateComments { get; init; } = false;
    public int IndentSize { get; init; } = 4;
    public bool UseSpaces { get; init; } = true;
    public string OutputDirectory { get; init; } = "generated";
}