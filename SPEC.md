# Seil 언어 사양서 (Language Specification)

## 개요

Seil은 현대적인 시스템 프로그래밍 언어로, 정적 타입 시스템과 Trait 기반 다형성을 제공합니다. C#으로 구현되어 인터프리터 실행과 Native AOT 컴파일을 모두 지원합니다.

## 어휘 구조 (Lexical Structure)

### 키워드 (Keywords)

```
let     func    if      else    for     while   in      return  match
trait   impl    struct  Self    static  true    false   and
or      not     implements      where   ..
```

### 연산자 (Operators)

#### 산술 연산자
- `+` : 덧셈, 문자열 연결
- `-` : 뺄셈
- `*` : 곱셈
- `/` : 나눗셈
- `%` : 나머지

#### 비교 연산자
- `==` : 같음
- `!=` : 다름
- `<` : 미만
- `<=` : 이하
- `>` : 초과
- `>=` : 이상

#### 논리 연산자
- `and` : 논리적 AND
- `or` : 논리적 OR
- `not` : 논리적 NOT

#### 할당 연산자
- `=` : 할당

#### 기타 연산자
- `->` : 함수 반환 타입 표시, 패턴 매칭 화살표
- `..` : 범위 연산자
- `.` : 멤버 접근
- `:` : 타입 명시, 슬라이싱
- `[` `]` : 인덱스 접근, 배열 리터럴, 슬라이싱
- `{` `}` : 딕셔너리 리터럴, 블록

### 구분자 (Delimiters)
- `(` `)` : 괄호
- `[` `]` : 대괄호
- `{` `}` : 중괄호
- `,` : 쉼표
- `;` : 세미콜론 (선택적)

### 리터럴 (Literals)

#### 정수 리터럴
```seil
42
-17
0
```

#### 실수 리터럴
```seil
3.14
-2.5
0.0
```

#### 문자열 리터럴
```seil
"안녕하세요"
"Hello, World!"
""
```

#### 불리언 리터럴
```seil
true
false
```

#### 배열 리터럴
```seil
[1, 2, 3]
["a", "b", "c"]
[1, "hello", true, 3.14]  // 다중 타입 지원
[]
```

#### 딕셔너리 리터럴
```seil
{"key": "value", "age": 25}
{"name": "김철수", "scores": [85, 90, 78], "isActive": true}  // 다중 타입 지원
{}
```

### 식별자 (Identifiers)

식별자는 문자 또는 밑줄로 시작하고, 이후에 문자, 숫자, 밑줄이 올 수 있습니다.

```seil
myVariable
_privateVar
camelCase
snake_case
```

## 타입 시스템 (Type System)

### 기본 타입 (Primitive Types)

#### `int` - 정수 타입
32비트 부호 있는 정수
```seil
let age: int = 25
```

#### `float` - 부동소수점 타입
32비트 단정밀도 부동소수점
```seil
let pi: float = 3.14159
```

#### `string` - 문자열 타입
UTF-8 인코딩 문자열
```seil
let name: string = "Seil"
```

#### `bool` - 불리언 타입
참(true) 또는 거짓(false)
```seil
let isReady: bool = true
```

### 복합 타입 (Composite Types)

#### `array` - 배열 타입
동일하거나 다중 타입의 요소들을 순서대로 저장
```seil
let numbers: array = [1, 2, 3, 4, 5]
let names: array = ["Alice", "Bob", "Charlie"]
let mixed: array = [1, "hello", true, 3.14]  // 다중 타입 배열
```

#### `dict` - 딕셔너리 타입
키-값 쌍으로 데이터 저장 (다중 타입 지원)
```seil
let person: dict = {"name": "John", "age": 30}
let complex: dict = {
    "name": "김철수",
    "scores": [85, 90, 78],
    "isActive": true,
    "metadata": {"created": "2024-01-01"}  // 중첩 딕셔너리
}
```

### 사용자 정의 타입

#### 구조체 (Struct)
```seil
struct Point {
    let x: int;
    let y: int;
}
```

### 타입 추론 (Type Inference)

