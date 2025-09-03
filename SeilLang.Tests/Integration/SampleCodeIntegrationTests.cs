using SeilLang.Core;
using SeilLang.Core.Execution;
using SeilLang.Core.Lexing;
using SeilLang.Core.Parsing;
using SeilLang.Core.Interfaces;

namespace SeilLang.Tests.Integration;

/// <summary>
/// 샘플 코드 통합 테스트 - 모든 samples 디렉토리의 예제 검증
/// </summary>
public class SampleCodeIntegrationTests
{
    private readonly SeilCompiler _compiler;
    private readonly SeilInterpreter _interpreter;

    public SampleCodeIntegrationTests()
    {
        // 테스트 환경에서 UTF-8 인코딩 설정
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
        }
        catch
        {
            // 인코딩 설정 실패 시 무시 (일부 테스트 환경에서 설정 불가)
        }
        
        _compiler = new SeilCompiler();
        _interpreter = new SeilInterpreter();
    }

    [Fact]
    public void Sample01_HelloWorld_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            print("안녕하세요, Seil 월드!")
            let message = "환영합니다!"
            print(message)
            
            func greet(name: string) -> string {
                return "Hello, " + name + "!"
            }
            
            print(greet("Seil"))
            
            let x = 10
            let y = 20
            let sum = x + y
            print("10 + 20 = " + sum)
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"Hello World 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample02_BasicTypes_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            let age: int = 25
            let temperature: int = -5
            print("나이: " + age)
            print("온도: " + temperature)
            
            let height: float = 175.5
            let weight: float = 68.3
            print("키: " + height + "cm")
            print("몸무게: " + weight + "kg")
            
            let name: string = "김철수"
            let city: string = "서울"
            print("이름: " + name)
            print("도시: " + city)
            
            let isStudent: bool = true
            let hasJob: bool = false
            print("학생 여부: " + isStudent)
            print("직업 유무: " + hasJob)
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"기본 타입 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample03_Functions_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            func greet(name: string) -> string {
                return "안녕하세요, " + name + "님!"
            }
            
            print(greet("철수"))
            
            func add(a: int, b: int) -> int {
                return a + b
            }
            
            func multiply(x: float, y: float) -> float {
                return x * y
            }
            
            print("5 + 3 = " + add(5, 3))
            print("2.5 * 4.0 = " + multiply(2.5, 4.0))
            
            func factorial(n: int) -> int {
                if n <= 1 {
                    return 1
                } else {
                    return n * factorial(n - 1)
                }
            }
            
            print("5! = " + factorial(5))
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"함수 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample04_Conditionals_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            let age = 25
            let hasLicense = true
            
            if age >= 18 {
                print("성인입니다")
            } else {
                print("미성년자입니다")
            }
            
            if age >= 18 and hasLicense {
                print("운전 가능합니다")
            } else {
                print("운전할 수 없습니다")
            }
            
            func getGrade(score: int) -> string {
                if score >= 90 {
                    return "A"
                } else if score >= 80 {
                    return "B"
                } else if score >= 70 {
                    return "C"
                } else if score >= 60 {
                    return "D"
                } else {
                    return "F"
                }
            }
            
            let mathScore = 85
            print("수학 점수: " + mathScore + " (등급: " + getGrade(mathScore) + ")")
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"조건문 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample05_Loops_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            print("1부터 5까지:")
            for i in 1..6 {
                print("숫자: " + i)
            }
            
            print("3단:")
            for num in 1..4 {
                let result = 3 * num
                print("3 × " + num + " = " + result)
            }
            
            func sumRange(start: int, end: int) -> int {
                let total = 0
                for i in start..end {
                    total = total + i
                }
                return total
            }
            
            print("1부터 5까지의 합: " + sumRange(1, 6))
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"반복문 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample06_Arrays_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            let numbers = [1, 2, 3, 4, 5]
            
            let first = numbers[0]
            let last = numbers[4]
            print("첫 번째 요소: " + first)
            print("마지막 요소: " + last)
            
            numbers[2] = 10
            print("수정된 세 번째 요소: " + numbers[2])
            
            let names = ["김철수", "이영희", "박민수"]
            print("이름들:")
            for i in 0..3 {
                print("  " + names[i])
            }
            
            let empty = []
            print("빈 배열 생성됨")
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"배열 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample07_Dictionaries_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            let scores = {
                "김철수": 85,
                "이영희": 92,
                "박민수": 78
            }
            
            let kimScore = scores["김철수"]
            print("김철수 점수: " + kimScore)
            
            scores["김철수"] = 90
            print("김철수 수정된 점수: " + scores["김철수"])
            
            scores["최지현"] = 88
            
            let emptyDict = {}
            print("빈 딕셔너리 생성됨")
            
            let user = {
                "name": "홍길동",
                "age": 30,
                "city": "서울"
            }
            
            print("사용자 정보:")
            print("이름: " + user["name"])
            print("나이: " + user["age"])
            print("도시: " + user["city"])
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"딕셔너리 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample08_Traits_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            trait Display {
                func display() -> string;
            }
            
            struct User implements Display {
                let name: string;
                let age: int;
            
                func display() -> string {
                    return name + " (나이: " + age + "세)";
                }
            }
            
            struct Product implements Display {
                let name: string;
                let price: int;
            
                func display() -> string {
                    return name + " - " + price + "원";
                }
            }
            
            let user = User("김철수", 30)
            let product = Product("노트북", 1500000)
            
            print("사용자 정보: " + user.display())
            print("제품 정보: " + product.display())
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"Trait 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample09_Match_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            func getDayName(dayNumber: int) -> string {
                match dayNumber {
                    1 -> "월요일"
                    2 -> "화요일"
                    3 -> "수요일"
                    4 -> "목요일"
                    5 -> "금요일"
                    6 -> "토요일"
                    7 -> "일요일"
                    _ -> "잘못된 요일"
                }
            }
            
            print("요일 확인:")
            for i in 1..4 {
                print(i + "번: " + getDayName(i))
            }
            
            func getGrade(score: int) -> string {
                match score {
                    90..101 -> "A"
                    80..90 -> "B"
                    70..80 -> "C"
                    60..70 -> "D"
                    0..60 -> "F"
                    _ -> "유효하지 않은 점수"
                }
            }
            
            let testScore = 85
            print("점수 " + testScore + "의 등급: " + getGrade(testScore))
            
            func calculate(operation: string, a: int, b: int) -> int {
                match operation {
                    "+" -> a + b
                    "-" -> a - b
                    "*" -> a * b
                    "/" -> if b != 0 { a / b } else { 0 }
                    _ -> 0
                }
            }
            
            print("계산 결과:")
            print("10 + 5 = " + calculate("+", 10, 5))
            print("10 - 3 = " + calculate("-", 10, 3))
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"Match 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void Sample10_ComplexData_ShouldExecuteSuccessfully()
    {
        // Arrange
        const string code = """
            let classRooms = {
                "1반": [85, 92, 78, 88, 95],
                "2반": [90, 87, 82, 91, 89],
                "3반": [88, 94, 86, 83, 92]
            }
            
            func calculateAverage(scores: array) -> float {
                let sum = 0
                let count = 0
                for i in 0..5 {
                    sum = sum + scores[i]
                    count = count + 1
                }
                return sum / count
            }
            
            print("반별 평균 점수:")
            print("1반 평균: " + calculateAverage(classRooms["1반"]))
            print("2반 평균: " + calculateAverage(classRooms["2반"]))
            
            let students = [
                {"name": "김철수", "grade": "A", "subject": "수학"},
                {"name": "이영희", "grade": "B+", "subject": "영어"},
                {"name": "박민수", "grade": "A-", "subject": "과학"}
            ]
            
            print("학생 세부 정보:")
            for i in 0..3 {
                let student = students[i]
                print(student["name"] + " - " + student["subject"] + ": " + student["grade"])
            }
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"복합 데이터 구조 실행 실패: {result.ErrorMessage}");
    }

    [Theory]
    [InlineData("let x = 10\nprint(x)", "기본 변수")]
    [InlineData("let arr = [1, 2, 3]\nprint(arr[1])", "배열 접근")]
    [InlineData("let dict = {\"key\": \"value\"}\nprint(dict[\"key\"])", "사전 접근")]
    [InlineData("func test() -> int { return 42 }\nprint(test())", "함수 호출")]
    [InlineData("if true { print(\"참\") } else { print(\"거짓\") }", "조건문")]
    [InlineData("for i in 1..3 { print(i) }", "반복문")]
    public void QuickSyntaxTests_ShouldExecuteSuccessfully(string code, string description)
    {
        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"{description} 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void AdvancedFeatures_ShouldWork()
    {
        // Arrange
        const string code = """
            // 중첩 함수 호출
            func double(x: int) -> int {
                return x * 2
            }
            
            func triple(x: int) -> int {
                return x * 3
            }
            
            func combined(x: int) -> int {
                return double(triple(x))
            }
            
            print("combined(5): " + combined(5))
            
            // 조건부 표현식
            let result = if true { "참" } else { "거짓" }
            print("조건부 표현식: " + result)
            
            // 복잡한 배열 조작
            let matrix = [
                [1, 2, 3],
                [4, 5, 6],
                [7, 8, 9]
            ]
            
            print("매트릭스 중앙값: " + matrix[1][1])
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"고급 기능 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void ExecuteCode_ComplexDataManipulation_WorksCorrectly()
    {
        // Arrange
        var code = """
            // 고급 데이터 조작 테스트
            let numbers = [1, 2, 3, 4, 5]
            let user = {
                "name": "김철수",
                "age": 30,
                "scores": [85, 90, 88]
            }
            
            // 배열 인덱싱
            print("첫 번째 숫자: " + numbers[0])
            print("사용자 이름: " + user["name"])
            
            // 중첩 접근
            print("첫 번째 점수: " + user["scores"][0])
            
            // 조건부 표현식
            let result = if true { "참" } else { "거짓" }
            print("조건부 표현식: " + result)
            
            // 복잡한 배열 조작
            let matrix = [
                [1, 2, 3],
                [4, 5, 6],
                [7, 8, 9]
            ]
            
            print("매트릭스 중앙값: " + matrix[1][1])
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"고급 기능 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void ExecuteCode_ElseIfStatement_WorksCorrectly()
    {
        // Arrange
        var code = """
            let score = 85
            let grade = ""
            
            if score >= 90 {
                grade = "A"
            } else if score >= 80 {
                grade = "B"
            } else if score >= 70 {
                grade = "C"
            } else {
                grade = "F"
            }
            
            print("등급: " + grade)
            """;

        // Act & Assert
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"else if 실행 실패: {result.ErrorMessage}");
    }

    [Fact]
    public void ExecuteCode_ComplexElseIfWithLogicalOperators_WorksCorrectly()
    {
        // Arrange
        var code = """
            let age = 25
            let hasLicense = true
            let canDrive = false
            
            if age >= 18 and hasLicense {
                canDrive = true
            } else if age >= 16 {
                canDrive = false  // 보호자 동승 필요
            } else {
                canDrive = false
            }
            
            if canDrive {
                print("운전 가능")
            } else {
                print("운전 불가")
            }
            """;

        // Act & Assert  
        var result = ExecuteCode(code);
        Assert.True(result.IsSuccess, $"복잡한 else if 실행 실패: {result.ErrorMessage}");
    }

    private ExecutionResult ExecuteCode(string code)
    {
        try
        {
            var lexer = new SeilLexer(code.AsSpan());
            var tokens = lexer.ScanTokens();
            
            var parser = new SeilParser(tokens);
            var parseResult = parser.Parse();
            
            if (!parseResult.IsSuccess)
            {
                return ExecutionResult.Error(parseResult.ErrorMessage ?? "파싱 실패");
            }
            
            return _interpreter.Execute(parseResult.RootNode!);
        }
        catch (Exception ex)
        {
            return ExecutionResult.Error(ex.Message);
        }
    }
}