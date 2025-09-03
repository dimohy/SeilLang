using SeilLang.Core;
using SeilLang.Core.CodeGeneration;

var compiler = new SeilCompiler();

const string seilCode = """
    trait Display {
        func display() -> string;
    }

    struct User implements Display {
        let name: string;
        
        func display() -> string {
            return name
        }
    }

    let user = User("김철수")
    print(user.display())
    """;

var result = compiler.Compile(seilCode, "csharp", new CodeGenerationOptions
{
    EnableOptimization = true,
    GenerateComments = true
});

if (result.IsSuccess)
{
    Console.WriteLine("=== 생성된 C# 코드 ===");
    Console.WriteLine(result.GeneratedCode);
}
else
{
    Console.WriteLine($"컴파일 실패: {result.ErrorMessage}");
}