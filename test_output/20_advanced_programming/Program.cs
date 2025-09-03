using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;

namespace _20_advanced_programming;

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
        Console.WriteLine(ConvertToString("=== 고급 프로그래밍 예제 ==="));
        null;
        null;
        null;
        null;
        null;
        _functions["quickSort"] = (args) =>
        {
            _variables["arr"] = args.Length > 0 ? args[0] : null;
            _variables["low"] = args.Length > 1 ? args[1] : null;
            _variables["high"] = args.Length > 2 ? args[2] : null;
            object? returnValue = null;
            if (ConvertToBoolean(PerformArithmetic(GetVariable("low"), GetVariable("high"), "<")))
            {
                _variables["pi"] = CallFunction("partition", new object?[] { GetVariable("arr"), GetVariable("low"), GetVariable("high") });
                CallFunction("quickSort", new object?[] { GetVariable("arr"), GetVariable("low"), PerformArithmetic(GetVariable("pi"), 1, "-") });
                CallFunction("quickSort", new object?[] { GetVariable("arr"), AddValues(GetVariable("pi"), 1), GetVariable("high") });
            }
            return returnValue;
        };
        _functions["partition"] = (args) =>
        {
            _variables["arr"] = args.Length > 0 ? args[0] : null;
            _variables["low"] = args.Length > 1 ? args[1] : null;
            _variables["high"] = args.Length > 2 ? args[2] : null;
            object? returnValue = null;
            _variables["pivot"] = GetElement(GetVariable("arr"), GetVariable("high"));
            _variables["i"] = PerformArithmetic(GetVariable("low"), 1, "-");
            {
                var _temp_145 = CreateRange(GetVariable("low"), GetVariable("high"));
                foreach (var _temp_146 in ConvertForIteration(_temp_145))
                {
                    _variables["j"] = _temp_146;
                    if (ConvertToBoolean(PerformArithmetic(GetElement(GetVariable("arr"), GetVariable("j")), GetVariable("pivot"), "<=")))
                    {
                        _variables["i"] = AddValues(GetVariable("i"), 1);
                        _variables["temp"] = GetElement(GetVariable("arr"), GetVariable("i"));
                        SetElement(GetVariable("arr"), GetVariable("i"), GetElement(GetVariable("arr"), GetVariable("j")));
                        SetElement(GetVariable("arr"), GetVariable("j"), GetVariable("temp"));
                    }
                }
            }
            _variables["temp"] = GetElement(GetVariable("arr"), AddValues(GetVariable("i"), 1));
            SetElement(GetVariable("arr"), AddValues(GetVariable("i"), 1), GetElement(GetVariable("arr"), GetVariable("high")));
            SetElement(GetVariable("arr"), GetVariable("high"), GetVariable("temp"));
            returnValue = AddValues(GetVariable("i"), 1);
            return returnValue;
            return returnValue;
        };
        _functions["binarySearch"] = (args) =>
        {
            _variables["arr"] = args.Length > 0 ? args[0] : null;
            _variables["target"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["left"] = 0;
            _variables["right"] = PerformArithmetic(GetLength(GetVariable("arr")), 1, "-");
            while (ConvertToBoolean(PerformArithmetic(GetVariable("left"), GetVariable("right"), "<=")))
            {
                _variables["mid"] = PerformArithmetic(AddValues(GetVariable("left"), GetVariable("right")), 2, "/");
                if (ConvertToBoolean(CompareValues(GetElement(GetVariable("arr"), GetVariable("mid")), GetVariable("target"), "==")))
                {
                    returnValue = GetVariable("mid");
                    return returnValue;
                }
                else
                {
                    if (ConvertToBoolean(PerformArithmetic(GetElement(GetVariable("arr"), GetVariable("mid")), GetVariable("target"), "<")))
                    {
                        _variables["left"] = AddValues(GetVariable("mid"), 1);
                    }
                    else
                    {
                        _variables["right"] = PerformArithmetic(GetVariable("mid"), 1, "-");
                    }
                }
            }
            returnValue = -(ConvertToDouble(1));
            return returnValue;
            return returnValue;
        };
        _functions["processData"] = (args) =>
        {
            _variables["data"] = args.Length > 0 ? args[0] : null;
            _variables["operation"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            ((Func<object?>)(() => { var _temp_147 = GetVariable("operation"); if (CompareValues(_temp_147, "filter_positive", "==")) { return null; } else if (CompareValues(_temp_147, "map_double", "==")) { return null; } else if (CompareValues(_temp_147, "reduce_sum", "==")) { return null; } else if (true) { return GetVariable("data"); } return null; }))();
            return returnValue;
        };
        null;
        Console.WriteLine(ConvertToString("\n=== Person 객체 테스트 ==="));
        _variables["person1"] = CallFunction("Person", new object?[] { "김철수", 30, "kim@example.com", 85.5d });
        _variables["person2"] = CallFunction("Person", new object?[] { "이영희", 25, "lee@example.com", 92.3d });
        Console.WriteLine(ConvertToString(AddValues("Person 1: ", null)));
        Console.WriteLine(ConvertToString(AddValues("Person 2: ", null)));
        Console.WriteLine(ConvertToString(AddValues("Display Name 1: ", null)));
        Console.WriteLine(ConvertToString(AddValues("Display Name 2: ", null)));
        _variables["comparison"] = null;
        Console.WriteLine(ConvertToString(AddValues("비교 결과: ", (ConvertToBoolean(PerformArithmetic(GetVariable("comparison"), 0, ">")) ? "person1이 더 높은 점수" : (ConvertToBoolean(PerformArithmetic(GetVariable("comparison"), 0, "<")) ? "person2가 더 높은 점수" : "동일한 점수")))));
        Console.WriteLine(ConvertToString("\n=== 정렬 알고리즘 테스트 ==="));
        _variables["numbers"] = new object[] { 64, 34, 25, 12, 22, 11, 90 };
        Console.WriteLine(ConvertToString(AddValues("정렬 전: ", GetVariable("numbers"))));
        {
            var _temp_148 = CreateRange(GetLength(GetVariable("numbers")));
            foreach (var _temp_149 in ConvertForIteration(_temp_148))
            {
                _variables["i"] = _temp_149;
                {
                    var _temp_150 = CreateRange(PerformArithmetic(GetLength(GetVariable("numbers")), 1, "-"));
                    foreach (var _temp_151 in ConvertForIteration(_temp_150))
                    {
                        _variables["j"] = _temp_151;
                        if (ConvertToBoolean(PerformArithmetic(GetElement(GetVariable("numbers"), GetVariable("j")), GetElement(GetVariable("numbers"), AddValues(GetVariable("j"), 1)), ">")))
                        {
                            _variables["temp"] = GetElement(GetVariable("numbers"), GetVariable("j"));
                            SetElement(GetVariable("numbers"), GetVariable("j"), GetElement(GetVariable("numbers"), AddValues(GetVariable("j"), 1)));
                            SetElement(GetVariable("numbers"), AddValues(GetVariable("j"), 1), GetVariable("temp"));
                        }
                    }
                }
            }
        }
        Console.WriteLine(ConvertToString(AddValues("정렬 후: ", GetVariable("numbers"))));
        _variables["searchTarget"] = 25;
        _variables["foundIndex"] = CallFunction("binarySearch", new object?[] { GetVariable("numbers"), GetVariable("searchTarget") });
        Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues("숫자 ", GetVariable("searchTarget")), " 검색 결과: "), (ConvertToBoolean(PerformArithmetic(GetVariable("foundIndex"), 0, ">=")) ? AddValues(AddValues("인덱스 ", GetVariable("foundIndex")), "에서 발견") : "찾을 수 없음"))));
        Console.WriteLine(ConvertToString("\n=== 함수형 프로그래밍 스타일 테스트 ==="));
        _variables["testData"] = new object[] { -(ConvertToDouble(3)), 5, -(ConvertToDouble(1)), 8, 0, -(ConvertToDouble(7)), 2, 10 };
        Console.WriteLine(ConvertToString(AddValues("원본 데이터: ", GetVariable("testData"))));
        _variables["positiveOnly"] = CallFunction("processData", new object?[] { GetVariable("testData"), "filter_positive" });
        Console.WriteLine(ConvertToString(AddValues("양수만: ", GetVariable("positiveOnly"))));
        _variables["doubled"] = CallFunction("processData", new object?[] { GetVariable("positiveOnly"), "map_double" });
        Console.WriteLine(ConvertToString(AddValues("두 배: ", GetVariable("doubled"))));
        _variables["sum"] = CallFunction("processData", new object?[] { GetVariable("doubled"), "reduce_sum" });
        Console.WriteLine(ConvertToString(AddValues("합계: ", GetVariable("sum"))));
        Console.WriteLine(ConvertToString("\n=== 주문 관리 시스템 테스트 ==="));
        _variables["orderManager"] = CallFunction("OrderManager", new object?[] {  });
        null;
        null;
        null;
        null;
        null;
        null;
        _variables["order1"] = null;
        if (ConvertToBoolean(GetElement(GetVariable("order1"), "success")))
        {
            Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues("주문 성공: ", GetElement(GetVariable("order1"), "orderId")), " (총액: "), GetElement(GetVariable("order1"), "total")), "원)")));
        }
        else
        {
            Console.WriteLine(ConvertToString(AddValues("주문 실패: ", GetElement(GetVariable("order1"), "error"))));
        }
        _variables["order2"] = null;
        if (ConvertToBoolean(GetElement(GetVariable("order2"), "success")))
        {
            Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues("주문 성공: ", GetElement(GetVariable("order2"), "orderId")), " (총액: "), GetElement(GetVariable("order2"), "total")), "원)")));
        }
        _variables["order3"] = null;
        if (ConvertToBoolean(GetElement(GetVariable("order3"), "success")))
        {
            Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues("주문 성공: ", GetElement(GetVariable("order3"), "orderId")), " (총액: "), GetElement(GetVariable("order3"), "total")), "원)")));
        }
        _variables["customerOrders"] = null;
        Console.WriteLine(ConvertToString("\nCUST001의 주문 목록:"));
        {
            var _temp_152 = GetVariable("customerOrders");
            foreach (var _temp_153 in ConvertForIteration(_temp_152))
            {
                _variables["order"] = _temp_153;
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues(AddValues(AddValues(AddValues("주문 ID: ", GetElement(GetVariable("order"), "id")), ", 상품: "), GetElement(GetVariable("order"), "productId")), ", 수량: "), GetElement(GetVariable("order"), "quantity")), ", 총액: "), GetElement(GetVariable("order"), "total"))));
            }
        }
        _variables["report"] = null;
        Console.WriteLine(ConvertToString("\n=== 매출 리포트 ==="));
        Console.WriteLine(ConvertToString(AddValues(AddValues("총 매출: ", GetElement(GetVariable("report"), "totalRevenue")), "원")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("총 주문 수: ", GetElement(GetVariable("report"), "totalOrders")), "건")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("평균 주문 금액: ", GetElement(GetVariable("report"), "averageOrderValue")), "원")));
        Console.WriteLine(ConvertToString("\n상품별 판매량:"));
        _variables["productSales"] = GetElement(GetVariable("report"), "productSales");
        {
            var _temp_154 = GetVariable("productSales");
            foreach (var _temp_155 in ConvertForIteration(_temp_154))
            {
                _variables["pair"] = _temp_155;
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(GetElement(GetVariable("pair"), 0), ": "), GetElement(GetVariable("pair"), 1)), "개")));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 고급 프로그래밍 예제 완료 ==="));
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
