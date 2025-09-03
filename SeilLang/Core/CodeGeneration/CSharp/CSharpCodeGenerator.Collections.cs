using System.Text;
using System.Globalization;

namespace SeilLang.Core.CodeGeneration.CSharp;

/// <summary>
/// CSharpCodeGenerator의 컬렉션 및 사용자 입력 메서드 부분
/// </summary>
public sealed partial class CSharpCodeGenerator
{
    private static void GenerateCollectionMethods(StringBuilder code)
    {
        // 배열 관련 메서드들
        code.AppendLine("    private static object? GetArrayElement(object? array, object? index)");
        code.AppendLine("    {");
        code.AppendLine("        if (array is object[] arr && index is not null)");
        code.AppendLine("        {");
        code.AppendLine("            var idx = ConvertToInt32(index);");
        code.AppendLine("            return idx >= 0 && idx < arr.Length ? arr[idx] : null;");
        code.AppendLine("        }");
        code.AppendLine("        return null;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object? GetElement(object? container, object? key)");
        code.AppendLine("    {");
        code.AppendLine("        if (container is object[] arr && key is not null)");
        code.AppendLine("        {");
        code.AppendLine("            return GetArrayElement(arr, key);");
        code.AppendLine("        }");
        code.AppendLine("        else if (container is Dictionary<object, object?> dict && key is not null)");
        code.AppendLine("        {");
        code.AppendLine("            return dict.TryGetValue(key, out var value) ? value : null;");
        code.AppendLine("        }");
        code.AppendLine("        return null;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static int GetLength(object? container)");
        code.AppendLine("    {");
        code.AppendLine("        if (container is object[] arr)");
        code.AppendLine("        {");
        code.AppendLine("            return arr.Length;");
        code.AppendLine("        }");
        code.AppendLine("        else if (container is Dictionary<object, object?> dict)");
        code.AppendLine("        {");
        code.AppendLine("            return dict.Count;");
        code.AppendLine("        }");
        code.AppendLine("        else if (container is string str)");
        code.AppendLine("        {");
        code.AppendLine("            return str.Length;");
        code.AppendLine("        }");
        code.AppendLine("        return 0;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private object? PushToArray(object? array, object? value)");
        code.AppendLine("    {");
        code.AppendLine("        if (array is object[] arr)");
        code.AppendLine("        {");
        code.AppendLine("            var list = new List<object?>(arr) { value };");
        code.AppendLine("            return list.ToArray();");
        code.AppendLine("        }");
        code.AppendLine("        return array;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private object? PopFromArray(object? array)");
        code.AppendLine("    {");
        code.AppendLine("        if (array is object[] arr && arr.Length > 0)");
        code.AppendLine("        {");
        code.AppendLine("            return arr[arr.Length - 1];");
        code.AppendLine("        }");
        code.AppendLine("        return null;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object[] CreateEmptyArray()");
        code.AppendLine("    {");
        code.AppendLine("        return new object[0];");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static Dictionary<object, object?> CreateEmptyDictionary()");
        code.AppendLine("    {");
        code.AppendLine("        return new Dictionary<object, object?>();");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private void SetElement(object? container, object? key, object? value)");
        code.AppendLine("    {");
        code.AppendLine("        switch (container)");
        code.AppendLine("        {");
        code.AppendLine("            case object[] arr when key is not null:");
        code.AppendLine("                var idx = ConvertToInt32(key);");
        code.AppendLine("                if (idx >= 0 && idx < arr.Length)");
        code.AppendLine("                {");
        code.AppendLine("                    arr[idx] = value;");
        code.AppendLine("                }");
        code.AppendLine("                break;");
        code.AppendLine("            case Dictionary<object, object?> dict when key is not null:");
        code.AppendLine("                dict[key] = value;");
        code.AppendLine("                break;");
        code.AppendLine("        }");
        code.AppendLine("    }");
        code.AppendLine();
        
        // 딕셔너리 관련 메서드들
        code.AppendLine("    private static bool HasDictionaryKey(object? dictionary, object? key)");
        code.AppendLine("    {");
        code.AppendLine("        return dictionary is Dictionary<object, object?> dict && key is not null && dict.ContainsKey(key);");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object[] GetDictionaryKeys(object? dictionary)");
        code.AppendLine("    {");
        code.AppendLine("        return dictionary is Dictionary<object, object?> dict ? dict.Keys.ToArray() : new object[0];");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object[] GetDictionaryValues(object? dictionary)");
        code.AppendLine("    {");
        code.AppendLine("        return dictionary is Dictionary<object, object?> dict ? dict.Values.ToArray() : new object[0];");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static bool RemoveFromDictionary(object? dictionary, object? key)");
        code.AppendLine("    {");
        code.AppendLine("        if (dictionary is Dictionary<object, object?> dict && key is not null)");
        code.AppendLine("        {");
        code.AppendLine("            return dict.Remove(key);");
        code.AppendLine("        }");
        code.AppendLine("        return false;");
        code.AppendLine("    }");
        code.AppendLine();
        
        // 순회 관련 메서드들
        code.AppendLine("    private static System.Collections.IEnumerable ConvertForIteration(object? collection)");
        code.AppendLine("    {");
        code.AppendLine("        if (collection is Dictionary<object, object?> dict)");
        code.AppendLine("        {");
        code.AppendLine("            foreach (var kvp in dict)");
        code.AppendLine("            {");
        code.AppendLine("                yield return new object[] { kvp.Key, kvp.Value };");
        code.AppendLine("            }");
        code.AppendLine("        }");
        code.AppendLine("        else if (collection is System.Collections.IEnumerable enumerable)");
        code.AppendLine("        {");
        code.AppendLine("            foreach (var item in enumerable)");
        code.AppendLine("            {");
        code.AppendLine("                yield return item is char chr ? chr.ToString() : item;");
        code.AppendLine("            }");
        code.AppendLine("        }");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object[] CreateRange(object? start, object? end = null, object? step = null)");
        code.AppendLine("    {");
        code.AppendLine("        var startVal = start != null ? ConvertToInt32(start) : 0;");
        code.AppendLine("        var endVal = end != null ? ConvertToInt32(end) : startVal;");
        code.AppendLine("        var stepVal = step != null ? ConvertToInt32(step) : 1;");
        code.AppendLine();
        code.AppendLine("        // range(n) -> 0부터 n-1까지");
        code.AppendLine("        if (end == null)");
        code.AppendLine("        {");
        code.AppendLine("            endVal = startVal;");
        code.AppendLine("            startVal = 0;");
        code.AppendLine("        }");
        code.AppendLine();
        code.AppendLine("        var result = new List<object>();");
        code.AppendLine("        if (stepVal > 0)");
        code.AppendLine("        {");
        code.AppendLine("            for (int i = startVal; i < endVal; i += stepVal)");
        code.AppendLine("            {");
        code.AppendLine("                result.Add(i);");
        code.AppendLine("            }");
        code.AppendLine("        }");
        code.AppendLine("        else if (stepVal < 0)");
        code.AppendLine("        {");
        code.AppendLine("            for (int i = startVal; i > endVal; i += stepVal)");
        code.AppendLine("            {");
        code.AppendLine("                result.Add(i);");
        code.AppendLine("            }");
        code.AppendLine("        }");
        code.AppendLine("        return result.ToArray();");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object[] EnumerateCollection(object? collection)");
        code.AppendLine("    {");
        code.AppendLine("        if (collection is object[] arr)");
        code.AppendLine("        {");
        code.AppendLine("            var result = new List<object>();");
        code.AppendLine("            for (int i = 0; i < arr.Length; i++)");
        code.AppendLine("            {");
        code.AppendLine("                result.Add(new object[] { i, arr[i] });");
        code.AppendLine("            }");
        code.AppendLine("            return result.ToArray();");
        code.AppendLine("        }");
        code.AppendLine("        else if (collection is string str)");
        code.AppendLine("        {");
        code.AppendLine("            var result = new List<object>();");
        code.AppendLine("            for (int i = 0; i < str.Length; i++)");
        code.AppendLine("            {");
        code.AppendLine("                result.Add(new object[] { i, str[i].ToString() });");
        code.AppendLine("            }");
        code.AppendLine("            return result.ToArray();");
        code.AppendLine("        }");
        code.AppendLine("        return new object[0];");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object[] RepeatValue(object? value, object? count)");
        code.AppendLine("    {");
        code.AppendLine("        var countVal = ConvertToInt32(count);");
        code.AppendLine("        var result = new object[Math.Max(0, countVal)];");
        code.AppendLine("        for (int i = 0; i < result.Length; i++)");
        code.AppendLine("        {");
        code.AppendLine("            result[i] = value;");
        code.AppendLine("        }");
        code.AppendLine("        return result;");
        code.AppendLine("    }");
        code.AppendLine();
    }
    
