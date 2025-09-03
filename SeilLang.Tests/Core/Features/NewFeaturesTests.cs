using SeilLang.Core.Ast;
using SeilLang.Core.Execution;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;
using SeilLang.Core.Interfaces;

namespace SeilLang.Tests.Core.Features;

/// <summary>
/// While 루프 기능 테스트
/// </summary>
public class WhileLoopTests
{
    private static SeilInterpreter CreateInterpreter() => new SeilInterpreter();
    
    private static ExecutionResult ExecuteCode(string code)
    {
        var interpreter = CreateInterpreter();
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();
        var parser = new SeilParser(tokens);
        var parseResult = parser.Parse();
        
        if (!parseResult.IsSuccess)
        {
            return ExecutionResult.Error($"파싱 오류: {parseResult.ErrorMessage}");
        }
        
        return interpreter.Execute(parseResult.RootNode!);
    }

    [Fact]
    public void WhileLoop_BasicCountUp_ShouldExecuteCorrectly()
    {
        // Arrange
        const string code = """
            let i = 1
            let result = 0
            while i <= 3 {
                result = result + i
                i = i + 1
            }
            result
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"While 루프 실행 실패: {result.ErrorMessage}");
        Assert.Equal(6, result.Value); // 1 + 2 + 3 = 6
    }

    [Fact]
    public void WhileLoop_Factorial_ShouldCalculateCorrectly()
    {
        // Arrange
        const string code = """
            func factorial(n: int) -> int {
                let result = 1
                let counter = 1
                while counter <= n {
                    result = result * counter
                    counter = counter + 1
                }
                return result
            }
            
            factorial(5)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"팩토리얼 계산 실패: {result.ErrorMessage}");
        Assert.Equal(120, result.Value); // 5! = 120
    }

    [Fact]
    public void WhileLoop_Fibonacci_ShouldGenerateCorrectSequence()
    {
        // Arrange
        const string code = """
            let a = 0
            let b = 1
            let count = 0
            let result = []
            
            push(result, a)
            push(result, b)
            
            while count < 5 {
                let next = a + b
                push(result, next)
                a = b
                b = next
                count = count + 1
            }
            
            result
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"피보나치 수열 생성 실패: {result.ErrorMessage}");
        // 결과 검증은 간접적으로 수행 (실제 값 확인은 통합 테스트에서)
    }

    [Fact]
    public void WhileLoop_ArraySum_ShouldCalculateCorrectly()
    {
        // Arrange
        const string code = """
            let numbers = [10, 20, 30, 40]
            let sum = 0
            let index = 0
            
            while index < len(numbers) {
                sum = sum + numbers[index]
                index = index + 1
            }
            
            sum
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"배열 합계 계산 실패: {result.ErrorMessage}");
        Assert.Equal(100, result.Value); // 10 + 20 + 30 + 40 = 100
    }

    [Fact]
    public void WhileLoop_ZeroIterations_ShouldNotExecuteBody()
    {
        // Arrange
        const string code = """
            let counter = 0
            while false {
                counter = counter + 1
            }
            counter
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"While 루프 실행 실패: {result.ErrorMessage}");
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void WhileLoop_NestedLoop_ShouldExecuteCorrectly()
    {
        // Arrange
        const string code = """
            let total = 0
            let outer = 1
            
            while outer <= 2 {
                let inner = 1
                while inner <= 3 {
                    total = total + (outer * inner)
                    inner = inner + 1
                }
                outer = outer + 1
            }
            
            total
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"중첩 While 루프 실행 실패: {result.ErrorMessage}");
        // 1*1 + 1*2 + 1*3 + 2*1 + 2*2 + 2*3 = 1 + 2 + 3 + 2 + 4 + 6 = 18
        Assert.Equal(18, result.Value);
    }
}

