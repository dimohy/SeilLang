using SeilLang.Core.Ast;
using System.Text;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 함수 호출 처리 부분
/// </summary>
public sealed partial class CSharpCodeGenerator
{
    private void GenerateFunctionCallCode(FunctionCallNode funcCall, StringBuilder code)
    {
        switch (funcCall.FunctionName)
        {
            case "print":
                code.Append("Console.WriteLine(ConvertToString(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"\"");
                }
                code.Append("))");
                break;
                
            case "len":
                code.Append("GetLength(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case "push":
                code.Append("PushToArray(");
                if (funcCall.Arguments.Length >= 2)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                    code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[1], code);
                }
                else
                {
                    code.Append("null, null");
                }
                code.Append(")");
                break;
                
            case "pop":
                code.Append("PopFromArray(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case "array":
                code.Append("CreateEmptyArray()");
                break;
                
            case "dict":
                code.Append("CreateEmptyDictionary()");
                break;
                
            case "has_key":
                code.Append("HasDictionaryKey(");
                if (funcCall.Arguments.Length >= 2)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                    code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[1], code);
                }
                else
                {
                    code.Append("null, null");
                }
                code.Append(")");
                break;
                
            case "keys":
                code.Append("GetDictionaryKeys(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case "values":
                code.Append("GetDictionaryValues(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case "keys_only":
                code.Append("GetDictionaryKeys(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case "values_only":
                code.Append("GetDictionaryValues(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case "remove":
                code.Append("RemoveFromDictionary(");
                if (funcCall.Arguments.Length >= 2)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                    code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[1], code);
                }
                else
                {
                    code.Append("null, null");
                }
                code.Append(")");
                break;
                
            case "range":
                code.Append("CreateRange(");
                for (int i = 0; i < funcCall.Arguments.Length; i++)
                {
                    if (i > 0) code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[i], code);
                }
                // range 함수는 1-3개의 인수를 받을 수 있음
                while (funcCall.Arguments.Length + (3 - funcCall.Arguments.Length) < 3)
                {
                    code.Append(", null");
                }
                code.Append(")");
                break;
                
            case "enumerate":
                code.Append("EnumerateCollection(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("null");
                }
                code.Append(")");
                break;
                
            case "repeat":
                code.Append("RepeatValue(");
                if (funcCall.Arguments.Length >= 2)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                    code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[1], code);
                }
                else
                {
                    code.Append("null, 0");
                }
                code.Append(")");
                break;
                
            case "input":
                code.Append("GetUserInput(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"입력: \"");
                }
                code.Append(")");
                break;
                
            case "input_int":
                code.Append("GetUserInputInt(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"숫자 입력: \"");
                }
                code.Append(")");
                break;
                
            case "input_float":
                code.Append("GetUserInputFloat(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"실수 입력: \"");
                }
                code.Append(")");
                break;
                
            case "input_bool":
                code.Append("GetUserInputBool(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"참/거짓 입력 (y/n): \"");
                }
                code.Append(")");
                break;
                
            case "input_choice":
                code.Append("GetUserInputChoice(");
                if (funcCall.Arguments.Length >= 2)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                    code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[1], code);
                }
                else
                {
                    code.Append("new object[0], \"선택하세요: \"");
                }
                code.Append(")");
                break;
                
            case "input_password":
                code.Append("GetUserInputPassword(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"비밀번호: \"");
                }
                code.Append(")");
                break;
                
            case "input_multiline":
                code.Append("GetUserInputMultiline(");
                if (funcCall.Arguments.Length >= 2)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                    code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[1], code);
                }
                else if (funcCall.Arguments.Length == 1)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                    code.Append(", \"END\"");
                }
                else
                {
                    code.Append("\"여러 줄을 입력하세요 (빈 줄로 종료):\", \"\"");
                }
                code.Append(")");
                break;
                
            case "parse_int":
                code.Append("ParseInt(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"0\"");
                }
                code.Append(")");
                break;
                
            case "parse_float":
                code.Append("ParseFloat(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"0.0\"");
                }
                code.Append(")");
                break;
                
            case "parse_bool":
                code.Append("ParseBool(");
                if (funcCall.Arguments.Length > 0)
                {
                    GenerateExpressionCode(funcCall.Arguments[0], code);
                }
                else
                {
                    code.Append("\"false\"");
                }
                code.Append(")");
                break;
                
            default:
                code.Append("CallFunction(\"");
                code.Append(EscapeString(funcCall.FunctionName));
                code.Append("\", new object?[] { ");
                
                for (int i = 0; i < funcCall.Arguments.Length; i++)
                {
                    if (i > 0) code.Append(", ");
                    GenerateExpressionCode(funcCall.Arguments[i], code);
                }
                
                code.Append(" })");
                break;
        }
    }
}