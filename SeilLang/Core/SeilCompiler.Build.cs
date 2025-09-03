using System.Diagnostics;
using System.Text;

namespace SeilLang.Core;

/// <summary>
/// SeilCompiler의 빌드 관련 기능
/// </summary>
public partial class SeilCompiler
{
    /// <summary>
    /// Seil 코드를 Native AOT 실행 파일로 빌드
    /// </summary>
    public BuildResult BuildToNativeExecutable(string sourceCode, string projectName = "SeilProgram", string outputPath = ".")
    {
        try
        {
            // 1. C# 코드 생성
            var compileResult = CompileToExecutable(sourceCode, projectName, true);
            if (!compileResult.IsSuccess)
            {
                return BuildResult.Error($"컴파일 실패: {compileResult.ErrorMessage}");
            }
            
            // 2. 프로젝트 디렉토리 생성
            var projectDir = Path.Combine(outputPath, projectName);
            if (Directory.Exists(projectDir))
            {
                Directory.Delete(projectDir, true);
            }
            Directory.CreateDirectory(projectDir);
            
            // 3. 파일 생성
            var programPath = Path.Combine(projectDir, "Program.cs");
            var csprojPath = Path.Combine(projectDir, $"{projectName}.csproj");
            
            File.WriteAllText(programPath, compileResult.GeneratedCode, Encoding.UTF8);
            File.WriteAllText(csprojPath, CreateNativeAotCsprojContent(projectName), Encoding.UTF8);
            
            // 4. Native AOT 빌드 실행
            var buildResult = RunDotnetBuild(projectDir, true);
            if (!buildResult.Success)
            {
                return BuildResult.Error($"빌드 실패: {buildResult.Output}");
            }
            
            // 5. 실행 파일 경로 반환
            var executableName = OperatingSystem.IsWindows() ? $"{projectName}.exe" : projectName;
            var executablePath = Path.Combine(projectDir, "bin", "Release", "net10.0", "win-x64", "publish", executableName);
            
            return BuildResult.Success(executablePath, buildResult.Output);
        }
        catch (Exception ex)
        {
            return BuildResult.Error($"빌드 오류: {ex.Message}");
        }
    }
    
    private static string CreateNativeAotCsprojContent(string projectName)
    {
        return $"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>net10.0</TargetFramework>
                <AssemblyName>{projectName}</AssemblyName>
                <RootNamespace>{projectName}</RootNamespace>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <PublishAot>true</PublishAot>
                <InvariantGlobalization>false</InvariantGlobalization>
                <TrimMode>partial</TrimMode>
                <SuppressTrimAnalysisWarnings>true</SuppressTrimAnalysisWarnings>
                <RuntimeIdentifier>win-x64</RuntimeIdentifier>
                <SelfContained>true</SelfContained>
                <PublishSingleFile>true</PublishSingleFile>
                <PublishTrimmed>true</PublishTrimmed>
              </PropertyGroup>
            </Project>
            """;
    }
    
    private static BuildCommandResult RunDotnetBuild(string workingDirectory, bool nativeAot = false)
    {
        var command = nativeAot ? "publish -c Release" : "build";
        
        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = command,
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        var output = new StringBuilder();
        var error = new StringBuilder();

        using var process = new Process { StartInfo = startInfo };
        
        process.OutputDataReceived += (_, e) => { if (e.Data != null) output.AppendLine(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) error.AppendLine(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        var completed = process.WaitForExit(120000); // 2분 타임아웃 (Native AOT는 오래 걸림)
        
        if (!completed)
        {
            try { process.Kill(); } catch { }
            return new BuildCommandResult 
            { 
                Success = false, 
                Output = "빌드가 2분 내에 완료되지 않아 종료되었습니다." 
            };
        }

        var combinedOutput = output.ToString();
        if (error.Length > 0)
        {
            combinedOutput += "\nErrors:\n" + error.ToString();
        }

        return new BuildCommandResult 
        { 
            Success = process.ExitCode == 0, 
            Output = combinedOutput,
            ExitCode = process.ExitCode
        };
    }
}