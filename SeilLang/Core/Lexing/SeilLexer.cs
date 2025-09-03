using SeilLang.Core.Lexing;
using System.Globalization;
using System.Text;

namespace SeilLang.Core.Lexing;

/// <summary>
/// Seil 언어 어휘 분석기 - ReadOnlySpan을 활용한 고성능 토큰화
/// </summary>
public ref struct SeilLexer
{
    private readonly ReadOnlySpan<char> _source;
    private readonly string _originalSource; // ReadOnlyMemory 생성을 위해 원본 문자열 보관
    private int _current;
    private int _line;
    private int _column;
    
    public SeilLexer(ReadOnlySpan<char> source)
    {
        _source = source;
        _originalSource = source.ToString(); // Span을 문자열로 변환
        _current = 0;
        _line = 1;
        _column = 1;
    }
    
    public SeilLexer(string source) : this(source.AsSpan())
    {
        _originalSource = source; // 이미 문자열이므로 직접 사용
    }
    
    /// <summary>
    /// ReadOnlySpan<char>를 ReadOnlyMemory<char>로 변환하는 헬퍼 메서드
    /// </summary>
    private ReadOnlyMemory<char> SpanToMemory(int start, int length)
    {
        // 안전한 범위 검증
        if (start < 0 || start >= _originalSource.Length)
            return ReadOnlyMemory<char>.Empty;
        
        if (length <= 0)
            return ReadOnlyMemory<char>.Empty;
        
        // 길이가 원본 문자열 범위를 벗어나지 않도록 조정
        var actualLength = Math.Min(length, _originalSource.Length - start);
        if (actualLength <= 0)
            return ReadOnlyMemory<char>.Empty;
        
        return _originalSource.AsMemory(start, actualLength);
    }
    
    /// <summary>
    /// 모든 토큰을 스캔하여 배열로 반환
    /// </summary>
    public Token[] ScanTokens()
    {
        var tokens = new List<Token>();
        
        while (!IsAtEnd())
        {
            var token = ScanToken();
            if (token.Type != TokenType.Invalid)
            {
                tokens.Add(token);
            }
        }
        
        // EOF 토큰 추가
        tokens.Add(new Token(TokenType.EOF, ReadOnlyMemory<char>.Empty, null, _line, _column));
        
        return [.. tokens];
    }
    
    /// <summary>
    /// 단일 토큰 스캔
    /// </summary>
    public Token ScanToken()
    {
        var start = _current;
        var startLine = _line;
        var startColumn = _column;
        
        var c = Advance();
        
        return c switch
        {
            ' ' or '\r' or '\t' => ScanToken(), // 공백 건너뛰기
            '\n' => new Token(TokenType.Newline, SpanToMemory(start, _current - start), null, startLine, startColumn),
            
            // 단일 문자 토큰
            '(' => new Token(TokenType.LeftParen, SpanToMemory(start, 1), null, startLine, startColumn),
            ')' => new Token(TokenType.RightParen, SpanToMemory(start, 1), null, startLine, startColumn),
            '{' => new Token(TokenType.LeftBrace, SpanToMemory(start, 1), null, startLine, startColumn),
            '}' => new Token(TokenType.RightBrace, SpanToMemory(start, 1), null, startLine, startColumn),
            '[' => new Token(TokenType.LeftBracket, SpanToMemory(start, 1), null, startLine, startColumn),
            ']' => new Token(TokenType.RightBracket, SpanToMemory(start, 1), null, startLine, startColumn),
            ',' => new Token(TokenType.Comma, SpanToMemory(start, 1), null, startLine, startColumn),
            ';' => new Token(TokenType.Semicolon, SpanToMemory(start, 1), null, startLine, startColumn),
            ':' => new Token(TokenType.Colon, SpanToMemory(start, 1), null, startLine, startColumn),
            '+' => new Token(TokenType.Plus, SpanToMemory(start, 1), null, startLine, startColumn),
            '*' => new Token(TokenType.Multiply, SpanToMemory(start, 1), null, startLine, startColumn),
            '/' => ScanComment(start, startLine, startColumn),
            '%' => new Token(TokenType.Modulo, SpanToMemory(start, 1), null, startLine, startColumn),
            
            // 두 문자 토큰 가능성
            '-' => Match('>') ? new Token(TokenType.Arrow, SpanToMemory(start, 2), null, startLine, startColumn)
                              : new Token(TokenType.Minus, SpanToMemory(start, 1), null, startLine, startColumn),
            '=' => Match('=') ? new Token(TokenType.Equal, SpanToMemory(start, 2), null, startLine, startColumn)
                              : new Token(TokenType.Assign, SpanToMemory(start, 1), null, startLine, startColumn),
            '!' => Match('=') ? new Token(TokenType.NotEqual, SpanToMemory(start, 2), null, startLine, startColumn)
                              : new Token(TokenType.Not, SpanToMemory(start, 1), null, startLine, startColumn),
            '<' => Match('=') ? new Token(TokenType.LessThanOrEqual, SpanToMemory(start, 2), null, startLine, startColumn)
                              : new Token(TokenType.LessThan, SpanToMemory(start, 1), null, startLine, startColumn),
            '>' => Match('=') ? new Token(TokenType.GreaterThanOrEqual, SpanToMemory(start, 2), null, startLine, startColumn)
                              : new Token(TokenType.GreaterThan, SpanToMemory(start, 1), null, startLine, startColumn),
            '.' => Match('.') ? new Token(TokenType.Range, SpanToMemory(start, 2), null, startLine, startColumn)
                              : new Token(TokenType.Dot, SpanToMemory(start, 1), null, startLine, startColumn),
            
            // 문자열 리터럴
            '"' => ScanString(start, startLine, startColumn),
            '$' when Peek() == '"' => ScanInterpolatedString(start, startLine, startColumn),
            
            // 숫자 리터럴
            var digit when char.IsDigit(digit) => ScanNumber(start, startLine, startColumn),
            
            // 식별자와 키워드
            var letter when char.IsLetter(letter) || letter == '_' => ScanIdentifier(start, startLine, startColumn),
            
            _ => new Token(TokenType.Invalid, SpanToMemory(start, 1), null, startLine, startColumn)
        };
    }
    
    private Token ScanComment(int start, int line, int column)
    {
        // // 주석 확인
        if (Peek() == '/')
        {
            // 줄 끝까지 건너뛰기
            while (Peek() != '\n' && !IsAtEnd())
                Advance();
            
            return ScanToken(); // 다음 토큰으로 이동
        }
        
        // /* */ 주석 확인
        if (Peek() == '*')
        {
            Advance(); // '*' 소비
            
            while (!IsAtEnd())
            {
                if (Peek() == '*' && PeekNext() == '/')
                {
                    Advance(); // '*' 소비
                    Advance(); // '/' 소비
                    break;
                }
                
                Advance(); // 현재 문자 소비 (라인/컬럼 자동 업데이트)
            }
            
            return ScanToken(); // 다음 토큰으로 이동
        }
        
        // 일반 나눗셈 연산자
        return new Token(TokenType.Divide, SpanToMemory(start, 1), null, line, column);
    }
    
    private Token ScanNumber(int start, int line, int column)
    {
        // 정수 부분 스캔
        while (char.IsDigit(Peek()))
            Advance();
        
        // 소수점이 있는지 확인
        var hasDecimal = false;
        if (Peek() == '.' && char.IsDigit(PeekNext()))
        {
            hasDecimal = true;
            Advance(); // '.' 소비
            
            // 소수 부분 스캔
            while (char.IsDigit(Peek()))
                Advance();
        }
        
        var numberText = new string(_source.Slice(start, _current - start));
        
        if (hasDecimal)
        {
            if (float.TryParse(numberText, NumberStyles.Float, CultureInfo.InvariantCulture, out var floatValue))
            {
                return new Token(TokenType.FloatLiteral, SpanToMemory(start, _current - start), floatValue, line, column);
            }
        }
        else
        {
            if (int.TryParse(numberText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var intValue))
            {
                return new Token(TokenType.IntegerLiteral, SpanToMemory(start, _current - start), intValue, line, column);
            }
        }
        
        return new Token(TokenType.Invalid, SpanToMemory(start, _current - start), null, line, column);
    }
    
    private Token ScanIdentifier(int start, int line, int column)
    {
        while (char.IsLetterOrDigit(Peek()) || Peek() == '_')
            Advance();
        
        var text = new string(_source.Slice(start, _current - start));
        var tokenType = GetKeywordType(text);
        
        // 키워드가 아니면 식별자로 처리하고, Literal에 텍스트 저장
        object? literal = tokenType switch
        {
            TokenType.Identifier => text,
            TokenType.BooleanLiteral => text == "true",
            _ => null
        };
        
        return new Token(tokenType, SpanToMemory(start, _current - start), literal, line, column);
    }
    
    private static TokenType GetKeywordType(string text) => text switch
    {
        "let" => TokenType.Let,
        "func" => TokenType.Func,
        "if" => TokenType.If,
        "else" => TokenType.Else,
        "for" => TokenType.For,
        "while" => TokenType.While,
        "in" => TokenType.In,
        "return" => TokenType.Return,
        "match" => TokenType.Match,
        "struct" => TokenType.Struct,
        "trait" => TokenType.Trait,
        "impl" => TokenType.Impl,
        "implements" => TokenType.Implements,
        "where" => TokenType.Where,
        "Self" => TokenType.Self,
        "static" => TokenType.Static,
        "and" => TokenType.And,
        "or" => TokenType.Or,
        "not" => TokenType.Not,
        "true" or "false" => TokenType.BooleanLiteral,
        _ => TokenType.Identifier
    };
    
    private Token ScanString(int start, int line, int column)
    {
        var text = new StringBuilder();
        
        while (Peek() != '"' && !IsAtEnd())
        {
            var c = Peek();
            if (c == '\\')
            {
                // 이스케이프 시퀀스 처리
                Advance(); // '\' 소비
                var escaped = Peek();
                switch (escaped)
                {
                    case 'n':
                        text.Append('\n');
                        break;
                    case 't':
                        text.Append('\t');
                        break;
                    case 'r':
                        text.Append('\r');
                        break;
                    case '\\':
                        text.Append('\\');
                        break;
                    case '"':
                        text.Append('"');
                        break;
                    case '{':
                        text.Append('{');
                        break;
                    case '}':
                        text.Append('}');
                        break;
                    default:
                        text.Append(escaped);
                        break;
                }
            }
            else
            {
                text.Append(c);
            }
            
            Advance(); // 현재 문자 소비 (라인/컬럼 자동 업데이트)
        }
        
        if (IsAtEnd())
        {
            return new Token(TokenType.Invalid, SpanToMemory(start, _current - start), 
                           "문자열이 닫히지 않았습니다", line, column);
        }
        
        Advance(); // 닫는 따옴표
        
        return new Token(TokenType.StringLiteral, SpanToMemory(start, _current - start),
                         text.ToString(), line, column);
    }
    
    private Token ScanInterpolatedString(int start, int line, int column)
    {
        // $" 을 건너뛰기
        Advance(); // "를 건너뛰기
        
        // 보간 문자열의 전체 내용을 저장
        var contentBuilder = new StringBuilder();
        var braceCount = 0;
        var inString = false;
        var inChar = false;
        
        while (!IsAtEnd())
        {
            var c = Peek();
            
            if (c == '"' && braceCount == 0 && !inChar)
            {
                // 보간 문자열의 끝
                Advance(); // " 소비
                break;
            }
            else if (c == '\\')
            {
                // 이스케이프 시퀀스 처리 - 현재 문자와 다음 문자 모두 추가
                contentBuilder.Append(c);
                Advance();
                if (!IsAtEnd())
                {
                    contentBuilder.Append(Peek());
                    Advance(); // 라인/컬럼 자동 업데이트
                }
            }
            else
            {
                // 문자열과 문자 리터럴 상태 추적
                if (!inString && !inChar)
                {
                    if (c == '"')
                    {
                        inString = true;
                    }
                    else if (c == '\'')
                    {
                        inChar = true;
                    }
                    else if (c == '{')
                    {
                        braceCount++;
                    }
                    else if (c == '}')
                    {
                        braceCount--;
                    }
                }
                else if (inString && c == '"')
                {
                    inString = false;
                }
                else if (inChar && c == '\'')
                {
                    inChar = false;
                }
                
                // 전체 내용을 그대로 저장 (중괄호 포함)
                contentBuilder.Append(c);
                Advance(); // 라인/컬럼 자동 업데이트
            }
        }
        
        var content = contentBuilder.ToString();
        return new Token(TokenType.InterpolatedStringStart, SpanToMemory(start, _current - start), 
                        content, line, column);
    }
    
    private char Advance()
    {
        if (IsAtEnd()) return '\0';
        
        var current = _source[_current];
        
        // 줄바꿈 처리 - 현재 문자를 확인한 후 위치 업데이트
        if (current == '\n')
        {
            _line++;
            _column = 1;
        }
        else
        {
            _column++;
        }
        
        _current++;
        return current;
    }
    
    private bool Match(char expected)
    {
        if (IsAtEnd() || _source[_current] != expected)
            return false;
        
        var current = _source[_current];
        _current++;
        
        // 줄바꿈 처리
        if (current == '\n')
        {
            _line++;
            _column = 1;
        }
        else
        {
            _column++;
        }
        
        return true;
    }
    
    private char Peek() => IsAtEnd() ? '\0' : _source[_current];
    
    private char PeekNext() => (_current + 1 >= _source.Length) ? '\0' : _source[_current + 1];
    
    private bool IsAtEnd() => _current >= _source.Length;
}