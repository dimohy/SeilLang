using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;

namespace _14_functions_advanced;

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
        Console.WriteLine(ConvertToString("=== 고급 함수 예제 ==="));
        _functions["factorial"] = (args) =>
        {
            _variables["n"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            if (ConvertToBoolean(PerformArithmetic(GetVariable("n"), 1, "<=")))
            {
                returnValue = 1;
                return returnValue;
            }
            else
            {
                returnValue = PerformArithmetic(GetVariable("n"), CallFunction("factorial", new object?[] { PerformArithmetic(GetVariable("n"), 1, "-") }), "*");
                return returnValue;
            }
            return returnValue;
        };
        Console.WriteLine(ConvertToString("재귀 팩토리얼:"));
        {
            var _temp_50 = CreateRange(1, 6);
            foreach (var _temp_51 in ConvertForIteration(_temp_50))
            {
                _variables["i"] = _temp_51;
                Console.WriteLine(ConvertToString(AddValues(AddValues(GetVariable("i"), "! = "), CallFunction("factorial", new object?[] { GetVariable("i") }))));
            }
        }
        _functions["fibonacci"] = (args) =>
        {
            _variables["n"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            if (ConvertToBoolean(PerformArithmetic(GetVariable("n"), 1, "<=")))
            {
                returnValue = GetVariable("n");
                return returnValue;
            }
            else
            {
                returnValue = AddValues(CallFunction("fibonacci", new object?[] { PerformArithmetic(GetVariable("n"), 1, "-") }), CallFunction("fibonacci", new object?[] { PerformArithmetic(GetVariable("n"), 2, "-") }));
                return returnValue;
            }
            return returnValue;
        };
        Console.WriteLine(ConvertToString("\n재귀 피보나치:"));
        {
            var _temp_52 = CreateRange(0, 10);
            foreach (var _temp_53 in ConvertForIteration(_temp_52))
            {
                _variables["i"] = _temp_53;
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues("fib(", GetVariable("i")), ") = "), CallFunction("fibonacci", new object?[] { GetVariable("i") }))));
            }
        }
        _functions["arraySum"] = (args) =>
        {
            _variables["numbers"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["total"] = 0;
            {
                var _temp_54 = GetVariable("numbers");
                foreach (var _temp_55 in ConvertForIteration(_temp_54))
                {
                    _variables["num"] = _temp_55;
                    _variables["total"] = AddValues(GetVariable("total"), GetVariable("num"));
                }
            }
            returnValue = GetVariable("total");
            return returnValue;
            return returnValue;
        };
        _functions["arrayMax"] = (args) =>
        {
            _variables["numbers"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["max"] = GetElement(GetVariable("numbers"), 0);
            {
                var _temp_56 = GetVariable("numbers");
                foreach (var _temp_57 in ConvertForIteration(_temp_56))
                {
                    _variables["num"] = _temp_57;
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("num"), GetVariable("max"), ">")))
                    {
                        _variables["max"] = GetVariable("num");
                    }
                }
            }
            returnValue = GetVariable("max");
            return returnValue;
            return returnValue;
        };
        _functions["arrayMin"] = (args) =>
        {
            _variables["numbers"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["min"] = GetElement(GetVariable("numbers"), 0);
            {
                var _temp_58 = GetVariable("numbers");
                foreach (var _temp_59 in ConvertForIteration(_temp_58))
                {
                    _variables["num"] = _temp_59;
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("num"), GetVariable("min"), "<")))
                    {
                        _variables["min"] = GetVariable("num");
                    }
                }
            }
            returnValue = GetVariable("min");
            return returnValue;
            return returnValue;
        };
        _variables["testNumbers"] = new object[] { 5, 2, 8, 1, 9, 3 };
        Console.WriteLine(ConvertToString("\n배열 함수 테스트:"));
        Console.WriteLine(ConvertToString(AddValues("배열: ", GetVariable("testNumbers"))));
        Console.WriteLine(ConvertToString(AddValues("합계: ", CallFunction("arraySum", new object?[] { GetVariable("testNumbers") }))));
        Console.WriteLine(ConvertToString(AddValues("최댓값: ", CallFunction("arrayMax", new object?[] { GetVariable("testNumbers") }))));
        Console.WriteLine(ConvertToString(AddValues("최솟값: ", CallFunction("arrayMin", new object?[] { GetVariable("testNumbers") }))));
        _functions["createRange"] = (args) =>
        {
            _variables["start"] = args.Length > 0 ? args[0] : null;
            _variables["end"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["result"] = CreateEmptyArray();
            {
                var _temp_60 = CreateRange(GetVariable("start"), GetVariable("end"));
                foreach (var _temp_61 in ConvertForIteration(_temp_60))
                {
                    _variables["i"] = _temp_61;
                    PushToArray(GetVariable("result"), GetVariable("i"));
                }
            }
            returnValue = GetVariable("result");
            return returnValue;
            return returnValue;
        };
        _functions["filterPositive"] = (args) =>
        {
            _variables["numbers"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["result"] = CreateEmptyArray();
            {
                var _temp_62 = GetVariable("numbers");
                foreach (var _temp_63 in ConvertForIteration(_temp_62))
                {
                    _variables["num"] = _temp_63;
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("num"), 0, ">")))
                    {
                        PushToArray(GetVariable("result"), GetVariable("num"));
                    }
                }
            }
            returnValue = GetVariable("result");
            return returnValue;
            return returnValue;
        };
        Console.WriteLine(ConvertToString("\n배열 생성 및 필터링:"));
        _variables["rangeArray"] = CallFunction("createRange", new object?[] { 1, 6 });
        Console.WriteLine(ConvertToString(AddValues("범위 배열: ", GetVariable("rangeArray"))));
        _variables["mixedNumbers"] = new object[] { -(ConvertToDouble(3)), 5, -(ConvertToDouble(1)), 8, 0, -(ConvertToDouble(7)), 2 };
        _variables["positiveNumbers"] = CallFunction("filterPositive", new object?[] { GetVariable("mixedNumbers") });
        Console.WriteLine(ConvertToString(AddValues("원래 배열: ", GetVariable("mixedNumbers"))));
        Console.WriteLine(ConvertToString(AddValues("양수만: ", GetVariable("positiveNumbers"))));
        _functions["printPersonInfo"] = (args) =>
        {
            _variables["person"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            Console.WriteLine(ConvertToString("=== 개인 정보 ==="));
            {
                var _temp_64 = GetVariable("person");
                foreach (var _temp_65 in ConvertForIteration(_temp_64))
                {
                    _variables["pair"] = _temp_65;
                    Console.WriteLine(ConvertToString(AddValues(AddValues(GetElement(GetVariable("pair"), 0), ": "), GetElement(GetVariable("pair"), 1))));
                }
            }
            return returnValue;
        };
        _functions["calculateAge"] = (args) =>
        {
            _variables["person"] = args.Length > 0 ? args[0] : null;
            _variables["currentYear"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["birthYear"] = GetElement(GetVariable("person"), "birthYear");
            returnValue = PerformArithmetic(GetVariable("currentYear"), GetVariable("birthYear"), "-");
            return returnValue;
            return returnValue;
        };
        _variables["person"] = new Dictionary<object, object?> { { "name"!, "김철수" }, { "birthYear"!, 1990 }, { "city"!, "서울" }, { "job"!, "개발자" } };
        CallFunction("printPersonInfo", new object?[] { GetVariable("person") });
        _variables["age"] = CallFunction("calculateAge", new object?[] { GetVariable("person"), 2024 });
        Console.WriteLine(ConvertToString(AddValues(AddValues("계산된 나이: ", GetVariable("age")), "세")));
        _functions["applyOperation"] = (args) =>
        {
            _variables["numbers"] = args.Length > 0 ? args[0] : null;
            _variables["operation"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["result"] = CreateEmptyArray();
            {
                var _temp_66 = GetVariable("numbers");
                foreach (var _temp_67 in ConvertForIteration(_temp_66))
                {
                    _variables["num"] = _temp_67;
                    ((Func<object?>)(() => { var _temp_68 = GetVariable("operation"); if (CompareValues(_temp_68, "double", "==")) { return PushToArray(GetVariable("result"), PerformArithmetic(GetVariable("num"), 2, "*")); } else if (CompareValues(_temp_68, "square", "==")) { return PushToArray(GetVariable("result"), PerformArithmetic(GetVariable("num"), GetVariable("num"), "*")); } else if (CompareValues(_temp_68, "increment", "==")) { return PushToArray(GetVariable("result"), AddValues(GetVariable("num"), 1)); } else if (true) { return PushToArray(GetVariable("result"), GetVariable("num")); } return null; }))();
                }
            }
            returnValue = GetVariable("result");
            return returnValue;
            return returnValue;
        };
        _variables["baseNumbers"] = new object[] { 1, 2, 3, 4, 5 };
        Console.WriteLine(ConvertToString("\n고차 함수 예제:"));
        Console.WriteLine(ConvertToString(AddValues("원래 배열: ", GetVariable("baseNumbers"))));
        Console.WriteLine(ConvertToString(AddValues("두 배: ", CallFunction("applyOperation", new object?[] { GetVariable("baseNumbers"), "double" }))));
        Console.WriteLine(ConvertToString(AddValues("제곱: ", CallFunction("applyOperation", new object?[] { GetVariable("baseNumbers"), "square" }))));
        Console.WriteLine(ConvertToString(AddValues("1 증가: ", CallFunction("applyOperation", new object?[] { GetVariable("baseNumbers"), "increment" }))));
        _functions["processGrades"] = (args) =>
        {
            _variables["scores"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["result"] = new Dictionary<object, object?> { { "total"!, 0 }, { "average"!, 0 }, { "passed"!, 0 }, { "failed"!, 0 } };
            _variables["total"] = 0;
            _variables["passed"] = 0;
            _variables["failed"] = 0;
            {
                var _temp_69 = GetVariable("scores");
                foreach (var _temp_70 in ConvertForIteration(_temp_69))
                {
                    _variables["score"] = _temp_70;
                    _variables["total"] = AddValues(GetVariable("total"), GetVariable("score"));
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("score"), 60, ">=")))
                    {
                        _variables["passed"] = AddValues(GetVariable("passed"), 1);
                    }
                    else
                    {
                        _variables["failed"] = AddValues(GetVariable("failed"), 1);
                    }
                }
            }
            SetElement(GetVariable("result"), "total", GetVariable("total"));
            SetElement(GetVariable("result"), "average", PerformArithmetic(GetVariable("total"), GetLength(GetVariable("scores")), "/"));
            SetElement(GetVariable("result"), "passed", GetVariable("passed"));
            SetElement(GetVariable("result"), "failed", GetVariable("failed"));
            returnValue = GetVariable("result");
            return returnValue;
            return returnValue;
        };
        _variables["classScores"] = new object[] { 85, 92, 58, 76, 95, 43, 88, 67 };
        _variables["gradeReport"] = CallFunction("processGrades", new object?[] { GetVariable("classScores") });
        Console.WriteLine(ConvertToString("\n성적 분석:"));
        Console.WriteLine(ConvertToString(AddValues("점수들: ", GetVariable("classScores"))));
        Console.WriteLine(ConvertToString(AddValues("총점: ", GetElement(GetVariable("gradeReport"), "total"))));
        Console.WriteLine(ConvertToString(AddValues("평균: ", GetElement(GetVariable("gradeReport"), "average"))));
        Console.WriteLine(ConvertToString(AddValues(AddValues("합격자: ", GetElement(GetVariable("gradeReport"), "passed")), "명")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("불합격자: ", GetElement(GetVariable("gradeReport"), "failed")), "명")));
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
