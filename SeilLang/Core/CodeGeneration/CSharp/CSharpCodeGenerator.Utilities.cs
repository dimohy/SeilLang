using SeilLang.Core.Ast;
using SeilLang.Core.Interfaces;
using SeilLang.Core.Traits;
using System.Text;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 Visitor 패턴 구현
/// </summary>
public sealed partial class CSharpCodeGenerator : IAstVisitor<string>
{
    public string VisitLiteral(LiteralNode literal)
    {
        return literal.Type switch
        {
            SeilType.Int => literal.Value?.ToString() ?? "0",
            SeilType.Float => $"{literal.Value}",
            SeilType.String => $"\"{EscapeString(literal.Value?.ToString() ?? "")}\"",
            SeilType.Bool => literal.Value?.ToString()?.ToLowerInvariant() ?? "false",
            _ => literal.Value?.ToString() ?? "null"
        };
    }
    
    public string VisitVariable(VariableNode variable)
    {
        var varName = variable.Name;
        
        // 구조체 내부에서 필드 접근시 this. 접두사 추가
        // 알려진 구조체 필드들을 하드코딩으로 처리 (임시 방법)
        var structFields = new HashSet<string> 
        { 
            "name", "age", "category", "price", "radius", "width", "height", 
            "title", "author", "pages", "director", "duration", "rating" 
        };
        
        if (structFields.Contains(varName))
        {
            return $"this.{varName}";
        }
        
        return varName;
    }
    
    public string VisitBinaryOperation(BinaryOperationNode binaryOp)
    {
        var left = binaryOp.Left.Accept(this);
        var right = binaryOp.Right.Accept(this);
        
        switch (binaryOp.Operator)
        {
            case BinaryOperator.Add:
                // 문자열 연결 처리 개선
                return $"SeilBuiltins.Add({left}, {right})";
                
            case BinaryOperator.Subtract:
                return $"SeilBuiltins.Subtract({left}, {right})";
                
            case BinaryOperator.Multiply:
                return $"SeilBuiltins.Multiply({left}, {right})";
                
            case BinaryOperator.Divide:
                return $"SeilBuiltins.Divide({left}, {right})";
                
            case BinaryOperator.Modulo:
                return $"SeilBuiltins.Modulo({left}, {right})";
                
            case BinaryOperator.Equal:
                return $"SeilBuiltins.Equal({left}, {right})";
                
            case BinaryOperator.NotEqual:
                return $"SeilBuiltins.NotEqual({left}, {right})";
                
            case BinaryOperator.LessThan:
                return $"SeilBuiltins.LessThan({left}, {right})";
                
            case BinaryOperator.LessThanOrEqual:
                return $"SeilBuiltins.LessThanOrEqual({left}, {right})";
                
            case BinaryOperator.GreaterThan:
                return $"SeilBuiltins.GreaterThan({left}, {right})";
                
            case BinaryOperator.GreaterThanOrEqual:
                return $"SeilBuiltins.GreaterThanOrEqual({left}, {right})";
                
            case BinaryOperator.And:
                return $"SeilBuiltins.ToBoolean({left}) && SeilBuiltins.ToBoolean({right})";
                
            case BinaryOperator.Or:
                return $"SeilBuiltins.ToBoolean({left}) || SeilBuiltins.ToBoolean({right})";
                
            default:
                return $"({left} + {right})"; // 기본은 덧셈으로 처리
        }
    }
    
    private static string GetOperatorSymbol(BinaryOperator op)
    {
        return op switch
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
    }
    
    public string VisitUnaryOperation(UnaryOperationNode unaryOp)
    {
        var operand = unaryOp.Operand.Accept(this);
        
        var op = unaryOp.Operator switch
        {
            UnaryOperator.Not => "!",
            UnaryOperator.Minus => "-",
            _ => unaryOp.Operator.ToString()
        };
        
        return $"({op}{operand})";
    }
    