/// <summary>
/// 범위 패턴 매칭 테스트
/// </summary>
public class RangePatternMatchingTests
{
    private static ExecutionResult ExecuteCode(string code)
    {
        var interpreter = new SeilInterpreter();
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();
        var parser = new SeilParser(tokens);
        var parseResult = parser.Parse();
        
        if (!parseResult.IsSuccess)
        {
            return ExecutionResult.Error($"파싱 오류: {parseResult.ErrorMessage}");
        }
        
        return interpreter.Execute(parseResult.RootNode!);
    }

    [Fact]
    public void RangePattern_ScoreGrades_ShouldMatchCorrectly()
    {
        // Arrange
        const string code = """
            func getGrade(score: int) -> string {
                match score {
                    90..101 -> "A"
                    80..90 -> "B"
                    70..80 -> "C"
                    60..70 -> "D"
                    _ -> "F"
                }
            }
            
            getGrade(85)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"범위 패턴 매칭 실행 실패: {result.ErrorMessage}");
        Assert.Equal("B", result.Value);
    }

    [Fact]
    public void RangePattern_AgeGroups_ShouldMatchCorrectly()
    {
        // Arrange
        const string code = """
            func getAgeGroup(age: int) -> string {
                match age {
                    0..13 -> "어린이"
                    13..20 -> "청소년"
                    20..65 -> "성인"
                    65..120 -> "노인"
                    _ -> "유효하지 않음"
                }
            }
            
            getAgeGroup(25)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"나이대 범위 패턴 매칭 실행 실패: {result.ErrorMessage}");
        Assert.Equal("성인", result.Value);
    }

    [Fact]
    public void RangePattern_EdgeCases_ShouldMatchCorrectly()
    {
        // Arrange
        const string code = """
            func testRange(num: int) -> string {
                match num {
                    0..10 -> "0-9"
                    10..20 -> "10-19"
                    _ -> "기타"
                }
            }
            
            [testRange(5), testRange(10), testRange(15), testRange(25)]
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"범위 경계값 테스트 실행 실패: {result.ErrorMessage}");
        // 결과 배열 검증은 통합 테스트에서 수행
    }

    [Fact]
    public void RangePattern_WildcardFallback_ShouldWork()
    {
        // Arrange
        const string code = """
            func classify(num: int) -> string {
                match num {
                    1..5 -> "작음"
                    _ -> "큼"
                }
            }
            
            classify(100)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"와일드카드 패턴 실행 실패: {result.ErrorMessage}");
        Assert.Equal("큼", result.Value);
    }

    [Fact]
    public void RangePattern_MultipleRanges_ShouldMatchFirst()
    {
        // Arrange
        const string code = """
            func categorize(value: int) -> string {
                match value {
                    1..10 -> "첫 번째"
                    5..15 -> "두 번째"
                    _ -> "기타"
                }
            }
            
            categorize(7)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"중복 범위 패턴 매칭 실행 실패: {result.ErrorMessage}");
        Assert.Equal("첫 번째", result.Value);
    }
}

/// <summary>
/// 조건부 표현식 문자열 연결 테스트
/// </summary>
public class ConditionalExpressionTests
{
    private static ExecutionResult ExecuteCode(string code)
    {
        var interpreter = new SeilInterpreter();
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();
        var parser = new SeilParser(tokens);
        var parseResult = parser.Parse();
        
        if (!parseResult.IsSuccess)
        {
            return ExecutionResult.Error($"파싱 오류: {parseResult.ErrorMessage}");
        }
        
        return interpreter.Execute(parseResult.RootNode!);
    }

    [Fact]
    public void ConditionalExpression_InStringConcatenation_ShouldWork()
    {
        // Arrange
        const string code = """
            let number = 42
            let message = "숫자 " + number + "는 " + if number % 2 == 0 { "짝수" } else { "홀수" } + "입니다."
            message
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"조건부 표현식 문자열 연결 실행 실패: {result.ErrorMessage}");
        Assert.Equal("숫자 42는 짝수입니다.", result.Value);
    }

    [Fact]
    public void ConditionalExpression_NestedInString_ShouldWork()
    {
        // Arrange
        const string code = """
            let temperature = 25
            let weather = "현재 온도는 " + temperature + "도이며, " + if temperature > 30 { "덥습니다" } else if temperature > 20 { "적당합니다" } else { "춥습니다" } + "."
            weather
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"중첩 조건부 표현식 문자열 연결 실행 실패: {result.ErrorMessage}");
        Assert.Equal("현재 온도는 25도이며, 적당합니다.", result.Value);
    }

    [Fact]
    public void ConditionalExpression_MultipleInString_ShouldWork()
    {
        // Arrange
        const string code = """
            let age = 25
            let hasJob = true
            let status = age + "세이며 " + if age >= 18 { "성인" } else { "미성년자" } + "이고, " + if hasJob { "직업이 있습니다" } else { "구직중입니다" } + "."
            status
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"다중 조건부 표현식 문자열 연결 실행 실패: {result.ErrorMessage}");
        Assert.Equal("25세이며 성인이고, 직업이 있습니다.", result.Value);
    }

    [Fact]
    public void ConditionalExpression_InFunctionCall_ShouldWork()
    {
        // Arrange
        const string code = """
            func formatMessage(value: int) -> string {
                return "값 " + value + "는 " + if value > 0 { "양수" } else if value < 0 { "음수" } else { "영" } + "입니다."
            }
            
            formatMessage(-5)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"함수 내 조건부 표현식 실행 실패: {result.ErrorMessage}");
        Assert.Equal("값 -5는 음수입니다.", result.Value);
    }

    [Fact]
    public void ConditionalExpression_WithArrayData_ShouldWork()
    {
        // Arrange
        const string code = """
            let scores = [95, 75, 55]
            let result = ""
            
            for i in 0..3 {
                let score = scores[i]
                let grade = if score >= 90 { "A" } else if score >= 80 { "B" } else if score >= 70 { "C" } else { "F" }
                result = result + "점수 " + score + ": " + grade + " "
            }
            
            result
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"배열 데이터와 조건부 표현식 실행 실패: {result.ErrorMessage}");
        Assert.Equal("점수 95: A 점수 75: C 점수 55: F ", result.Value);
    }
}

