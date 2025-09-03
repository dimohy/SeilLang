using SeilLang.Core.Ast;
using SeilLang.Core.Interfaces;
using System.Text;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 런타임 기반 코드 생성 부분
/// </summary>
public sealed partial class CSharpCodeGenerator
{
    /// <summary>
    /// 런타임 기반 C# 코드 생성 (기존 SeilCompiler 방식)
    /// </summary>
    public string GenerateRuntimeCode(AstNode rootNode, string projectName)
    {
        var code = new StringBuilder();
        
        // 기본 using 문
        code.AppendLine("using System;");
        code.AppendLine("using System.Collections.Generic;");
        code.AppendLine("using System.Linq;");
        code.AppendLine("using System.Globalization;");
        code.AppendLine("using System.Text;");
        code.AppendLine();
        
        // 네임스페이스 시작 (file-scoped namespace 사용, C# 식별자 규칙 준수)
        var safeProjectName = MakeSafeCSharpIdentifier(projectName);
        code.AppendLine($"namespace {safeProjectName};");
        code.AppendLine();
        
        // Program 클래스
        code.AppendLine("public class Program");
        code.AppendLine("{");
        
        // Main 메서드
        code.AppendLine("    public static void Main(string[] args)");
        code.AppendLine("    {");
        code.AppendLine("        try");
        code.AppendLine("        {");
        
        // Seil 런타임 초기화
        code.AppendLine("            var runtime = new SeilRuntime();");
        code.AppendLine("            runtime.Execute();");
        
        code.AppendLine("        }");
        code.AppendLine("        catch (Exception ex)");
        code.AppendLine("        {");
        code.AppendLine("            Console.WriteLine($\"오류: {ex.Message}\");");
        code.AppendLine("            Environment.Exit(1);");
        code.AppendLine("        }");
        code.AppendLine("    }");
        code.AppendLine("}");
        code.AppendLine();
        
        // Seil 런타임 클래스
        code.AppendLine("public class SeilRuntime");
        code.AppendLine("{");
        code.AppendLine("    private readonly Dictionary<string, object?> _variables = new();");
        code.AppendLine("    private readonly Dictionary<string, Func<object?[], object?>> _functions = new();");
        code.AppendLine();
        
        code.AppendLine("    public void Execute()");
        code.AppendLine("    {");
        code.AppendLine("        InitializeBuiltinFunctions();");
        
        // AST 노드를 C# 코드로 변환
        GenerateNodeCode(rootNode, code, "        ");
        
        code.AppendLine("    }");
        code.AppendLine();
        
        // 내장 함수들과 유틸리티 메서드들
        GenerateBuiltinFunctions(code);
        
        code.AppendLine("}");
        
        return code.ToString();
    }
    
    /// <summary>
    /// C# 식별자로 사용할 수 있도록 프로젝트 이름을 안전하게 변환
    /// </summary>
    private static string MakeSafeCSharpIdentifier(string input)
    {
        if (string.IsNullOrEmpty(input))
            return "SeilProgram";
        
        var sb = new StringBuilder();
        
        // 첫 번째 문자는 반드시 문자 또는 _이어야 함
        char firstChar = input[0];
        if (char.IsLetter(firstChar) || firstChar == '_')
        {
            sb.Append(firstChar);
        }
        else
        {
            sb.Append('_');
            if (char.IsDigit(firstChar))
            {
                sb.Append(firstChar);
            }
        }
        
        // 나머지 문자들 처리
        for (int i = 1; i < input.Length; i++)
        {
            char c = input[i];
            if (char.IsLetterOrDigit(c) || c == '_')
            {
                sb.Append(c);
            }
            else
            {
                sb.Append('_');
            }
        }
        
        var result = sb.ToString();
        
        // C# 키워드와 충돌하는 경우 앞에 _ 추가
        if (IsCSharpKeyword(result))
        {
            result = "_" + result;
        }
        
        return result;
    }
    
    /// <summary>
    /// C# 키워드인지 확인
    /// </summary>
    private static bool IsCSharpKeyword(string identifier)
    {
        var keywords = new HashSet<string>(StringComparer.Ordinal)
        {
            "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
            "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
            "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
            "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
            "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
            "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed",
            "short", "sizeof", "stackalloc", "static", "string", "struct", "switch", "this",
            "throw", "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort",
            "using", "virtual", "void", "volatile", "while"
        };
        
        return keywords.Contains(identifier);
    }
}