명시적 타입 선언 없이 값으로부터 타입을 추론합니다.

```seil
let name = "Seil"        // string으로 추론
let age = 25             // int로 추론
let pi = 3.14            // float로 추론
let isActive = true      // bool로 추론
```

## 변수와 상수 (Variables and Constants)

### 변수 선언

```seil
let variableName = value
let variableName: type = value
let variableName: type
```

### 변수 할당

```seil
// 변수는 let으로 먼저 선언되어야 함
let count = 10
count = 20  // 할당 가능
```

### 예제

```seil
// 타입 추론
let message = "Hello"
let count = 10

// 명시적 타입
let name: string = "Seil"
let age: int = 25

// 초기값 없이 선언 (타입 필수)
let temperature: float
temperature = 36.5
```

## 함수 (Functions)

### 함수 선언

```seil
func functionName(param1: type1, param2: type2) -> returnType {
    // 함수 본문
    return value
}
```

### 매개변수가 없는 함수

```seil
func sayHello() -> string {
    return "Hello, World!"
}
```

### 반환값이 없는 함수

```seil
func printMessage(message: string) -> void {
    print(message)
}
```

### 재귀 함수

```seil
func factorial(n: int) -> int {
    if n <= 1 {
        return 1
    } else {
        return n * factorial(n - 1)
    }
}
```

## 제어 구조 (Control Structures)

### 조건문 (Conditional Statements)

#### if 문

```seil
if condition {
    // 실행 코드
}

if condition {
    // 조건이 참일 때
} else {
    // 조건이 거짓일 때
}

if condition1 {
    // 조건1이 참일 때
} else if condition2 {
    // 조건2가 참일 때
} else {
    // 모든 조건이 거짓일 때
}
```

#### else if 체이닝

여러 조건을 순차적으로 검사할 수 있습니다:

```seil
let score = 85

if score >= 90 {
    print("등급: A")
} else if score >= 80 {
    print("등급: B")
} else if score >= 70 {
    print("등급: C")
} else if score >= 60 {
    print("등급: D")
} else {
    print("등급: F")
}
```

복잡한 조건문과 논리 연산자 결합:

```seil
let age = 25
let hasLicense = true

if age >= 18 and hasLicense {
    print("운전 가능")
} else if age >= 16 {
    print("보호자 동승 시 운전 가능")
} else {
    print("운전 불가")
}
```

#### 조건부 표현식

Seil에서는 조건부 표현식을 문자열 연결 등 다양한 표현식 내에서 사용할 수 있습니다. 여러 줄에 걸친 복잡한 표현식도 지원합니다:

```seil
let result = if condition { trueValue } else { falseValue }

// 문자열 연결 내 조건부 표현식
let number = 42
let message = "숫자 " + number + "는 " + if number % 2 == 0 { "짝수" } else { "홀수" } + "입니다."

// 중첩 조건부 표현식
let temperature = 25
let weather = "현재 온도는 " + temperature + "도이며, " + 
              if temperature > 30 { "덥습니다" } 
              else if temperature > 20 { "적당합니다" } 
              else { "춥습니다" } + "."

// 여러 줄에 걸친 복잡한 조건부 표현식
let username = "김철수"
let age = 25
let hasSubscription = true

let detailedReport = "사용자 " + username + "님은 " +
                    if age >= 65 { "노인" }
                    else if age >= 18 { "성인" }
                    else { "미성년자" } + "이며, " +
                    if hasSubscription { "프리미엄 회원" }
                    else { "일반 회원" } + "입니다. " +
                    if age >= 18 and hasSubscription { "모든 서비스를 이용할 수 있습니다." }
                    else { "일부 서비스는 제한될 수 있습니다." }
```

### 반복문 (Loops)

#### for 루프 (범위 기반)

```seil
for variable in start..end {
    // 반복 실행할 코드
}
```

예제:
```seil
for i in 1..10 {
    print(i)  // 1부터 9까지 출력
}

for i in 0..5 {
    print("반복: " + i)
}
```

#### for-in 루프 (컬렉션 순회)

