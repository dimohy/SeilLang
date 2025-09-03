using SeilLang.Core.Ast;
using SeilLang.Core.Lexing;

namespace SeilLang.Core.Interfaces;

/// <summary>
/// 파서 인터페이스 - 토큰을 AST로 변환
/// </summary>
public interface IParser
{
    /// <summary>
    /// 토큰 배열을 AST로 파싱
    /// </summary>
    ParseResult Parse(ReadOnlySpan<Token> tokens);
    
    /// <summary>
    /// 파싱 옵션 설정
    /// </summary>
    void Configure(ParsingOptions options);
}

/// <summary>
/// 파싱 결과
/// </summary>
public record ParseResult
{
    public AstNode? RootNode { get; init; }
    public bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }
    public int ErrorLine { get; init; }
    public int ErrorColumn { get; init; }
    public Token? ErrorToken { get; init; }
    
    public static ParseResult Success(AstNode rootNode) =>
        new() { IsSuccess = true, RootNode = rootNode };
    
    public static ParseResult Error(string message, Token? errorToken = null) =>
        new() 
        {
            IsSuccess = false,
            ErrorMessage = message,
            ErrorToken = errorToken,
            ErrorLine = errorToken?.Line ?? 0,
            ErrorColumn = errorToken?.Column ?? 0
        };
}

/// <summary>
/// 파싱 옵션
/// </summary>
public record ParsingOptions
{
    public bool AllowImplicitSemicolons { get; init; } = true;
    public bool StrictTypeChecking { get; init; } = false;
    public bool RecoverFromErrors { get; init; } = true;
}