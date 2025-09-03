using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;

namespace _16_calculator_app;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            var runtime = new SeilRuntime();
            runtime.Execute();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"오류: {ex.Message}");
            Environment.Exit(1);
        }
    }
}

public class SeilRuntime
{
    private readonly Dictionary<string, object?> _variables = new();
    private readonly Dictionary<string, Func<object?[], object?>> _functions = new();

    public void Execute()
    {
        InitializeBuiltinFunctions();
        Console.WriteLine(ConvertToString("=== 간단한 계산기 애플리케이션 ==="));
        _functions["showMenu"] = (args) =>
        {
            object? returnValue = null;
            Console.WriteLine(ConvertToString("\n=== 계산기 메뉴 ==="));
            Console.WriteLine(ConvertToString("1. 덧셈"));
            Console.WriteLine(ConvertToString("2. 뺄셈"));
            Console.WriteLine(ConvertToString("3. 곱셈"));
            Console.WriteLine(ConvertToString("4. 나눗셈"));
            Console.WriteLine(ConvertToString("5. 나머지"));
            Console.WriteLine(ConvertToString("6. 거듭제곱"));
            Console.WriteLine(ConvertToString("7. 종료"));
            return returnValue;
        };
        _functions["add"] = (args) =>
        {
            _variables["a"] = args.Length > 0 ? args[0] : null;
            _variables["b"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            returnValue = AddValues(GetVariable("a"), GetVariable("b"));
            return returnValue;
            return returnValue;
        };
        _functions["subtract"] = (args) =>
        {
            _variables["a"] = args.Length > 0 ? args[0] : null;
            _variables["b"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            returnValue = PerformArithmetic(GetVariable("a"), GetVariable("b"), "-");
            return returnValue;
            return returnValue;
        };
        _functions["multiply"] = (args) =>
        {
            _variables["a"] = args.Length > 0 ? args[0] : null;
            _variables["b"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            returnValue = PerformArithmetic(GetVariable("a"), GetVariable("b"), "*");
            return returnValue;
            return returnValue;
        };
        _functions["divide"] = (args) =>
        {
            _variables["a"] = args.Length > 0 ? args[0] : null;
            _variables["b"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            if (ConvertToBoolean(CompareValues(GetVariable("b"), 0, "==")))
            {
                returnValue = "오류: 0으로 나눌 수 없습니다";
                return returnValue;
            }
            else
            {
                returnValue = AddValues("", PerformArithmetic(GetVariable("a"), GetVariable("b"), "/"));
                return returnValue;
            }
            return returnValue;
        };
        _functions["modulo"] = (args) =>
        {
            _variables["a"] = args.Length > 0 ? args[0] : null;
            _variables["b"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            if (ConvertToBoolean(CompareValues(GetVariable("b"), 0, "==")))
            {
                returnValue = "오류: 0으로 나눌 수 없습니다";
                return returnValue;
            }
            else
            {
                returnValue = AddValues("", PerformArithmetic(GetVariable("a"), GetVariable("b"), "%"));
                return returnValue;
            }
            return returnValue;
        };
        _functions["power"] = (args) =>
        {
            _variables["base"] = args.Length > 0 ? args[0] : null;
            _variables["exponent"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["result"] = 1.0d;
            _variables["counter"] = 0;
            while (ConvertToBoolean(PerformArithmetic(GetVariable("counter"), GetVariable("exponent"), "<")))
            {
                _variables["result"] = PerformArithmetic(GetVariable("result"), GetVariable("base"), "*");
                _variables["counter"] = AddValues(GetVariable("counter"), 1);
            }
            returnValue = GetVariable("result");
            return returnValue;
            return returnValue;
        };
        _functions["calculateWithPattern"] = (args) =>
        {
            _variables["operation"] = args.Length > 0 ? args[0] : null;
            _variables["a"] = args.Length > 1 ? args[1] : null;
            _variables["b"] = args.Length > 2 ? args[2] : null;
            object? returnValue = null;
            ((Func<object?>)(() => { var _temp_71 = GetVariable("operation"); if (CompareValues(_temp_71, "add", "==")) { return AddValues("결과: ", AddValues(GetVariable("a"), GetVariable("b"))); } else if (CompareValues(_temp_71, "sub", "==")) { return AddValues("결과: ", PerformArithmetic(GetVariable("a"), GetVariable("b"), "-")); } else if (CompareValues(_temp_71, "mul", "==")) { return AddValues("결과: ", PerformArithmetic(GetVariable("a"), GetVariable("b"), "*")); } else if (CompareValues(_temp_71, "div", "==")) { return (ConvertToBoolean(CompareValues(GetVariable("b"), 0, "!=")) ? AddValues("결과: ", PerformArithmetic(GetVariable("a"), GetVariable("b"), "/")) : "오류: 0으로 나눌 수 없습니다"); } else if (true) { return "지원하지 않는 연산입니다"; } return null; }))();
            return returnValue;
        };
        _variables["history"] = CreateEmptyArray();
        _functions["addToHistory"] = (args) =>
        {
            _variables["operation"] = args.Length > 0 ? args[0] : null;
            _variables["a"] = args.Length > 1 ? args[1] : null;
            _variables["b"] = args.Length > 2 ? args[2] : null;
            _variables["result"] = args.Length > 3 ? args[3] : null;
            object? returnValue = null;
            _variables["record"] = AddValues(AddValues(AddValues(AddValues(AddValues(AddValues(AddValues(AddValues(GetVariable("operation"), ": "), GetVariable("a")), " "), GetVariable("operation")), " "), GetVariable("b")), " = "), GetVariable("result"));
            PushToArray(GetVariable("history"), GetVariable("record"));
            return returnValue;
        };
        _functions["showHistory"] = (args) =>
        {
            object? returnValue = null;
            Console.WriteLine(ConvertToString("\n=== 계산 기록 ==="));
            if (ConvertToBoolean(CompareValues(GetLength(GetVariable("history")), 0, "==")))
            {
                Console.WriteLine(ConvertToString("계산 기록이 없습니다."));
            }
            else
            {
                {
                    var _temp_72 = CreateRange(GetLength(GetVariable("history")));
                    foreach (var _temp_73 in ConvertForIteration(_temp_72))
                    {
                        _variables["i"] = _temp_73;
                        Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(GetVariable("i"), 1), ". "), GetElement(GetVariable("history"), GetVariable("i")))));
                    }
                }
            }
            return returnValue;
        };
        Console.WriteLine(ConvertToString("계산기 프로그램을 시작합니다!"));
        _variables["running"] = true;
        while (ConvertToBoolean(GetVariable("running")))
        {
            CallFunction("showMenu", new object?[] {  });
            _variables["choice"] = GetUserInputInt("선택하세요 (1-7): ");
            ((Func<object?>)(() => { var _temp_74 = GetVariable("choice"); if (CompareValues(_temp_74, 1, "==")) { return null; } else if (CompareValues(_temp_74, 2, "==")) { return null; } else if (CompareValues(_temp_74, 3, "==")) { return null; } else if (CompareValues(_temp_74, 4, "==")) { return null; } else if (CompareValues(_temp_74, 5, "==")) { return null; } else if (CompareValues(_temp_74, 6, "==")) { return null; } else if (CompareValues(_temp_74, 7, "==")) { return null; } else if (true) { return null; } return null; }))();
        }
        Console.WriteLine(ConvertToString("프로그램이 종료되었습니다."));
    }

    private void InitializeBuiltinFunctions()
    {
        // 내장 함수들은 런타임에서 직접 처리
    }

    private object? GetVariable(string name)
    {
        return _variables.TryGetValue(name, out var value) ? value : null;
    }

    private object? CallFunction(string name, object?[] args)
    {
        if (_functions.TryGetValue(name, out var func))
        {
            return func(args);
        }
        throw new InvalidOperationException($"함수 '{name}'을 찾을 수 없습니다");
    }

    private static string ConvertToString(object? value)
    {
        if (value == null) return "null";
        if (value is string s) return s;
        if (value is bool b) return b.ToString().ToLower();
        if (value is double d) return d.ToString(CultureInfo.InvariantCulture);
        if (value is float f) return f.ToString(CultureInfo.InvariantCulture);
        if (value is object[] arr) return "[" + string.Join(", ", arr.Select(ConvertToString)) + "]";
        if (value is Dictionary<object, object?> dict) return "{" + string.Join(", ", dict.Select(kv => ConvertToString(kv.Key) + ": " + ConvertToString(kv.Value))) + "}";
        return value.ToString() ?? "";
    }

    private static bool ConvertToBoolean(object? value)
    {
        return value switch
        {
            null => false,
            bool b => b,
            string s => !string.IsNullOrEmpty(s),
            int i => i != 0,
            double d => d != 0.0,
            float f => f != 0.0f,
            _ => true
        };
    }

    private static double ConvertToDouble(object? value)
    {
        return value switch
        {
            null => 0.0,
            double d => d,
            float f => f,
            int i => i,
            string s when double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) => result,
            _ => 0.0
        };
    }

    private static int ConvertToInt32(object? value)
    {
        return value switch
        {
            null => 0,
            int i => i,
            double d => (int)d,
            float f => (int)f,
            string s when int.TryParse(s, out var result) => result,
            _ => 0
        };
    }

    private static int ParseInt(object? value)
    {
        if (value is string s && int.TryParse(s, out var result))
            return result;
        return ConvertToInt32(value);
    }

    private static double ParseFloat(object? value)
    {
        if (value is string s && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
            return result;
        return ConvertToDouble(value);
    }

    private static bool ParseBool(object? value)
    {
        if (value is string s)
        {
            var lower = s.ToLower().Trim();
            return lower == "true" || lower == "1" || lower == "yes" || lower == "y" || lower == "예" || lower == "네";
        }
        return ConvertToBoolean(value);
    }

    private static object? AddValues(object? left, object? right)
    {
        if (left is string || right is string)
        {
            return ConvertToString(left) + ConvertToString(right);
        }
        return ConvertToDouble(left) + ConvertToDouble(right);
    }

    private static object? PerformArithmetic(object? left, object? right, string op)
    {
        var leftVal = ConvertToDouble(left);
        var rightVal = ConvertToDouble(right);
        return op switch
        {
            "-" => leftVal - rightVal,
            "*" => leftVal * rightVal,
            "/" => rightVal != 0 ? leftVal / rightVal : throw new DivideByZeroException(),
            "%" => rightVal != 0 ? leftVal % rightVal : throw new DivideByZeroException(),
            "<" => leftVal < rightVal,
            "<=" => leftVal <= rightVal,
            ">" => leftVal > rightVal,
            ">=" => leftVal >= rightVal,
            _ => 0.0
        };
    }

    private static bool CompareValues(object? left, object? right, string op)
    {
        var isEqual = left?.Equals(right) ?? right is null;
        return op == "==" ? isEqual : !isEqual;
    }

    private static object? GetArrayElement(object? array, object? index)
    {
        if (array is object[] arr && index is not null)
        {
            var idx = ConvertToInt32(index);
            return idx >= 0 && idx < arr.Length ? arr[idx] : null;
        }
        return null;
    }

    private static object? GetElement(object? container, object? key)
    {
        if (container is object[] arr && key is not null)
        {
            return GetArrayElement(arr, key);
        }
        else if (container is Dictionary<object, object?> dict && key is not null)
        {
            return dict.TryGetValue(key, out var value) ? value : null;
        }
        return null;
    }

    private static int GetLength(object? container)
    {
        if (container is object[] arr)
        {
            return arr.Length;
        }
        else if (container is Dictionary<object, object?> dict)
        {
            return dict.Count;
        }
        else if (container is string str)
        {
            return str.Length;
        }
        return 0;
    }

    private object? PushToArray(object? array, object? value)
    {
        if (array is object[] arr)
        {
            var list = new List<object?>(arr) { value };
            return list.ToArray();
        }
        return array;
    }

    private object? PopFromArray(object? array)
    {
        if (array is object[] arr && arr.Length > 0)
        {
            return arr[arr.Length - 1];
        }
        return null;
    }

    private static object[] CreateEmptyArray()
    {
        return new object[0];
    }

    private static Dictionary<object, object?> CreateEmptyDictionary()
    {
        return new Dictionary<object, object?>();
    }

    private void SetElement(object? container, object? key, object? value)
    {
        switch (container)
        {
            case object[] arr when key is not null:
                var idx = ConvertToInt32(key);
                if (idx >= 0 && idx < arr.Length)
                {
                    arr[idx] = value;
                }
                break;
            case Dictionary<object, object?> dict when key is not null:
                dict[key] = value;
                break;
        }
    }

    private static bool HasDictionaryKey(object? dictionary, object? key)
    {
        return dictionary is Dictionary<object, object?> dict && key is not null && dict.ContainsKey(key);
    }

    private static object[] GetDictionaryKeys(object? dictionary)
    {
        return dictionary is Dictionary<object, object?> dict ? dict.Keys.ToArray() : new object[0];
    }

    private static object[] GetDictionaryValues(object? dictionary)
    {
        return dictionary is Dictionary<object, object?> dict ? dict.Values.ToArray() : new object[0];
    }

    private static bool RemoveFromDictionary(object? dictionary, object? key)
    {
        if (dictionary is Dictionary<object, object?> dict && key is not null)
        {
            return dict.Remove(key);
        }
        return false;
    }

    private static System.Collections.IEnumerable ConvertForIteration(object? collection)
    {
        if (collection is Dictionary<object, object?> dict)
        {
            foreach (var kvp in dict)
            {
                yield return new object[] { kvp.Key, kvp.Value };
            }
        }
        else if (collection is System.Collections.IEnumerable enumerable)
        {
            foreach (var item in enumerable)
            {
                yield return item is char chr ? chr.ToString() : item;
            }
        }
    }

    private static object[] CreateRange(object? start, object? end = null, object? step = null)
    {
        var startVal = start != null ? ConvertToInt32(start) : 0;
        var endVal = end != null ? ConvertToInt32(end) : startVal;
        var stepVal = step != null ? ConvertToInt32(step) : 1;

        // range(n) -> 0부터 n-1까지
        if (end == null)
        {
            endVal = startVal;
            startVal = 0;
        }

        var result = new List<object>();
        if (stepVal > 0)
        {
            for (int i = startVal; i < endVal; i += stepVal)
            {
                result.Add(i);
            }
        }
        else if (stepVal < 0)
        {
            for (int i = startVal; i > endVal; i += stepVal)
            {
                result.Add(i);
            }
        }
        return result.ToArray();
    }

    private static object[] EnumerateCollection(object? collection)
    {
        if (collection is object[] arr)
        {
            var result = new List<object>();
            for (int i = 0; i < arr.Length; i++)
            {
                result.Add(new object[] { i, arr[i] });
            }
            return result.ToArray();
        }
        else if (collection is string str)
        {
            var result = new List<object>();
            for (int i = 0; i < str.Length; i++)
            {
                result.Add(new object[] { i, str[i].ToString() });
            }
            return result.ToArray();
        }
        return new object[0];
    }

    private static object[] RepeatValue(object? value, object? count)
    {
        var countVal = ConvertToInt32(count);
        var result = new object[Math.Max(0, countVal)];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = value;
        }
        return result;
    }

    private static string GetUserInput(object? prompt)
    {
        Console.Write(ConvertToString(prompt));
        return Console.ReadLine() ?? "";
    }

    private static int GetUserInputInt(object? prompt)
    {
        while (true)
        {
            Console.Write(ConvertToString(prompt));
            var input = Console.ReadLine();
            if (int.TryParse(input, out var result))
            {
                return result;
            }
            Console.WriteLine("올바른 정수를 입력하세요.");
        }
    }

    private static double GetUserInputFloat(object? prompt)
    {
        while (true)
        {
            Console.Write(ConvertToString(prompt));
            var input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
            {
                return result;
            }
            Console.WriteLine("올바른 실수를 입력하세요.");
        }
    }

    private static bool GetUserInputBool(object? prompt)
    {
        while (true)
        {
            Console.Write(ConvertToString(prompt));
            var input = Console.ReadLine()?.ToLower().Trim();
            if (input == "y" || input == "yes" || input == "예" || input == "네" || input == "true")
            {
                return true;
            }
            if (input == "n" || input == "no" || input == "아니오" || input == "아니" || input == "false")
            {
                return false;
            }
            Console.WriteLine("y/n, yes/no, 예/아니오, true/false 중 하나를 입력하세요.");
        }
    }

    private static object? GetUserInputChoice(object? choices, object? prompt)
    {
        if (choices is not object[] choiceArray || choiceArray.Length == 0)
        {
            Console.WriteLine("선택지가 없습니다.");
            return null;
        }

        while (true)
        {
            Console.WriteLine(ConvertToString(prompt));
            for (int i = 0; i < choiceArray.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {ConvertToString(choiceArray[i])}");
            }
            Console.Write("번호를 선택하세요: ");
            var input = Console.ReadLine();
            if (int.TryParse(input, out var choice) && choice >= 1 && choice <= choiceArray.Length)
            {
                return choiceArray[choice - 1];
            }
            Console.WriteLine($"1부터 {choiceArray.Length} 사이의 번호를 입력하세요.");
        }
    }

    private static string GetUserInputPassword(object? prompt)
    {
        Console.Write(ConvertToString(prompt));
        var password = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }
            else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write("*");
            }
        }
        return password.ToString();
    }

    private static string GetUserInputMultiline(object? prompt, object? endKeyword)
    {
        Console.WriteLine(ConvertToString(prompt));
        var lines = new List<string>();
        var endKey = ConvertToString(endKeyword);
        var isEmpty = string.IsNullOrEmpty(endKey);

        if (!isEmpty)
        {
            Console.WriteLine($"'{endKey}'를 입력하면 종료됩니다.");
        }
        else
        {
            Console.WriteLine("빈 줄을 입력하면 종료됩니다.");
        }

        while (true)
        {
            var line = Console.ReadLine() ?? "";
            
            if (isEmpty && string.IsNullOrEmpty(line))
            {
                break;
            }
            else if (!isEmpty && line.Trim().Equals(endKey, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
            
            lines.Add(line);
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static object? GetSlice(object? container, object? start, object? end)
    {
        if (container is object[] arr)
        {
            return GetArraySlice(arr, start, end);
        }
        else if (container is string str)
        {
            return GetStringSlice(str, start, end);
        }
        return null;
    }

    private static object[] GetArraySlice(object[] array, object? start, object? end)
    {
        var length = array.Length;
        var startIdx = start != null ? ConvertToInt32(start) : 0;
        var endIdx = end != null ? ConvertToInt32(end) : length;

        // 음수 인덱스 처리
        if (startIdx < 0) startIdx = Math.Max(0, length + startIdx);
        if (endIdx < 0) endIdx = Math.Max(0, length + endIdx);

        // 범위 제한
        startIdx = Math.Max(0, Math.Min(startIdx, length));
        endIdx = Math.Max(startIdx, Math.Min(endIdx, length));

        var result = new object[endIdx - startIdx];
        Array.Copy(array, startIdx, result, 0, endIdx - startIdx);
        return result;
    }

    private static string GetStringSlice(string str, object? start, object? end)
    {
        var length = str.Length;
        var startIdx = start != null ? ConvertToInt32(start) : 0;
        var endIdx = end != null ? ConvertToInt32(end) : length;

        // 음수 인덱스 처리
        if (startIdx < 0) startIdx = Math.Max(0, length + startIdx);
        if (endIdx < 0) endIdx = Math.Max(0, length + endIdx);

        // 범위 제한
        startIdx = Math.Max(0, Math.Min(startIdx, length));
        endIdx = Math.Max(startIdx, Math.Min(endIdx, length));

        return str.Substring(startIdx, endIdx - startIdx);
    }
}
