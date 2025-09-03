using SeilLang.Core.Lexing;

namespace SeilLang.Tests.Core.Lexing;

public class SeilLexerTests
{
    [Fact]
    public void Lexer_EmptyInput_ReturnsEOFToken()
    {
        // Arrange
        var lexer = new SeilLexer("");

        // Act
        var tokens = lexer.ScanTokens();

        // Assert
        Assert.Single(tokens);
        Assert.Equal(TokenType.EOF, tokens[0].Type);
    }

    [Fact]
    public void Lexer_WhitespaceOnly_ReturnsEOFToken()
    {
        // Arrange
        var lexer = new SeilLexer("   \t   ");

        // Act
        var tokens = lexer.ScanTokens();

        // Assert - 공백만 있는 경우 EOF만 반환되어야 함
        Assert.Single(tokens);
        Assert.Equal(TokenType.EOF, tokens[0].Type);
    }

    [Fact]
    public void Lexer_SingleLineComment_IgnoresComment()
    {
        // Arrange
        var lexer = new SeilLexer("// this is a comment\n42");

        // Act
        var tokens = lexer.ScanTokens();

        // Assert
        // 주석은 무시되고, \n은 Newline 토큰으로, 42는 IntegerLiteral로, 마지막은 EOF
        Assert.True(tokens.Length >= 3);

        // 토큰의 타입들을 확인
        var tokenTypes = tokens.Select(t => t.Type).ToArray();
        Assert.Contains(TokenType.Newline, tokenTypes);
        Assert.Contains(TokenType.IntegerLiteral, tokenTypes);
        Assert.Equal(TokenType.EOF, tokenTypes[^1]);

        // 숫자 값 확인
        var numberToken = tokens.First(t => t.Type == TokenType.IntegerLiteral);
        Assert.Equal(42, numberToken.Literal);
    }

    [Fact]
    public void Lexer_Keywords_RecognizesAllKeywords()
    {
        // Arrange
        var keywords = new Dictionary<string, TokenType>
        {
            ["let"] = TokenType.Let,
            ["if"] = TokenType.If,
            ["else"] = TokenType.Else,
            ["for"] = TokenType.For,
            ["in"] = TokenType.In,
            ["func"] = TokenType.Func,
            ["return"] = TokenType.Return,
            ["match"] = TokenType.Match,
            ["true"] = TokenType.BooleanLiteral,
            ["false"] = TokenType.BooleanLiteral,
            ["trait"] = TokenType.Trait,
            ["impl"] = TokenType.Impl,
            ["implements"] = TokenType.Implements,
            ["where"] = TokenType.Where,
            ["Self"] = TokenType.Self,
            ["static"] = TokenType.Static
        };

        foreach (var (keyword, expectedType) in keywords)
        {
            // Act
            var lexer = new SeilLexer(keyword);
            var tokens = lexer.ScanTokens();

            // Assert
            Assert.Equal(2, tokens.Length);
            Assert.Equal(expectedType, tokens[0].Type);
            Assert.Equal(keyword, new string(tokens[0].Lexeme.Span));
            Assert.Equal(TokenType.EOF, tokens[1].Type);
        }
    }

    [Fact]
    public void Lexer_Operators_RecognizesAllOperators()
    {
        // Arrange
        var operators = new Dictionary<string, TokenType>
        {
            ["+"] = TokenType.Plus,
            ["-"] = TokenType.Minus,
            ["*"] = TokenType.Multiply,
            ["/"] = TokenType.Divide,
            ["%"] = TokenType.Modulo,
            ["="] = TokenType.Assign,
            ["=="] = TokenType.Equal,
            ["!="] = TokenType.NotEqual,
            ["<"] = TokenType.LessThan,
            ["<="] = TokenType.LessThanOrEqual,
            [">"] = TokenType.GreaterThan,
            [">="] = TokenType.GreaterThanOrEqual,
            ["!"] = TokenType.Not,
            ["->"] = TokenType.Arrow,
            [".."] = TokenType.Range  // 범위 연산자 추가
        };

        foreach (var (op, expectedType) in operators)
        {
            // Act
            var lexer = new SeilLexer(op);
            var tokens = lexer.ScanTokens();

            // Assert
            Assert.Equal(2, tokens.Length);
            Assert.Equal(expectedType, tokens[0].Type);
            Assert.Equal(op, new string(tokens[0].Lexeme.Span));
            Assert.Equal(TokenType.EOF, tokens[1].Type);
        }
    }

