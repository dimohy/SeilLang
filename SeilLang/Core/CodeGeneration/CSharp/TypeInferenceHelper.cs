using SeilLang.Core.Ast;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// AST 노드에서 타입을 추론하는 헬퍼 클래스
/// </summary>
public sealed class TypeInferenceHelper
{
    /// <summary>
    /// AST 노드에서 Seil 타입을 추론
    /// </summary>
    public string InferType(AstNode? node)
    {
        if (node == null) return "object";
        
        return node switch
        {
            LiteralNode literal => ConvertSeilTypeToString(literal.Type),
            VariableNode => "auto", // 컨텍스트에서 결정
            BinaryOperationNode binaryOp => InferBinaryOperationType(binaryOp),
            UnaryOperationNode unaryOp => InferUnaryOperationType(unaryOp),
            FunctionCallNode funcCall => InferFunctionCallType(funcCall),
            ArrayLiteralNode => "array",
            DictionaryLiteralNode => "dict",
            IndexAccessNode => "auto", // 배열 타입에 따라 결정
            SliceNode => "array",
            ConditionalExpressionNode conditional => InferConditionalType(conditional),
            MatchExpressionNode => "auto", // 케이스들의 공통 타입
            _ => "object"
        };
    }
    
    /// <summary>
    /// SeilType enum을 문자열로 변환
    /// </summary>
    public string ConvertSeilTypeToString(SeilType type)
    {
        return type switch
        {
            SeilType.Int => "int",
            SeilType.Float => "float",
            SeilType.String => "string",
            SeilType.Bool => "bool",
            SeilType.Array => "array",
            SeilType.Dict => "dict",
            SeilType.Void => "void",
            SeilType.Any => "object",
            _ => "object"
        };
    }
    
    /// <summary>
    /// 이진 연산의 결과 타입 추론
    /// </summary>
    private string InferBinaryOperationType(BinaryOperationNode binaryOp)
    {
        var leftType = InferType(binaryOp.Left);
        var rightType = InferType(binaryOp.Right);
        
        return binaryOp.Operator switch
        {
            BinaryOperator.Add => InferArithmeticType(leftType, rightType, allowStringConcat: true),
            BinaryOperator.Subtract or BinaryOperator.Multiply or BinaryOperator.Divide or BinaryOperator.Modulo => InferArithmeticType(leftType, rightType),
            BinaryOperator.Equal or BinaryOperator.NotEqual or BinaryOperator.LessThan or BinaryOperator.LessThanOrEqual or BinaryOperator.GreaterThan or BinaryOperator.GreaterThanOrEqual => "bool",
            BinaryOperator.And or BinaryOperator.Or => "bool",
            _ => "object"
        };
    }
    
    /// <summary>
    /// 단항 연산의 결과 타입 추론
    /// </summary>
    private string InferUnaryOperationType(UnaryOperationNode unaryOp)
    {
        var operandType = InferType(unaryOp.Operand);
        
        return unaryOp.Operator switch
        {
            UnaryOperator.Not => "bool",
            UnaryOperator.Minus => operandType is "int" or "float" ? operandType : "int",
            _ => operandType
        };
    }
    
    /// <summary>
    /// 함수 호출의 결과 타입 추론
    /// </summary>
    private string InferFunctionCallType(FunctionCallNode funcCall)
    {
        return funcCall.FunctionName switch
        {
            "print" => "void",
            "input" => "string",
            "input_int" => "int",
            "input_float" => "float",
            "input_bool" => "bool",
            "len" => "int",
            "push" => "void",
            "pop" => "auto", // 컬렉션 타입에 따라 결정
            "range" => "array",
            "parse_int" => "int",
            "parse_float" => "float",
            "parse_bool" => "bool",
            "keys" => "array",
            "values" => "array",
            "has_key" => "bool",
            "remove" => "void",
            "array" => "array",
            "dict" => "dict",
            "enumerate" => "array",
            "keys_only" => "array",
            "values_only" => "array",
            "repeat" => "array",
            _ => "auto" // 사용자 정의 함수
        };
    }
    
    /// <summary>
    /// 조건부 표현식의 타입 추론
    /// </summary>
    private string InferConditionalType(ConditionalExpressionNode conditional)
    {
        var thenType = InferType(conditional.ThenExpression);
        var elseType = InferType(conditional.ElseExpression);
        
        // 같은 타입이면 그 타입 반환
        if (thenType == elseType)
        {
            return thenType;
        }
        
        // 숫자 타입들 간의 승격
        if (IsNumericType(thenType) && IsNumericType(elseType))
        {
            return PromoteNumericTypes(thenType, elseType);
        }
        
        // 다른 타입이면 object
        return "object";
    }
    
    /// <summary>
    /// 산술 연산의 결과 타입 추론
    /// </summary>
    private string InferArithmeticType(string leftType, string rightType, bool allowStringConcat = false)
    {
        // 문자열 연결
        if (allowStringConcat && (leftType == "string" || rightType == "string"))
        {
            return "string";
        }
        
        // 숫자 타입 승격
        if (IsNumericType(leftType) && IsNumericType(rightType))
        {
            return PromoteNumericTypes(leftType, rightType);
        }
        
        // 한쪽이 숫자가 아니면 object
        return "object";
    }
    
    /// <summary>
    /// 숫자 타입인지 확인
    /// </summary>
    private bool IsNumericType(string type)
    {
        return type is "int" or "float";
    }
    
    /// <summary>
    /// 숫자 타입들을 공통 타입으로 승격
    /// </summary>
    private string PromoteNumericTypes(string type1, string type2)
    {
        // float가 있으면 float로 승격
        if (type1 == "float" || type2 == "float")
        {
            return "float";
        }
        
        // 둘 다 int면 int
        if (type1 == "int" && type2 == "int")
        {
            return "int";
        }
        
        // 기본값
        return "object";
    }
    
    /// <summary>
    /// C# 타입으로 변환
    /// </summary>
    public string ConvertToCSharpType(string seilType)
    {
        return seilType switch
        {
            "int" => "int",
            "float" => "double",
            "string" => "string",
            "bool" => "bool",
            "array" => "List<object>",
            "dict" => "Dictionary<string, object>",
            "void" => "void",
            "auto" => "var",
            _ => "object"
        };
    }
    
    /// <summary>
    /// 기본값 생성
    /// </summary>
    public string GetDefaultValue(string seilType)
    {
        return seilType switch
        {
            "int" => "0",
            "float" => "0.0",
            "string" => "string.Empty",
            "bool" => "false",
            "array" => "new List<object>()",
            "dict" => "new Dictionary<string, object>()",
            _ => "null"
        };
    }
}