namespace SeilLang.Core.Lexing;

/// <summary>
/// 토큰 타입 열거
/// </summary>
public enum TokenType
{
    // 리터럴
    IntegerLiteral, FloatLiteral, StringLiteral, BooleanLiteral,
    
    // 보간 문자열 (Interpolated String)
    InterpolatedStringStart,     // $"
    InterpolatedStringMiddle,    // text between expressions
    InterpolatedStringEnd,       // "
    InterpolationStart,          // {
    InterpolationEnd,            // }
    
    // 식별자
    Identifier,
    
    // 키워드
    Let, Func, If, Else, For, While, In, Return, Match, Struct,
    
    // Trait 시스템 키워드
    Trait, Impl, Implements, Where, Self, Static,
    
    // 연산자
    Plus, Minus, Multiply, Divide, Modulo,
    Equal, NotEqual, LessThan, LessThanOrEqual, GreaterThan, GreaterThanOrEqual,
    And, Or, Not,
    Assign, Arrow,
    
    // 구분자
    LeftParen, RightParen, LeftBrace, RightBrace, LeftBracket, RightBracket,
    Comma, Semicolon, Colon, Dot, Range,
    
    // 특수
    Newline, EOF, Invalid
}

/// <summary>
/// 토큰 구조체 (메모리 효율적)
/// </summary>
public readonly record struct Token
{
    public TokenType Type { get; init; }
    public ReadOnlyMemory<char> Lexeme { get; init; }
    public object? Literal { get; init; }
    public int Line { get; init; }
    public int Column { get; init; }
    
    public Token(TokenType type, ReadOnlyMemory<char> lexeme, object? literal, int line, int column)
    {
        Type = type;
        Lexeme = lexeme;
        Literal = literal;
        Line = line;
        Column = column;
    }
}