    [Fact]
    public void Lexer_Delimiters_RecognizesAllDelimiters()
    {
        // Arrange
        var delimiters = new Dictionary<string, TokenType>
        {
            ["("] = TokenType.LeftParen,
            [")"] = TokenType.RightParen,
            ["{"] = TokenType.LeftBrace,
            ["}"] = TokenType.RightBrace,
            ["["] = TokenType.LeftBracket,
            ["]"] = TokenType.RightBracket,
            [","] = TokenType.Comma,
            [";"] = TokenType.Semicolon,
            [":"] = TokenType.Colon
            // 범위 연산자 .. 는 Operators 테스트에서 처리
        };

        foreach (var (delimiter, expectedType) in delimiters)
        {
            // Act
            var lexer = new SeilLexer(delimiter);
            var tokens = lexer.ScanTokens();

            // Assert
            Assert.Equal(2, tokens.Length);
            Assert.Equal(expectedType, tokens[0].Type);
            Assert.Equal(delimiter, new string(tokens[0].Lexeme.Span));
            Assert.Equal(TokenType.EOF, tokens[1].Type);
        }
    }

    [Fact]
    public void Lexer_Identifier_RecognizesValidIdentifiers()
    {
        // Arrange
        var identifiers = new[] { "variable", "myVar", "_private", "test123", "한글변수" };

        foreach (var identifier in identifiers)
        {
            // Act
            var lexer = new SeilLexer(identifier);
            var tokens = lexer.ScanTokens();

            // Assert
            Assert.Equal(2, tokens.Length);
            Assert.Equal(TokenType.Identifier, tokens[0].Type);
            Assert.Equal(identifier, new string(tokens[0].Lexeme.Span));
            Assert.Equal(TokenType.EOF, tokens[1].Type);
        }
    }

    [Fact]
    public void Lexer_String_RecognizesStringLiterals()
    {
        // Arrange
        var testCases = new[]
        {
            ("\"hello\"", "hello"),
            ("\"world with spaces\"", "world with spaces"),
            ("\"한글 문자열\"", "한글 문자열"),
            ("\"\"", ""),
            ("\"string with numbers 123\"", "string with numbers 123")
        };

        foreach (var (input, expected) in testCases)
        {
            // Act
            var lexer = new SeilLexer(input);
            var tokens = lexer.ScanTokens();

            // Assert
            Assert.Equal(2, tokens.Length);
            Assert.Equal(TokenType.StringLiteral, tokens[0].Type);
            Assert.Equal(expected, tokens[0].Literal);
            Assert.Equal(TokenType.EOF, tokens[1].Type);
        }
    }

    [Theory]
    [InlineData("123", 123)]
    [InlineData("0", 0)]
    [InlineData("999", 999)]
    public void Lexer_Integer_RecognizesIntegerLiterals(string input, int expected)
    {
        // Act
        var lexer = new SeilLexer(input);
        var tokens = lexer.ScanTokens();

        // Assert
        Assert.Equal(2, tokens.Length);
        Assert.Equal(TokenType.IntegerLiteral, tokens[0].Type);
        Assert.Equal(input, new string(tokens[0].Lexeme.Span));
        Assert.Equal(expected, tokens[0].Literal);
        Assert.Equal(TokenType.EOF, tokens[1].Type);
    }

