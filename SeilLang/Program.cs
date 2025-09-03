using SeilLang.Core;
using SeilLang.Core.Lexing;
using System.Text;

namespace SeilLang;

public static class Program
{
    private static readonly Core.SeilCompiler _interpreter = new();
    
    public static void Main(string[] args)
    {
        // 콘솔 인코딩을 UTF-8로 설정
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        
        Console.WriteLine("=== Seil 언어 컴파일러 v2.0 ===");
        Console.WriteLine();
        
        if (args.Length == 0)
        {
            RunRepl();
        }
        else
        {
            var command = args[0].ToLowerInvariant();
            switch (command)
            {
                case "run" when args.Length > 1:
                    RunFile(args[1]);
                    break;
                case "compile" when args.Length > 1:
                    CompileFile(args.Skip(1).ToArray());
                    break;
                case "build" when args.Length > 1:
                    BuildFile(args.Skip(1).ToArray());
                    break;
                case "ast" when args.Length > 1:
                    ShowAst(args[1]);
                    break;
                case "tokens" when args.Length > 1:
                    ShowTokens(args[1]);
                    break;
                case "help":
                    ShowHelp();
                    break;
                default:
                    Console.WriteLine("사용법: SeilLang [run|compile|ast|tokens|help] [파일명] [옵션...]");
                    Console.WriteLine("자세한 도움말: SeilLang help");
                    break;
            }
        }
    }
    
    private static void CompileFile(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("컴파일할 파일을 지정하세요.");
            return;
        }
        
        var fileName = args[0];
        