```seil
// 배열 순회
let fruits = ["apple", "banana", "cherry"]
for fruit in fruits {
    print("- " + fruit)
}

// 사전 순회 (키-값 쌍)
let scores = {"수학": 85, "영어": 92}
for pair in scores {
    print(pair[0] + ": " + pair[1])
}

// 문자열 순회 (각 문자)
for char in "Hello" {
    print(char)
}

// range 함수 활용
for i in range(5) {           // 0, 1, 2, 3, 4
    print(i)
}

for i in range(2, 8) {        // 2, 3, 4, 5, 6, 7
    print(i)
}

for i in range(0, 10, 2) {    // 0, 2, 4, 6, 8
    print(i)
}

// enumerate 활용 (인덱스와 값)
for item in enumerate(fruits) {
    print(item[0] + ": " + item[1])  // 0: apple, 1: banana, ...
}

// 사전 키/값만 순회
for key in keys_only(scores) {
    print("키: " + key)
}

for value in values_only(scores) {
    print("값: " + value)
}
```

#### while 루프

```seil
while condition {
    // 조건이 참인 동안 반복 실행
}
```

예제:
```seil
let i = 1
while i <= 5 {
    print("카운트: " + i)
    i = i + 1
}

// while 루프로 팩토리얼 계산
func factorial(n: int) -> int {
    let result = 1
    let counter = 1
    while counter <= n {
        result = result * counter
        counter = counter + 1
    }
    return result
}
```

### 패턴 매칭 (Pattern Matching)

Seil은 강력한 패턴 매칭을 지원하며, 범위 패턴도 포함됩니다:

```seil
match expression {
    pattern1 -> result1
    pattern2 -> result2
    _ -> defaultResult
}
```

#### 기본 패턴 매칭

```seil
func getDayName(day: int) -> string {
    match day {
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
```

#### 범위 패턴 매칭

```seil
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

func getAgeGroup(age: int) -> string {
    match age {
        0..13 -> "어린이"
        13..20 -> "청소년"
        20..65 -> "성인"
        65..120 -> "노인"
        _ -> "유효하지 않은 나이"
    }
}
```

범위 패턴은 `start..end` 형식으로 표현되며, `start <= value < end` 방식으로 동작합니다.

## 배열 및 딕셔너리 (Arrays and Dictionaries)

### 배열 (Arrays)

#### 생성과 초기화
```seil
let numbers = [1, 2, 3, 4, 5]
let names = ["Alice", "Bob", "Charlie"]
let mixed = [1, "hello", true, 3.14]  // 다중 타입 배열
let empty = []
```

#### 접근과 수정
```seil
let first = numbers[0]      // 첫 번째 요소
numbers[1] = 10             // 두 번째 요소 수정
```

#### 슬라이싱 (Python 스타일)
```seil
let slice = numbers[1:3]    // 인덱스 1부터 2까지
let fromStart = numbers[:3] // 처음부터 인덱스 2까지
let toEnd = numbers[2:]     // 인덱스 2부터 끝까지

// 음수 인덱스 지원
let lastTwo = numbers[-2:]  // 마지막 두 요소
let withoutLast = numbers[:-1] // 마지막 요소 제외

// 문자열 슬라이싱도 동일하게 지원
let text = "Hello, World!"
let hello = text[:5]        // "Hello"
let world = text[7:]        // "World!"
```

### 딕셔너리 (Dictionaries)

#### 생성과 초기화
```seil
let person = {
    "name": "John",
    "age": 30,
    "city": "Seoul"
}

let complex = {
    "name": "김철수",
    "scores": [85, 90, 78],
    "isActive": true,
    "metadata": {"created": "2024-01-01"}  // 중첩 딕셔너리
}

let empty = {}
```

#### 접근과 수정
```seil
let name = person["name"]   // 값 접근
person["age"] = 31          // 값 수정
person["job"] = "Developer" // 새 키-값 추가
```

## Trait 시스템 (Trait System)

### Trait 정의

```seil
trait TraitName {
    func methodName(params) -> returnType;
    func anotherMethod() -> void;
}
```

#### 기본 구현을 가진 Trait

