using SeilLang.Core.Ast;

namespace SeilLang.Core.Interfaces;

/// <summary>
/// 실행 엔진 인터페이스 (인터프리터용)
/// </summary>
public interface IExecutionEngine
{
    /// <summary>
    /// AST를 실행하고 결과 반환
    /// </summary>
    ExecutionResult Execute(AstNode rootNode);
    
    /// <summary>
    /// 변수 스코프 관리
    /// </summary>
    void PushScope();
    void PopScope();
    
    /// <summary>
    /// 변수 설정/조회
    /// </summary>
    void SetVariable(ReadOnlySpan<char> name, object value);
    object? GetVariable(ReadOnlySpan<char> name);
}

/// <summary>
/// 실행 결과
/// </summary>
public record ExecutionResult
{
    public object? Value { get; init; }
    public bool IsSuccess { get; init; }
    public string? ErrorMessage { get; init; }
    public int ErrorLine { get; init; }
    public int ErrorColumn { get; init; }
    
    public static ExecutionResult Success(object? value = null) =>
        new() { IsSuccess = true, Value = value };
    
    public static ExecutionResult Error(string message, int line = 0, int column = 0) =>
        new() { IsSuccess = false, ErrorMessage = message, ErrorLine = line, ErrorColumn = column };
}