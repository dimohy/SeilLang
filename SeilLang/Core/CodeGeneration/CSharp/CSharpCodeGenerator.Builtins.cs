using System.Text;
using System.Globalization;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 내장 함수 및 런타임 생성 부분
/// </summary>
public sealed partial class CSharpCodeGenerator
{
    /// <summary>
    /// 내장 함수들과 유틸리티 메서드들 생성
    /// </summary>
    private static void GenerateBuiltinFunctions(StringBuilder code)
    {
        code.AppendLine("    private void InitializeBuiltinFunctions()");
        code.AppendLine("    {");
        code.AppendLine("        // 내장 함수들은 런타임에서 직접 처리");
        code.AppendLine("    }");
        code.AppendLine();
        
        GenerateVariableAndFunctionManagement(code);
        GenerateTypeConversionMethods(code);
        GenerateArithmeticAndComparisonMethods(code);
        GenerateCollectionMethods(code);
        GenerateUserInputMethods(code);
        GenerateUtilityMethods(code);
    }
    
    private static void GenerateVariableAndFunctionManagement(StringBuilder code)
    {
        code.AppendLine("    private object? GetVariable(string name)");
        code.AppendLine("    {");
        code.AppendLine("        return _variables.TryGetValue(name, out var value) ? value : null;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private object? CallFunction(string name, object?[] args)");
        code.AppendLine("    {");
        code.AppendLine("        if (_functions.TryGetValue(name, out var func))");
        code.AppendLine("        {");
        code.AppendLine("            return func(args);");
        code.AppendLine("        }");
        code.AppendLine("        throw new InvalidOperationException($\"함수 '{name}'을 찾을 수 없습니다\");");
        code.AppendLine("    }");
        code.AppendLine();
    }
    
    private static void GenerateTypeConversionMethods(StringBuilder code)
    {
        code.AppendLine("    private static string ConvertToString(object? value)");
        code.AppendLine("    {");
        code.AppendLine("        if (value == null) return \"null\";");
        code.AppendLine("        if (value is string s) return s;");
        code.AppendLine("        if (value is bool b) return b.ToString().ToLower();");
        code.AppendLine("        if (value is double d) return d.ToString(CultureInfo.InvariantCulture);");
        code.AppendLine("        if (value is float f) return f.ToString(CultureInfo.InvariantCulture);");
        code.AppendLine("        if (value is object[] arr) return \"[\" + string.Join(\", \", arr.Select(ConvertToString)) + \"]\";");
        code.AppendLine("        if (value is Dictionary<object, object?> dict) return \"{\" + string.Join(\", \", dict.Select(kv => ConvertToString(kv.Key) + \": \" + ConvertToString(kv.Value))) + \"}\";");
        code.AppendLine("        return value.ToString() ?? \"\";");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static bool ConvertToBoolean(object? value)");
        code.AppendLine("    {");
        code.AppendLine("        return value switch");
        code.AppendLine("        {");
        code.AppendLine("            null => false,");
        code.AppendLine("            bool b => b,");
        code.AppendLine("            string s => !string.IsNullOrEmpty(s),");
        code.AppendLine("            int i => i != 0,");
        code.AppendLine("            double d => d != 0.0,");
        code.AppendLine("            float f => f != 0.0f,");
        code.AppendLine("            _ => true");
        code.AppendLine("        };");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static double ConvertToDouble(object? value)");
        code.AppendLine("    {");
        code.AppendLine("        return value switch");
        code.AppendLine("        {");
        code.AppendLine("            null => 0.0,");
        code.AppendLine("            double d => d,");
        code.AppendLine("            float f => f,");
        code.AppendLine("            int i => i,");
        code.AppendLine("            string s when double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) => result,");
        code.AppendLine("            _ => 0.0");
        code.AppendLine("        };");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static int ConvertToInt32(object? value)");
        code.AppendLine("    {");
        code.AppendLine("        return value switch");
        code.AppendLine("        {");
        code.AppendLine("            null => 0,");
        code.AppendLine("            int i => i,");
        code.AppendLine("            double d => (int)d,");
        code.AppendLine("            float f => (int)f,");
        code.AppendLine("            string s when int.TryParse(s, out var result) => result,");
        code.AppendLine("            _ => 0");
        code.AppendLine("        };");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static int ParseInt(object? value)");
        code.AppendLine("    {");
        code.AppendLine("        if (value is string s && int.TryParse(s, out var result))");
        code.AppendLine("            return result;");
        code.AppendLine("        return ConvertToInt32(value);");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static double ParseFloat(object? value)");
        code.AppendLine("    {");
        code.AppendLine("        if (value is string s && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))");
        code.AppendLine("            return result;");
        code.AppendLine("        return ConvertToDouble(value);");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static bool ParseBool(object? value)");
        code.AppendLine("    {");
        code.AppendLine("        if (value is string s)");
        code.AppendLine("        {");
        code.AppendLine("            var lower = s.ToLower().Trim();");
        code.AppendLine("            return lower == \"true\" || lower == \"1\" || lower == \"yes\" || lower == \"y\" || lower == \"예\" || lower == \"네\";");
        code.AppendLine("        }");
        code.AppendLine("        return ConvertToBoolean(value);");
        code.AppendLine("    }");
        code.AppendLine();
    }
    
    private static void GenerateArithmeticAndComparisonMethods(StringBuilder code)
    {
        code.AppendLine("    private static object? AddValues(object? left, object? right)");
        code.AppendLine("    {");
        code.AppendLine("        if (left is string || right is string)");
        code.AppendLine("        {");
        code.AppendLine("            return ConvertToString(left) + ConvertToString(right);");
        code.AppendLine("        }");
        code.AppendLine("        return ConvertToDouble(left) + ConvertToDouble(right);");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object? PerformArithmetic(object? left, object? right, string op)");
        code.AppendLine("    {");
        code.AppendLine("        var leftVal = ConvertToDouble(left);");
        code.AppendLine("        var rightVal = ConvertToDouble(right);");
        code.AppendLine("        return op switch");
        code.AppendLine("        {");
        code.AppendLine("            \"-\" => leftVal - rightVal,");
        code.AppendLine("            \"*\" => leftVal * rightVal,");
        code.AppendLine("            \"/\" => rightVal != 0 ? leftVal / rightVal : throw new DivideByZeroException(),");
        code.AppendLine("            \"%\" => rightVal != 0 ? leftVal % rightVal : throw new DivideByZeroException(),");
        code.AppendLine("            \"<\" => leftVal < rightVal,");
        code.AppendLine("            \"<=\" => leftVal <= rightVal,");
        code.AppendLine("            \">\" => leftVal > rightVal,");
        code.AppendLine("            \">=\" => leftVal >= rightVal,");
        code.AppendLine("            _ => 0.0");
        code.AppendLine("        };");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static bool CompareValues(object? left, object? right, string op)");
        code.AppendLine("    {");
        code.AppendLine("        var isEqual = left?.Equals(right) ?? right is null;");
        code.AppendLine("        return op == \"==\" ? isEqual : !isEqual;");
        code.AppendLine("    }");
        code.AppendLine();
    }
}