    public string VisitFunctionCall(FunctionCallNode funcCall)
    {
        var functionName = funcCall.FunctionName;
        var args = funcCall.Arguments.Select(arg => {
            var argCode = arg.Accept(this);
            // 사용자 정의 함수 호출시 숫자 연산 결과만 변환
            if (functionName != "print" && !functionName.StartsWith("input") && 
                !functionName.StartsWith("len") && !functionName.StartsWith("push") && 
                !functionName.StartsWith("pop") && !functionName.StartsWith("range") && 
                !functionName.StartsWith("parse") &&
                (argCode.StartsWith("SeilBuiltins.Subtract") || argCode.StartsWith("SeilBuiltins.Multiply") || argCode.StartsWith("SeilBuiltins.Divide")))
            {
                return $"Convert.ToInt32({argCode})";
            }
            return argCode;
        });
        
        var argsStr = string.Join(", ", args);
        
        // 구조체 생성자 호출 감지 개선 (대문자로 시작하는 식별자이고 일반 함수가 아닌 경우)
        if (char.IsUpper(functionName[0]) && !IsBuiltinFunction(functionName))
        {
            return $"new {functionName}({argsStr})";
        }
        
        // 알려진 Trait 메서드들을 감지 (첫 번째 인수가 있는 경우 인스턴스 메서드로 변환)
        var traitMethods = new HashSet<string> 
        { 
            "display", "add", "multiply", "draw", "getArea", "toString" 
        };
        
        if (traitMethods.Contains(functionName) && funcCall.Arguments.Length > 0)
        {
            var firstArg = args.First();
            var remainingArgs = args.Skip(1);
            if (remainingArgs.Any())
            {
                return $"{firstArg}.{functionName}({string.Join(", ", remainingArgs)})";
            }
            else
            {
                return $"{firstArg}.{functionName}()";
            }
        }
        
        // 내장 함수 매핑
        return functionName switch
        {
            "print" => $"SeilBuiltins.Print({argsStr})",
            "input" => $"SeilBuiltins.Input({argsStr})",
            "input_int" => $"SeilBuiltins.InputInt({argsStr})",
            "input_float" => $"SeilBuiltins.InputFloat({argsStr})",
            "input_bool" => $"SeilBuiltins.InputBool({argsStr})",
            "input_choice" => $"SeilBuiltins.InputChoice({argsStr})",
            "input_password" => $"SeilBuiltins.InputPassword({argsStr})",
            "input_multiline" => $"SeilBuiltins.InputMultiline({argsStr})",
            "len" => $"SeilBuiltins.Len({argsStr})",
            "push" => $"SeilBuiltins.Push({argsStr})",
            "pop" => $"SeilBuiltins.Pop({argsStr})",
            "range" => $"SeilBuiltins.Range({argsStr})",
            "parse_int" => $"SeilBuiltins.ParseInt({argsStr})",
            "parse_float" => $"SeilBuiltins.ParseFloat({argsStr})",
            "parse_bool" => $"SeilBuiltins.ParseBool({argsStr})",
            "dict" => $"new Dictionary<string, object>()",
            _ => $"{functionName}({argsStr})"
        };
    }
    
    private static bool IsBuiltinFunction(string functionName)
    {
        var builtins = new HashSet<string>
        {
            "print", "input", "input_int", "input_float", "input_bool", 
            "input_choice", "input_password", "input_multiline",
            "len", "push", "pop", "range", "parse_int", "parse_float", "parse_bool",
            "dict", "array", "keys", "values", "has_key", "remove", "enumerate", "repeat"
        };
        return builtins.Contains(functionName);
    }
    
    public string VisitMemberAccess(MemberAccessNode memberAccess)
    {
        var obj = memberAccess.Object.Accept(this);
        
        // self를 this로 변환
        if (obj == "self")
        {
            obj = "this";
        }
        
        return $"{obj}.{memberAccess.MemberName}";
    }
    
    public string VisitMethodCall(MethodCallNode methodCall)
    {
        var obj = methodCall.Object.Accept(this);
        var args = string.Join(", ", methodCall.Arguments.Select(arg => arg.Accept(this)));
        
        // self를 this로 변환
        if (obj == "self")
        {
            obj = "this";
        }
        
        var methodName = methodCall.MethodName;
        
        // 메서드 호출을 인스턴스 메서드로 처리
        if (args.Length > 0)
        {
            return $"{obj}.{methodName}({args})";
        }
        else
        {
            return $"{obj}.{methodName}()";
        }
    }
    
    public string VisitFunctionDeclaration(FunctionDeclarationNode funcDecl)
    {
        // 별도 처리됨
        return string.Empty;
    }
    
    public string VisitVariableDeclaration(VariableDeclarationNode varDecl)
    {
        if (varDecl.InitialValue != null)
        {
            var initialValue = varDecl.InitialValue.Accept(this);
            return $"var {varDecl.Name} = {initialValue}";
        }
        else
        {
            return $"object {varDecl.Name} = null";
        }
    }
    
    public string VisitAssignment(AssignmentNode assignment)
    {
        var value = assignment.Value.Accept(this);
        
        // 단순히 값만 할당
        return $"{assignment.VariableName} = {value}";
    }
    