```seil
trait Display {
    func display() -> string;
    
    func debugDisplay() -> string {
        return "[DEBUG] " + display()
    }
}
```

### Trait 상속

```seil
trait Clone {
    func clone() -> Self;
}

trait Display {
    func display() -> string;
}

trait Debug implements Display {
    func debug() -> string {
        return "Debug: " + display()
    }
}
```

### 구조체에서 Trait 구현

```seil
struct User implements Display, Clone {
    let name: string;
    let age: int;
    
    func display() -> string {
        return name + " (" + age + "세)"
    }
    
    func clone() -> Self {
        return User(name, age)
    }
}
```

### Trait 구현 블록

```seil
impl Display for int {
    func display() -> string {
        return self.toString()
    }
}
```

### Where 절 (제약 조건)

```seil
trait Comparable {
    func compare(other: Self) -> int;
}

func sort<T>(items: array<T>) -> array<T> where T: Comparable {
    // 정렬 구현
}
```

## 구조체 (Structures)

### 기본 구조체

```seil
struct Point {
    let x: int;
    let y: int;
}
```

### 메서드를 가진 구조체

```seil
struct Rectangle {
    let width: float;
    let height: float;
    
    func area() -> float {
        return width * height
    }
    
    func perimeter() -> float {
        return 2.0 * (width + height)
    }
}
```

### 구조체 인스턴스 생성

```seil
let point = Point(10, 20)
let rect = Rectangle(5.0, 3.0)
```

## 연산자 우선순위 (Operator Precedence)

우선순위가 높은 순서:

1. 멤버 접근: `.`
2. 인덱스 접근/슬라이싱: `[` `]`, `[:]`
3. 함수 호출: `(` `)`
4. 단항 연산자: `-`, `not`
5. 곱셈, 나눗셈, 나머지: `*`, `/`, `%`
6. 덧셈, 뺄셈: `+`, `-`
7. 비교 연산자: `<`, `<=`, `>`, `>=`
8. 동등 연산자: `==`, `!=`
9. 논리적 AND: `and`
10. 논리적 OR: `or`
11. 할당: `=`

## 세미콜론 정책 (Semicolon Policy)

세미콜론은 선택적입니다. 다음 경우에는 세미콜론이나 줄바꿈이 필요합니다:

- 같은 줄에 여러 문장이 있을 때
- 구조체 필드 선언 시

```seil
// 세미콜론 없이 (권장)
let name = "Seil"
let age = 25

// 세미콜론 사용
let name = "Seil"; let age = 25

// 구조체에서는 필수
struct Person {
    let name: string;
    let age: int;
}
```

## 주석 (Comments)

### 한 줄 주석

```seil
// 이것은 한 줄 주석입니다
let x = 10  // 변수 선언
```

### 여러 줄 주석

```seil
/*
이것은 여러 줄 주석입니다.
여러 줄에 걸쳐 설명할 수 있습니다.
*/
```

## 내장 함수 (Built-in Functions)

### 출력 함수

#### `print(value...)`
값들을 콘솔에 출력합니다.

```seil
print("Hello, World!")
print(42)
print(3.14)
print("여러", "값을", "한번에", 42)
```

### 입력 함수

#### `input([prompt])`
기본 문자열 입력

```seil
let name = input("이름을 입력하세요: ")
let message = input()  // 프롬프트 없이
```

#### `input_int([prompt])`
정수 입력 (자동 검증)

```seil
let age = input_int("나이: ")
let year = input_int()
```

#### `input_float([prompt])`
실수 입력 (자동 검증)

```seil
let height = input_float("키 (cm): ")
let weight = input_float()
```

#### `input_bool([prompt])`
Boolean 입력 (y/n, yes/no, true/false 지원)

```seil
let agree = input_bool("동의하시나요? (y/n): ")
let flag = input_bool()
```

#### `input_choice(choices, [prompt])`
선택지 입력

```seil
let options = ["옵션1", "옵션2", "옵션3"]
let choice = input_choice(options, "선택하세요:")
let selected = input_choice(["예", "아니오"])
```

#### `input_password([prompt])`
비밀번호 입력 (마스킹)