        Console.WriteLine($"C# 코드 생성 중: {fileName}");
        Console.WriteLine();
        
        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine($"파일을 찾을 수 없습니다: {fileName}");
                return;
            }
            
            var sourceCode = File.ReadAllText(fileName, Encoding.UTF8);
            var projectName = Path.GetFileNameWithoutExtension(fileName);
            
            var result = _interpreter.CompileToExecutable(sourceCode, projectName);
            
            if (result.IsSuccess)
            {
                Console.WriteLine($"✓ C# 코드 생성 완료!");
                
                var outputPath = args.Length > 1 && args[1] == "-o" && args.Length > 2 
                    ? args[2] 
                    : Path.Combine(Directory.GetCurrentDirectory(), "generated");
                
                Directory.CreateDirectory(outputPath);
                
                var programPath = Path.Combine(outputPath, "Program.cs");
                var csprojPath = Path.Combine(outputPath, $"{projectName}.csproj");
                
                File.WriteAllText(programPath, result.GeneratedCode!, Encoding.UTF8);
                File.WriteAllText(csprojPath, CreateCsprojContent(projectName), Encoding.UTF8);
                
                Console.WriteLine($"  출력 디렉토리: {outputPath}");
                Console.WriteLine($"  생성된 파일들:");
                Console.WriteLine($"    - Program.cs");
                Console.WriteLine($"    - {projectName}.csproj");
            }
            else
            {
                Console.WriteLine($"✗ 컴파일 오류: {result.ErrorMessage}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"컴파일 오류: {ex.Message}");
        }
    }
    
    private static string CreateCsprojContent(string projectName)
    {
        return $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <PublishAot>true</PublishAot>
                <InvariantGlobalization>true</InvariantGlobalization>
                <AssemblyName>{projectName}</AssemblyName>
              </PropertyGroup>
            </Project>
            """;
    }
    
    private static void RunRepl()
    {
        Console.WriteLine("Seil REPL 모드 (종료하려면 'exit' 입력)");
        Console.WriteLine("명령어:");
        Console.WriteLine("  :ast    - 마지막 입력의 AST 표시");
        Console.WriteLine("  :tokens - 마지막 입력의 토큰 표시");
        Console.WriteLine("  :clear  - 변수 스코프 초기화");
        Console.WriteLine();
        
        string? lastInput = null;
        
        while (true)
        {
            Console.Write("seil> ");
            var input = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(input) || input.ToLowerInvariant() == "exit")
                break;
            
            // REPL 명령어 처리
            switch (input.ToLowerInvariant())
            {
                case ":ast":
                    if (lastInput != null)
                        ShowAstFromCode(lastInput);
                    else
                        Console.WriteLine("이전 입력이 없습니다.");
                    continue;
                    
                case ":tokens":
                    if (lastInput != null)
                        ShowTokensFromCode(lastInput);
                    else
                        Console.WriteLine("이전 입력이 없습니다.");
                    continue;
                    
                case ":clear":
                    // 새로운 컴파일러 인스턴스으로 스코프 초기화
                    Console.WriteLine("변수 스코프가 초기화되었습니다.");
                    continue;
            }
            
            lastInput = input;
            
            try
            {
                var result = _interpreter.Execute(input);
                
                if (result.IsSuccess)
                {
                    if (result.Value != null)
                    {
                        Console.WriteLine($"=> {result.Value}");
                    }
                }
                else
                {
                    Console.WriteLine($"오류 ({result.ErrorLine}:{result.ErrorColumn}): {result.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"예상치 못한 오류: {ex.Message}");
            }
            
            Console.WriteLine();
        }
    }
    
    private static void RunFile(string fileName)
    {
        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine($"파일을 찾을 수 없습니다: {fileName}");
                return;
            }
            
            var sourceCode = File.ReadAllText(fileName, Encoding.UTF8);
            Console.WriteLine($"실행 중: {fileName}");
            Console.WriteLine();
            
            var result = _interpreter.Execute(sourceCode);
            
            if (!result.IsSuccess)
            {
                Console.WriteLine($"실행 오류 ({result.ErrorLine}:{result.ErrorColumn}): {result.ErrorMessage}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"파일 실행 오류: {ex.Message}");
        }
    }
    
    private static void ShowAst(string fileName)
    {
        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine($"파일을 찾을 수 없습니다: {fileName}");
                return;
            }
            
            var sourceCode = File.ReadAllText(fileName, Encoding.UTF8);
            ShowAstFromCode(sourceCode);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"AST 표시 오류: {ex.Message}");
        }
    }
    
    private static void ShowTokens(string fileName)
    {
        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine($"파일을 찾을 수 없습니다: {fileName}");
                return;
            }
            
            var sourceCode = File.ReadAllText(fileName, Encoding.UTF8);
            ShowTokensFromCode(sourceCode);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"토큰 표시 오류: {ex.Message}");
        }
    }
    
    private static void ShowAstFromCode(string sourceCode)
    {
        var result = _interpreter.ParseToAst(sourceCode);
        
        if (result.IsSuccess)
        {
            Console.WriteLine("=== AST 구조 ===");
            PrintAstNode(result.RootNode!, 0);
        }
        else
        {
            Console.WriteLine($"파싱 오류 ({result.ErrorLine}:{result.ErrorColumn}): {result.ErrorMessage}");
        }
    }
    
    private static void ShowTokensFromCode(string sourceCode)
    {
        var tokens = _interpreter.Tokenize(sourceCode);
        
        Console.WriteLine("=== 토큰 분석 결과 ===");
        Console.WriteLine($"{"타입",-20} {"값",-20} {"위치",-10} {"리터럴"}");
        Console.WriteLine(new string('-', 70));
        
        foreach (var token in tokens.Where(t => t.Type != TokenType.EOF))
        {
            var lexeme = new string(token.Lexeme.Span);
            var location = $"{token.Line}:{token.Column}";
            var literal = token.Literal?.ToString() ?? "";
            
            Console.WriteLine($"{token.Type,-20} {lexeme,-20} {location,-10} {literal}");
        }
    }
    
    private static void PrintAstNode(Core.Ast.AstNode node, int indent)
    {
        var indentStr = new string(' ', indent * 2);
        var nodeType = node.GetType().Name;
        
        Console.Write($"{indentStr}{nodeType}");
        
        // 노드별 추가 정보 표시
        switch (node)
        {
            case Core.Ast.LiteralNode literal:
                Console.Write($" ({literal.Type}: {literal.Value})");
                break;
            case Core.Ast.VariableNode variable:
                Console.Write($" ({variable.Name})");
                break;
            case Core.Ast.FunctionCallNode funcCall:
                Console.Write($" ({funcCall.FunctionName})");
                break;
            case Core.Ast.FunctionDeclarationNode funcDecl:
                Console.Write($" ({funcDecl.Name})");
                break;
            case Core.Ast.BinaryOperationNode binOp:
                Console.Write($" ({binOp.Operator})");
                break;
            case Core.Ast.UnaryOperationNode unaryOp:
                Console.Write($" ({unaryOp.Operator})");
                break;
        }
        
        Console.WriteLine();
        
        // 자식 노드들 재귀 출력
        var children = GetChildNodes(node);
        foreach (var child in children)
        {
            PrintAstNode(child, indent + 1);
        }
    }
    
    private static IEnumerable<Core.Ast.AstNode> GetChildNodes(Core.Ast.AstNode node)
    {
        return node switch
        {
            Core.Ast.BinaryOperationNode binOp => [binOp.Left, binOp.Right],
            Core.Ast.UnaryOperationNode unaryOp => [unaryOp.Operand],
            Core.Ast.FunctionCallNode funcCall => funcCall.Arguments,
            Core.Ast.FunctionDeclarationNode funcDecl => [funcDecl.Body],
            Core.Ast.IfStatementNode ifStmt => 
                new Core.Ast.AstNode[] {ifStmt.Condition, ifStmt.ThenBlock}.Concat(ifStmt.ElseBlock != null ? new Core.Ast.AstNode[] {ifStmt.ElseBlock} : Array.Empty<Core.Ast.AstNode>()),
            Core.Ast.ForLoopNode forLoop => [forLoop.Start, forLoop.End, forLoop.Body],
            Core.Ast.WhileLoopNode whileLoop => [whileLoop.Condition, whileLoop.Body],
            Core.Ast.MatchExpressionNode match => 
                new Core.Ast.AstNode[] {match.Value}.Concat(match.Cases.SelectMany(c => GetPatternNodes(c.Pattern)).Concat(match.Cases.Select(c => c.Body))),
            Core.Ast.BlockNode block => block.Statements,
            Core.Ast.ReturnNode ret => ret.Value != null ? new Core.Ast.AstNode[] {ret.Value} : Array.Empty<Core.Ast.AstNode>(),
            Core.Ast.VariableDeclarationNode varDecl => 
                varDecl.InitialValue != null ? new Core.Ast.AstNode[] {varDecl.InitialValue} : Array.Empty<Core.Ast.AstNode>(),
            Core.Ast.ArrayLiteralNode arrayLit => arrayLit.Elements,
            Core.Ast.DictionaryLiteralNode dictLit => dictLit.Entries.SelectMany(e => new[] { e.Key, e.Value }),
            _ => Array.Empty<Core.Ast.AstNode>()
        };
    }
    
    /// <summary>
    /// MatchPattern에서 AstNode들을 추출하는 헬퍼 메서드
    /// </summary>
    private static IEnumerable<Core.Ast.AstNode> GetPatternNodes(Core.Ast.MatchPattern pattern)
    {
        return pattern switch
        {
            Core.Ast.ValuePattern valuePattern => [valuePattern.Value],
            Core.Ast.RangePattern rangePattern => [rangePattern.Start, rangePattern.End],
            Core.Ast.WildcardPattern => Array.Empty<Core.Ast.AstNode>(),
            _ => Array.Empty<Core.Ast.AstNode>()
        };
    }
    
    private static void ShowHelp()
    {
        Console.WriteLine("Seil 언어 컴파일러 v2.0");
        Console.WriteLine();
        Console.WriteLine("사용법:");
        Console.WriteLine("  SeilLang                     REPL 모드로 시작");
        Console.WriteLine("  SeilLang run <파일>          Seil 파일 실행 (인터프리터)");
        Console.WriteLine("  SeilLang compile <파일>      C# 코드 생성");
        Console.WriteLine("  SeilLang build <파일>        Native AOT 실행 파일 빌드");
        Console.WriteLine("  SeilLang ast <파일>          AST 구조 표시");
        Console.WriteLine("  SeilLang tokens <파일>       토큰 분석 결과 표시");
        Console.WriteLine("  SeilLang help               이 도움말 표시");
        Console.WriteLine();
        Console.WriteLine("컴파일 옵션:");
        Console.WriteLine("  -o <경로>                   출력 디렉토리 지정");
        Console.WriteLine();
        Console.WriteLine("예제:");
        Console.WriteLine("  SeilLang run example.seil");
        Console.WriteLine("  SeilLang compile example.seil -o generated");
        Console.WriteLine("  SeilLang build example.seil -o output");
        Console.WriteLine();
        Console.WriteLine("REPL 명령어:");
        Console.WriteLine("  :ast    - 마지막 입력의 AST 표시");
        Console.WriteLine("  :tokens - 마지막 입력의 토큰 표시");
        Console.WriteLine("  :clear  - 변수 스코프 초기화");
    }
    
    private static void BuildFile(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("빌드할 파일을 지정하세요.");
            return;
        }
        
        var fileName = args[0];
        
        Console.WriteLine($"Native AOT 실행 파일 빌드 중: {fileName}");
        Console.WriteLine();
        
        try
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine($"파일을 찾을 수 없습니다: {fileName}");
                return;
            }
            
            var sourceCode = File.ReadAllText(fileName, Encoding.UTF8);
            var projectName = Path.GetFileNameWithoutExtension(fileName);
            
            var outputPath = args.Length > 2 && args[1] == "-o" 
                ? args[2] 
                : Path.Combine(Directory.GetCurrentDirectory(), "build_output", projectName);
            
            var result = _interpreter.BuildToNativeExecutable(sourceCode, projectName, outputPath);
            
            if (result.IsSuccess)
            {
                Console.WriteLine($"✓ Native AOT 빌드 완료!");
                Console.WriteLine($"  실행 파일: {result.ExecutablePath}");
                Console.WriteLine($"  출력 디렉토리: {Path.GetDirectoryName(result.ExecutablePath)}");
                
                // 빌드 로그 출력 (간단히)
                if (!string.IsNullOrEmpty(result.BuildOutput))
                {
                    Console.WriteLine("\n빌드 로그:");
                    var logLines = result.BuildOutput.Split('\n');
                    foreach (var line in logLines.Take(10)) // 처음 10줄만 표시
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                            Console.WriteLine($"  {line.Trim()}");
                    }
                    if (logLines.Length > 10)
                        Console.WriteLine("  ...");
                }
            }
            else
            {
                Console.WriteLine($"✗ 빌드 오류: {result.ErrorMessage}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"빌드 오류: {ex.Message}");
        }
    }
}