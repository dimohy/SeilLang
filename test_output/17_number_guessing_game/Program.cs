using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;

namespace _17_number_guessing_game;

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
        Console.WriteLine(ConvertToString("=== 숫자 맞추기 게임 ==="));
        Console.WriteLine(ConvertToString("1부터 100 사이의 숫자를 맞춰보세요!"));
        _functions["generateRandomNumber"] = (args) =>
        {
            object? returnValue = null;
            returnValue = 42;
            return returnValue;
            return returnValue;
        };
        _functions["playGame"] = (args) =>
        {
            object? returnValue = null;
            _variables["targetNumber"] = CallFunction("generateRandomNumber", new object?[] {  });
            _variables["attempts"] = 0;
            _variables["maxAttempts"] = 10;
            _variables["gameWon"] = false;
            Console.WriteLine(ConvertToString(AddValues(AddValues("게임 시작! ", GetVariable("maxAttempts")), "번의 기회가 있습니다.")));
            while (ConvertToBoolean((ConvertToBoolean(PerformArithmetic(GetVariable("attempts"), GetVariable("maxAttempts"), "<")) && ConvertToBoolean((!ConvertToBoolean(GetVariable("gameWon")))))))
            {
                _variables["attempts"] = AddValues(GetVariable("attempts"), 1);
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues("\n시도 ", GetVariable("attempts")), "/"), GetVariable("maxAttempts"))));
                _variables["guess"] = GetUserInputInt("숫자를 입력하세요 (1-100): ");
                if (ConvertToBoolean((ConvertToBoolean(PerformArithmetic(GetVariable("guess"), 1, "<")) || ConvertToBoolean(PerformArithmetic(GetVariable("guess"), 100, ">")))))
                {
                    Console.WriteLine(ConvertToString("1부터 100 사이의 숫자를 입력해주세요!"));
                    _variables["attempts"] = PerformArithmetic(GetVariable("attempts"), 1, "-");
                }
                else
                {
                    if (ConvertToBoolean(CompareValues(GetVariable("guess"), GetVariable("targetNumber"), "==")))
                    {
                        Console.WriteLine(ConvertToString("🎉 정답입니다! 축하합니다!"));
                        Console.WriteLine(ConvertToString(AddValues(AddValues("시도 횟수: ", GetVariable("attempts")), "번")));
                        _variables["gameWon"] = true;
                    }
                    else
                    {
                        if (ConvertToBoolean(PerformArithmetic(GetVariable("guess"), GetVariable("targetNumber"), "<")))
                        {
                            _variables["difference"] = PerformArithmetic(GetVariable("targetNumber"), GetVariable("guess"), "-");
                            if (ConvertToBoolean(PerformArithmetic(GetVariable("difference"), 5, "<=")))
                            {
                                Console.WriteLine(ConvertToString("🔥 아주 가까워요! 더 큰 숫자입니다."));
                            }
                            else
                            {
                                if (ConvertToBoolean(PerformArithmetic(GetVariable("difference"), 15, "<=")))
                                {
                                    Console.WriteLine(ConvertToString("⬆️ 조금 더 큰 숫자입니다."));
                                }
                                else
                                {
                                    Console.WriteLine(ConvertToString("📈 훨씬 더 큰 숫자입니다."));
                                }
                            }
                        }
                        else
                        {
                            _variables["difference"] = PerformArithmetic(GetVariable("guess"), GetVariable("targetNumber"), "-");
                            if (ConvertToBoolean(PerformArithmetic(GetVariable("difference"), 5, "<=")))
                            {
                                Console.WriteLine(ConvertToString("🔥 아주 가까워요! 더 작은 숫자입니다."));
                            }
                            else
                            {
                                if (ConvertToBoolean(PerformArithmetic(GetVariable("difference"), 15, "<=")))
                                {
                                    Console.WriteLine(ConvertToString("⬇️ 조금 더 작은 숫자입니다."));
                                }
                                else
                                {
                                    Console.WriteLine(ConvertToString("📉 훨씬 더 작은 숫자입니다."));
                                }
                            }
                        }
                    }
                    if (ConvertToBoolean((ConvertToBoolean((!ConvertToBoolean(GetVariable("gameWon")))) && ConvertToBoolean(PerformArithmetic(GetVariable("attempts"), GetVariable("maxAttempts"), "<")))))
                    {
                        _variables["remaining"] = PerformArithmetic(GetVariable("maxAttempts"), GetVariable("attempts"), "-");
                        Console.WriteLine(ConvertToString(AddValues(AddValues("남은 기회: ", GetVariable("remaining")), "번")));
                    }
                }
            }
            if (ConvertToBoolean((!ConvertToBoolean(GetVariable("gameWon")))))
            {
                Console.WriteLine(ConvertToString(AddValues(AddValues("\n😢 게임 오버! 정답은 ", GetVariable("targetNumber")), "이었습니다.")));
            }
            return returnValue;
        };
        _functions["showGameStats"] = (args) =>
        {
            _variables["games"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            Console.WriteLine(ConvertToString("\n=== 게임 통계 ==="));
            if (ConvertToBoolean(CompareValues(GetLength(GetVariable("games")), 0, "==")))
            {
                Console.WriteLine(ConvertToString("플레이한 게임이 없습니다."));
                returnValue = null;
                return returnValue;
            }
            _variables["totalGames"] = GetLength(GetVariable("games"));
            _variables["wonGames"] = 0;
            _variables["totalAttempts"] = 0;
            {
                var _temp_75 = GetVariable("games");
                foreach (var _temp_76 in ConvertForIteration(_temp_75))
                {
                    _variables["game"] = _temp_76;
                    if (ConvertToBoolean(GetElement(GetVariable("game"), "won")))
                    {
                        _variables["wonGames"] = AddValues(GetVariable("wonGames"), 1);
                    }
                    _variables["totalAttempts"] = AddValues(GetVariable("totalAttempts"), GetElement(GetVariable("game"), "attempts"));
                }
            }
            _variables["winRate"] = PerformArithmetic(PerformArithmetic(GetVariable("wonGames"), 100, "*"), GetVariable("totalGames"), "/");
            _variables["avgAttempts"] = PerformArithmetic(GetVariable("totalAttempts"), GetVariable("totalGames"), "/");
            Console.WriteLine(ConvertToString(AddValues("총 게임 수: ", GetVariable("totalGames"))));
            Console.WriteLine(ConvertToString(AddValues("승리한 게임: ", GetVariable("wonGames"))));
            Console.WriteLine(ConvertToString(AddValues(AddValues("승률: ", GetVariable("winRate")), "%")));
            Console.WriteLine(ConvertToString(AddValues("평균 시도 횟수: ", GetVariable("avgAttempts"))));
            return returnValue;
        };
        _variables["gameHistory"] = CreateEmptyArray();
        _functions["recordGame"] = (args) =>
        {
            _variables["won"] = args.Length > 0 ? args[0] : null;
            _variables["attempts"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["gameRecord"] = new Dictionary<object, object?> { { "won"!, GetVariable("won") }, { "attempts"!, GetVariable("attempts") } };
            PushToArray(GetVariable("gameHistory"), GetVariable("gameRecord"));
            return returnValue;
        };
        _functions["playWithDifficulty"] = (args) =>
        {
            object? returnValue = null;
            _variables["difficulties"] = new object[] { "쉬움 (1-50, 15회)", "보통 (1-100, 10회)", "어려움 (1-200, 8회)" };
            _variables["difficulty"] = GetUserInputChoice(GetVariable("difficulties"), "난이도를 선택하세요:");
            _variables["maxNumber"] = 100;
            _variables["maxAttempts"] = 10;
            ((Func<object?>)(() => { var _temp_77 = GetVariable("difficulty"); if (CompareValues(_temp_77, "쉬움 (1-50, 15회)", "==")) { return null; } else if (CompareValues(_temp_77, "어려움 (1-200, 8회)", "==")) { return null; } else if (true) { return null; } return null; }))();
            Console.WriteLine(ConvertToString(AddValues("선택한 난이도: ", GetVariable("difficulty"))));
            Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues("1부터 ", GetVariable("maxNumber")), " 사이의 숫자를 "), GetVariable("maxAttempts")), "번 안에 맞춰보세요!")));
            return returnValue;
        };
        _variables["playAgain"] = true;
        while (ConvertToBoolean(GetVariable("playAgain")))
        {
            Console.WriteLine(ConvertToString(AddValues("\n", null)));
            _variables["gameMode"] = GetUserInputChoice(new object[] { "기본 게임", "난이도 선택", "통계 보기", "종료" }, "모드를 선택하세요:");
            ((Func<object?>)(() => { var _temp_78 = GetVariable("gameMode"); if (CompareValues(_temp_78, "기본 게임", "==")) { return null; } else if (CompareValues(_temp_78, "난이도 선택", "==")) { return null; } else if (CompareValues(_temp_78, "통계 보기", "==")) { return null; } else if (CompareValues(_temp_78, "종료", "==")) { return null; } return null; }))();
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