```seil
let password = input_password("비밀번호: ")
let secret = input_password()
```

#### `input_multiline([prompt], [end_keyword])`
여러 줄 입력

```seil
let lines = input_multiline("여러 줄을 입력하세요:", "END")
let text = input_multiline()  // 빈 줄로 종료
```

### 타입 변환 함수

#### `parse_int(str)`, `parse_float(str)`, `parse_bool(str)`
문자열을 해당 타입으로 변환

```seil
let num = parse_int("123")        // 123
let decimal = parse_float("3.14") // 3.14
let flag = parse_bool("true")     // true
```

### 컬렉션 함수

#### `len(collection)`
컬렉션의 길이를 반환합니다.

```seil
let arr = [1, 2, 3]
let dict = {"a": 1, "b": 2}
print(len(arr))   // 3
print(len(dict))  // 2
print(len("hello"))  // 5
```

#### 배열 조작 함수
```seil
let arr = [1, 2, 3]
push(arr, 4)      // [1, 2, 3, 4]
let last = pop(arr)  // 4, arr은 [1, 2, 3]
```

#### 딕셔너리 조작 함수
```seil
let dict = {"a": 1, "b": 2}
let keyArray = keys(dict)         // ["a", "b"]
let valueArray = values(dict)     // [1, 2]
let exists = has_key(dict, "a")   // true
remove(dict, "a")                 // {"b": 2}
```

### 순회 함수

#### `range(end)`, `range(start, end)`, `range(start, end, step)`
범위 배열 생성 (Python 스타일)

```seil
for i in range(5) {           // 0, 1, 2, 3, 4
    print(i)
}

for i in range(2, 8) {        // 2, 3, 4, 5, 6, 7
    print(i)
}

for i in range(0, 10, 2) {    // 0, 2, 4, 6, 8
    print(i)
}
```

#### `enumerate(array, [start])`
인덱스와 값 쌍 생성

```seil
let fruits = ["apple", "banana", "cherry"]
for item in enumerate(fruits) {
    print(item[0] + ": " + item[1])  // 0: apple, 1: banana, ...
}

for item in enumerate(fruits, 1) {
    print(item[0] + ": " + item[1])  // 1: apple, 2: banana, ...
}
```

#### `keys_only(dict)`, `values_only(dict)`
사전 키/값만 순회

```seil
let scores = {"수학": 85, "영어": 92}
for key in keys_only(scores) {
    print("키: " + key)
}

for value in values_only(scores) {
    print("값: " + value)
}
```

#### `repeat(value, count)`
반복 배열 생성

```seil
let zeros = repeat(0, 5)      // [0, 0, 0, 0, 0]
let hellos = repeat("hi", 3)  // ["hi", "hi", "hi"]
```

### 생성 함수

#### `array()`, `dict()`
빈 컬렉션 생성

```seil
let emptyArray = array()
let emptyDict = dict()
```

#### `min(a, b)`, `max(a, b)`
최솟값과 최댓값

```seil
let smaller = min(5, 10)  // 5
let larger = max(5, 10)   // 10
```

#### `abs(num)`
절댓값

```seil
let positive = abs(-5)    // 5
let stillPositive = abs(3) // 3
```

#### `random()`, `random_int(min, max)`
난수 생성

```seil
let randFloat = random()         // 0.0 ~ 1.0 사이
let randInt = random_int(1, 100) // 1 ~ 100 사이 정수
```

## 문법 (Grammar)

### EBNF 문법 정의

