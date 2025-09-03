using SeilLang.Core;

var compiler = new SeilCompiler();

var sourceCode = """
let x = 10
let y = 20
let z = x + ; // 3번째 줄에서 파싱 오류
print(z)
""";

var result = compiler.Execute(sourceCode);

Console.WriteLine($"성공: {result.IsSuccess}");
Console.WriteLine($"오류 메시지: {result.ErrorMessage}");
Console.WriteLine($"오류 라인: {result.ErrorLine}");
Console.WriteLine($"오류 컬럼: {result.ErrorColumn}");