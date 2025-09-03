using SeilLang.Core.Ast;
using SeilLang.Core.Interfaces;
using SeilLang.Core.Lexing;
using System.Text;

namespace SeilLang.Core.Parsing;

/// <summary>
/// Seil 언어 재귀 하양 파서 - Span을 활용한 고성능 파싱
/// </summary>
public ref struct SeilParser
{
    private readonly ReadOnlySpan<Token> _tokens;
    private int _current;
    private ParsingOptions _options;
    
    public SeilParser(ReadOnlySpan<Token> tokens, ParsingOptions? options = null)
    {
        _tokens = tokens;
        _current = 0;
        _options = options ?? new ParsingOptions();
    }
    
    /// <summary>
    /// 토큰을 파싱하여 AST 반환
    /// </summary>
    public ParseResult Parse()
    {
        try
        {
            var statements = new List<AstNode>();
            
            while (!IsAtEnd())
            {
                // 빈 줄 건너뛰기
                if (Check(TokenType.Newline))
                {
                    Advance();
                    continue;
                }
                
                var statement = ParseStatement();
                statements.Add(statement);
            }
            
            var rootNode = new BlockNode([.. statements]);
            return ParseResult.Success(rootNode);
        }
        catch (ParseException ex)
        {
            return ParseResult.Error(ex.Message, ex.Token);
        }
    }
    
    private AstNode ParseStatement()
    {
        var currentType = Current().Type;
        
        if (currentType == TokenType.Let)
            return ParseVariableDeclaration();
        if (currentType == TokenType.Func)
            return ParseFunctionDeclaration();
        if (currentType == TokenType.If)
            return ParseIfStatement();
        if (currentType == TokenType.For)
            return ParseForLoop();
        if (currentType == TokenType.While)
            return ParseWhileLoop();
        if (currentType == TokenType.Return)
            return ParseReturn();
        if (currentType == TokenType.Trait)
            return ParseTraitDeclaration();
        if (currentType == TokenType.Impl)
            return ParseTraitImplementation();
        if (currentType == TokenType.Struct)
            return ParseStructDeclaration();
        
        // 할당문인지 확인 (identifier = expression 또는 expr[index] = expression)
        if (currentType == TokenType.Identifier)
        {
            // 앞을 내다보기로 할당문인지 확인
            var lookahead = _current;
            var hasAssignment = false;
            
            // identifier[...] = ... 패턴 확인
            while (lookahead + 1 < _tokens.Length)
            {
                var nextType = _tokens[lookahead + 1].Type;
                if (nextType == TokenType.Assign)
                {
                    hasAssignment = true;
                    break;
                }
                else if (nextType == TokenType.LeftBracket)
                {
                    // 인덱스 접근 찾기
                    lookahead++;
                    var bracketDepth = 1;
                    while (lookahead + 1 < _tokens.Length && bracketDepth > 0)
                    {
                        lookahead++;
                        if (_tokens[lookahead].Type == TokenType.LeftBracket)
                            bracketDepth++;
                        else if (_tokens[lookahead].Type == TokenType.RightBracket)
                            bracketDepth--;
                    }
                    // 브래킷 닫힌 후 = 확인
                    if (lookahead + 1 < _tokens.Length && _tokens[lookahead + 1].Type == TokenType.Assign)
                    {
                        hasAssignment = true;
                        break;
                    }
                }
                else if (nextType == TokenType.Dot)
                {
                    lookahead++; // '.' 건너뛰기
                    if (lookahead + 1 < _tokens.Length && _tokens[lookahead + 1].Type == TokenType.Identifier)
                        lookahead++; // 멤버 이름 건너뛰기
                    else
                        break;
                }
                else
                {
                    break;
                }
            }
            
            if (hasAssignment)
                return ParseAssignmentOrIndexAssignment();
        }
        
        return ParseExpressionStatement();
    }
    
    private AstNode ParseAssignmentOrIndexAssignment()
    {
        var expr = ParseExpression();
        
        // = 토큰이 있어야 함
        if (!Match(TokenType.Assign))
        {
            throw new ParseException("'='가 필요합니다", Current());
        }
        
        var value = ParseExpression();
        ConsumeNewlineOrSemicolon();
        
        // 어떤 종류의 할당인지 판단
        if (expr is VariableNode variable)
        {
            return new AssignmentNode(variable.Name, value)
            {
                Line = variable.Line,
                Column = variable.Column
            };
        }
        else if (expr is IndexAccessNode indexAccess)
        {
            return new IndexAssignmentNode(indexAccess.Object, indexAccess.Index, value)
            {
                Line = indexAccess.Line,
                Column = indexAccess.Column
            };
        }
        else
        {
            throw new ParseException("할당 대상이 올바르지 않습니다", Current());
        }
    }
    
    private AstNode ParseVariableDeclaration()
    {
        Consume(TokenType.Let, "let 키워드가 필요합니다");
        
        var nameToken = Consume(TokenType.Identifier, "변수 이름이 필요합니다");
        var name = nameToken.Literal as string ?? new string(nameToken.Lexeme.Span);
        
        SeilType? type = null;
        if (Match(TokenType.Colon))
        {
            type = ParseType();
        }
        
        AstNode? initialValue = null;
        if (Match(TokenType.Assign))
        {
            initialValue = ParseExpression();
        }
        else if (type == null)
        {
            // 타입도 없고 초기값도 없으면 오류
            throw new ParseException("변수 선언시 타입 또는 초기값이 필요합니다", Current());
        }
        
        ConsumeNewlineOrSemicolon();
        
        return new VariableDeclarationNode(name, type, initialValue)
        {
            Line = nameToken.Line,
            Column = nameToken.Column
        };
    }
    
    private AstNode ParseFunctionDeclaration()
    {
        var funcToken = Consume(TokenType.Func, "func 키워드가 필요합니다");
        var nameToken = Consume(TokenType.Identifier, "함수 이름이 필요합니다");
        var name = nameToken.Literal as string ?? new string(nameToken.Lexeme.Span);
        
        Consume(TokenType.LeftParen, "'('가 필요합니다");
        
        var parameters = new List<Parameter>();
        if (!Check(TokenType.RightParen))
        {
            do
            {
                var paramName = Consume(TokenType.Identifier, "매개변수 이름이 필요합니다");
                Consume(TokenType.Colon, "':'가 필요합니다");
                var paramType = ParseType();
                
                parameters.Add(new Parameter(
                    paramName.Literal as string ?? new string(paramName.Lexeme.Span),
                    paramType
                ));
            } while (Match(TokenType.Comma));
        }
        
        Consume(TokenType.RightParen, "')'가 필요합니다");
        
        var returnType = SeilType.Void;
        if (Match(TokenType.Arrow))
        {
            returnType = ParseType();
        }
        
        var body = ParseBlock();
        
        return new FunctionDeclarationNode(name, [.. parameters], returnType, body)
        {
            Line = funcToken.Line,
            Column = funcToken.Column
        };
    }
    
    private AstNode ParseIfStatement()
    {
        var ifToken = Consume(TokenType.If, "if 키워드가 필요합니다");
        var condition = ParseExpression();
        var thenBlock = ParseBlock();
        
        BlockNode? elseBlock = null;
        if (Match(TokenType.Else))
        {
            // else if를 지원하기 위해 다음 토큰이 if인지 확인
            if (Check(TokenType.If))
            {
                // else if는 nested if statement로 처리
                var nestedIf = ParseIfStatement();
                elseBlock = new BlockNode([nestedIf])
                {
                    Line = nestedIf.Line,
                    Column = nestedIf.Column
                };
            }
            else
            {
                // 일반 else 블록
                elseBlock = ParseBlock();
            }
        }
        
        return new IfStatementNode(condition, thenBlock, elseBlock)
        {
            Line = ifToken.Line,
            Column = ifToken.Column
        };
    }
    
    private AstNode ParseForLoop()
    {
        var forToken = Consume(TokenType.For, "for 키워드가 필요합니다");
        var variableToken = Consume(TokenType.Identifier, "변수 이름이 필요합니다");
        var variable = variableToken.Literal as string ?? new string(variableToken.Lexeme.Span);
        
        Consume(TokenType.In, "in 키워드가 필요합니다");
        
        // for i in start..end 또는 for item in collection 구분
        var iterableStart = ParseExpression();
        
        // 범위 연산자 ..가 있으면 기존 ForLoopNode
        if (Match(TokenType.Range))
        {
            var end = ParseExpression();
            var body = ParseBlock();
            
            return new ForLoopNode(variable, iterableStart, end, body)
            {
                Line = forToken.Line,
                Column = forToken.Column
            };
        }
        else
        {
            // 컬렉션 순회를 위한 ForInLoopNode
            var body = ParseBlock();
            
            return new ForInLoopNode(variable, iterableStart, body)
            {
                Line = forToken.Line,
                Column = forToken.Column
            };
        }
    }
    
    private AstNode ParseWhileLoop()
    {
        var whileToken = Consume(TokenType.While, "while 키워드가 필요합니다");
        var condition = ParseExpression();
        var body = ParseBlock();
        
        return new WhileLoopNode(condition, body)
        {
            Line = whileToken.Line,
            Column = whileToken.Column
        };
    }
    
    private AstNode ParseReturn()
    {
        var returnToken = Consume(TokenType.Return, "return 키워드가 필요합니다");
        
        AstNode? value = null;
        if (!Check(TokenType.Newline) && !Check(TokenType.Semicolon) && !IsAtEnd())
        {
            value = ParseExpression();
        }
        
        ConsumeNewlineOrSemicolon();
        
        return new ReturnNode(value)
        {
            Line = returnToken.Line,
            Column = returnToken.Column
        };
    }
    
    private AstNode ParseExpressionStatement()
    {
        var expression = ParseExpression();
        ConsumeNewlineOrSemicolon();
        return expression;
    }
    
    private BlockNode ParseBlock()
    {
        var leftBrace = Consume(TokenType.LeftBrace, "'{'가 필요합니다");
        
        var statements = new List<AstNode>();
        
        while (!Check(TokenType.RightBrace) && !IsAtEnd())
        {
            // 빈줄 건너뛰기
            if (Match(TokenType.Newline))
                continue;
            
            statements.Add(ParseStatement());
        }
        
        Consume(TokenType.RightBrace, "'}'가 필요합니다");
        
        return new BlockNode([.. statements])
        {
            Line = leftBrace.Line,
            Column = leftBrace.Column
        };
    }
    
    private AstNode ParseExpression() => ParseLogicalOr();
    
    private AstNode ParseLogicalOr()
    {
        var expr = ParseLogicalAnd();
        
        while (true)
        {
            // 뉴라인 건너뛰기
            while (Check(TokenType.Newline) && !IsAtEnd())
            {
                Advance();
            }
            
            if (Match(TokenType.Or))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseLogicalAnd();
                expr = new BinaryOperationNode(expr, BinaryOperator.Or, right);
            }
            else
            {
                break;
            }
        }
        
        return expr;
    }
    
    private AstNode ParseLogicalAnd()
    {
        var expr = ParseEquality();
        
        while (true)
        {
            // 뉴라인 건너뛰기
            while (Check(TokenType.Newline) && !IsAtEnd())
            {
                Advance();
            }
            
            if (Match(TokenType.And))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseEquality();
                expr = new BinaryOperationNode(expr, BinaryOperator.And, right);
            }
            else
            {
                break;
            }
        }
        
        return expr;
    }
    
    private AstNode ParseEquality()
    {
        var expr = ParseComparison();
        
        while (true)
        {
            // 뉴라인 건너뛰기
            while (Check(TokenType.Newline) && !IsAtEnd())
            {
                Advance();
            }
            
            if (Match(TokenType.Equal))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseComparison();
                expr = new BinaryOperationNode(expr, BinaryOperator.Equal, right);
            }
            else if (Match(TokenType.NotEqual))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseComparison();
                expr = new BinaryOperationNode(expr, BinaryOperator.NotEqual, right);
            }
            else
            {
                break;
            }
        }
        
        return expr;
    }
    
    private AstNode ParseComparison()
    {
        var expr = ParseTerm();
        
        while (true)
        {
            // 뉴라인 건너뛰기
            while (Check(TokenType.Newline) && !IsAtEnd())
            {
                Advance();
            }
            
            if (Match(TokenType.LessThan))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseTerm();
                expr = new BinaryOperationNode(expr, BinaryOperator.LessThan, right);
            }
            else if (Match(TokenType.LessThanOrEqual))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseTerm();
                expr = new BinaryOperationNode(expr, BinaryOperator.LessThanOrEqual, right);
            }
            else if (Match(TokenType.GreaterThan))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseTerm();
                expr = new BinaryOperationNode(expr, BinaryOperator.GreaterThan, right);
            }
            else if (Match(TokenType.GreaterThanOrEqual))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseTerm();
                expr = new BinaryOperationNode(expr, BinaryOperator.GreaterThanOrEqual, right);
            }
            else
            {
                break;
            }
        }
        
        return expr;
    }
    
    private AstNode ParseTerm()
    {
        var expr = ParseFactor();
        
        while (true)
        {
            // 뉴라인 건너뛰기 (표현식 연속을 위해)
            while (Check(TokenType.Newline) && !IsAtEnd())
            {
                Advance();
            }
            
            if (Match(TokenType.Plus))
            {
                // 더하기 연산자 후에도 뉴라인 건너뛰기
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseFactor();
                expr = new BinaryOperationNode(expr, BinaryOperator.Add, right);
            }
            else if (Match(TokenType.Minus))
            {
                // 빼기 연산자 후에도 뉴라인 건너뛰기
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseFactor();
                expr = new BinaryOperationNode(expr, BinaryOperator.Subtract, right);
            }
            else
            {
                break;
            }
        }
        
        return expr;
    }
    
    private AstNode ParseFactor()
    {
        var expr = ParseUnary();
        
        while (true)
        {
            // 뉴라인 건너뛰기
            while (Check(TokenType.Newline) && !IsAtEnd())
            {
                Advance();
            }
            
            if (Match(TokenType.Multiply))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseUnary();
                expr = new BinaryOperationNode(expr, BinaryOperator.Multiply, right);
            }
            else if (Match(TokenType.Divide))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseUnary();
                expr = new BinaryOperationNode(expr, BinaryOperator.Divide, right);
            }
            else if (Match(TokenType.Modulo))
            {
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                var right = ParseUnary();
                expr = new BinaryOperationNode(expr, BinaryOperator.Modulo, right);
            }
            else
            {
                break;
            }
        }
        
        return expr;
    }
    
    private AstNode ParseUnary()
    {
        if (Match(TokenType.Minus))
        {
            var operand = ParseUnary();
            return new UnaryOperationNode(UnaryOperator.Minus, operand);
        }
        
        if (Match(TokenType.Not))
        {
            var operand = ParseUnary();
            return new UnaryOperationNode(UnaryOperator.Not, operand);
        }
        
        return ParseCall();
    }
    
    private AstNode ParseCall()
    {
        var expr = ParsePrimary();
        
        while (true)
        {
            if (Match(TokenType.LeftParen))
            {
                expr = FinishCall(expr);
            }
            else if (Match(TokenType.Dot))
            {
                expr = FinishMemberAccess(expr);
            }
            else if (Match(TokenType.LeftBracket))
            {
                expr = FinishIndexAccess(expr);
            }
            else
            {
                break;
            }
        }
        
        return expr;
    }
    
    private AstNode FinishCall(AstNode callee)
    {
        var arguments = new List<AstNode>();
        
        if (!Check(TokenType.RightParen))
        {
            do
            {
                arguments.Add(ParseExpression());
            } while (Match(TokenType.Comma));
        }
        
        Consume(TokenType.RightParen, "')'가 필요합니다");
        
        if (callee is VariableNode variable)
        {
            return new FunctionCallNode(variable.Name, [.. arguments]);
        }
        else if (callee is MemberAccessNode memberAccess)
        {
            return new MethodCallNode(memberAccess.Object, memberAccess.MemberName, [.. arguments]);
        }
        
        throw new ParseException("함수 호출은 식별자 또는 멤버 접근에서만 가능합니다", Current());
    }
    
    private AstNode FinishMemberAccess(AstNode obj)
    {
        var memberToken = Consume(TokenType.Identifier, "멤버 이름이 필요합니다");
        var memberName = memberToken.Literal as string ?? new string(memberToken.Lexeme.Span);
        
        return new MemberAccessNode(obj, memberName)
        {
            Line = memberToken.Line,
            Column = memberToken.Column
        };
    }
    
    private AstNode FinishIndexAccess(AstNode obj)
    {
        // 빈 슬라이스 확인 (arr[:end] 형태)
        if (Check(TokenType.Colon))
        {
            Advance(); // ':' 소비
            AstNode? end = null;
            if (!Check(TokenType.RightBracket))
            {
                end = ParseExpression();
            }
            Consume(TokenType.RightBracket, "']'가 필요합니다");
            return new SliceNode(obj, null, end); // start가 null인 경우
        }
        
        var index = ParseExpression();
        
        // 슬라이싱 지원 (arr[start:end], arr[start:])
        if (Match(TokenType.Colon))
        {
            AstNode? end = null;
            if (!Check(TokenType.RightBracket))
            {
                end = ParseExpression();
            }
            Consume(TokenType.RightBracket, "']'가 필요합니다");
            return new SliceNode(obj, index, end);
        }
        
        Consume(TokenType.RightBracket, "']'가 필요합니다");
        return new IndexAccessNode(obj, index);
    }
    
    private AstNode ParsePrimary()
    {
        try
        {
            if (Match(TokenType.IntegerLiteral))
            {
                var token = Previous();
                return new LiteralNode(token.Literal!, SeilType.Int) 
                { 
                    Line = token.Line, 
                    Column = token.Column 
                };
            }
            
            if (Match(TokenType.FloatLiteral))
            {
                var token = Previous();
                return new LiteralNode(token.Literal!, SeilType.Float) 
                { 
                    Line = token.Line, 
                    Column = token.Column 
                };
            }
            
            if (Match(TokenType.StringLiteral))
            {
                var token = Previous();
                return new LiteralNode(token.Literal!, SeilType.String) 
                { 
                    Line = token.Line, 
                    Column = token.Column 
                };
            }
            
            if (Match(TokenType.BooleanLiteral))
            {
                var token = Previous();
                return new LiteralNode(token.Literal!, SeilType.Bool) 
                { 
                    Line = token.Line, 
                    Column = token.Column 
                };
            }
            
            if (Match(TokenType.InterpolatedStringStart))
            {
                return ParseInterpolatedString();
            }
            
            if (Match(TokenType.Identifier))
            {
                var token = Previous();
                var name = new string(token.Lexeme.Span);
                return new VariableNode(name) 
                { 
                    Line = token.Line, 
                    Column = token.Column 
                };
            }
            
            if (Match(TokenType.Self))
            {
                var token = Previous();
                return new SelfTypeNode 
                { 
                    Line = token.Line, 
                    Column = token.Column 
                };
            }
            
            if (Match(TokenType.LeftParen))
            {
                // 뉴라인 건너뛰기 (여러 줄 괄호 표현식 지원)
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                
                var expr = ParseExpression();
                
                // 뉴라인 건너뛰기 (여러 줄 괄호 표현식 지원)
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                
                Consume(TokenType.RightParen, "')' 가 필요합니다");
                return expr;
            }
            
            if (Check(TokenType.LeftBracket))
            {
                return ParseArrayLiteral();
            }
            
            if (Check(TokenType.LeftBrace))
            {
                return ParseDictionaryLiteral();
            }
            
            // 조건부 표현식 지원 (if expr { expr } else { expr })
            if (Check(TokenType.If))
            {
                return ParseConditionalExpression();
            }
            
            // Match 표현식 지원
            if (Check(TokenType.Match))
            {
                return ParseMatchExpression();
            }
            
            throw new ParseException("예상치 못한 토큰입니다", Current());
        }
        catch (Exception ex) when (ex is not ParseException)
        {
            throw new ParseException($"파싱 중 오류 발생: {ex.Message}", Current());
        }
    }
    
    private AstNode ParseMatchExpression()
    {
        var matchToken = Consume(TokenType.Match, "match 키워드가 필요합니다");
        var expression = ParseExpression();
        
        Consume(TokenType.LeftBrace, "'{'가 필요합니다");
        
        var cases = new List<MatchCase>();
        
        while (!Check(TokenType.RightBrace) && !IsAtEnd())
        {
            if (Match(TokenType.Newline))
                continue;
                
            cases.Add(ParseMatchCase());
        }
        
        Consume(TokenType.RightBrace, "'}'가 필요합니다");
        
        return new MatchExpressionNode(expression, [.. cases])
        {
            Line = matchToken.Line,
            Column = matchToken.Column
        };
    }
    
    private MatchCase ParseMatchCase()
    {
        var pattern = ParseMatchPattern();
        Consume(TokenType.Arrow, "'->'가 필요합니다");
        
        AstNode body;
        if (Check(TokenType.LeftBrace))
        {
            // 블록 형태의 match case body
            body = ParseBlock();
        }
        else
        {
            // 단순 표현식 형태의 match case body
            body = ParseExpression();
        }
        
        // 선택적으로 줄바꿈이나 쉼표 허용
        if (Check(TokenType.Newline) || Check(TokenType.Comma))
            Advance();
        
        return new MatchCase(pattern, body);
    }
    
    private MatchPattern ParseMatchPattern()
    {
        // 와일드카드 패턴 (_)
        if (Match(TokenType.Identifier) && Previous().Lexeme.Span.SequenceEqual("_"))
        {
            return new WildcardPattern();
        }
        
        // 범위 패턴을 위해 첫 번째 표현식을 파싱
        var start = ParseExpression();
        
        // 범위 패턴 확인 (start..end)
        if (Match(TokenType.Range))
        {
            var end = ParseExpression();
            return new RangePattern(start, end);
        }
        else
        {
            // 일반 값 패턴
            return new ValuePattern(start);
        }
    }
    
    private AstNode ParseConditionalExpression()
    {
        var ifToken = Consume(TokenType.If, "if 키워드가 필요합니다");
        var condition = ParseExpression();
        
        Consume(TokenType.LeftBrace, "'{'가 필요합니다");
        
        // 뉴라인 건너뛰기 (여러 줄 지원)
        while (Check(TokenType.Newline) && !IsAtEnd())
        {
            Advance();
        }
        
        var thenExpression = ParseExpression();
        
        // 뉴라인 건너뛰기 (여러 줄 지원)
        while (Check(TokenType.Newline) && !IsAtEnd())
        {
            Advance();
        }
        
        Consume(TokenType.RightBrace, "'}'가 필요합니다");
        
        // 뉴라인 건너뛰기 (여러 줄에 걸친 조건부 표현식 지원)
        while (Check(TokenType.Newline) && !IsAtEnd())
        {
            Advance();
        }
        
        // else if 체인 지원
        if (Check(TokenType.Else))
        {
            Advance(); // else 소비
            
            // 뉴라인 건너뛰기
            while (Check(TokenType.Newline) && !IsAtEnd())
            {
                Advance();
            }
            
            if (Check(TokenType.If))
            {
                // else if - 재귀적으로 처리
                var elseIfExpression = ParseConditionalExpression();
                return new ConditionalExpressionNode(condition, thenExpression, elseIfExpression)
                {
                    Line = ifToken.Line,
                    Column = ifToken.Column
                };
            }
            else
            {
                // 일반 else
                Consume(TokenType.LeftBrace, "'{'가 필요합니다");
                
                // 뉴라인 건너뛰기 (여러 줄 지원)
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                
                var elseExpression = ParseExpression();
                
                // 뉴라인 건너뛰기 (여러 줄 지원)
                while (Check(TokenType.Newline) && !IsAtEnd())
                {
                    Advance();
                }
                
                Consume(TokenType.RightBrace, "'}'가 필요합니다");
                
                return new ConditionalExpressionNode(condition, thenExpression, elseExpression)
                {
                    Line = ifToken.Line,
                    Column = ifToken.Column
                };
            }
        }
        else
        {
            // else가 없는 경우에는 빈 문자열을 기본값으로 사용
            var emptyStringElse = new LiteralNode("", SeilType.String)
            {
                Line = ifToken.Line,
                Column = ifToken.Column
            };
            
            return new ConditionalExpressionNode(condition, thenExpression, emptyStringElse)
            {
                Line = ifToken.Line,
                Column = ifToken.Column
            };
        }
    }
    
    private AstNode ParseDictionaryLiteral()
    {
        var leftBrace = Consume(TokenType.LeftBrace, "'{'가 필요합니다");
        
        // 빈 사전 {}
        if (Check(TokenType.RightBrace))
        {
            Consume(TokenType.RightBrace, "'}'가 필요합니다");
            return new DictionaryLiteralNode([])
            {
                Line = leftBrace.Line,
                Column = leftBrace.Column
            };
        }
        
        // 사전 항목들 파싱
        var entries = new List<DictionaryEntry>();
        
        do
        {
            // 빈줄 건너뛰기 (다중 라인 사전 지원)
            while (Match(TokenType.Newline)) { }
            
            if (Check(TokenType.RightBrace))
                break; // 후행 쉼표 후 사전 종료
                
            var key = ParseExpression();
            Consume(TokenType.Colon, "':' 가 필요합니다");
            var value = ParseExpression();
            entries.Add(new DictionaryEntry(key, value));
            
            // 쉼표나 줄바꿈 후 계속
            if (!Match(TokenType.Comma))
            {
                // 쉼표가 없으면 줄바꿈이나 사전 종료여야 함
                while (Match(TokenType.Newline)) { }
                if (!Check(TokenType.RightBrace))
                {
                    throw new ParseException("','가 필요합니다", Current());
                }
                break;
            }
        } while (!Check(TokenType.RightBrace) && !IsAtEnd());
        
        Consume(TokenType.RightBrace, "'}'가 필요합니다");
        
        return new DictionaryLiteralNode([.. entries])
        {
            Line = leftBrace.Line,
            Column = leftBrace.Column
        };
    }
    
    private AstNode ParseInterpolatedString()
    {
        var token = Previous();
        var content = token.Literal?.ToString() ?? "";
        
        var parts = new List<InterpolatedStringPart>();
        ParseInterpolatedStringContent(content, parts, token.Line, token.Column);
        
        return new InterpolatedStringNode([.. parts])
        {
            Line = token.Line,
            Column = token.Column
        };
    }
    
    /// <summary>
    /// 보간 문자열 내용을 파싱합니다 - 중첩 중괄호와 복잡한 표현식 지원
    /// </summary>
    private void ParseInterpolatedStringContent(string content, List<InterpolatedStringPart> parts, int line, int column)
    {
        var i = 0;
        var textBuilder = new StringBuilder();
        
        while (i < content.Length)
        {
            var c = content[i];
            
            if (c == '\\' && i + 1 < content.Length)
            {
                // 이스케이프 시퀀스 처리
                i++; // '\' 건너뛰기
                var nextChar = content[i];
                switch (nextChar)
                {
                    case 'n':
                        textBuilder.Append('\n');
                        break;
                    case 't':
                        textBuilder.Append('\t');
                        break;
                    case 'r':
                        textBuilder.Append('\r');
                        break;
                    case '\\':
                        textBuilder.Append('\\');
                        break;
                    case '"':
                        textBuilder.Append('"');
                        break;
                    case '{':
                        textBuilder.Append('{');
                        break;
                    case '}':
                        textBuilder.Append('}');
                        break;
                    default:
                        textBuilder.Append(nextChar);
                        break;
                }
                i++;
            }
            else if (c == '{')
            {
                // 현재까지의 텍스트를 추가
                if (textBuilder.Length > 0)
                {
                    parts.Add(new InterpolatedStringText(textBuilder.ToString()));
                    textBuilder.Clear();
                }
                
                // 표현식 시작 - 중첩 중괄호 지원
                i++; // '{' 건너뛰기
                var exprStart = i;
                var braceCount = 1;
                var inString = false;
                var inChar = false;
                
                // 매칭되는 '}' 찾기 (중첩 고려)
                while (i < content.Length && braceCount > 0)
                {
                    var currentChar = content[i];
                    
                    if (!inString && !inChar)
                    {
                        if (currentChar == '"')
                        {
                            inString = true;
                        }
                        else if (currentChar == '\'')
                        {
                            inChar = true;
                        }
                        else if (currentChar == '{')
                        {
                            braceCount++;
                        }
                        else if (currentChar == '}')
                        {
                            braceCount--;
                        }
                    }
                    else if (inString)
                    {
                        if (currentChar == '\\' && i + 1 < content.Length)
                        {
                            // 이스케이프된 문자 건너뛰기
                            i++; // 다음 문자도 건너뛰기
                        }
                        else if (currentChar == '"')
                        {
                            inString = false;
                        }
                    }
                    else if (inChar)
                    {
                        if (currentChar == '\\' && i + 1 < content.Length)
                        {
                            // 이스케이프된 문자 건너뛰기
                            i++; // 다음 문자도 건너뛰기
                        }
                        else if (currentChar == '\'')
                        {
                            inChar = false;
                        }
                    }
                    
                    i++;
                }
                
                if (braceCount > 0)
                {
                    throw new ParseException("보간 문자열에서 닫는 '}'를 찾을 수 없습니다", 
                        new Token(TokenType.Invalid, content.ToCharArray(), null, line, column));
                }
                
                // 표현식 텍스트 추출 (마지막 '}' 제외)
                var exprText = content.Substring(exprStart, i - exprStart - 1);
                
                // 표현식 파싱
                try
                {
                    var exprNode = ParseExpressionFromString(exprText);
                    parts.Add(new InterpolatedStringExpression(exprNode));
                }
                catch (Exception ex)
                {
                    throw new ParseException($"보간 문자열 표현식 파싱 오류: {ex.Message} (표현식: '{exprText}')", 
                        new Token(TokenType.Invalid, content.ToCharArray(), null, line, column));
                }
            }
            else
            {
                // 일반 텍스트
                textBuilder.Append(c);
                i++;
            }
        }
        
        // 남은 텍스트 추가
        if (textBuilder.Length > 0)
        {
            parts.Add(new InterpolatedStringText(textBuilder.ToString()));
        }
    }
    
    /// <summary>
    /// 문자열로부터 표현식을 파싱합니다
    /// </summary>
    private AstNode ParseExpressionFromString(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new ParseException("빈 표현식은 허용되지 않습니다");
        }
        
        // 새로운 렉서와 파서 생성
        var lexer = new SeilLexer(expression);
        var tokens = lexer.ScanTokens();
        
        // EOF 토큰 제거 (마지막 토큰)
        var tokensWithoutEof = tokens.Length > 0 && tokens[^1].Type == TokenType.EOF 
            ? tokens[..^1] 
            : tokens;
        
        if (tokensWithoutEof.Length == 0)
        {
            throw new ParseException("표현식이 비어있습니다");
        }
        
        var parser = new SeilParser(tokensWithoutEof, _options);
        
        try
        {
            return parser.ParseExpression();
        }
        catch (ParseException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ParseException($"표현식 파싱 중 오류: {ex.Message}");
        }
    }
    
    private SeilType ParseType()
    {
        // Self 타입 처리
        if (Match(TokenType.Self))
        {
            return SeilType.Self;
        }
        
        var typeToken = Consume(TokenType.Identifier, "타입 이름이 필요합니다");
        var typeName = typeToken.Literal as string ?? new string(typeToken.Lexeme.Span);
        
        return typeName switch
        {
            "int" => SeilType.Int,
            "float" => SeilType.Float,
            "string" => SeilType.String,
            "bool" => SeilType.Bool,
            "array" => SeilType.Array,
            "list" => SeilType.List,
            "dict" => SeilType.Dict,
            "map" => SeilType.Map,
            "void" => SeilType.Void,
            _ => SeilType.Struct // 사용자 정의 타입으로 처리
        };
    }
    
    // Trait 시스템 파싱 메서드들
    private AstNode ParseTraitDeclaration()
    {
        var traitToken = Consume(TokenType.Trait, "trait 키워드가 필요합니다");
        var nameToken = Consume(TokenType.Identifier, "trait 이름이 필요합니다");
        var name = nameToken.Literal as string ?? new string(nameToken.Lexeme.Span);
        
        // Super traits 파싱 (선택적)
        var superTraits = new List<string>();
        if (Match(TokenType.Implements))
        {
            do
            {
                var superTraitToken = Consume(TokenType.Identifier, "super trait 이름이 필요합니다");
                var superTraitName = superTraitToken.Literal as string ?? new string(superTraitToken.Lexeme.Span);
                superTraits.Add(superTraitName);
            } while (Match(TokenType.Comma));
        }
        
        Consume(TokenType.LeftBrace, "'{'가 필요합니다");
        
        var members = new List<TraitMember>();
        while (!Check(TokenType.RightBrace) && !IsAtEnd())
        {
            if (Match(TokenType.Newline))
                continue;
                
            members.Add(ParseTraitMember());
        }
        
        Consume(TokenType.RightBrace, "'}'가 필요합니다");
        
        return new TraitDeclarationNode(name, [.. superTraits], [.. members], [])
        {
            Line = traitToken.Line,
            Column = traitToken.Column
        };
    }
    
    private TraitMember ParseTraitMember()
    {
        var isStatic = Match(TokenType.Static);
        Consume(TokenType.Func, "func 키워드가 필요합니다");
        
        var nameToken = Consume(TokenType.Identifier, "메서드 이름이 필요합니다");
        var name = nameToken.Literal as string ?? new string(nameToken.Lexeme.Span);
        
        Consume(TokenType.LeftParen, "'('가 필요합니다");
        
        var parameters = new List<Parameter>();
        if (!Check(TokenType.RightParen))
        {
            do
            {
                var paramName = Consume(TokenType.Identifier, "매개변수 이름이 필요합니다");
                Consume(TokenType.Colon, "':'가 필요합니다");
                var paramType = ParseType();
                
                parameters.Add(new Parameter(
                    paramName.Literal as string ?? new string(paramName.Lexeme.Span),
                    paramType
                ));
            } while (Match(TokenType.Comma));
        }
        
        Consume(TokenType.RightParen, "')'가 필요합니다");
        
        var returnType = SeilType.Void;
        if (Match(TokenType.Arrow))
        {
            returnType = ParseType();
        }
        
        BlockNode? defaultImplementation = null;
        if (Check(TokenType.LeftBrace))
        {
            defaultImplementation = ParseBlock();
        }
        else
        {
            Consume(TokenType.Semicolon, "';'가 필요합니다");
        }
        
        return new TraitMember(name, [.. parameters], returnType, defaultImplementation, isStatic);
    }
    
    private AstNode ParseTraitImplementation()
    {
        var implToken = Consume(TokenType.Impl, "impl 키워드가 필요합니다");
        var traitNameToken = Consume(TokenType.Identifier, "trait 이름이 필요합니다");
        var traitName = traitNameToken.Literal as string ?? new string(traitNameToken.Lexeme.Span);
        
        Consume(TokenType.For, "for 키워드가 필요합니다");
        
        var targetTypeToken = Consume(TokenType.Identifier, "대상 타입 이름이 필요합니다");
        var targetType = targetTypeToken.Literal as string ?? new string(targetTypeToken.Lexeme.Span);
        
        Consume(TokenType.LeftBrace, "'{'가 필요합니다");
        
        var members = new List<TraitMember>();
        while (!Check(TokenType.RightBrace) && !IsAtEnd())
        {
            if (Match(TokenType.Newline))
                continue;
                
            members.Add(ParseTraitMember());
        }
        
        Consume(TokenType.RightBrace, "'}'가 필요합니다");
        
        return new TraitImplementationNode(traitName, targetType, [.. members], [])
        {
            Line = implToken.Line,
            Column = implToken.Column
        };
    }
    
    private AstNode ParseStructDeclaration()
    {
        var structToken = Consume(TokenType.Struct, "struct 키워드가 필요합니다");
        var nameToken = Consume(TokenType.Identifier, "struct 이름이 필요합니다");
        var name = nameToken.Literal as string ?? new string(nameToken.Lexeme.Span);
        
        // Implements 절 파싱 (선택적)
        var implementedTraits = new List<string>();
        if (Match(TokenType.Implements))
        {
            do
            {
                var traitToken = Consume(TokenType.Identifier, "trait 이름이 필요합니다");
                var traitName = traitToken.Literal as string ?? new string(traitToken.Lexeme.Span);
                implementedTraits.Add(traitName);
            } while (Match(TokenType.Comma));
        }
        
        Consume(TokenType.LeftBrace, "'{'가 필요합니다");
        
        var fields = new List<StructField>();
        var traitImplementations = new List<TraitMember>();
        
        while (!Check(TokenType.RightBrace) && !IsAtEnd())
        {
            if (Match(TokenType.Newline))
                continue;
            
            if (Check(TokenType.Let))
            {
                // 필드 파싱
                Consume(TokenType.Let, "let 키워드가 필요합니다");
                var fieldNameToken = Consume(TokenType.Identifier, "필드 이름이 필요합니다");
                var fieldName = fieldNameToken.Literal as string ?? new string(fieldNameToken.Lexeme.Span);
                Consume(TokenType.Colon, "':'가 필요합니다");
                var fieldType = ParseType();
                Consume(TokenType.Semicolon, "';'가 필요합니다");
                
                fields.Add(new StructField(fieldName, fieldType));
            }
            else if (Check(TokenType.Func))
            {
                // 메서드 구현 파싱
                traitImplementations.Add(ParseTraitMember());
            }
            else
            {
                throw new ParseException("struct 내부에는 필드 또는 메서드만 올 수 있습니다", Current());
            }
        }
        
        Consume(TokenType.RightBrace, "'}'가 필요합니다");
        
        return new StructDeclarationNode(name, [.. fields], [.. implementedTraits], [.. traitImplementations])
        {
            Line = structToken.Line,
            Column = structToken.Column
        };
    }
    
    // 기본 유틸리티 메서드들
    private void ConsumeNewlineOrSemicolon()
    {
        if (_options.AllowImplicitSemicolons)
        {
            // 줄바꿈이나 세미콜론, 또는 파일 끝이면 허용
            if (Check(TokenType.Newline) || Check(TokenType.Semicolon) || IsAtEnd())
            {
                if (!IsAtEnd())
                    Advance();
            }
        }
        else
        {
            if (!Match(TokenType.Semicolon))
            {
                Consume(TokenType.Newline, "';' 또는 줄바꿈이 필요합니다");
            }
        }
    }
    
    private Token Consume(TokenType type, string message)
    {
        if (Check(type))
            return Advance();
        
        throw new ParseException(message, Current());
    }
    
    private bool Match(params TokenType[] types)
    {
        foreach (var type in types)
        {
            if (Check(type))
            {
                Advance();
                return true;
            }
        }
        return false;
    }
    
    private bool Check(TokenType type) => !IsAtEnd() && Current().Type == type;
    
    private Token Advance()
    {
        if (!IsAtEnd()) _current++;
        return Previous();
    }
    
    private bool IsAtEnd() => _current >= _tokens.Length || Current().Type == TokenType.EOF;
    
    private Token Current() => _current < _tokens.Length ? _tokens[_current] : _tokens[^1];
    
    private Token Previous() => _tokens[_current - 1];
    
    private AstNode ParseArrayLiteral()
    {
        var leftBracket = Consume(TokenType.LeftBracket, "'['가 필요합니다");
        
        // 빈 배열 []
        if (Check(TokenType.RightBracket))
        {
            Consume(TokenType.RightBracket, "']'가 필요합니다");
            return new ArrayLiteralNode([])
            {
                Line = leftBracket.Line,
                Column = leftBracket.Column
            };
        }
        
        // 배열 요소들 파싱
        var elements = new List<AstNode>();
        
        do
        {
            // 빈줄 건너뛰기 (다중 라인 배열 지원)
            while (Match(TokenType.Newline)) { }
            
            if (Check(TokenType.RightBracket))
                break; // 후행 쉼표 후 배열 종료
                
            elements.Add(ParseExpression());
            
            // 쉼표나 줄바꿈 후 계속
            if (!Match(TokenType.Comma))
            {
                // 쉼표가 없으면 줄바꿈이나 배열 종료여야 함
                while (Match(TokenType.Newline)) { }
                if (!Check(TokenType.RightBracket))
                {
                    throw new ParseException("','가 필요합니다", Current());
                }
                break;
            }
        } while (!Check(TokenType.RightBracket) && !IsAtEnd());
        
        Consume(TokenType.RightBracket, "']'가 필요합니다");
        
        return new ArrayLiteralNode([.. elements])
        {
            Line = leftBracket.Line,
            Column = leftBracket.Column
        };
    }
}

/// <summary>
/// 파싱 예외
/// </summary>
public class ParseException : Exception
{
    public Token Token { get; }
    
    public ParseException(string message, Token token) : base(message)
    {
        Token = token;
    }
    
    public ParseException(string message) : base(message)
    {
        Token = new Token(TokenType.Invalid, ReadOnlyMemory<char>.Empty, null, 1, 1);
    }
}