```ebnf
program = { statement } ;

statement = variableDeclaration
         | functionDeclaration
         | structDeclaration
         | traitDeclaration
         | traitImplementation
         | ifStatement
         | forLoop
         | forInLoop
         | whileLoop
         | returnStatement
         | expressionStatement ;

variableDeclaration = "let" IDENTIFIER [ ":" type ] [ "=" expression ] ;
assignment = IDENTIFIER "=" expression ;

functionDeclaration = "func" IDENTIFIER "(" [ parameters ] ")" [ "->" type ] block ;

parameters = parameter { "," parameter } ;
parameter = IDENTIFIER ":" type ;

block = "{" { statement } "}" ;

forLoop = "for" IDENTIFIER "in" expression ".." expression block ;
forInLoop = "for" IDENTIFIER "in" expression block ;
whileLoop = "while" expression block ;

expression = assignment ;
assignment = logicalOr [ "=" assignment ] ;
logicalOr = logicalAnd { "or" logicalAnd } ;
logicalAnd = equality { "and" equality } ;
equality = comparison { ( "==" | "!=" ) comparison } ;
comparison = term { ( "<" | "<=" | ">" | ">=" ) term } ;
term = factor { ( "+" | "-" ) factor } ;
factor = unary { ( "*" | "/" | "%" ) unary } ;
unary = ( "-" | "not" ) unary | call ;
call = primary { ( "(" [ arguments ] ")" | "." IDENTIFIER | indexAccess | slicing ) } ;
primary = IDENTIFIER | literal | "(" expression ")" | arrayLiteral | dictLiteral | conditionalExpression | matchExpression ;

indexAccess = "[" expression "]" ;
slicing = "[" [ expression ] ":" [ expression ] "]" ;

conditionalExpression = "if" expression "{" expression "}" "else" "{" expression "}" ;

matchExpression = "match" expression "{" { matchCase } "}" ;
matchCase = ( pattern | rangePattern ) "->" expression ;
pattern = expression ;
rangePattern = expression ".." expression ;

literal = INTEGER | FLOAT | STRING | BOOLEAN ;
arrayLiteral = "[" [ expression { "," expression } ] "]" ;
dictLiteral = "{" [ dictEntry { "," dictEntry } ] "}" ;
dictEntry = expression ":" expression ;

type = "int" | "float" | "string" | "bool" | "array" | "dict" | "void" | IDENTIFIER ;
```

## 예제 프로그램

### Hello World
```seil
print("Hello, Seil!")
```

### 사용자 입력과 조건부 표현식
```seil
let name = input("이름을 입력하세요: ")
let age = input_int("나이를 입력하세요: ")

let greeting = "안녕하세요, " + name + "님! " +
               if age >= 18 { "성인이시군요." }
               else { "미성년자시군요." }

print(greeting)
```

### 향상된 순회와 슬라이싱
```seil
// 배열 순회와 슬라이싱
let numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]

print("전체 배열: " + numbers)
print("처음 5개: " + numbers[:5])
print("마지막 3개: " + numbers[-3:])
print("3번째부터 7번째까지: " + numbers[2:7])

// enumerate를 사용한 인덱스와 값 순회
for item in enumerate(numbers[:5]) {
    print("인덱스 " + item[0] + ": " + item[1])
}

// 사전 순회 (키-값 쌍)
let scores = {"수학": 85, "영어": 92, "과학": 88}
for pair in scores {
    print(pair[0] + ": " + pair[1] + "점")
}

// 문자열 슬라이싱
let message = "Hello, Seil Programming Language!"
print("인사말: " + message[:5])      // "Hello"
print("언어명: " + message[7:11])    // "Seil"
print("마지막 단어: " + message[-9:]) // "Language!"
```

### While 루프 팩토리얼
```seil
func factorial(n: int) -> int {
    let result = 1
    let counter = 1
    while counter <= n {
        result = result * counter
        counter = counter + 1
    }
    return result
}

print("5! = " + factorial(5))
```

### 범위 패턴 매칭
```seil
func classifyTemperature(temp: int) -> string {
    match temp {
        -50..0 -> "빙점 이하"
        0..10 -> "추움"
        10..20 -> "서늘함"
        20..30 -> "적당함"
        30..40 -> "더움"
        _ -> "극한 온도"
    }
}

let temperatures = [-10, 5, 15, 25, 35, 50]
for i in range(len(temperatures)) {
    let temp = temperatures[i]
    print(temp + "도: " + classifyTemperature(temp))
}
```

