using SeilLang.Core.Ast;
using System.Text;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 표현식 처리 부분
/// </summary>
public sealed partial class CSharpCodeGenerator
{
    /// <summary>
    /// 표현식을 C# 코드로 변환
    /// </summary>
    private void GenerateExpressionCode(AstNode node, StringBuilder code)
    {
        switch (node)
        {
            case LiteralNode literal:
                GenerateLiteralCode(literal, code);
                break;
                
            case VariableNode variable:
                code.Append("GetVariable(\"");
                code.Append(EscapeString(variable.Name));
                code.Append("\")");
                break;
                
            case BinaryOperationNode binOp:
                GenerateBinaryOperationCode(binOp, code);
                break;
                
            case UnaryOperationNode unaryOp:
                GenerateUnaryOperationCode(unaryOp, code);
                break;
                
            case FunctionCallNode funcCall:
                GenerateFunctionCallCode(funcCall, code);
                break;
                
            case ConditionalExpressionNode condExpr:
                code.Append("(ConvertToBoolean(");
                GenerateExpressionCode(condExpr.Condition, code);
                code.Append(") ? ");
                GenerateExpressionCode(condExpr.ThenExpression, code);
                code.Append(" : ");
                GenerateExpressionCode(condExpr.ElseExpression, code);
                code.Append(")");
                break;
                
            case MatchExpressionNode matchExpr:
                GenerateMatchExpression(matchExpr, code);
                break;
                
            case ArrayLiteralNode arrayLiteral:
                code.Append("new object[] { ");
                for (int i = 0; i < arrayLiteral.Elements.Length; i++)
                {
                    if (i > 0) code.Append(", ");
                    GenerateExpressionCode(arrayLiteral.Elements[i], code);
                }
                code.Append(" }");
                break;
                
            case IndexAccessNode indexAccess:
                code.Append("GetElement(");
                GenerateExpressionCode(indexAccess.Object, code);
                code.Append(", ");
                GenerateExpressionCode(indexAccess.Index, code);
                code.Append(")");
                break;
                
            case SliceNode slice:
                code.Append("GetSlice(");
                GenerateExpressionCode(slice.Object, code);
                code.Append(", ");
                if (slice.Start != null)
                {
                    GenerateExpressionCode(slice.Start, code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(", ");
                if (slice.End != null)
                {
                    GenerateExpressionCode(slice.End, code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case DictionaryLiteralNode dictLiteral:
                code.Append("new Dictionary<object, object?> { ");
                for (int i = 0; i < dictLiteral.Entries.Length; i++)
                {
                    if (i > 0) code.Append(", ");
                    code.Append("{ ");
                    GenerateExpressionCode(dictLiteral.Entries[i].Key, code);
                    code.Append("!, ");
                    GenerateExpressionCode(dictLiteral.Entries[i].Value, code);
                    code.Append(" }");
                }
                code.Append(" }");
                break;
                
            default:
                code.Append("null");
                break;
        }
    }
    
    private void GenerateLiteralCode(LiteralNode literal, StringBuilder code)
    {
        switch (literal.Type)
        {
            case SeilType.String:
                code.Append("\"");
                code.Append(EscapeString(literal.Value?.ToString() ?? ""));
                code.Append("\"");
                break;
            case SeilType.Int:
                code.Append(literal.Value?.ToString() ?? "0");
                break;
            case SeilType.Float:
                var floatValue = literal.Value?.ToString() ?? "0.0";
                code.Append(floatValue);
                if (!floatValue.Contains('.'))
                {
                    code.Append(".0");
                }
                code.Append("d");
                break;
            case SeilType.Bool:
                code.Append((literal.Value?.ToString()?.ToLower()) == "true" ? "true" : "false");
                break;
            default:
                code.Append("null");
                break;
        }
    }
    
    private void GenerateBinaryOperationCode(BinaryOperationNode binOp, StringBuilder code)
    {
        switch (binOp.Operator)
        {
            case BinaryOperator.Add:
                // 덧셈은 타입에 따라 처리
                code.Append("AddValues(");
                GenerateExpressionCode(binOp.Left, code);
                code.Append(", ");
                GenerateExpressionCode(binOp.Right, code);
                code.Append(")");
                break;
                
            case BinaryOperator.And:
            case BinaryOperator.Or:
                code.Append("(ConvertToBoolean(");
                GenerateExpressionCode(binOp.Left, code);
                code.Append(") ");
                code.Append(GetCSharpOperator(binOp.Operator));
                code.Append(" ConvertToBoolean(");
                GenerateExpressionCode(binOp.Right, code);
                code.Append("))");
                break;
                
            case BinaryOperator.Equal:
            case BinaryOperator.NotEqual:
                code.Append("CompareValues(");
                GenerateExpressionCode(binOp.Left, code);
                code.Append(", ");
                GenerateExpressionCode(binOp.Right, code);
                code.Append(", \"");
                code.Append(binOp.Operator == BinaryOperator.Equal ? "==" : "!=");
                code.Append("\")");
                break;
                
            default:
                // 산술 연산
                code.Append("PerformArithmetic(");
                GenerateExpressionCode(binOp.Left, code);
                code.Append(", ");
                GenerateExpressionCode(binOp.Right, code);
                code.Append(", \"");
                code.Append(GetCSharpOperator(binOp.Operator));
                code.Append("\")");
                break;
        }
    }
    
    private void GenerateUnaryOperationCode(UnaryOperationNode unaryOp, StringBuilder code)
    {
        switch (unaryOp.Operator)
        {
            case UnaryOperator.Minus:
                code.Append("-(ConvertToDouble(");
                GenerateExpressionCode(unaryOp.Operand, code);
                code.Append("))");
                break;
                
            case UnaryOperator.Not:
                code.Append("(!ConvertToBoolean(");
                GenerateExpressionCode(unaryOp.Operand, code);
                code.Append("))");
                break;
                
            default:
                GenerateExpressionCode(unaryOp.Operand, code);
                break;
        }
    }
    
    private static string GetCSharpOperator(BinaryOperator op) => op switch
    {
        BinaryOperator.Add => "+",
        BinaryOperator.Subtract => "-",
        BinaryOperator.Multiply => "*",
        BinaryOperator.Divide => "/",
        BinaryOperator.Modulo => "%",
        BinaryOperator.Equal => "==",
        BinaryOperator.NotEqual => "!=",
        BinaryOperator.LessThan => "<",
        BinaryOperator.LessThanOrEqual => "<=",
        BinaryOperator.GreaterThan => ">",
        BinaryOperator.GreaterThanOrEqual => ">=",
        BinaryOperator.And => "&&",
        BinaryOperator.Or => "||",
        _ => "+"
    };
    
    private void GenerateMatchExpression(MatchExpressionNode matchExpr, StringBuilder code)
    {
        var matchVar = GenerateUniqueId();
        
        code.Append("((Func<object?>)(() => {");
        code.Append($" var {matchVar} = ");
        GenerateExpressionCode(matchExpr.Value, code);
        code.Append(";");
        
        for (int i = 0; i < matchExpr.Cases.Length; i++)
        {
            var matchCase = matchExpr.Cases[i];
            
            if (i == 0)
                code.Append(" if (");
            else
                code.Append(" else if (");
                
            GenerateMatchPattern(matchCase.Pattern, matchVar, code);
            code.Append(") { return ");
            GenerateExpressionCode(matchCase.Body, code);
            code.Append("; }");
        }
        
        code.Append(" return null; }))()");
    }
    
    private void GenerateMatchPattern(MatchPattern pattern, string matchVar, StringBuilder code)
    {
        switch (pattern)
        {
            case WildcardPattern:
                code.Append("true");
                break;
                
            case ValuePattern valuePattern:
                code.Append("CompareValues(");
                code.Append(matchVar);
                code.Append(", ");
                GenerateExpressionCode(valuePattern.Value, code);
                code.Append(", \"==\")");
                break;
                
            case RangePattern rangePattern:
                code.Append("(ConvertToDouble(");
                code.Append(matchVar);
                code.Append(") >= ConvertToDouble(");
                GenerateExpressionCode(rangePattern.Start, code);
                code.Append(") && ConvertToDouble(");
                code.Append(matchVar);
                code.Append(") < ConvertToDouble(");
                GenerateExpressionCode(rangePattern.End, code);
                code.Append("))");
                break;
                
            default:
                code.Append("false");
                break;
        }
    }
}