    private static void GenerateUserInputMethods(StringBuilder code)
    {
        code.AppendLine("    private static string GetUserInput(object? prompt)");
        code.AppendLine("    {");
        code.AppendLine("        Console.Write(ConvertToString(prompt));");
        code.AppendLine("        return Console.ReadLine() ?? \"\";");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static int GetUserInputInt(object? prompt)");
        code.AppendLine("    {");
        code.AppendLine("        while (true)");
        code.AppendLine("        {");
        code.AppendLine("            Console.Write(ConvertToString(prompt));");
        code.AppendLine("            var input = Console.ReadLine();");
        code.AppendLine("            if (int.TryParse(input, out var result))");
        code.AppendLine("            {");
        code.AppendLine("                return result;");
        code.AppendLine("            }");
        code.AppendLine("            Console.WriteLine(\"올바른 정수를 입력하세요.\");");
        code.AppendLine("        }");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static double GetUserInputFloat(object? prompt)");
        code.AppendLine("    {");
        code.AppendLine("        while (true)");
        code.AppendLine("        {");
        code.AppendLine("            Console.Write(ConvertToString(prompt));");
        code.AppendLine("            var input = Console.ReadLine();");
        code.AppendLine("            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))");
        code.AppendLine("            {");
        code.AppendLine("                return result;");
        code.AppendLine("            }");
        code.AppendLine("            Console.WriteLine(\"올바른 실수를 입력하세요.\");");
        code.AppendLine("        }");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static bool GetUserInputBool(object? prompt)");
        code.AppendLine("    {");
        code.AppendLine("        while (true)");
        code.AppendLine("        {");
        code.AppendLine("            Console.Write(ConvertToString(prompt));");
        code.AppendLine("            var input = Console.ReadLine()?.ToLower().Trim();");
        code.AppendLine("            if (input == \"y\" || input == \"yes\" || input == \"예\" || input == \"네\" || input == \"true\")");
        code.AppendLine("            {");
        code.AppendLine("                return true;");
        code.AppendLine("            }");
        code.AppendLine("            if (input == \"n\" || input == \"no\" || input == \"아니오\" || input == \"아니\" || input == \"false\")");
        code.AppendLine("            {");
        code.AppendLine("                return false;");
        code.AppendLine("            }");
        code.AppendLine("            Console.WriteLine(\"y/n, yes/no, 예/아니오, true/false 중 하나를 입력하세요.\");");
        code.AppendLine("        }");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object? GetUserInputChoice(object? choices, object? prompt)");
        code.AppendLine("    {");
        code.AppendLine("        if (choices is not object[] choiceArray || choiceArray.Length == 0)");
        code.AppendLine("        {");
        code.AppendLine("            Console.WriteLine(\"선택지가 없습니다.\");");
        code.AppendLine("            return null;");
        code.AppendLine("        }");
        code.AppendLine();
        code.AppendLine("        while (true)");
        code.AppendLine("        {");
        code.AppendLine("            Console.WriteLine(ConvertToString(prompt));");
        code.AppendLine("            for (int i = 0; i < choiceArray.Length; i++)");
        code.AppendLine("            {");
        code.AppendLine("                Console.WriteLine($\"{i + 1}. {ConvertToString(choiceArray[i])}\");");
        code.AppendLine("            }");
        code.AppendLine("            Console.Write(\"번호를 선택하세요: \");");
        code.AppendLine("            var input = Console.ReadLine();");
        code.AppendLine("            if (int.TryParse(input, out var choice) && choice >= 1 && choice <= choiceArray.Length)");
        code.AppendLine("            {");
        code.AppendLine("                return choiceArray[choice - 1];");
        code.AppendLine("            }");
        code.AppendLine("            Console.WriteLine($\"1부터 {choiceArray.Length} 사이의 번호를 입력하세요.\");");
        code.AppendLine("        }");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static string GetUserInputPassword(object? prompt)");
        code.AppendLine("    {");
        code.AppendLine("        Console.Write(ConvertToString(prompt));");
        code.AppendLine("        var password = new StringBuilder();");
        code.AppendLine("        while (true)");
        code.AppendLine("        {");
        code.AppendLine("            var key = Console.ReadKey(true);");
        code.AppendLine("            if (key.Key == ConsoleKey.Enter)");
        code.AppendLine("            {");
        code.AppendLine("                Console.WriteLine();");
        code.AppendLine("                break;");
        code.AppendLine("            }");
        code.AppendLine("            else if (key.Key == ConsoleKey.Backspace && password.Length > 0)");
        code.AppendLine("            {");
        code.AppendLine("                password.Length--;");
        code.AppendLine("                Console.Write(\"\\b \\b\");");
        code.AppendLine("            }");
        code.AppendLine("            else if (!char.IsControl(key.KeyChar))");
        code.AppendLine("            {");
        code.AppendLine("                password.Append(key.KeyChar);");
        code.AppendLine("                Console.Write(\"*\");");
        code.AppendLine("            }");
        code.AppendLine("        }");
        code.AppendLine("        return password.ToString();");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static string GetUserInputMultiline(object? prompt, object? endKeyword)");
        code.AppendLine("    {");
        code.AppendLine("        Console.WriteLine(ConvertToString(prompt));");
        code.AppendLine("        var lines = new List<string>();");
        code.AppendLine("        var endKey = ConvertToString(endKeyword);");
        code.AppendLine("        var isEmpty = string.IsNullOrEmpty(endKey);");
        code.AppendLine();
        code.AppendLine("        if (!isEmpty)");
        code.AppendLine("        {");
        code.AppendLine("            Console.WriteLine($\"'{endKey}'를 입력하면 종료됩니다.\");");
        code.AppendLine("        }");
        code.AppendLine("        else");
        code.AppendLine("        {");
        code.AppendLine("            Console.WriteLine(\"빈 줄을 입력하면 종료됩니다.\");");
        code.AppendLine("        }");
        code.AppendLine();
        code.AppendLine("        while (true)");
        code.AppendLine("        {");
        code.AppendLine("            var line = Console.ReadLine() ?? \"\";");
        code.AppendLine("            ");
        code.AppendLine("            if (isEmpty && string.IsNullOrEmpty(line))");
        code.AppendLine("            {");
        code.AppendLine("                break;");
        code.AppendLine("            }");
        code.AppendLine("            else if (!isEmpty && line.Trim().Equals(endKey, StringComparison.OrdinalIgnoreCase))");
        code.AppendLine("            {");
        code.AppendLine("                break;");
        code.AppendLine("            }");
        code.AppendLine("            ");
        code.AppendLine("            lines.Add(line);");
        code.AppendLine("        }");
        code.AppendLine();
        code.AppendLine("        return string.Join(Environment.NewLine, lines);");
        code.AppendLine("    }");
        code.AppendLine();
    }
    
