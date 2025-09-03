namespace SeilLang.Core;

/// <summary>
/// 컴파일 결과
/// </summary>
public class CompilationResult
{
    public bool IsSuccess { get; private set; }
    public string? GeneratedCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    public int ErrorLine { get; private set; }
    public int ErrorColumn { get; private set; }

    private CompilationResult() { }

    public static CompilationResult Success(string generatedCode)
    {
        return new CompilationResult
        {
            IsSuccess = true,
            GeneratedCode = generatedCode
        };
    }

    public static CompilationResult Error(string errorMessage, int line = 0, int column = 0)
    {
        return new CompilationResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            ErrorLine = line,
            ErrorColumn = column
        };
    }
}

/// <summary>
/// 빌드 결과
/// </summary>
public record BuildResult
{
    public bool IsSuccess { get; init; }
    public string? ExecutablePath { get; init; }
    public string? BuildOutput { get; init; }
    public string? ErrorMessage { get; init; }

    private BuildResult() { }

    public static BuildResult Success(string executablePath, string buildOutput = "")
    {
        return new BuildResult
        {
            IsSuccess = true,
            ExecutablePath = executablePath,
            BuildOutput = buildOutput
        };
    }

    public static BuildResult Error(string errorMessage)
    {
        return new BuildResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
    }
}

/// <summary>
/// 빌드 명령 결과
/// </summary>
internal record BuildCommandResult
{
    public bool Success { get; init; }
    public string Output { get; init; } = "";
    public int ExitCode { get; init; }
}