    public string VisitIfStatement(IfStatementNode ifStmt)
    {
        var condition = ifStmt.Condition.Accept(this);
        var thenBlock = ifStmt.ThenBlock.Accept(this);
        
        var result = $"if ({condition})" + Environment.NewLine + "{" + Environment.NewLine + 
                    IndentBlock(thenBlock) + Environment.NewLine + "}";
        
        if (ifStmt.ElseBlock != null)
        {
            var elseBlock = ifStmt.ElseBlock.Accept(this);
            result += Environment.NewLine + "else" + Environment.NewLine + "{" + Environment.NewLine + 
                     IndentBlock(elseBlock) + Environment.NewLine + "}";
        }
        
        return result;
    }
    
    public string VisitForLoop(ForLoopNode forLoop)
    {
        var start = forLoop.Start.Accept(this);
        var end = forLoop.End.Accept(this);
        var body = forLoop.Body.Accept(this);
        
        // start와 end가 SeilBuiltins 호출인 경우 int로 변환
        if (start.StartsWith("SeilBuiltins."))
        {
            start = $"Convert.ToInt32({start})";
        }
        if (end.StartsWith("SeilBuiltins."))
        {
            end = $"Convert.ToInt32({end})";
        }
        
        return $"for (var {forLoop.Variable} = {start}; {forLoop.Variable} < {end}; {forLoop.Variable}++)" + 
               Environment.NewLine + "{" + Environment.NewLine + 
               IndentBlock(body) + Environment.NewLine + "}";
    }
    
    public string VisitForInLoop(ForInLoopNode forInLoop)
    {
        var iterable = forInLoop.Iterable.Accept(this);
        var body = forInLoop.Body.Accept(this);
        
        // range 함수 호출인지 확인
        if (iterable.StartsWith("SeilBuiltins.Range"))
        {
            return $"foreach (var {forInLoop.Variable} in {iterable})" + 
                   Environment.NewLine + "{" + Environment.NewLine + 
                   IndentBlock(body) + Environment.NewLine + "}";
        }
        else
        {
            return $"foreach (var {forInLoop.Variable} in {iterable})" + 
                   Environment.NewLine + "{" + Environment.NewLine + 
                   IndentBlock(body) + Environment.NewLine + "}";
        }
    }
    
    public string VisitWhileLoop(WhileLoopNode whileLoop)
    {
        var condition = whileLoop.Condition.Accept(this);
        var body = whileLoop.Body.Accept(this);
        
        return $"while ({condition})" + Environment.NewLine + "{" + Environment.NewLine + 
               IndentBlock(body) + Environment.NewLine + "}";
    }
    
    public string VisitMatchExpression(MatchExpressionNode match)
    {
        var value = match.Value.Accept(this);
        var switchCases = new List<string>();
        
        foreach (var matchCase in match.Cases)
        {
            var body = matchCase.Body.Accept(this);
            
            if (matchCase.Pattern is WildcardPattern)
            {
                switchCases.Add($"_ => {body}");
            }
            else if (matchCase.Pattern is RangePattern rangePattern)
            {
                var start = rangePattern.Start.Accept(this);
                var end = rangePattern.End.Accept(this);
                // 범위 패턴: when 조건 사용
                switchCases.Add($"var x when x >= {start} && x < {end} => {body}");
            }
            else if (matchCase.Pattern is ValuePattern valuePattern)
            {
                var pattern = valuePattern.Value.Accept(this);
                switchCases.Add($"{pattern} => {body}");
            }
            else
            {
                // 일반 패턴
                var pattern = ConvertMatchPattern(matchCase.Pattern);
                switchCases.Add($"{pattern} => {body}");
            }
        }
        
        var cases = string.Join("," + Environment.NewLine + "    ", switchCases);
        return $"({value}) switch" + Environment.NewLine + "{" + Environment.NewLine + "    " + cases + Environment.NewLine + "}";
    }
    
    public string VisitRangePattern(RangePatternNode rangePattern)
    {
        var start = rangePattern.Start.Accept(this);
        var end = rangePattern.End.Accept(this);
        return $">= {start} and < {end}";
    }
    
    public string VisitConditionalExpression(ConditionalExpressionNode conditional)
    {
        var condition = conditional.Condition.Accept(this);
        var thenExpr = conditional.ThenExpression.Accept(this);
        var elseExpr = conditional.ElseExpression.Accept(this);
        
        return $"({condition} ? {thenExpr} : {elseExpr})";
    }
    
    public string VisitBlock(BlockNode block)
    {
        var statements = new List<string>();
        
        foreach (var statement in block.Statements)
        {
            var code = statement.Accept(this);
            if (!string.IsNullOrEmpty(code))
            {
                // 구문이 이미 세미콜론으로 끝나는지 확인
                var trimmedCode = code.TrimEnd();
                if (!trimmedCode.EndsWith(";") && !trimmedCode.EndsWith("}"))
                {
                    statements.Add(trimmedCode + ";");
                }
                else
                {
                    statements.Add(trimmedCode);
                }
            }
        }
        
        return string.Join(Environment.NewLine, statements);
    }
    