### 다중 타입 컬렉션
```seil
// 다중 타입 배열
let mixedArray = [1, "hello", true, 3.14]
print(mixedArray[0])  // 1
print(mixedArray[1])  // "hello"

// 다중 타입 딕셔너리
let userData = {
    "name": "김철수",
    "age": 30,
    "scores": [85, 90, 78],
    "isActive": true
}
print("이름: " + userData["name"])
print("첫 번째 점수: " + userData["scores"][0])
```

### 구조체와 Trait
```seil
trait Shape {
    func area() -> float;
}

struct Circle implements Shape {
    let radius: float;
    
    func area() -> float {
        return 3.14159 * radius * radius
    }
}

let circle = Circle(5.0)
print("원의 넓이: " + circle.area())
```

### 복잡한 조건부 표현식
```seil
let products = [
    {"name": "노트북", "price": 1500000, "stock": 5},
    {"name": "마우스", "price": 50000, "stock": 0},
    {"name": "키보드", "price": 150000, "stock": 10}
]

for i in range(len(products)) {
    let product = products[i]
    let status = if product["stock"] > 0 { "재고 있음" } else { "품절" }
    let priceLevel = if product["price"] > 1000000 { "고가" } 
                     else if product["price"] > 100000 { "중가" } 
                     else { "저가" }
    
    // 여러 줄에 걸친 문자열 연결에서 조건부 표현식 사용
    let description = product["name"] + ": " + status + " (" + priceLevel + " 제품, " + 
                     product["price"] + "원) - " +
                     if product["stock"] > 10 { "충분한 재고" }
                     else if product["stock"] > 0 { "제한된 재고" }
                     else { "재고 부족" }
    
    print(description)
}
```

### 고급 사용자 입력 처리
```seil
print("=== 상품 주문 시스템 ===")

let name = input("고객명: ")
let age = input_int("나이: ")

let categories = ["전자제품", "의류", "도서", "식품"]
let category = input_choice(categories, "카테고리를 선택하세요:")

let vip = input_bool("VIP 회원이신가요? (y/n): ")
let quantity = input_int("수량: ")

// 할인율 계산 (여러 조건 고려)
let discountRate = if vip { 
    if age >= 65 { 0.2 } else { 0.15 }
} else {
    if age >= 65 { 0.1 } else { 0.05 }
}

let basePrice = 10000
let totalPrice = basePrice * quantity * (1.0 - discountRate)

print("=== 주문 요약 ===")
print("고객명: " + name + " (" + age + "세)")
print("카테고리: " + category)
print("수량: " + quantity)
print("할인율: " + (discountRate * 100) + "%")
print("총 금액: " + totalPrice + "원")
```

## 에러 처리 (계획 중)

향후 버전에서 추가될 예정:

```seil
// 계획된 문법
func divide(a: int, b: int) -> Result<int, string> {
    if b == 0 {
        return Err("0으로 나눌 수 없습니다")
    }
    return Ok(a / b)
}

match divide(10, 2) {
    Ok(value) -> print("결과: " + value)
    Err(error) -> print("에러: " + error)
}
```

## 제네릭 (계획 중)

향후 버전에서 추가될 예정:

```seil
// 계획된 문법
struct Container<T> {
    let value: T;
    
    func get() -> T {
        return value
    }
}

func identity<T>(value: T) -> T {
    return value
}
```

## 메모리 최적화

Seil 언어는 다음과 같은 메모리 최적화 기법을 사용합니다:

- **Span<T> 활용**: 어휘 분석에서 `ReadOnlySpan<char>`를 사용하여 메모리 할당 최소화
- **구조체 기반 토큰**: 값 타입을 활용하여 GC 압박 감소
- **Native AOT 호환**: 런타임 없이 실행되는 네이티브 바이너리 생성 가능
- **객체 풀링**: 빈번하게 생성되는 객체의 재사용을 통한 성능 향상
- **지연 평가**: 필요할 때만 계산하는 lazy evaluation 지원

## 성능 특징

- **빠른 파싱**: 단일 패스 파서로 빠른 구문 분석
- **효율적인 인터프리터**: 최적화된 AST 순회
- **메모리 효율성**: 최소한의 힙 할당
- **확장성**: 대용량 파일 처리 가능