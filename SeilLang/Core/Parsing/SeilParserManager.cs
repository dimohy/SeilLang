using SeilLang.Core.Interfaces;
using SeilLang.Core.Lexing;

namespace SeilLang.Core.Parsing;

/// <summary>
/// 파서 매니저 - IParser 인터페이스 구현
/// </summary>
public class SeilParserManager : IParser
{
    private Interfaces.ParsingOptions _options = new();
    
    public void Configure(Interfaces.ParsingOptions options)
    {
        _options = options;
    }
    
    public Interfaces.ParseResult Parse(ReadOnlySpan<Token> tokens)
    {
        // Interfaces.ParsingOptions를 Parsing.ParsingOptions로 변환
        var parsingOptions = new ParsingOptions
        {
            AllowImplicitSemicolons = _options.AllowImplicitSemicolons
        };
        
        var parser = new SeilParser(tokens, parsingOptions);
        var result = parser.Parse();
        
        // SeilParser의 결과를 IParser의 결과로 변환 - 라인 정보 포함
        if (result.IsSuccess && result.RootNode != null)
        {
            return Interfaces.ParseResult.Success(result.RootNode);
        }
        else
        {
            // 라인과 컬럼 정보를 포함하여 에러 결과 생성
            var errorResult = new Interfaces.ParseResult
            {
                IsSuccess = false,
                ErrorMessage = result.ErrorMessage ?? "알 수 없는 파싱 오류",
                ErrorToken = result.ErrorToken,
                ErrorLine = result.ErrorLine,
                ErrorColumn = result.ErrorColumn,
                RootNode = null
            };
            return errorResult;
        }
    }
}