using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;

namespace _19_complex_collections;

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
        Console.WriteLine(ConvertToString("=== 복합 컬렉션 활용 예제 ==="));
        _variables["mixedData"] = new object[] { "사용자 정보", new Dictionary<object, object?> { { "name"!, "김철수" }, { "age"!, 30 } }, new object[] { 85, 90, 78 }, true, 3.14159d };
        Console.WriteLine(ConvertToString("다중 타입 배열:"));
        Console.WriteLine(ConvertToString(AddValues("제목: ", GetElement(GetVariable("mixedData"), 0))));
        Console.WriteLine(ConvertToString(AddValues("사용자: ", GetElement(GetVariable("mixedData"), 1))));
        Console.WriteLine(ConvertToString(AddValues("점수들: ", GetElement(GetVariable("mixedData"), 2))));
        Console.WriteLine(ConvertToString(AddValues("활성 상태: ", GetElement(GetVariable("mixedData"), 3))));
        Console.WriteLine(ConvertToString(AddValues("수치: ", GetElement(GetVariable("mixedData"), 4))));
        _variables["companyData"] = new Dictionary<object, object?> { { "company"!, "테크 회사" }, { "departments"!, new object[] { new Dictionary<object, object?> { { "name"!, "개발팀" }, { "employees"!, new object[] { new Dictionary<object, object?> { { "name"!, "김개발" }, { "position"!, "시니어" }, { "salary"!, 5000 } }, new Dictionary<object, object?> { { "name"!, "이코딩" }, { "position"!, "주니어" }, { "salary"!, 3500 } } } }, { "projects"!, new object[] { "웹사이트", "모바일앱", "API서버" } } }, new Dictionary<object, object?> { { "name"!, "디자인팀" }, { "employees"!, new object[] { new Dictionary<object, object?> { { "name"!, "박디자인" }, { "position"!, "리드" }, { "salary"!, 4500 } }, new Dictionary<object, object?> { { "name"!, "최UI" }, { "position"!, "디자이너" }, { "salary"!, 3800 } } } }, { "projects"!, new object[] { "브랜딩", "UI/UX", "그래픽" } } } } }, { "revenue"!, new object[] { 120000, 135000, 150000 } }, { "founded"!, 2020 }, { "isPublic"!, false } };
        Console.WriteLine(ConvertToString("\n=== 회사 정보 ==="));
        Console.WriteLine(ConvertToString(AddValues("회사명: ", GetElement(GetVariable("companyData"), "company"))));
        Console.WriteLine(ConvertToString(AddValues("설립연도: ", GetElement(GetVariable("companyData"), "founded"))));
        Console.WriteLine(ConvertToString(AddValues("공개회사 여부: ", GetElement(GetVariable("companyData"), "isPublic"))));
        Console.WriteLine(ConvertToString("\n=== 부서별 정보 ==="));
        _variables["departments"] = GetElement(GetVariable("companyData"), "departments");
        {
            var _temp_109 = GetVariable("departments");
            foreach (var _temp_110 in ConvertForIteration(_temp_109))
            {
                _variables["dept"] = _temp_110;
                Console.WriteLine(ConvertToString(AddValues(AddValues("\n", GetElement(GetVariable("dept"), "name")), ":")));
                Console.WriteLine(ConvertToString("  직원들:"));
                {
                    var _temp_111 = GetElement(GetVariable("dept"), "employees");
                    foreach (var _temp_112 in ConvertForIteration(_temp_111))
                    {
                        _variables["employee"] = _temp_112;
                        Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues(AddValues(AddValues("    - ", GetElement(GetVariable("employee"), "name")), " ("), GetElement(GetVariable("employee"), "position")), ") - "), GetElement(GetVariable("employee"), "salary")), "만원")));
                    }
                }
                Console.WriteLine(ConvertToString("  프로젝트들:"));
                {
                    var _temp_113 = GetElement(GetVariable("dept"), "projects");
                    foreach (var _temp_114 in ConvertForIteration(_temp_113))
                    {
                        _variables["project"] = _temp_114;
                        Console.WriteLine(ConvertToString(AddValues("    - ", GetVariable("project"))));
                    }
                }
            }
        }
        Console.WriteLine(ConvertToString("\n=== 급여 통계 ==="));
        _functions["calculateDepartmentStats"] = (args) =>
        {
            _variables["department"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["employees"] = GetElement(GetVariable("department"), "employees");
            _variables["totalSalary"] = 0;
            _variables["maxSalary"] = 0;
            _variables["minSalary"] = GetElement(GetElement(GetVariable("employees"), 0), "salary");
            {
                var _temp_115 = GetVariable("employees");
                foreach (var _temp_116 in ConvertForIteration(_temp_115))
                {
                    _variables["employee"] = _temp_116;
                    _variables["salary"] = GetElement(GetVariable("employee"), "salary");
                    _variables["totalSalary"] = AddValues(GetVariable("totalSalary"), GetVariable("salary"));
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("salary"), GetVariable("maxSalary"), ">")))
                    {
                        _variables["maxSalary"] = GetVariable("salary");
                    }
                    if (ConvertToBoolean(PerformArithmetic(GetVariable("salary"), GetVariable("minSalary"), "<")))
                    {
                        _variables["minSalary"] = GetVariable("salary");
                    }
                }
            }
            returnValue = new Dictionary<object, object?> { { "total"!, GetVariable("totalSalary") }, { "average"!, PerformArithmetic(GetVariable("totalSalary"), GetLength(GetVariable("employees")), "/") }, { "max"!, GetVariable("maxSalary") }, { "min"!, GetVariable("minSalary") }, { "count"!, GetLength(GetVariable("employees")) } };
            return returnValue;
            return returnValue;
        };
        {
            var _temp_117 = GetVariable("departments");
            foreach (var _temp_118 in ConvertForIteration(_temp_117))
            {
                _variables["dept"] = _temp_118;
                _variables["stats"] = CallFunction("calculateDepartmentStats", new object?[] { GetVariable("dept") });
                Console.WriteLine(ConvertToString(AddValues(GetElement(GetVariable("dept"), "name"), " 급여 통계:")));
                Console.WriteLine(ConvertToString(AddValues(AddValues("  총 급여: ", GetElement(GetVariable("stats"), "total")), "만원")));
                Console.WriteLine(ConvertToString(AddValues(AddValues("  평균 급여: ", GetElement(GetVariable("stats"), "average")), "만원")));
                Console.WriteLine(ConvertToString(AddValues(AddValues("  최고 급여: ", GetElement(GetVariable("stats"), "max")), "만원")));
                Console.WriteLine(ConvertToString(AddValues(AddValues("  최저 급여: ", GetElement(GetVariable("stats"), "min")), "만원")));
                Console.WriteLine(ConvertToString(AddValues(AddValues("  직원 수: ", GetElement(GetVariable("stats"), "count")), "명")));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 매출 분석 ==="));
        _variables["revenue"] = GetElement(GetVariable("companyData"), "revenue");
        _variables["totalRevenue"] = 0;
        {
            var _temp_119 = GetVariable("revenue");
            foreach (var _temp_120 in ConvertForIteration(_temp_119))
            {
                _variables["monthRevenue"] = _temp_120;
                _variables["totalRevenue"] = AddValues(GetVariable("totalRevenue"), GetVariable("monthRevenue"));
            }
        }
        _variables["avgRevenue"] = PerformArithmetic(GetVariable("totalRevenue"), GetLength(GetVariable("revenue")), "/");
        Console.WriteLine(ConvertToString(AddValues(AddValues("총 매출: ", GetVariable("totalRevenue")), "만원")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("평균 월 매출: ", GetVariable("avgRevenue")), "만원")));
        {
            var _temp_121 = CreateRange(GetLength(GetVariable("revenue")));
            foreach (var _temp_122 in ConvertForIteration(_temp_121))
            {
                _variables["i"] = _temp_122;
                _variables["month"] = AddValues(GetVariable("i"), 1);
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(GetVariable("month"), "월 매출: "), GetElement(GetVariable("revenue"), GetVariable("i"))), "만원")));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 데이터 검색 ==="));
        _functions["findEmployeeByName"] = (args) =>
        {
            _variables["companyData"] = args.Length > 0 ? args[0] : null;
            _variables["searchName"] = args.Length > 1 ? args[1] : null;
            object? returnValue = null;
            _variables["departments"] = GetElement(GetVariable("companyData"), "departments");
            {
                var _temp_123 = GetVariable("departments");
                foreach (var _temp_124 in ConvertForIteration(_temp_123))
                {
                    _variables["dept"] = _temp_124;
                    {
                        var _temp_125 = GetElement(GetVariable("dept"), "employees");
                        foreach (var _temp_126 in ConvertForIteration(_temp_125))
                        {
                            _variables["employee"] = _temp_126;
                            if (ConvertToBoolean(CompareValues(GetElement(GetVariable("employee"), "name"), GetVariable("searchName"), "==")))
                            {
                                returnValue = new Dictionary<object, object?> { { "found"!, true }, { "employee"!, GetVariable("employee") }, { "department"!, GetElement(GetVariable("dept"), "name") } };
                                return returnValue;
                            }
                        }
                    }
                }
            }
            returnValue = new Dictionary<object, object?> { { "found"!, false } };
            return returnValue;
            return returnValue;
        };
        _variables["searchResult"] = CallFunction("findEmployeeByName", new object?[] { GetVariable("companyData"), "김개발" });
        if (ConvertToBoolean(GetElement(GetVariable("searchResult"), "found")))
        {
            _variables["emp"] = GetElement(GetVariable("searchResult"), "employee");
            Console.WriteLine(ConvertToString("직원 검색 결과:"));
            Console.WriteLine(ConvertToString(AddValues("이름: ", GetElement(GetVariable("emp"), "name"))));
            Console.WriteLine(ConvertToString(AddValues("부서: ", GetElement(GetVariable("searchResult"), "department"))));
            Console.WriteLine(ConvertToString(AddValues("직급: ", GetElement(GetVariable("emp"), "position"))));
            Console.WriteLine(ConvertToString(AddValues(AddValues("급여: ", GetElement(GetVariable("emp"), "salary")), "만원")));
        }
        else
        {
            Console.WriteLine(ConvertToString("직원을 찾을 수 없습니다."));
        }
        Console.WriteLine(ConvertToString("\n=== 전체 프로젝트 목록 ==="));
        _variables["allProjects"] = CreateEmptyArray();
        {
            var _temp_127 = GetVariable("departments");
            foreach (var _temp_128 in ConvertForIteration(_temp_127))
            {
                _variables["dept"] = _temp_128;
                {
                    var _temp_129 = GetElement(GetVariable("dept"), "projects");
                    foreach (var _temp_130 in ConvertForIteration(_temp_129))
                    {
                        _variables["project"] = _temp_130;
                        PushToArray(GetVariable("allProjects"), AddValues(AddValues(GetElement(GetVariable("dept"), "name"), ": "), GetVariable("project")));
                    }
                }
            }
        }
        {
            var _temp_131 = CreateRange(GetLength(GetVariable("allProjects")));
            foreach (var _temp_132 in ConvertForIteration(_temp_131))
            {
                _variables["i"] = _temp_132;
                Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(GetVariable("i"), 1), ". "), GetElement(GetVariable("allProjects"), GetVariable("i")))));
            }
        }
        Console.WriteLine(ConvertToString("\n=== 종합 보고서 ==="));
        _variables["report"] = new Dictionary<object, object?> { { "company"!, GetElement(GetVariable("companyData"), "company") }, { "totalEmployees"!, 0 }, { "totalSalaryExpense"!, 0 }, { "departmentCount"!, GetLength(GetVariable("departments")) }, { "projectCount"!, GetLength(GetVariable("allProjects")) }, { "quarterlyRevenue"!, GetVariable("totalRevenue") } };
        {
            var _temp_133 = GetVariable("departments");
            foreach (var _temp_134 in ConvertForIteration(_temp_133))
            {
                _variables["dept"] = _temp_134;
                _variables["stats"] = CallFunction("calculateDepartmentStats", new object?[] { GetVariable("dept") });
                SetElement(GetVariable("report"), "totalEmployees", AddValues(GetElement(GetVariable("report"), "totalEmployees"), GetElement(GetVariable("stats"), "count")));
                SetElement(GetVariable("report"), "totalSalaryExpense", AddValues(GetElement(GetVariable("report"), "totalSalaryExpense"), GetElement(GetVariable("stats"), "total")));
            }
        }
        Console.WriteLine(ConvertToString(AddValues("회사: ", GetElement(GetVariable("report"), "company"))));
        Console.WriteLine(ConvertToString(AddValues(AddValues("전체 직원 수: ", GetElement(GetVariable("report"), "totalEmployees")), "명")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("부서 수: ", GetElement(GetVariable("report"), "departmentCount")), "개")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("진행 프로젝트 수: ", GetElement(GetVariable("report"), "projectCount")), "개")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("분기 매출: ", GetElement(GetVariable("report"), "quarterlyRevenue")), "만원")));
        Console.WriteLine(ConvertToString(AddValues(AddValues("총 급여 비용: ", GetElement(GetVariable("report"), "totalSalaryExpense")), "만원")));
        _variables["profitMargin"] = PerformArithmetic(GetElement(GetVariable("report"), "quarterlyRevenue"), GetElement(GetVariable("report"), "totalSalaryExpense"), "-");
        Console.WriteLine(ConvertToString(AddValues(AddValues("급여 제외 이익: ", GetVariable("profitMargin")), "만원")));
        Console.WriteLine(ConvertToString("\n=== 고급 데이터 조작 ==="));
        _functions["sortEmployeesBySalary"] = (args) =>
        {
            _variables["employees"] = args.Length > 0 ? args[0] : null;
            object? returnValue = null;
            _variables["sorted"] = CreateEmptyArray();
            {
                var _temp_135 = GetVariable("employees");
                foreach (var _temp_136 in ConvertForIteration(_temp_135))
                {
                    _variables["emp"] = _temp_136;
                    PushToArray(GetVariable("sorted"), GetVariable("emp"));
                }
            }
            {
                var _temp_137 = CreateRange(GetLength(GetVariable("sorted")));
                foreach (var _temp_138 in ConvertForIteration(_temp_137))
                {
                    _variables["i"] = _temp_138;
                    {
                        var _temp_139 = CreateRange(PerformArithmetic(GetLength(GetVariable("sorted")), 1, "-"));
                        foreach (var _temp_140 in ConvertForIteration(_temp_139))
                        {
                            _variables["j"] = _temp_140;
                            if (ConvertToBoolean(PerformArithmetic(GetElement(GetElement(GetVariable("sorted"), GetVariable("j")), "salary"), GetElement(GetElement(GetVariable("sorted"), AddValues(GetVariable("j"), 1)), "salary"), "<")))
                            {
                                _variables["temp"] = GetElement(GetVariable("sorted"), GetVariable("j"));
                                SetElement(GetVariable("sorted"), GetVariable("j"), GetElement(GetVariable("sorted"), AddValues(GetVariable("j"), 1)));
                                SetElement(GetVariable("sorted"), AddValues(GetVariable("j"), 1), GetVariable("temp"));
                            }
                        }
                    }
                }
            }
            returnValue = GetVariable("sorted");
            return returnValue;
            return returnValue;
        };
        {
            var _temp_141 = GetVariable("departments");
            foreach (var _temp_142 in ConvertForIteration(_temp_141))
            {
                _variables["dept"] = _temp_142;
                Console.WriteLine(ConvertToString(AddValues(GetElement(GetVariable("dept"), "name"), " 급여순 정렬:")));
                _variables["sortedEmployees"] = CallFunction("sortEmployeesBySalary", new object?[] { GetElement(GetVariable("dept"), "employees") });
                {
                    var _temp_143 = CreateRange(GetLength(GetVariable("sortedEmployees")));
                    foreach (var _temp_144 in ConvertForIteration(_temp_143))
                    {
                        _variables["i"] = _temp_144;
                        _variables["emp"] = GetElement(GetVariable("sortedEmployees"), GetVariable("i"));
                        Console.WriteLine(ConvertToString(AddValues(AddValues(AddValues(AddValues(AddValues(AddValues("  ", AddValues(GetVariable("i"), 1)), ". "), GetElement(GetVariable("emp"), "name")), " - "), GetElement(GetVariable("emp"), "salary")), "만원")));
                    }
                }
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