    [Theory]
    [InlineData("3.14", 3.14f)]
    [InlineData("0.5", 0.5f)]
    [InlineData("123.456", 123.456f)]
    public void Lexer_Float_RecognizesFloatLiterals(string input, float expected)
    {
        // Act
        var lexer = new SeilLexer(input);
        var tokens = lexer.ScanTokens();

        // Assert
        Assert.Equal(2, tokens.Length);
        Assert.Equal(TokenType.FloatLiteral, tokens[0].Type);
        Assert.Equal(input, new string(tokens[0].Lexeme.Span));
        Assert.Equal(expected, tokens[0].Literal);
        Assert.Equal(TokenType.EOF, tokens[1].Type);
    }

    [Fact]
    public void Lexer_ComplexExpression_TokenizesCorrectly()
    {
        // Arrange
        var input = "let result = calculate(10, 20) + 5";
        var lexer = new SeilLexer(input);

        // Act
        var tokens = lexer.ScanTokens();

        // Assert
        var expectedTokens = new[]
        {
            TokenType.Let,
            TokenType.Identifier,
            TokenType.Assign,
            TokenType.Identifier,
            TokenType.LeftParen,
            TokenType.IntegerLiteral,
            TokenType.Comma,
            TokenType.IntegerLiteral,
            TokenType.RightParen,
            TokenType.Plus,
            TokenType.IntegerLiteral,
            TokenType.EOF
        };

        Assert.Equal(expectedTokens.Length, tokens.Length);

        for (int i = 0; i < expectedTokens.Length; i++)
        {
            Assert.Equal(expectedTokens[i], tokens[i].Type);
        }
    }

    [Fact]
    public void Lexer_FunctionDefinition_TokenizesCorrectly()
    {
        // Arrange
        var input = @"func greet(name: string) -> string {
            return ""Hello, "" + name
        }";
        var lexer = new SeilLexer(input);

        // Act
        var tokens = lexer.ScanTokens();

        // Assert
        Assert.Contains(tokens, t => t.Type == TokenType.Func);
        Assert.Contains(tokens, t => t.Type == TokenType.Identifier && new string(t.Lexeme.Span) == "greet");
        Assert.Contains(tokens, t => t.Type == TokenType.LeftParen);
        Assert.Contains(tokens, t => t.Type == TokenType.Identifier && new string(t.Lexeme.Span) == "name");
        Assert.Contains(tokens, t => t.Type == TokenType.Colon);
        Assert.Contains(tokens, t => t.Type == TokenType.Identifier && new string(t.Lexeme.Span) == "string");
        Assert.Contains(tokens, t => t.Type == TokenType.RightParen);
        Assert.Contains(tokens, t => t.Type == TokenType.Arrow);
        Assert.Contains(tokens, t => t.Type == TokenType.Return);
        Assert.Contains(tokens, t => t.Type == TokenType.StringLiteral && t.Literal!.ToString() == "Hello, ");
        Assert.Contains(tokens, t => t.Type == TokenType.Plus);
    }

    [Fact]
    public void Lexer_TraitSyntax_TokenizesCorrectly()
    {
        // Arrange
        var input = @"trait Display {
            func display() -> string;
        }

        struct User implements Display {
            let name: string;
        }";
        var lexer = new SeilLexer(input);

        // Act
        var tokens = lexer.ScanTokens();

        // Assert
        Assert.Contains(tokens, t => t.Type == TokenType.Trait);
        Assert.Contains(tokens, t => t.Type == TokenType.Implements);
    }

    [Fact]
    public void Lexer_BooleanLiterals_TokenizesCorrectly()
    {
        // Arrange
        var testCases = new[]
        {
            ("true", true),
            ("false", false)
        };

        foreach (var (input, expected) in testCases)
        {
            // Act
            var lexer = new SeilLexer(input);
            var tokens = lexer.ScanTokens();

            // Assert
            Assert.Equal(2, tokens.Length);
            Assert.Equal(TokenType.BooleanLiteral, tokens[0].Type);
            Assert.Equal(expected, tokens[0].Literal);
            Assert.Equal(TokenType.EOF, tokens[1].Type);
        }
    }
}