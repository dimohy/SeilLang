using SeilLang.Core;
using SeilLang.Core.Ast;
using SeilLang.Core.Interfaces;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;
using SeilLang.Core.Execution;
using SeilLang.Core.Traits;
using SeilLang.Core.CodeGeneration.CSharp;
using System.Text;
using System.Diagnostics;

namespace SeilLang.Core;

/// <summary>
/// Seil 언어 컴파일러 - 렉싱, 파싱, 실행 및 C# 코드 생성의 통합 관리
/// </summary>
public partial class SeilCompiler
{
    private readonly IParser _parser;
    private readonly IExecutionEngine _interpreter;
    private readonly TraitRegistry _traitRegistry;
    private readonly CSharpCodeGenerator _codeGenerator;
    private int _uniqueIdCounter = 0;
    
    public SeilCompiler()
    {
        _parser = new SeilParserManager();
        _interpreter = new SeilInterpreter();
        _traitRegistry = new TraitRegistry();
        _codeGenerator = new CSharpCodeGenerator();
    }
    
    /// <summary>
    /// Trait Registry 접근
    /// </summary>
    public TraitRegistry TraitRegistry => _traitRegistry;
    
    /// <summary>
    /// 고유한 식별자 생성
    /// </summary>
    private string GenerateUniqueId() => $"_seil_{++_uniqueIdCounter}";
    
    /// <summary>
    /// 소스 코드를 인터프리터로 실행
    /// </summary>
    public ExecutionResult Execute(string sourceCode)
    {
        try
        {
            // 1. 렉싱
            var lexer = new SeilLexer(sourceCode.AsSpan());
            var tokens = lexer.ScanTokens();
            
            // 2. 파싱
            var parseResult = _parser.Parse(tokens);
            if (!parseResult.IsSuccess)
            {
                return ExecutionResult.Error($"파싱 오류: {parseResult.ErrorMessage}",
                     parseResult.ErrorLine, parseResult.ErrorColumn);
            }
            
            // 2.5. TraitRegistry에 trait/struct 정의 등록
            RegisterTraitsAndStructsFromAst(parseResult.RootNode!);
            
            // 3. 실행
            return _interpreter.Execute(parseResult.RootNode!);
        }
        catch (Exception ex)
        {
            return ExecutionResult.Error($"실행 오류: {ex.Message}");
        }
    }
    
    /// <summary>
    /// Seil 코드를 C# 실행 파일로 컴파일
    /// </summary>
    public CompilationResult CompileToExecutable(string sourceCode, string projectName = "SeilProgram", bool enableNativeAot = false)
    {
        try
        {
            // 1. 렉싱
            var lexer = new SeilLexer(sourceCode.AsSpan());
            var tokens = lexer.ScanTokens();
            
            // 2. 파싱
            var parseResult = _parser.Parse(tokens);
            if (!parseResult.IsSuccess)
            {
                return CompilationResult.Error($"파싱 오류: {parseResult.ErrorMessage}",
                    parseResult.ErrorLine, parseResult.ErrorColumn);
            }
            
            // 2.5. TraitRegistry에 trait/struct 정의 등록
            RegisterTraitsAndStructsFromAst(parseResult.RootNode!);
            
            // 3. C# 코드 생성 - 두 가지 방식 지원
            string csharpCode;
            if (enableNativeAot)
            {
                // 최신 방식: 정적 타입 기반 코드 생성
                csharpCode = _codeGenerator.GenerateCode(parseResult.RootNode!);
            }
            else
            {
                // 기존 방식: 런타임 기반 코드 생성
                csharpCode = _codeGenerator.GenerateRuntimeCode(parseResult.RootNode!, projectName);
            }
            
            return CompilationResult.Success(csharpCode);
        }
        catch (Exception ex)
        {
            return CompilationResult.Error($"컴파일 오류: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 소스 코드를 AST 구조로만 (디버깅)
    /// </summary>
    public Interfaces.ParseResult ParseToAst(string sourceCode)
    {
        try
        {
            var lexer = new SeilLexer(sourceCode.AsSpan());
            var tokens = lexer.ScanTokens();
            return _parser.Parse(tokens);
        }
        catch (Exception ex)
        {
            return Interfaces.ParseResult.Error($"파싱 오류: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 소스 코드를 토큰 구조로만 (디버깅)
    /// </summary>
    public Token[] Tokenize(string sourceCode)
    {
        var lexer = new SeilLexer(sourceCode.AsSpan());
        return lexer.ScanTokens();
    }
}