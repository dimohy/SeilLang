using SeilLang.Core.Ast;
using System.Text;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 고급 기능 처리 부분 (Trait 지원)
/// </summary>
public sealed partial class CSharpCodeGenerator
{
    private void GenerateAdvancedGlobalVariables(AstNode rootNode)
    {
        CollectAdvancedGlobalVariables(rootNode);
    }
    
    private void CollectAdvancedGlobalVariables(AstNode node)
    {
        switch (node)
        {
            case BlockNode block:
                foreach (var statement in block.Statements)
                {
                    if (statement is VariableDeclarationNode varDecl)
                    {
                        var csType = "object";
                        
                        if (varDecl.InitialValue != null)
                        {
                            var initialValue = varDecl.InitialValue.Accept(this);
                            AppendLine($"private static {csType} {varDecl.Name} = {initialValue};");
                        }
                        else
                        {
                            AppendLine($"private static {csType} {varDecl.Name} = null;");
                        }
                    }
                    else if (statement is not TraitDeclarationNode and 
                             not StructDeclarationNode and 
                             not TraitImplementationNode)
                    {
                        CollectAdvancedGlobalVariables(statement);
                    }
                }
                break;
        }
    }
    
    private List<string> GenerateAdvancedMainStatements(AstNode rootNode)
    {
        var statements = new List<string>();
        
        if (rootNode is BlockNode block)
        {
            foreach (var statement in block.Statements)
            {
                // 전역 변수 선언, 함수 선언, Trait/Struct 선언은 메인에서 제외
                if (statement is VariableDeclarationNode || 
                    statement is FunctionDeclarationNode ||
                    statement is TraitDeclarationNode ||
                    statement is StructDeclarationNode ||
                    statement is TraitImplementationNode)
                    continue;
                
                var code = statement.Accept(this);
                if (!string.IsNullOrEmpty(code))
                {
                    statements.Add(code);
                }
            }
        }
        else
        {
            var code = rootNode.Accept(this);
            if (!string.IsNullOrEmpty(code))
            {
                statements.Add(code);
            }
        }
        
        return statements;
    }
    
    private void GenerateAdvancedUserFunctions(AstNode rootNode)
    {
        AppendLine();
        AppendLine("// 사용자 정의 함수들");
        CollectAdvancedUserFunctions(rootNode);
    }
    
    private void CollectAdvancedUserFunctions(AstNode node)
    {
        switch (node)
        {
            case BlockNode block:
                foreach (var statement in block.Statements)
                {
                    if (statement is FunctionDeclarationNode funcDecl)
                    {
                        GenerateAdvancedFunction(funcDecl);
                    }
                    else if (statement is not TraitDeclarationNode and 
                             not StructDeclarationNode and 
                             not TraitImplementationNode)
                    {
                        CollectAdvancedUserFunctions(statement);
                    }
                }
                break;
        }
    }
    
    private void GenerateAdvancedFunction(FunctionDeclarationNode funcDecl)
    {
        // 모든 매개변수를 적절한 타입으로 추론
        var parameters = string.Join(", ", funcDecl.Parameters.Select(p => {
            var paramType = _typeInference.ConvertSeilTypeToString(p.Type);
            var csType = ConvertAdvancedType(paramType);
            return $"{csType} {p.Name}";
        }));
        
        // 함수 선언에서 직접 반환 타입 확인
        var returnType = funcDecl.ReturnType == SeilType.Void ? "void" : ConvertAdvancedType(_typeInference.ConvertSeilTypeToString(funcDecl.ReturnType));
        
        AppendLine($"public static {returnType} {funcDecl.Name}({parameters})");
        AppendLine("{");
        Indent();
        
        try 
        {
            var bodyCode = Visit(funcDecl.Body);
            
            // void 함수 특별 처리
            if (returnType == "void")
            {
                if (!string.IsNullOrWhiteSpace(bodyCode))
                {
                    var lines = bodyCode.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var line in lines)
                    {
                        var cleanLine = line.Trim();
                        if (!cleanLine.StartsWith("return;") && !string.IsNullOrEmpty(cleanLine))
                        {
                            AppendLine(cleanLine);
                        }
                    }
                }
                AppendLine("return;");
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(bodyCode))
                {
                    AppendLine(bodyCode);
                }
                
                if (!bodyCode.TrimEnd().EndsWith(";"))
                {
                    var defaultValue = GetDefaultValue(returnType);
                    AppendLine($"return {defaultValue};");
                }
            }
        }
        catch (Exception ex)
        {
            AppendLine($"// 함수 생성 오류: {ex.Message}");
            if (returnType == "void")
            {
                AppendLine("return;");
            }
            else
            {
                var defaultValue = GetDefaultValue(returnType);
                AppendLine($"return {defaultValue};");
            }
        }
        
        Outdent();
        AppendLine("}");
        AppendLine();
    }
    
    /// <summary>
    /// Trait 시스템을 고려한 고급 타입 변환
    /// </summary>
    private string ConvertAdvancedType(string seilType)
    {
        // 사용자 정의 Struct 타입인지 확인
        if (_collectedStructs.ContainsKey(seilType))
        {
            return seilType;
        }
        
        // 기본 타입 변환
        return ConvertType(seilType);
    }
}