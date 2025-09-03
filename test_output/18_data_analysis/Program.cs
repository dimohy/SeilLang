using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;

namespace _18_data_analysis;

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
        Console.WriteLine(ConvertToString("=== 데이터 분석 예제 ==="));
        _variables["students"] = new object[] { new Dictionary<object, object?> { { "name"!, "김철수" }, { "math"!, 85 }, { "english"!, 92 }, { "science"!, 78 } }, new Dictionary<object, object?> { { "name"!, "이영희" }, { "math"!, 95 }, { "english"!, 88 }, { "science"!, 96 } }, new Dictionary<object, object?> { { "name"!, "박민수" }, { "math"!, 76 }, { "english"!, 84 }, { "science"!, 82 } }, new Dictionary<object, object?> { { "name"!, "최지영" }, { "math"!, 88 }, { "english"!, 95 }, { "science"!, 89 } }, new Dictionary<object, object?> { { "name"!, "장동건" }, { "math"!, 92 }, { "english"!, 79 }, { "science"!, 91 } }, new Dictionary<object, object?> { { "name"!, "김미영" }, { "math"!, 83 }, { "english"!, 87 }, { "science"!, 85 } } };
        _functions["calculateAverage"] = (args) =>
        {
            _variables["scores"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["total"] = 0;
            {
                var _temp_79 = GetVariable("scores");
                foreach (var _temp_80 in ConvertForIteration(_temp_79))
                {
                    _variables["score"] = _temp_80;
                    _variables["total"] = AddValues(GetVariable("total"), GetVariable("score"));
                }
            }
            returnValue = PerformArithmetic(GetVariable("total"), GetLength(GetVariable("scores")), "/");
            return returnValue;
            return returnValue;
        };
        _functions["findMaximum"] = (args) =>
        {
            _variables["scores"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["max"] = GetElement(GetVariable("scores"), 0);
            {
                var _temp_81 = GetVariable("scores");
                foreach (var _temp_82 in ConvertForIteration(_temp_81))
                {
                    _variables["score"] = _temp_82;
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("score"), GetVariable("max"), ">")))
                    {
                        _variables["max"] = GetVariable("score");
                    }
                }
            }
            returnValue = GetVariable("max");
            return returnValue;
            return returnValue;
        };
        _functions["findMinimum"] = (args) =>
        {
            _variables["scores"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["min"] = GetElement(GetVariable("scores"), 0);
            {
                var _temp_83 = GetVariable("scores");
                foreach (var _temp_84 in ConvertForIteration(_temp_83))
                {
                    _variables["score"] = _temp_84;
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("score"), GetVariable("min"), "<")))
                    {
                        _variables["min"] = GetVariable("score");
                    }
                }
            }
            returnValue = GetVariable("min");
            return returnValue;
            return returnValue;
        };
        _functions["countPassingGrades"] = (args) =>
        {
            _variables["scores"] = args.Length > 0 ? args[0] : null;
            _variables["passingScore"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["count"] = 0;
            {
                var _temp_85 = GetVariable("scores");
                foreach (var _temp_86 in ConvertForIteration(_temp_85))
                {
                    _variables["score"] = _temp_86;
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("score"), GetVariable("passingScore"), ">=")))
                    {
                        _variables["count"] = AddValues(GetVariable("count"), 1);
                    }
                }
            }
            returnValue = GetVariable("count");
            return returnValue;
            return returnValue;
        };
        _functions["extractSubjectScores"] = (args) =>
        {
            _variables["students"] = args.Length > 0 ? args[0] : null;
            _variables["subject"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["scores"] = CreateEmptyArray();
            {
                var _temp_87 = GetVariable("students");
                foreach (var _temp_88 in ConvertForIteration(_temp_87))
                {
                    _variables["student"] = _temp_88;
                    PushToArray(GetVariable("scores"), GetElement(GetVariable("student"), GetVariable("subject")));
                }
            }
            returnValue = GetVariable("scores");
            return returnValue;
            return returnValue;
        };
        Console.WriteLine(ConvertToString("=== 과목별 성적 분석 ==="));
        _variables["subjects"] = new object[] { "math", "english", "science" };
        _variables["subjectNames"] = new object[] { "수학", "영어", "과학" };
        {
            var _temp_89 = CreateRange(GetLength(GetVariable("subjects")));
            foreach (var _temp_90 in ConvertForIteration(_temp_89))
            {
                _variables["i"] = _temp_90;
                _variables["subject"] = GetElement(GetVariable("subjects"), GetVariable("i"));
                _variables["subjectName"] = GetElement(GetVariable("subjectNames"), GetVariable("i"));
                _variables["scores"] = CallFunction("extractSubjectScores", new object?[] { GetVariable("students"), GetVariable("subject") });
                Console.WriteLine(ConvertToString(AddValues(AddValues("\n", GetVariable("subjectName")), " 성적 분석:")));
                Console.WriteLine(ConvertToString(AddValues("평균: ", CallFunction("calculateAverage", new object?[] { GetVariable("scores") }))));
                Console.WriteLine(ConvertToString(AddValues("최고점: ", CallFunction("findMaximum", new object?[] { GetVariable("scores") }))));
                Console.WriteLine(ConvertToString(AddValues("최저점: ", CallFunction("findMinimum", new object?[] { GetVariable("scores") }))));
                Console.WriteLine(ConvertToString(AddValues(AddValues("80점 이상: ", CallFunction("countPassingGrades", new object?[] { GetVariable("scores"), 80 })), "명")));
                Console.WriteLine(ConvertToString(AddValues(AddValues("60점 이상: ", CallFunction("countPassingGrades", new object?[] { GetVariable("scores"), 60 })), "명")));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 학생별 성적 분석 ==="));
        _functions["calculateStudentAverage"] = (args) =>
        {
            _variables["student"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["total"] = AddValues(AddValues(GetElement(GetVariable("student"), "math"), GetElement(GetVariable("student"), "english")), GetElement(GetVariable("student"), "science"));
            returnValue = PerformArithmetic(GetVariable("total"), 3, "/");
            return returnValue;
            return returnValue;
        };
        _functions["getGrade"] = (args) =>
        {
            _variables["average"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            if (ConvertToBoolean(PerformArithmetic(GetVariable("average"), 90, ">=")))
            {
                returnValue = "A";
                return returnValue;
            }
            else
            {
                if (ConvertToBoolean(PerformArithmetic(GetVariable("average"), 80, ">=")))
                {
                    returnValue = "B";
                    return returnValue;
                }
                else
                {
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("average"), 70, ">=")))
                    {
                        returnValue = "C";
                        return returnValue;
                    }
                    else
                    {
                        if (ConvertToBoolean(PerformArithmetic(GetVariable("average"), 60, ">=")))
                        {
                            returnValue = "D";
                            return returnValue;
                        }
                        else
                        {
                            returnValue = "F";
                            return returnValue;
                        }
                    }
                }
            }
            return returnValue;
        };
        {
            var _temp_91 = GetVariable("students");
            foreach (var _temp_92 in ConvertForIteration(_temp_91))
            {
                _variables["student"] = _temp_92;
                _variables["avg"] = CallFunction("calculateStudentAverage", new object?[] { GetVariable("student") });
                _variables["grade"] = CallFunction("getGrade", new object?[] { GetVariable("avg") });
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues(AddValues(GetElement(GetVariable("student"), "name"), ": 평균 "), GetVariable("avg")), " (등급: "), GetVariable("grade")), ")")));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 전체 클래스 통계 ==="));
        _variables["allMathScores"] = CallFunction("extractSubjectScores", new object?[] { GetVariable("students"), "math" });
        _variables["allEnglishScores"] = CallFunction("extractSubjectScores", new object?[] { GetVariable("students"), "english" });
        _variables["allScienceScores"] = CallFunction("extractSubjectScores", new object?[] { GetVariable("students"), "science" });
        _variables["overallAverage"] = PerformArithmetic(AddValues(AddValues(CallFunction("calculateAverage", new object?[] { GetVariable("allMathScores") }), CallFunction("calculateAverage", new object?[] { GetVariable("allEnglishScores") })), CallFunction("calculateAverage", new object?[] { GetVariable("allScienceScores") })), 3, "/");
        Console.WriteLine(ConvertToString(AddValues("전체 평균: ", GetVariable("overallAverage"))));
        Console.WriteLine(ConvertToString("\n=== 성적 순위 (평균 기준) ==="));
        _variables["studentAverages"] = CreateEmptyArray();
        {
            var _temp_93 = GetVariable("students");
            foreach (var _temp_94 in ConvertForIteration(_temp_93))
            {
                _variables["student"] = _temp_94;
                _variables["avg"] = CallFunction("calculateStudentAverage", new object?[] { GetVariable("student") });
                _variables["record"] = new Dictionary<object, object?> { { "name"!, GetElement(GetVariable("student"), "name") }, { "average"!, GetVariable("avg") } };
                PushToArray(GetVariable("studentAverages"), GetVariable("record"));
            }
        }
        {
            var _temp_95 = CreateRange(GetLength(GetVariable("studentAverages")));
            foreach (var _temp_96 in ConvertForIteration(_temp_95))
            {
                _variables["i"] = _temp_96;
                {
                    var _temp_97 = CreateRange(PerformArithmetic(GetLength(GetVariable("studentAverages")), 1, "-"));
                    foreach (var _temp_98 in ConvertForIteration(_temp_97))
                    {
                        _variables["j"] = _temp_98;
                        if (ConvertToBoolean(PerformArithmetic(GetElement(GetElement(GetVariable("studentAverages"), GetVariable("j")), "average"), GetElement(GetElement(GetVariable("studentAverages"), AddValues(GetVariable("j"), 1)), "average"), "<")))
                        {
                            _variables["temp"] = GetElement(GetVariable("studentAverages"), GetVariable("j"));
                            SetElement(GetVariable("studentAverages"), GetVariable("j"), GetElement(GetVariable("studentAverages"), AddValues(GetVariable("j"), 1)));
                            SetElement(GetVariable("studentAverages"), AddValues(GetVariable("j"), 1), GetVariable("temp"));
                        }
                    }
                }
            }
        }
        {
            var _temp_99 = CreateRange(GetLength(GetVariable("studentAverages")));
            foreach (var _temp_100 in ConvertForIteration(_temp_99))
            {
                _variables["i"] = _temp_100;
                _variables["rank"] = AddValues(GetVariable("i"), 1);
                _variables["student"] = GetElement(GetVariable("studentAverages"), GetVariable("i"));
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues(AddValues(GetVariable("rank"), "등: "), GetElement(GetVariable("student"), "name")), " (평균: "), GetElement(GetVariable("student"), "average")), ")")));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 과목별 최우수 학생 ==="));
        _functions["findTopStudent"] = (args) =>
        {
            _variables["students"] = args.Length > 0 ? args[0] : null;
            _variables["subject"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["topStudent"] = GetElement(GetVariable("students"), 0);
            _variables["topScore"] = GetElement(GetElement(GetVariable("students"), 0), GetVariable("subject"));
            {
                var _temp_101 = GetVariable("students");
                foreach (var _temp_102 in ConvertForIteration(_temp_101))
                {
                    _variables["student"] = _temp_102;
                    if (ConvertToBoolean(PerformArithmetic(GetElement(GetVariable("student"), GetVariable("subject")), GetVariable("topScore"), ">")))
                    {
                        _variables["topScore"] = GetElement(GetVariable("student"), GetVariable("subject"));
                        _variables["topStudent"] = GetVariable("student");
                    }
                }
            }
            returnValue = GetVariable("topStudent");
            return returnValue;
            return returnValue;
        };
        {
            var _temp_103 = CreateRange(GetLength(GetVariable("subjects")));
            foreach (var _temp_104 in ConvertForIteration(_temp_103))
            {
                _variables["i"] = _temp_104;
                _variables["subject"] = GetElement(GetVariable("subjects"), GetVariable("i"));
                _variables["subjectName"] = GetElement(GetVariable("subjectNames"), GetVariable("i"));
                _variables["topStudent"] = CallFunction("findTopStudent", new object?[] { GetVariable("students"), GetVariable("subject") });
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues(AddValues(GetVariable("subjectName"), " 최우수: "), GetElement(GetVariable("topStudent"), "name")), " ("), GetElement(GetVariable("topStudent"), GetVariable("subject"))), "점)")));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 분석 리포트 ==="));
        _variables["report"] = new Dictionary<object, object?> { { "totalStudents"!, GetLength(GetVariable("students")) }, { "overallAverage"!, GetVariable("overallAverage") }, { "topPerformer"!, GetElement(GetElement(GetVariable("studentAverages"), 0), "name") }, { "averageBySubject"!, new Dictionary<object, object?> { { "math"!, CallFunction("calculateAverage", new object?[] { GetVariable("allMathScores") }) }, { "english"!, CallFunction("calculateAverage", new object?[] { GetVariable("allEnglishScores") }) }, { "science"!, CallFunction("calculateAverage", new object?[] { GetVariable("allScienceScores") }) } } } };
        Console.WriteLine(ConvertToString(AddValues(AddValues("총 학생 수: ", GetElement(GetVariable("report"), "totalStudents")), "명")));
        Console.WriteLine(ConvertToString(AddValues("전체 평균: ", GetElement(GetVariable("report"), "overallAverage"))));
        Console.WriteLine(ConvertToString(AddValues("최우수 학생: ", GetElement(GetVariable("report"), "topPerformer"))));
        Console.WriteLine(ConvertToString("\n과목별 평균:"));
        Console.WriteLine(ConvertToString(AddValues("수학: ", GetElement(GetElement(GetVariable("report"), "averageBySubject"), "math"))));
        Console.WriteLine(ConvertToString(AddValues("영어: ", GetElement(GetElement(GetVariable("report"), "averageBySubject"), "english"))));
        Console.WriteLine(ConvertToString(AddValues("과학: ", GetElement(GetElement(GetVariable("report"), "averageBySubject"), "science"))));
        Console.WriteLine(ConvertToString("\n=== 성적 분포 분석 ==="));
        _functions["analyzeGradeDistribution"] = (args) =>
        {
            _variables["students"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["distribution"] = new Dictionary<object, object?> { { "A"!, 0 }, { "B"!, 0 }, { "C"!, 0 }, { "D"!, 0 }, { "F"!, 0 } };
            {
                var _temp_105 = GetVariable("students");
                foreach (var _temp_106 in ConvertForIteration(_temp_105))
                {
                    _variables["student"] = _temp_106;
                    _variables["avg"] = CallFunction("calculateStudentAverage", new object?[] { GetVariable("student") });
                    _variables["grade"] = CallFunction("getGrade", new object?[] { GetVariable("avg") });
                    SetElement(GetVariable("distribution"), GetVariable("grade"), AddValues(GetElement(GetVariable("distribution"), GetVariable("grade")), 1));
                }
            }
            returnValue = GetVariable("distribution");
            return returnValue;
            return returnValue;
        };
        _variables["gradeDistribution"] = CallFunction("analyzeGradeDistribution", new object?[] { GetVariable("students") });
        Console.WriteLine(ConvertToString("등급별 학생 수:"));
        {
            var _temp_107 = GetVariable("gradeDistribution");
            foreach (var _temp_108 in ConvertForIteration(_temp_107))
            {
                _variables["pair"] = _temp_108;
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(GetElement(GetVariable("pair"), 0), " 등급: "), GetElement(GetVariable("pair"), 1)), "명")));
            }
        }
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