    public string VisitReturn(ReturnNode returnNode)
    {
        if (returnNode.Value != null)
        {
            var value = returnNode.Value.Accept(this);
            
            // 숫자 연산 결과만 변환 (문자열 연결은 제외)
            if (value.StartsWith("SeilBuiltins.Subtract") || value.StartsWith("SeilBuiltins.Multiply") || value.StartsWith("SeilBuiltins.Divide"))
            {
                return $"return Convert.ToInt32({value});";
            }
            
            return $"return {value};";
        }
        return "return;";
    }
    
    public string VisitArrayLiteral(ArrayLiteralNode arrayLit)
    {
        var elements = string.Join(", ", arrayLit.Elements.Select(elem => elem.Accept(this)));
        return $"new List<object> {{ {elements} }}";
    }
    
    public string VisitDictionaryLiteral(DictionaryLiteralNode dictLit)
    {
        var entries = dictLit.Entries.Select(e => $"{{ {e.Key.Accept(this)}, {e.Value.Accept(this)} }}");
        var entriesStr = string.Join(", ", entries);
        return $"new Dictionary<string, object> {{ {entriesStr} }}";
    }
    
    public string VisitIndexAccess(IndexAccessNode indexAccess)
    {
        var obj = indexAccess.Object.Accept(this);
        var index = indexAccess.Index.Accept(this);
        return $"{obj}[{index}]";
    }
    
    public string VisitIndexAssignment(IndexAssignmentNode indexAssignment)
    {
        var obj = indexAssignment.Object.Accept(this);
        var index = indexAssignment.Index.Accept(this);
        var value = indexAssignment.Value.Accept(this);
        return $"{obj}[{index}] = {value};";
    }
    
    public string VisitSlice(SliceNode slice)
    {
        var obj = slice.Object.Accept(this);
        var start = slice.Start?.Accept(this) ?? "0";
        var end = slice.End?.Accept(this) ?? $"{obj}.Count";
        
        return $"{obj}.GetRange({start}, {end} - {start})";
    }
    
    public string VisitInterpolatedString(InterpolatedStringNode interpolatedString)
    {
        // 보간 문자열을 C# string interpolation으로 변환
        var parts = new List<string>();
        
        foreach (var part in interpolatedString.Parts)
        {
            switch (part)
            {
                case InterpolatedStringText text:
                    parts.Add(EscapeString(text.Text));
                    break;
                case InterpolatedStringExpression expr:
                    var exprCode = expr.Expression.Accept(this);
                    parts.Add($"{{{exprCode}}}");
                    break;
            }
        }
        
        return $"$\"{string.Join("", parts)}\"";
    }
    
    public string VisitTraitDeclaration(TraitDeclarationNode traitDecl)
    {
        // Trait 선언은 메인 코드에서 제외됨
        return string.Empty;
    }
    
    public string VisitTraitImplementation(TraitImplementationNode traitImpl)
    {
        // Trait 구현은 메인 코드에서 제외됨  
        return string.Empty;
    }
    
    public string VisitStructDeclaration(StructDeclarationNode structDecl)
    {
        // Struct 선언은 메인 코드에서 제외됨
        return string.Empty;
    }
    
    public string VisitSelfType(SelfTypeNode selfType)
    {
        // Trait 구현에서는 this를 참조
        return "this";
    }
    
    public string VisitTraitMethodCall(TraitMethodCallNode traitMethodCall)
    {
        var target = traitMethodCall.Target.Accept(this);
        var args = string.Join(", ", traitMethodCall.Arguments.Select(arg => arg.Accept(this)));
        return $"(({traitMethodCall.TraitName}){target}).{traitMethodCall.MethodName}({args})";
    }
    
    private string ConvertMatchPattern(MatchPattern pattern)
    {
        return pattern switch
        {
            ValuePattern valuePattern => valuePattern.Value.Accept(this),
            RangePattern rangePattern => $">= {rangePattern.Start.Accept(this)} and <= {rangePattern.End.Accept(this)}",
            WildcardPattern => "_",
            _ => throw new NotSupportedException($"지원되지 않는 패턴: {pattern.GetType().Name}")
        };
    }
    
    private string IndentBlock(string block)
    {
        if (string.IsNullOrEmpty(block)) return "";
        
        var lines = block.Split(new[] { Environment.NewLine, "\r\n", "\n" }, StringSplitOptions.None);
        return string.Join(Environment.NewLine, lines.Select(line => "    " + line));
    }
    
    private string EscapeString(string str)
    {
        return str.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t");
    }
}