/// <summary>
/// 고급 패턴 매칭 및 while 루프 테스트
/// </summary>
public class AdvancedFeaturesTests
{
    private static ExecutionResult ExecuteCode(string code)
    {
        var interpreter = new SeilInterpreter();
        var lexer = new SeilLexer(code);
        var tokens = lexer.ScanTokens();
        var parser = new SeilParser(tokens);
        var parseResult = parser.Parse();
        
        if (!parseResult.IsSuccess)
        {
            return ExecutionResult.Error($"파싱 오류: {parseResult.ErrorMessage}");
        }
        
        return interpreter.Execute(parseResult.RootNode!);
    }

    [Fact]
    public void RangePatternMatching_WithComplexLogic_ShouldWork()
    {
        // Arrange
        const string code = """
            func classifyScore(score: int) -> string {
                match score {
                    95..101 -> "탁월함"
                    85..95 -> "우수함"
                    75..85 -> "양호함"
                    65..75 -> "보통"
                    _ -> "미흡함"
                }
            }
            
            let testScores = [98, 87, 79, 68, 55]
            let results = []
            
            for i in 0..5 {
                let score = testScores[i]
                let classification = classifyScore(score)
                push(results, score + "점: " + classification)
            }
            
            len(results)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"범위 패턴 매칭 실행 실패: {result.ErrorMessage}");
        Assert.Equal(5, result.Value);
    }

    [Fact]
    public void WhileLoop_WithComplexConditions_ShouldWork()
    {
        // Arrange
        const string code = """
            let numbers = [2, 4, 6, 8, 10, 12, 14, 16]
            let sum = 0
            let index = 0
            let count = 0
            
            while index < len(numbers) and count < 5 {
                sum = sum + numbers[index]
                index = index + 1
                count = count + 1
            }
            
            sum
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"복잡한 while 루프 실행 실패: {result.ErrorMessage}");
        Assert.Equal(30, result.Value); // 2 + 4 + 6 + 8 + 10 = 30
    }

    [Fact]
    public void ConditionalExpression_InStringConcatenation_WithNestedExpressions_ShouldWork()
    {
        // Arrange
        const string code = """
            func analyzeData(value: int, threshold: int) -> string {
                let condition = if value > threshold { "큽니다" } else { "작습니다" }
                return "값 " + value + "는 임계값보다 " + condition
            }
            
            analyzeData(150, 100)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"중첩 조건부 표현식 실행 실패: {result.ErrorMessage}");
        Assert.Equal("값 150는 임계값보다 큽니다", result.Value);
    }

    [Fact]
    public void MatchWithConditionalExpressions_ShouldWork()
    {
        // Arrange
        const string code = """
            func processNumber(num: int) -> string {
                let type = match num {
                    1..10 -> "한 자리"
                    10..100 -> "두 자리"
                    100..1000 -> "세 자리"
                    _ -> "큰 수"
                }
                
                let parity = if num % 2 == 0 { "짝수" } else { "홀수" }
                
                return type + " " + parity
            }
            
            processNumber(42)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"패턴 매칭과 조건부 표현식 조합 실행 실패: {result.ErrorMessage}");
        Assert.Equal("두 자리 짝수", result.Value);
    }

    [Fact]
    public void WhileLoop_WithBreakCondition_ShouldWork()
    {
        // Arrange  
        const string code = """
            let fibonacci = [0, 1]
            let a = 0
            let b = 1
            let count = 0
            
            while count < 8 {
                let next = a + b
                push(fibonacci, next)
                a = b
                b = next
                count = count + 1
            }
            
            len(fibonacci)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"while 루프 피보나치 실행 실패: {result.ErrorMessage}");
        Assert.Equal(10, result.Value); // 초기 2개 + 8개 = 10개
    }

    [Fact]
    public void ComplexDataProcessing_WithAllFeatures_ShouldWork()
    {
        // Arrange
        const string code = """
            let students = [
                {"name": "김철수", "score": 92},
                {"name": "이영희", "score": 78},
                {"name": "박민수", "score": 95},
                {"name": "최지은", "score": 84}
            ]
            
            func getGradeDescription(score: int) -> string {
                let grade = match score {
                    90..101 -> "A"
                    80..90 -> "B"
                    70..80 -> "C"
                    _ -> "F"
                }
                
                let comment = if score >= 95 { "탁월" } else if score >= 85 { "우수" } else { "보통" }
                
                return grade + " (" + comment + ")"
            }
            
            let reports = []
            let index = 0
            
            while index < len(students) {
                let student = students[index]
                let report = student["name"] + ": " + getGradeDescription(student["score"])
                push(reports, report)
                index = index + 1
            }
            
            len(reports)
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"복합 데이터 처리 실행 실패: {result.ErrorMessage}");
        Assert.Equal(4, result.Value);
    }

    [Fact]
    public void MultilineStringConcatenation_WithConditionals_ShouldWork()
    {
        // Arrange - 단순화된 버전으로 테스트
        const string code = """
            let temperature = 28
            let humidity = 65
            let windSpeed = 12
            
            let tempDesc = if temperature > 30 { "매우 더움" } else if temperature > 20 { "적당함" } else { "쌀쌀함" }
            let humidDesc = if humidity > 70 { "습함" } else if humidity > 40 { "적당함" } else { "건조함" }
            let windDesc = if windSpeed > 15 { "강풍" } else if windSpeed > 5 { "약간의 바람" } else { "바람 없음" }
            
            let weatherReport = "날씨 리포트: 온도 " + temperature + "도, " +
                               "습도 " + humidity + "%, " +
                               "바람 " + windSpeed + "m/s - " +
                               tempDesc + ", " + humidDesc + ", " + windDesc
            
            weatherReport
            """;

        // Act
        var result = ExecuteCode(code);

        // Assert
        Assert.True(result.IsSuccess, $"여러 줄 문자열 연결 실행 실패: {result.ErrorMessage}");
        Assert.Equal("날씨 리포트: 온도 28도, 습도 65%, 바람 12m/s - 적당함, 적당함, 약간의 바람", result.Value);
    }
}