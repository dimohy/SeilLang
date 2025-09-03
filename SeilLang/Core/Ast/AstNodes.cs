using SeilLang.Core.Interfaces;

namespace SeilLang.Core.Ast;

/// <summary>
/// AST 노드의 기본 추상 클래스
/// </summary>
public abstract record AstNode
{
    public int Line { get; init; }
    public int Column { get; init; }
    
    public abstract T Accept<T>(IAstVisitor<T> visitor);
}

/// <summary>
/// 리터럴 값 노드 (숫자, 문자열, 실수)
/// </summary>
public record LiteralNode(object Value, SeilType Type) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitLiteral(this);
}

/// <summary>
/// 배열 리터럴 노드 [1, "hello", true] - 다중 타입 지원
/// </summary>
public record ArrayLiteralNode(AstNode[] Elements) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitArrayLiteral(this);
}

/// <summary>
/// 사전 리터럴 노드 {"age": 25, "name": "John"} - 다중 타입 지원
/// </summary>
public record DictionaryLiteralNode(DictionaryEntry[] Entries) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitDictionaryLiteral(this);
}

/// <summary>
/// 사전 항목 (키-값 쌍)
/// </summary>
public record DictionaryEntry(AstNode Key, AstNode Value);

/// <summary>
/// 보간 문자열 노드 $"Hello {name}!"
/// </summary>
public record InterpolatedStringNode(InterpolatedStringPart[] Parts) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitInterpolatedString(this);
}

/// <summary>
/// 보간 문자열 부분 (텍스트 또는 표현식)
/// </summary>
public abstract record InterpolatedStringPart;

/// <summary>
/// 보간 문자열의 텍스트 부분
/// </summary>
public record InterpolatedStringText(string Text) : InterpolatedStringPart;

/// <summary>
/// 보간 문자열의 표현식 부분 {expression}
/// </summary>
public record InterpolatedStringExpression(AstNode Expression) : InterpolatedStringPart;

/// <summary>
/// 배열/사전 인덱스 접근 노드 arr[index] 또는 dict["key"]
/// </summary>
public record IndexAccessNode(AstNode Object, AstNode Index) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitIndexAccess(this);
}

/// <summary>
/// 배열/사전 인덱스 할당 노드 arr[index] = value
/// </summary>
public record IndexAssignmentNode(AstNode Object, AstNode Index, AstNode Value) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitIndexAssignment(this);
}

/// <summary>
/// 슬라이싱 노드 arr[start:end]
/// </summary>
public record SliceNode(AstNode Object, AstNode? Start, AstNode? End) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitSlice(this);
}

/// <summary>
/// 변수 참조 노드
/// </summary>
public record VariableNode(string Name) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitVariable(this);
}

/// <summary>
/// 이항 연산 노드 (+, -, *, /, ==, != 등)
/// </summary>
public record BinaryOperationNode(AstNode Left, BinaryOperator Operator, AstNode Right) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitBinaryOperation(this);
}

/// <summary>
/// 단항 연산 노드 (-, !, 등)
/// </summary>
public record UnaryOperationNode(UnaryOperator Operator, AstNode Operand) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitUnaryOperation(this);
}

/// <summary>
/// 함수 호출 노드
/// </summary>
public record FunctionCallNode(string FunctionName, AstNode[] Arguments) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitFunctionCall(this);
}

/// <summary>
/// 멤버 접근 노드 (object.member)
/// </summary>
public record MemberAccessNode(AstNode Object, string MemberName) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitMemberAccess(this);
}

/// <summary>
/// 메서드 호출 노드 (object.method(args))
/// </summary>
public record MethodCallNode(AstNode Object, string MethodName, AstNode[] Arguments) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitMethodCall(this);
}

/// <summary>
/// 함수 정의 노드
/// </summary>
public record FunctionDeclarationNode(
    string Name, 
    Parameter[] Parameters, 
    SeilType ReturnType, 
    BlockNode Body) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitFunctionDeclaration(this);
}

/// <summary>
/// 조건문 노드
/// </summary>
public record IfStatementNode(AstNode Condition, BlockNode ThenBlock, BlockNode? ElseBlock = null) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitIfStatement(this);
}

/// <summary>
/// for 반복문 노드 (범위 기반)
/// </summary>
public record ForLoopNode(string Variable, AstNode Start, AstNode End, BlockNode Body) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitForLoop(this);
}

/// <summary>
/// for-in 반복문 노드 (컬렉션 순회)
/// </summary>
public record ForInLoopNode(string Variable, AstNode Iterable, BlockNode Body) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitForInLoop(this);
}

/// <summary>
/// while 반복문 노드
/// </summary>
public record WhileLoopNode(AstNode Condition, BlockNode Body) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitWhileLoop(this);
}

/// <summary>
/// 패턴 매칭 노드
/// </summary>
public record MatchExpressionNode(AstNode Value, MatchCase[] Cases) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitMatchExpression(this);
}