    private static void GenerateUtilityMethods(StringBuilder code)
    {
        code.AppendLine("    private static object? GetSlice(object? container, object? start, object? end)");
        code.AppendLine("    {");
        code.AppendLine("        if (container is object[] arr)");
        code.AppendLine("        {");
        code.AppendLine("            return GetArraySlice(arr, start, end);");
        code.AppendLine("        }");
        code.AppendLine("        else if (container is string str)");
        code.AppendLine("        {");
        code.AppendLine("            return GetStringSlice(str, start, end);");
        code.AppendLine("        }");
        code.AppendLine("        return null;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static object[] GetArraySlice(object[] array, object? start, object? end)");
        code.AppendLine("    {");
        code.AppendLine("        var length = array.Length;");
        code.AppendLine("        var startIdx = start != null ? ConvertToInt32(start) : 0;");
        code.AppendLine("        var endIdx = end != null ? ConvertToInt32(end) : length;");
        code.AppendLine();
        code.AppendLine("        // 음수 인덱스 처리");
        code.AppendLine("        if (startIdx < 0) startIdx = Math.Max(0, length + startIdx);");
        code.AppendLine("        if (endIdx < 0) endIdx = Math.Max(0, length + endIdx);");
        code.AppendLine();
        code.AppendLine("        // 범위 제한");
        code.AppendLine("        startIdx = Math.Max(0, Math.Min(startIdx, length));");
        code.AppendLine("        endIdx = Math.Max(startIdx, Math.Min(endIdx, length));");
        code.AppendLine();
        code.AppendLine("        var result = new object[endIdx - startIdx];");
        code.AppendLine("        Array.Copy(array, startIdx, result, 0, endIdx - startIdx);");
        code.AppendLine("        return result;");
        code.AppendLine("    }");
        code.AppendLine();
        
        code.AppendLine("    private static string GetStringSlice(string str, object? start, object? end)");
        code.AppendLine("    {");
        code.AppendLine("        var length = str.Length;");
        code.AppendLine("        var startIdx = start != null ? ConvertToInt32(start) : 0;");
        code.AppendLine("        var endIdx = end != null ? ConvertToInt32(end) : length;");
        code.AppendLine();
        code.AppendLine("        // 음수 인덱스 처리");
        code.AppendLine("        if (startIdx < 0) startIdx = Math.Max(0, length + startIdx);");
        code.AppendLine("        if (endIdx < 0) endIdx = Math.Max(0, length + endIdx);");
        code.AppendLine();
        code.AppendLine("        // 범위 제한");
        code.AppendLine("        startIdx = Math.Max(0, Math.Min(startIdx, length));");
        code.AppendLine("        endIdx = Math.Max(startIdx, Math.Min(endIdx, length));");
        code.AppendLine();
        code.AppendLine("        return str.Substring(startIdx, endIdx - startIdx);");
        code.AppendLine("    }");
    }
}