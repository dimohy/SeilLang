using SeilLang.Core.Ast;
using System.Text;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 AST 노드 처리 부분
/// </summary>
public sealed partial class CSharpCodeGenerator
{
    private int _uniqueIdCounter = 0;
    
    /// <summary>
    /// 고유한 식별자 생성
    /// </summary>
    private string GenerateUniqueId() => $"_temp_{++_uniqueIdCounter}";
    
    /// <summary>
    /// AST 노드를 C# 코드로 변환
    /// </summary>
    private void GenerateNodeCode(AstNode node, StringBuilder code, string indent)
    {
        switch (node)
        {
            case BlockNode block:
                foreach (var statement in block.Statements)
                {
                    GenerateNodeCode(statement, code, indent);
                }
                break;
                
            case FunctionCallNode funcCall when funcCall.FunctionName == "print":
                code.Append(indent);
                code.Append("Console.WriteLine(ConvertToString(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"\"");
                }
                code.AppendLine("));");
                break;
                
            case VariableDeclarationNode varDecl:
                code.Append(indent);
                code.Append("_variables[\"");
                code.Append(EscapeString(varDecl.Name));
                code.Append("\"] = ");
                if (varDecl.InitialValue != null)
                {
                    GenerateExpressionCode(varDecl.InitialValue, code);
                }
                else
                {
                    code.Append("null");
                }
                code.AppendLine(";");
                break;
                
            case AssignmentNode assignment:
                code.Append(indent);
                code.Append("_variables[\"");
                code.Append(EscapeString(assignment.VariableName));
                code.Append("\"] = ");
                GenerateExpressionCode(assignment.Value, code);
                code.AppendLine(";");
                break;
                
            case FunctionDeclarationNode funcDecl:
                GenerateFunctionDeclaration(funcDecl, code, indent);
                break;
                
            case IfStatementNode ifStmt:
                GenerateIfStatement(ifStmt, code, indent);
                break;
                
            case ForLoopNode forLoop:
                GenerateForLoop(forLoop, code, indent);
                break;
                
            case ForInLoopNode forInLoop:
                GenerateForInLoop(forInLoop, code, indent);
                break;
                
            case WhileLoopNode whileLoop:
                GenerateWhileLoop(whileLoop, code, indent);
                break;
                
            case ReturnNode returnNode:
                GenerateReturnStatement(returnNode, code, indent);
                break;
                
            case IndexAssignmentNode indexAssignment:
                GenerateIndexAssignment(indexAssignment, code, indent);
                break;
                
            case FunctionCallNode funcCall:
                // 다른 함수 호출 (print가 아닌)
                code.Append(indent);
                GenerateFunctionCallCode(funcCall, code);
                code.AppendLine(";");
                break;
                
            default:
                // 기타 표현식 - 단독으로 실행될 수 있는 표현식들
                code.Append(indent);
                GenerateExpressionCode(node, code);
                code.AppendLine(";");
                break;
        }
    }
    
    private void GenerateFunctionDeclaration(FunctionDeclarationNode funcDecl, StringBuilder code, string indent)
    {
        code.Append(indent);
        code.Append("_functions[\"");
        code.Append(EscapeString(funcDecl.Name));
        code.AppendLine("\"] = (args) =>");
        code.Append(indent);
        code.AppendLine("{");
        
        // 매개변수 설정
        for (int i = 0; i < funcDecl.Parameters.Length; i++)
        {
            code.Append(indent);
            code.Append("    _variables[\"");
            code.Append(EscapeString(funcDecl.Parameters[i].Name));
            code.Append("\"] = args.Length > ");
            code.Append(i);
            code.Append(" ? args[");
            code.Append(i);
            code.AppendLine("] : null;");
        }
        
        // 함수 본문
        code.Append(indent);
        code.AppendLine("    object? returnValue = null;");
        
        GenerateNodeCode(funcDecl.Body, code, indent + "    ");
        
        code.Append(indent);
        code.AppendLine("    return returnValue;");
        code.Append(indent);
        code.AppendLine("};");
    }
    
    private void GenerateIfStatement(IfStatementNode ifStmt, StringBuilder code, string indent)
    {
        code.Append(indent);
        code.Append("if (ConvertToBoolean(");
        GenerateExpressionCode(ifStmt.Condition, code);
        code.AppendLine("))");
        code.Append(indent);
        code.AppendLine("{");
        
        GenerateNodeCode(ifStmt.ThenBlock, code, indent + "    ");
        
        code.Append(indent);
        code.AppendLine("}");
        
        if (ifStmt.ElseBlock != null)
        {
            code.Append(indent);
            code.AppendLine("else");
            code.Append(indent);
            code.AppendLine("{");
            
            GenerateNodeCode(ifStmt.ElseBlock, code, indent + "    ");
            
            code.Append(indent);
            code.AppendLine("}");
        }
    }
    
    private void GenerateForLoop(ForLoopNode forLoop, StringBuilder code, string indent)
    {
        code.Append(indent);
        code.Append("for (int ");
        code.Append(forLoop.Variable);
        code.Append(" = ConvertToInt32(");
        GenerateExpressionCode(forLoop.Start, code);
        code.Append("); ");
        code.Append(forLoop.Variable);
        code.Append(" < ConvertToInt32(");
        GenerateExpressionCode(forLoop.End, code);
        code.Append("); ");
        code.Append(forLoop.Variable);
        code.AppendLine("++)");
        code.Append(indent);
        code.AppendLine("{");
        
        code.Append(indent);
        code.Append("    _variables[\"");
        code.Append(EscapeString(forLoop.Variable));
        code.Append("\"] = ");
        code.Append(forLoop.Variable);
        code.AppendLine(";");
        
        GenerateNodeCode(forLoop.Body, code, indent + "    ");
        
        code.Append(indent);
        code.AppendLine("}");
    }
    
    private void GenerateForInLoop(ForInLoopNode forInLoop, StringBuilder code, string indent)
    {
        var collectionVar = GenerateUniqueId();
        var itemVar = GenerateUniqueId();
        
        code.Append(indent);
        code.AppendLine("{");
        code.Append(indent);
        code.Append("    var ");
        code.Append(collectionVar);
        code.Append(" = ");
        GenerateExpressionCode(forInLoop.Iterable, code);
        code.AppendLine(";");
        
        // ConvertForIteration 헬퍼 메서드 사용
        code.Append(indent);
        code.Append("    foreach (var ");
        code.Append(itemVar);
        code.Append(" in ConvertForIteration(");
        code.Append(collectionVar);
        code.AppendLine("))");
        code.Append(indent);
        code.AppendLine("    {");
        
        code.Append(indent);
        code.Append("        _variables[\"");
        code.Append(EscapeString(forInLoop.Variable));
        code.Append("\"] = ");
        code.Append(itemVar);
        code.AppendLine(";");
        
        GenerateNodeCode(forInLoop.Body, code, indent + "        ");
        
        code.Append(indent);
        code.AppendLine("    }");
        code.Append(indent);
        code.AppendLine("}");
    }
    
    private void GenerateWhileLoop(WhileLoopNode whileLoop, StringBuilder code, string indent)
    {
        code.Append(indent);
        code.Append("while (ConvertToBoolean(");
        GenerateExpressionCode(whileLoop.Condition, code);
        code.AppendLine("))");
        code.Append(indent);
        code.AppendLine("{");
        
        GenerateNodeCode(whileLoop.Body, code, indent + "    ");
        
        code.Append(indent);
        code.AppendLine("}");
    }
    
    private void GenerateReturnStatement(ReturnNode returnNode, StringBuilder code, string indent)
    {
        code.Append(indent);
        code.Append("returnValue = ");
        if (returnNode.Value != null)
        {
            GenerateExpressionCode(returnNode.Value, code);
        }
        else
        {
            code.Append("null");
        }
        code.AppendLine(";");
        
        code.Append(indent);
        code.AppendLine("return returnValue;");
    }
    
    private void GenerateIndexAssignment(IndexAssignmentNode indexAssignment, StringBuilder code, string indent)
    {
        code.Append(indent);
        code.Append("SetElement(");
        GenerateExpressionCode(indexAssignment.Object, code);
        code.Append(", ");
        GenerateExpressionCode(indexAssignment.Index, code);
        code.Append(", ");
        GenerateExpressionCode(indexAssignment.Value, code);
        code.AppendLine(");");
    }
}