/// <summary>
/// 블록 노드 (여러 구문의 그룹화)
/// </summary>
public record BlockNode(AstNode[] Statements) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitBlock(this);
}

/// <summary>
/// return 문 노드
/// </summary>
public record ReturnNode(AstNode? Value = null) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitReturn(this);
}

/// <summary>
/// 변수 선언 노드
/// </summary>
public record VariableDeclarationNode(string Name, SeilType? Type, AstNode? InitialValue) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitVariableDeclaration(this);
}

/// <summary>
/// 조건부 표현식 노드 (if condition { then_expr } else { else_expr })
/// </summary>
public record ConditionalExpressionNode(AstNode Condition, AstNode ThenExpression, AstNode ElseExpression) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitConditionalExpression(this);
}

/// <summary>
/// 변수 할당 노드
/// </summary>
public record AssignmentNode(string VariableName, AstNode Value) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitAssignment(this);
}

// ===== Trait 시스템 AST 노드 =====

/// <summary>
/// Trait 선언 노드
/// </summary>
public record TraitDeclarationNode(
    string Name,
    string[] SuperTraits,
    TraitMember[] Members,
    WhereClause[] WhereConstraints) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitTraitDeclaration(this);
}

/// <summary>
/// Trait 구현 노드 (impl Trait for Type)
/// </summary>
public record TraitImplementationNode(
    string TraitName,
    string TargetType,
    TraitMember[] Members,
    WhereClause[] WhereConstraints) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitTraitImplementation(this);
}

/// <summary>
/// 구조체 선언 노드 (implements 포함)
/// </summary>
public record StructDeclarationNode(
    string Name,
    StructField[] Fields,
    string[] ImplementedTraits,
    TraitMember[] TraitImplementations) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitStructDeclaration(this);
}

/// <summary>
/// Trait 멤버 (메서드 시그니처 + 선택적 기본 구현)
/// </summary>
public record TraitMember(
    string Name,
    Parameter[] Parameters,
    SeilType ReturnType,
    BlockNode? DefaultImplementation = null,
    bool IsStatic = false);

/// <summary>
/// 구조체 필드
/// </summary>
public record StructField(string Name, SeilType Type, bool IsPublic = true);

/// <summary>
/// Where 절 (제네릭 제약조건)
/// </summary>
public record WhereClause(string TypeParameter, string[] TraitConstraints);

/// <summary>
/// Self 타입 참조 노드
/// </summary>
public record SelfTypeNode : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitSelfType(this);
}

/// <summary>
/// Trait 메서드 호출 노드
/// </summary>
public record TraitMethodCallNode(
    AstNode Target,
    string TraitName,
    string MethodName,
    AstNode[] Arguments) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitTraitMethodCall(this);
}

/// <summary>
/// 함수 매개변수
/// </summary>
public record Parameter(string Name, SeilType Type);

/// <summary>
/// 패턴 매칭 케이스
/// </summary>
public record MatchCase(MatchPattern Pattern, AstNode Body);

/// <summary>
/// 매치 패턴의 기본 추상 클래스
/// </summary>
public abstract record MatchPattern;

/// <summary>
/// 값 패턴 (리터럴이나 변수와 일치)
/// </summary>
public record ValuePattern(AstNode Value) : MatchPattern;

/// <summary>
/// 범위 패턴 (start..end)
/// </summary>
public record RangePattern(AstNode Start, AstNode End) : MatchPattern;

/// <summary>
/// 와일드카드 패턴 (_)
/// </summary>
public record WildcardPattern : MatchPattern;

/// <summary>
/// 범위 패턴 노드 (1..10 패턴 매칭용)
/// </summary>
public record RangePatternNode(AstNode Start, AstNode End) : AstNode
{
    public override T Accept<T>(IAstVisitor<T> visitor) => visitor.VisitRangePattern(this);
}

/// <summary>
/// 이항 연산자
/// </summary>
public enum BinaryOperator
{
    Add, Subtract, Multiply, Divide, Modulo,
    Equal, NotEqual, LessThan, LessThanOrEqual, GreaterThan, GreaterThanOrEqual,
    And, Or, Range
}

/// <summary>
/// 단항 연산자
/// </summary>
public enum UnaryOperator
{
    Minus, Not
}

/// <summary>
/// Seil 언어의 타입 시스템 - Trait 객체 및 혼합 타입 지원
/// </summary>
public enum SeilType
{
    Int, Float, String, Bool, 
    Array,      // 다중 타입 배열 [1, "hello", true]
    List,       // 타입화된 리스트 List<int>
    Map,        // 타입화된 맵 Map<string, int>
    Dict,       // 다중 타입 사전 {"age": 25, "name": "John"}
    Function, Void, Self, 
    Trait,      // Trait 객체 타입
    Struct,     // 구조체 타입
    Any         // 모든 타입을 담을 수 있는 타입 (런타임 타입 체크)
}