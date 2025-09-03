using SeilLang.Core.Ast;
using SeilLang.Core.Interfaces;
using SeilLang.Core.Traits;
using System.Text;

namespace SeilLang.Core.Execution;

/// <summary>
/// Seil 언어 인터프리터 - Span을 활용한 고성능 실행 엔진
/// </summary>
public class SeilInterpreter : IExecutionEngine
{
    private readonly Stack<Dictionary<string, object>> _scopes = new();
    private readonly TraitRegistry _traitRegistry = new();
    private AstNode? _currentNode; // 현재 방문 중인 노드
    
    public SeilInterpreter()
    {
        // 전역 스코프 초기화
        PushScope();
        
        // 내장 함수 등록
        RegisterBuiltinFunctions();
    }
    
    public ExecutionResult Execute(AstNode rootNode)
    {
        try
        {
            var result = Visit(rootNode);
            return ExecutionResult.Success(result);
        }
        catch (SeilRuntimeException ex)
        {
            return ExecutionResult.Error(ex.Message, ex.Line, ex.Column);
        }
        catch (Exception ex)
        {
            return ExecutionResult.Error($"기타 오류: {ex.Message}");
        }
    }
    
    public T Execute<T>(AstNode rootNode)
    {
        try
        {
            var result = Visit(rootNode);
            return (T)result!;
        }
        catch (SeilRuntimeException ex)
        {
            throw new SeilRuntimeException($"실행 오류: {ex.Message}", ex.Line, ex.Column);
        }
        catch (Exception ex)
        {
            throw new SeilRuntimeException($"기타 오류: {ex.Message}", rootNode.Line, rootNode.Column);
        }
    }
    
    public void PushScope()
    {
        _scopes.Push(new Dictionary<string, object>());
    }
    
    public void PopScope()
    {
        if (_scopes.Count > 1) // 전역 스코프는 유지
        {
            _scopes.Pop();
        }
    }
    
    public void SetVariable(string name, object value)
    {
        // 현재 스코프에 변수 설정
        _scopes.Peek()[name] = value;
    }
    
    public void SetVariableInExistingScope(string name, object value)
    {
        // 기존 스코프들에서 찾아서 업데이트 (할당문용)
        foreach (var scope in _scopes)
        {
            if (scope.ContainsKey(name))
            {
                scope[name] = value;
                return;
            }
        }
        
        // 못 찾으면 현재 스코프에 추가
        _scopes.Peek()[name] = value;
    }
    
    public void SetVariable(ReadOnlySpan<char> name, object value)
    {
        SetVariable(name.ToString(), value);
    }
    
    public object? GetVariable(ReadOnlySpan<char> name)
    {
        var nameString = name.ToString();
        
        foreach (var scope in _scopes)
        {
            if (scope.TryGetValue(nameString, out var value))
            {
                return value;
            }
        }
        
        throw new SeilRuntimeException($"정의되지 않은 변수: {nameString}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"));
    }
    
    private object? GetVariable(string name)
    {
        foreach (var scope in _scopes)
        {
            if (scope.TryGetValue(name, out var value))
            {
                return value;
            }
        }
        
        throw new SeilRuntimeException($"정의되지 않은 변수: {name}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"));
    }
    
    private object? Visit(AstNode node)
    {
        _currentNode = node; // 현재 노드 설정
        
        return node switch
        {
            LiteralNode literal => VisitLiteral(literal),
            VariableNode variable => VisitVariable(variable),
            BinaryOperationNode binary => VisitBinaryOperation(binary),
            UnaryOperationNode unary => VisitUnaryOperation(unary),
            FunctionCallNode call => VisitFunctionCall(call),
            MemberAccessNode memberAccess => VisitMemberAccess(memberAccess),
            MethodCallNode methodCall => VisitMethodCall(methodCall),
            FunctionDeclarationNode func => VisitFunctionDeclaration(func),
            IfStatementNode ifStmt => VisitIfStatement(ifStmt),
            ConditionalExpressionNode condExpr => VisitConditionalExpression(condExpr),
            ForLoopNode forLoop => VisitForLoop(forLoop),
            ForInLoopNode forInLoop => VisitForInLoop(forInLoop),
            WhileLoopNode whileLoop => VisitWhileLoop(whileLoop),
            MatchExpressionNode match => VisitMatchExpression(match),
            RangePatternNode range => VisitRangePattern(range),
            BlockNode block => VisitBlock(block),
            ReturnNode ret => VisitReturn(ret),
            VariableDeclarationNode varDecl => VisitVariableDeclaration(varDecl),
            AssignmentNode assignment => VisitAssignment(assignment),
            
            // 배열과 사전 노드
            ArrayLiteralNode array => VisitArrayLiteral(array),
            DictionaryLiteralNode dict => VisitDictionaryLiteral(dict),
            IndexAccessNode index => VisitIndexAccess(index),
            IndexAssignmentNode indexAssign => VisitIndexAssignment(indexAssign),
            SliceNode slice => VisitSlice(slice),
            
            // 보간 문자열 노드
            InterpolatedStringNode interpolated => VisitInterpolatedString(interpolated),
            
            // Trait 시스템 노드
            TraitDeclarationNode trait => VisitTraitDeclaration(trait),
            TraitImplementationNode impl => VisitTraitImplementation(impl),
            StructDeclarationNode structDecl => VisitStructDeclaration(structDecl),
            SelfTypeNode selfType => VisitSelfType(selfType),
            TraitMethodCallNode traitCall => VisitTraitMethodCall(traitCall),
            
            _ => throw new SeilRuntimeException($"지원하지 않는 AST 노드: {node.GetType()}", node)
        };
    }
    
    private object? VisitLiteral(LiteralNode node) 
    {
        // 값이 이미 올바른 타입이면 그대로 반환
        return node.Type switch
        {
            SeilType.Int when node.Value is int => node.Value,
            SeilType.Int => Convert.ToInt32(node.Value),
            SeilType.Float when node.Value is float => node.Value,
            SeilType.Float => Convert.ToSingle(node.Value),
            SeilType.String when node.Value is string => node.Value,
            SeilType.String => node.Value.ToString()!,
            SeilType.Bool when node.Value is bool => node.Value,
            SeilType.Bool => Convert.ToBoolean(node.Value),
            _ => node.Value
        };
    }
    
    private object? VisitVariable(VariableNode node) 
    {
        try
        {
            return GetVariable(node.Name);
        }
        catch (SeilRuntimeException ex) when (ex.Line == 0 && ex.Column == 0)
        {
            // 위치 정보가 없는 경우 현재 노드의 위치 정보 사용
            throw new SeilRuntimeException(ex.Message, node);
        }
    }
    
    private object VisitBinaryOperation(BinaryOperationNode node)
    {
        try
        {
            var left = Visit(node.Left);
            var right = Visit(node.Right);
            
            return node.Operator switch
            {
                BinaryOperator.Add => Add(left, right),
                BinaryOperator.Subtract => Subtract(left, right),
                BinaryOperator.Multiply => Multiply(left, right),
                BinaryOperator.Divide => Divide(left, right),
                BinaryOperator.Modulo => Modulo(left, right),
                BinaryOperator.Equal => Equals(left, right),
                BinaryOperator.NotEqual => !Equals(left, right),
                BinaryOperator.LessThan => Compare(left, right) < 0,
                BinaryOperator.LessThanOrEqual => Compare(left, right) <= 0,
                BinaryOperator.GreaterThan => Compare(left, right) > 0,
                BinaryOperator.GreaterThanOrEqual => Compare(left, right) >= 0,
                BinaryOperator.And => IsTruthy(left) && IsTruthy(right),
                BinaryOperator.Or => IsTruthy(left) || IsTruthy(right),
                _ => throw new SeilRuntimeException($"지원하지 않는 이항 연산자: {node.Operator}", node)
            };
        }
        catch (SeilRuntimeException ex) when (ex.Line == 0 && ex.Column == 0)
        {
            // 위치 정보가 없는 경우 현재 노드의 위치 정보 사용
            throw new SeilRuntimeException(ex.Message, node);
        }
    }
    
    private object VisitUnaryOperation(UnaryOperationNode node)
    {
        try
        {
            var operand = Visit(node.Operand);
            
            return node.Operator switch
            {
                UnaryOperator.Minus => Negate(operand),
                UnaryOperator.Not => !IsTruthy(operand),
                _ => throw new SeilRuntimeException($"지원하지 않는 단항 연산자: {node.Operator}", node)
            };
        }
        catch (SeilRuntimeException ex) when (ex.Line == 0 && ex.Column == 0)
        {
            // 위치 정보가 없는 경우 현재 노드의 위치 정보 사용
            throw new SeilRuntimeException(ex.Message, node);
        }
    }
    
    private object? VisitFunctionCall(FunctionCallNode node)
    {
        try
        {
            var function = GetVariable(node.FunctionName);
            var arguments = node.Arguments.Select(Visit).ToArray();
            
            if (function is SeilFunction seilFunction)
            {
                return CallFunction(seilFunction, arguments);
            }
            else if (function is Func<object?[], object?> builtinFunction)
            {
                return builtinFunction(arguments);
            }
            
            throw new SeilRuntimeException($"호출할 수 없는 객체: {node.FunctionName}", node);
        }
        catch (SeilRuntimeException ex) when (ex.Line == 0 && ex.Column == 0)
        {
            // 위치 정보가 없는 경우 현재 노드의 위치 정보 사용
            throw new SeilRuntimeException(ex.Message, node);
        }
    }
    
    private object? VisitMemberAccess(MemberAccessNode node)
    {
        try
        {
            var obj = Visit(node.Object);
            
            if (obj is SeilStructInstance instance)
            {
                return instance.GetField(node.MemberName);
            }
            
            throw new SeilRuntimeException($"멤버 접근이 불가능한 객체: {obj?.GetType().Name ?? "null"}", node);
        }
        catch (SeilRuntimeException ex) when (ex.Line == 0 && ex.Column == 0)
        {
            // 위치 정보가 없는 경우 현재 노드의 위치 정보 사용
            throw new SeilRuntimeException(ex.Message, node);
        }
    }
    
    private object? VisitMethodCall(MethodCallNode node)
    {
        try
        {
            var obj = Visit(node.Object);
            var arguments = node.Arguments.Select(Visit).ToArray();
            
            if (obj is SeilStructInstance instance)
            {
                // 구조체에서 trait 메서드 찾기
                var structDef = _traitRegistry.GetStruct(instance.TypeName);
                if (structDef != null)
                {
                    // 1. 구조체에서 직접 구현된 메서드 먼저 찾기
                    if (structDef.TraitImplementations.TryGetValue(node.MethodName, out var methodImpl))
                    {
                        return ExecuteTraitMethod(instance, methodImpl, arguments, node.MethodName);
                    }
                    
                    // 2. 구현된 trait들에서 메서드 찾기 (상속 포함)
                    foreach (var traitName in structDef.ImplementedTraits)
                    {
                        var method = FindMethodInTraitHierarchy(traitName, node.MethodName);
                        if (method != null)
                        {
                            return ExecuteTraitMethod(instance, method, arguments, node.MethodName);
                        }
                    }
                }
                
                // toString 같은 내장 메서드 처리
                if (node.MethodName == "toString")
                {
                    return obj.ToString();
                }
            }
            else if (obj is int intValue && node.MethodName == "toString")
            {
                return intValue.ToString();
            }
            else if (obj is float floatValue && node.MethodName == "toString")
            {
                return floatValue.ToString();
            }
            else if (obj is string stringValue && node.MethodName == "toString")
            {
                return stringValue;
            }
            else if (obj is bool boolValue && node.MethodName == "toString")
            {
                return boolValue.ToString();
            }
            
            throw new SeilRuntimeException($"메서드 '{node.MethodName}'을 '{obj?.GetType().Name ?? "null"}'에서 찾을 수 없습니다", node);
        }
        catch (SeilRuntimeException ex) when (ex.Line == 0 && ex.Column == 0)
        {
            // 위치 정보가 없는 경우 현재 노드의 위치 정보 사용
            throw new SeilRuntimeException(ex.Message, node);
        }
    }
    
    /// <summary>
    /// trait 상속 계층에서 메서드를 찾기
    /// </summary>
    private BlockNode? FindMethodInTraitHierarchy(string traitName, string methodName)
    {
        var trait = _traitRegistry.GetTrait(traitName);
        if (trait == null) return null;
        
        // 현재 trait에서 찾기
        if (trait.Methods.TryGetValue(methodName, out var method) && method.DefaultImplementation != null)
        {
            return method.DefaultImplementation;
        }
        
        // 상위 trait들에서 찾기
        foreach (var superTraitName in trait.SuperTraits)
        {
            var superMethod = FindMethodInTraitHierarchy(superTraitName, methodName);
            if (superMethod != null)
            {
                return superMethod;
            }
        }
        
        return null;
    }
    
    /// <summary>
    /// trait 메서드 실행
    /// </summary>
    private object? ExecuteTraitMethod(SeilStructInstance instance, BlockNode methodImpl, object?[] arguments, string methodName)
    {
        PushScope();
        try
        {
            SetVariable("self", instance);
            
            // 구조체의 모든 필드를 스코프에 추가
            var structDef = _traitRegistry.GetStruct(instance.TypeName);
            if (structDef != null)
            {
                foreach (var field in structDef.Fields)
                {
                    var fieldValue = instance.GetField(field.Name);
                    SetVariable(field.Name, fieldValue!);
                }
                
                // 구조체가 구현하는 모든 trait의 메서드들을 스코프에 추가
                foreach (var traitName in structDef.ImplementedTraits)
                {
                    AddTraitMethodsToScope(instance, traitName);
                }
            }
            
            // 인수를 매개변수에 바인딩
            if (structDef != null)
            {
                foreach (var traitName in structDef.ImplementedTraits)
                {
                    var trait = _traitRegistry.GetTrait(traitName);
                    if (trait?.Methods.TryGetValue(methodName, out var traitMethod) == true)
                    {
                        for (int i = 0; i < Math.Min(arguments.Length, traitMethod.Parameters.Length); i++)
                        {
                            SetVariable(traitMethod.Parameters[i].Name, arguments[i]!);
                        }
                        break;
                    }
                    
                    // 상위 trait들에서도 확인
                    foreach (var superTraitName in trait?.SuperTraits ?? [])
                    {
                        var superTrait = _traitRegistry.GetTrait(superTraitName);
                        if (superTrait?.Methods.TryGetValue(methodName, out var superTraitMethod) == true)
                        {
                            for (int i = 0; i < Math.Min(arguments.Length, superTraitMethod.Parameters.Length); i++)
                            {
                                SetVariable(superTraitMethod.Parameters[i].Name, arguments[i]!);
                            }
                            break;
                        }
                    }
                }
            }
            
            return Visit(methodImpl);
        }
        catch (ReturnException returnEx)
        {
            return returnEx.Value;
        }
        finally
        {
            PopScope();
        }
    }
    
    /// <summary>
    /// trait의 모든 메서드들을 스코프에 추가
    /// </summary>
    private void AddTraitMethodsToScope(SeilStructInstance instance, string traitName)
    {
        var trait = _traitRegistry.GetTrait(traitName);
        if (trait == null) return;
        
        var structDef = _traitRegistry.GetStruct(instance.TypeName);
        if (structDef == null) return;
        
        foreach (var method in trait.Methods.Values)
        {
            // 람다로 메서드 호출을 감싸서 스코프에 추가
            var methodClosure = new Func<object?[], object?>(args =>
            {
                // 구조체에서 직접 구현된 메서드 찾기
                if (structDef.TraitImplementations.TryGetValue(method.Name, out var impl))
                {
                    return ExecuteTraitMethod(instance, impl, args, method.Name);
                }
                
                // trait의 기본 구현 사용
                if (method.DefaultImplementation != null)
                {
                    return ExecuteTraitMethod(instance, method.DefaultImplementation, args, method.Name);
                }
                
                // 상위 trait들에서 찾기
                foreach (var superTraitName in trait.SuperTraits)
                {
                    var superMethod = FindMethodInTraitHierarchy(superTraitName, method.Name);
                    if (superMethod != null)
                    {
                        return ExecuteTraitMethod(instance, superMethod, args, method.Name);
                    }
                }
                
                throw new SeilRuntimeException($"메서드 '{method.Name}'의 구현을 찾을 수 없습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"));
            });
            
            SetVariable(method.Name, methodClosure);
        }
        
        // 상위 trait들의 메서드들도 추가
        foreach (var superTraitName in trait.SuperTraits)
        {
            AddTraitMethodsToScope(instance, superTraitName);
        }
    }
    
    private object? VisitFunctionDeclaration(FunctionDeclarationNode node)
    {
        var function = new SeilFunction(node.Name, node.Parameters, node.Body);
        SetVariable(node.Name, function);
        return null;
    }
    
    private object? VisitIfStatement(IfStatementNode node)
    {
        var condition = Visit(node.Condition);
        
        if (IsTruthy(condition))
        {
            return Visit(node.ThenBlock);
        }
        else if (node.ElseBlock != null)
        {
            return Visit(node.ElseBlock);
        }
        
        return null;
    }
    
    private object? VisitConditionalExpression(ConditionalExpressionNode node)
    {
        var condition = Visit(node.Condition);
        
        if (IsTruthy(condition))
        {
            return Visit(node.ThenExpression);
        }
        else
        {
            return Visit(node.ElseExpression);
        }
    }
    
    private object? VisitForLoop(ForLoopNode node)
    {
        var start = Convert.ToInt32(Visit(node.Start));
        var end = Convert.ToInt32(Visit(node.End));
        
        PushScope();
        try
        {
            object? result = null;
            for (int i = start; i < end; i++)
            {
                SetVariable(node.Variable, i);
                result = Visit(node.Body);
            }
            return result;
        }
        finally
        {
            PopScope();
        }
    }
    
    private object? VisitForInLoop(ForInLoopNode node)
    {
        var iterable = Visit(node.Iterable);
        
        PushScope();
        try
        {
            object? result = null;
            
            if (iterable is SeilArray array)
            {
                // 배열 순회
                for (int i = 0; i < array.Length; i++)
                {
                    var element = array.Get(i);
                    SetVariable(node.Variable, element!);
                    result = Visit(node.Body);
                }
            }
            else if (iterable is SeilDictionary dict)
            {
                // 사전 순회 (키-값 쌍)
                var keys = dict.GetKeys();
                for (int i = 0; i < keys.Length; i++)
                {
                    var key = keys.Get(i);
                    var value = dict.Get(key!);
                    
                    // 키-값 쌍을 배열로 제공: [key, value]
                    var pair = new SeilArray([key, value], SeilType.Any);
                    SetVariable(node.Variable, pair);
                    result = Visit(node.Body);
                }
            }
            else if (iterable is string str)
            {
                // 문자열 순회 (각 문자)
                foreach (char c in str)
                {
                    SetVariable(node.Variable, c.ToString());
                    result = Visit(node.Body);
                }
            }
            else
            {
                throw new SeilRuntimeException($"순회할 수 없는 타입: {iterable?.GetType().Name ?? "null"}", node);
            }
            
            return result;
        }
        catch (SeilRuntimeException ex)
        {
            throw new SeilRuntimeException(ex.Message, node);
        }
        finally
        {
            PopScope();
        }
    }
    
    private object? VisitWhileLoop(WhileLoopNode node)
    {
        PushScope();
        try
        {
            object? result = null;
            while (true)
            {
                var condition = Visit(node.Condition);
                if (!IsTruthy(condition))
                    break;
                    
                result = Visit(node.Body);
            }
            return result;
        }
        finally
        {
            PopScope();
        }
    }
    
    private object? VisitMatchExpression(MatchExpressionNode node)
    {
        try
        {
            var value = Visit(node.Value);
            
            foreach (var matchCase in node.Cases)
            {
                if (IsPatternMatch(value, matchCase.Pattern))
                {
                    return Visit(matchCase.Body);
                }
            }
            
            throw new SeilRuntimeException("일치하는 패턴을 찾지못했습니다", node);
        }
        catch (SeilRuntimeException ex) when (ex.Line == 0 && ex.Column == 0)
        {
            // 위치 정보가 없는 경우 현재 노드의 위치 정보 사용
            throw new SeilRuntimeException(ex.Message, node);
        }
    }
    
    /// <summary>
    /// 패턴 매칭 검사
    /// </summary>
    private bool IsPatternMatch(object? value, MatchPattern pattern)
    {
        return pattern switch
        {
            WildcardPattern => true, // 와일드카드는 모든 값에 매칭
            
            RangePattern range => 
                IsRangeMatch(value, range),
            
            ValuePattern valuePattern =>
                IsValueMatch(value, valuePattern),
            
            _ => throw new SeilRuntimeException($"지원하지 않는 패턴 타입: {pattern.GetType()}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    }
    
    private bool IsRangeMatch(object? value, RangePattern range)
    {
        var start = Convert.ToInt32(Visit(range.Start));
        var end = Convert.ToInt32(Visit(range.End));
        var testValue = Convert.ToInt32(value);
        
        // 범위는 start <= value < end로 처리 (Python/Rust 스타일)
        return testValue >= start && testValue < end;
    }
    
    private bool IsValueMatch(object? value, ValuePattern valuePattern)
    {
        var patternValue = Visit(valuePattern.Value);
        return Equals(value, patternValue);
    }
    
    private object? VisitRangePattern(RangePatternNode node)
    {
        // 범위 패턴은 매칭 컨텍스트에서만 의미가 있음
        // 직접 방문되는 경우는 없어야 하지만, 안전을 위해 null 반환
        return null;
    }
    
    private object? VisitBlock(BlockNode node)
    {
        object? result = null;
        
        foreach (var statement in node.Statements)
        {
            result = Visit(statement);
        }
        
        return result;
    }
    
    private object? VisitReturn(ReturnNode node)
    {
        var value = node.Value != null ? Visit(node.Value) : null;
        throw new ReturnException(value);
    }
    
    private object? VisitVariableDeclaration(VariableDeclarationNode node)
    {
        var value = node.InitialValue != null ? Visit(node.InitialValue) : null;
        SetVariable(node.Name, value!);
        
        // 초기값을 그대로 반환 할 수 (표현식으로 쓸 경우 있음)
        return value;
    }
    
    private object? VisitAssignment(AssignmentNode node)
    {
        var value = Visit(node.Value);
        
        // 변수가 이미 정의되어 있는지 확인 (let으로 먼저 정의되어야 함)
        bool variableExists = false;
        foreach (var scope in _scopes)
        {
            if (scope.ContainsKey(node.VariableName))
            {
                variableExists = true;
                break;
            }
        }
        
        if (!variableExists)
        {
            throw new SeilRuntimeException($"변수 '{node.VariableName}'은 let으로 먼저 정의되어야 합니다", node);
        }
        
        // 기존 스코프에서 변수를 찾아서 할당
        SetVariableInExistingScope(node.VariableName, value!);
        return value;
    }
    
    private object? VisitArrayLiteral(ArrayLiteralNode node)
    {
        var elements = new List<object?>();
        
        foreach (var element in node.Elements)
        {
            elements.Add(Visit(element));
        }
        
        // 다중 타입 배열은 SeilType.Any로 처리
        return new SeilArray(elements, SeilType.Any);
    }
    
    private object VisitDictionaryLiteral(DictionaryLiteralNode node)
    {
        // 다중 타í프 사전은 SeilType.Any로 처리
        var dict = new SeilDictionary(SeilType.Any, SeilType.Any);
        
        foreach (var entry in node.Entries)
        {
            var key = Visit(entry.Key);
            var value = Visit(entry.Value);
            dict.Set(key!, value);
        }
        
        return dict;
    }
    
    private object? VisitIndexAccess(IndexAccessNode node)
    {
        var obj = Visit(node.Object);
        var index = Visit(node.Index);
        
        if (obj is SeilArray array)
        {
            if (index is int intIndex)
            {
                return array.Get(intIndex);
            }
            throw new SeilRuntimeException("배열 인덱스는 정수여야 합니다", node);
        }
        else if (obj is SeilDictionary dict)
        {
            return dict.Get(index!);
        }
        
        throw new SeilRuntimeException($"인덱스 접근이 불가능한 타입: {obj?.GetType().Name ?? "null"}", node);
    }
    
    private object? VisitIndexAssignment(IndexAssignmentNode node)
    {
        var obj = Visit(node.Object);
        var index = Visit(node.Index);
        var value = Visit(node.Value);
        
        if (obj is SeilArray array)
        {
            if (index is int intIndex)
            {
                array.Set(intIndex, value);
                return value;
            }
            throw new SeilRuntimeException("배열 인덱스는 정수여야 합니다", node);
        }
        else if (obj is SeilDictionary dict)
        {
            dict.Set(index!, value);
            return value;
        }
        
        throw new SeilRuntimeException($"인덱스 할당이 불가능한 타입: {obj?.GetType().Name ?? "null"}", node);
    }
    
    private object VisitSlice(SliceNode node)
    {
        var obj = Visit(node.Object);
        
        if (obj is SeilArray array)
        {
            var length = array.Length;
            
            // 시작 인덱스 처리
            var start = 0;
            if (node.Start != null)
            {
                start = Convert.ToInt32(Visit(node.Start));
                // 음수 인덱스 지원 (Python 스타일)
                if (start < 0)
                {
                    start = Math.Max(0, length + start);
                }
                else
                {
                    start = Math.Max(0, Math.Min(start, length));
                }
            }
            
            // 끝 인덱스 처리
            var end = length;
            if (node.End != null)
            {
                end = Convert.ToInt32(Visit(node.End));
                // 음수 인덱스 지원 (Python 스타일)
                if (end < 0)
                {
                    end = Math.Max(0, length + end);
                }
                else
                {
                    end = Math.Max(0, Math.Min(end, length));
                }
            }
            
            // 시작이 끝보다 큰 경우 빈 배열 반환
            if (start >= end)
            {
                return new SeilArray([], array.ElementType);
            }
            
            return array.Slice(start, end);
        }
        else if (obj is string str)
        {
            // 문자열 슬라이싱도 지원
            var length = str.Length;
            
            var start = 0;
            if (node.Start != null)
            {
                start = Convert.ToInt32(Visit(node.Start));
                if (start < 0)
                {
                    start = Math.Max(0, length + start);
                }
                else
                {
                    start = Math.Max(0, Math.Min(start, length));
                }
            }
            
            var end = length;
            if (node.End != null)
            {
                end = Convert.ToInt32(Visit(node.End));
                if (end < 0)
                {
                    end = Math.Max(0, length + end);
                }
                else
                {
                    end = Math.Max(0, Math.Min(end, length));
                }
            }
            
            if (start >= end)
            {
                return "";
            }
            
            return str.Substring(start, end - start);
        }
        
        throw new SeilRuntimeException($"슬라이싱이 불가능한 타입: {obj?.GetType().Name ?? "null"}", node);
    }
    
    private object VisitInterpolatedString(InterpolatedStringNode node)
    {
        var result = new StringBuilder();
        
        foreach (var part in node.Parts)
        {
            switch (part)
            {
                case InterpolatedStringText text:
                    result.Append(text.Text);
                    break;
                
                case InterpolatedStringExpression expr:
                    var value = Visit(expr.Expression);
                    result.Append(value?.ToString() ?? "null");
                    break;
            }
        }
        
        return result.ToString();
    }
    
    // Trait 시스템 방문자 메서드
    private object? VisitTraitDeclaration(TraitDeclarationNode node)
    {
        var methods = new Dictionary<string, TraitMethod>();
        
        foreach (var member in node.Members)
        {
            var traitMethod = new TraitMethod(
                member.Name,
                member.Parameters,
                member.ReturnType,
                member.DefaultImplementation,
                member.IsStatic);
            
            methods[member.Name] = traitMethod;
        }
        
        var traitDef = new TraitDefinition(node.Name, node.SuperTraits, methods, node.WhereConstraints);
        _traitRegistry.RegisterTrait(traitDef);
        
        return null;
    }
    
    private object? VisitTraitImplementation(TraitImplementationNode node)
    {
        var methodImplementations = new Dictionary<string, BlockNode>();
        
        foreach (var member in node.Members)
        {
            if (member.DefaultImplementation != null)
            {
                methodImplementations[member.Name] = member.DefaultImplementation;
            }
        }
        
        var traitImpl = new TraitImplementation(
            node.TraitName,
            node.TargetType,
            methodImplementations,
            node.WhereConstraints);
        
        _traitRegistry.RegisterImplementation(traitImpl);
        
        return null;
    }
    
    private object? VisitStructDeclaration(StructDeclarationNode node)
    {
        var traitImplementations = new Dictionary<string, BlockNode>();
        
        foreach (var member in node.TraitImplementations)
        {
            if (member.DefaultImplementation != null)
            {
                traitImplementations[member.Name] = member.DefaultImplementation;
            }
        }
        
        var structDef = new StructDefinition(
            node.Name,
            node.Fields,
            node.ImplementedTraits,
            traitImplementations);
        
        // trait 구현 검증
        foreach (var traitName in node.ImplementedTraits)
        {
            var trait = _traitRegistry.GetTrait(traitName);
            if (trait == null)
            {
                throw new SeilRuntimeException($"trait '{traitName}'이 존재하지 않습니다", node);
            }
            
            // 필수 메서드가 모두 구현되었는지 확인
            var requiredMethods = trait.GetRequiredMethods();
            foreach (var requiredMethod in requiredMethods)
            {
                if (!traitImplementations.ContainsKey(requiredMethod.Name))
                {
                    throw new SeilRuntimeException(
                        $"구조체 '{node.Name}'에서 trait '{traitName}'의 필수 메서드 '{requiredMethod.Name}'이 구현되지 않았습니다",
                        node);
                }
            }
        }
        
        _traitRegistry.RegisterStruct(structDef);
        
        // 구조체 생성자 함수를 스코프에 추가
        var constructor = new Func<object?[], object?>(args =>
        {
            var instance = new SeilStructInstance(node.Name, node.Fields);
            
            if (args.Length != node.Fields.Length)
            {
                throw new SeilRuntimeException($"구조체 {node.Name}의 필드 개수와 인수 개수가 맞지 않습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"));
            }
            
            for (int i = 0; i < node.Fields.Length; i++)
            {
                instance.SetField(node.Fields[i].Name, args[i]!);
            }
            
            return instance;
        });
        
        SetVariable(node.Name, constructor);
        
        return null;
    }
    
    private object? VisitSelfType(SelfTypeNode node)
    {
        // Self 타입은 현재 context에서 해결되어야 함
        // 임시로 현재 인스턴스를 반환
        return GetVariable("self");
    }
    
    private object? VisitTraitMethodCall(TraitMethodCallNode node)
    {
        var target = Visit(node.Target);
        var arguments = node.Arguments.Select(Visit).ToArray();
        
        if (target is SeilStructInstance instance)
        {
            var methodImpl = _traitRegistry.GetMethodImplementation(
                instance.TypeName, node.TraitName, node.MethodName);
            
            if (methodImpl != null)
            {
                PushScope();
                try
                {
                    SetVariable("self", instance);
                    
                    // 메서드 매개변수 바인딩 (트레이스 정의에서 가져와야 함)
                    var trait = _traitRegistry.GetTrait(node.TraitName);
                    if (trait?.Methods.TryGetValue(node.MethodName, out var traitMethod) == true)
                    {
                        for (int i = 0; i < Math.Min(arguments.Length, traitMethod.Parameters.Length); i++)
                        {
                            SetVariable(traitMethod.Parameters[i].Name, arguments[i]!);
                        }
                    }
                    
                    return Visit(methodImpl);
                }
                catch (ReturnException returnEx)
                {
                    return returnEx.Value;
                }
                finally
                {
                    PopScope();
                }
            }
        }
        
        throw new SeilRuntimeException($"트레이트 메서드 {node.TraitName}.{node.MethodName}을 호출할 수 없습니다", node);
    }
    
    private void RegisterBuiltinFunctions()
    {
        SetVariable("print", new Func<object?[], object?>(args =>
        {
            // UTF-8 인코딩 강제 설정
            if (Console.OutputEncoding.CodePage != Encoding.UTF8.CodePage)
            {
                try
                {
                    Console.OutputEncoding = Encoding.UTF8;
                }
                catch
                {
                    // 인코딩 설정 실패 시 무시 (일부 환경에서 설정 불가)
                }
            }
            
            var output = string.Join(" ", args.Select(arg => arg?.ToString() ?? "null"));
            Console.WriteLine(output);
            return null;
        }));
        
        // 배열 관련 내장 함수
        SetVariable("len", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("len 함수는 인수를 1개만 받습니다");
            
            return args[0] switch
            {
                SeilArray arr => arr.Length,
                SeilDictionary dict => dict.Count,
                string str => str.Length,
                _ => throw new SeilRuntimeException($"len 함수는 배열, 사전, 문자열에만 사용할 수 있습니다")
            };
        }));
        
        SetVariable("push", new Func<object?[], object?>(args =>
        {
            if (args.Length != 2)
                throw new SeilRuntimeException("push 함수는 인수를 2개 받습니다 (배열, 값)");
            
            if (args[0] is SeilArray arr)
            {
                arr.Add(args[1]);
                return arr;
            }
            
            throw new SeilRuntimeException("push 함수는 배열에만 사용할 수 있습니다");
        }));
        
        SetVariable("pop", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("pop 함수는 인수를 1개만 받습니다");
            
            if (args[0] is SeilArray arr)
            {
                if (arr.Length == 0)
                    throw new SeilRuntimeException("빈 배열에서 pop할 수 없습니다");
                    
                var lastValue = arr.Get(arr.Length - 1);
                arr.RemoveAt(arr.Length - 1);
                return lastValue;
            }
            
            throw new SeilRuntimeException("pop 함수는 배열에만 사용할 수 있습니다");
        }));
        
        SetVariable("keys", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("keys 함수는 인수를 1개만 받습니다");
            
            if (args[0] is SeilDictionary dict)
            {
                return dict.GetKeys();
            }
            
            throw new SeilRuntimeException("keys 함수는 사전에만 사용할 수 있습니다");
        }));
        
        SetVariable("values", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("values 함수는 인수를 1개만 받습니다");
            
            if (args[0] is SeilDictionary dict)
            {
                return dict.GetValues();
            }
            
            throw new SeilRuntimeException("values 함수는 사전에만 사용할 수 있습니다");
        }));
        
        SetVariable("has_key", new Func<object?[], object?>(args =>
        {
            if (args.Length != 2)
                throw new SeilRuntimeException("has_key 함수는 인수를 2개 받습니다 (사전, 키)");
            
            if (args[0] is SeilDictionary dict)
            {
                return dict.Contains(args[1]!);
            }
            
            throw new SeilRuntimeException("has_key 함수는 사전에만 사용할 수 있습니다");
        }));
        
        SetVariable("remove", new Func<object?[], object?>(args =>
        {
            if (args.Length != 2)
                throw new SeilRuntimeException("remove 함수는 인수를 2개 받습니다 (사전, 키)");
            
            if (args[0] is SeilDictionary dict)
            {
                dict.Remove(args[1]!);
                return dict;
            }
            
            throw new SeilRuntimeException("remove 함수는 사전에만 사용할 수 있습니다");
        }));
        
        // 빈 배열과 사전 생성 함수
        SetVariable("array", new Func<object?[], object?>(args =>
        {
            return new SeilArray(SeilType.Void);
        }));
        
        SetVariable("dict", new Func<object?[], object?>(args =>
        {
            return new SeilDictionary(SeilType.String, SeilType.Void);
        }));
        
        // 범위 생성 함수 (Python의 range와 유사)
        SetVariable("range", new Func<object?[], object?>(args =>
        {
            if (args.Length == 1)
            {
                // range(n) -> 0부터 n-1까지
                var end = Convert.ToInt32(args[0]);
                var elements = new List<object?>();
                for (int i = 0; i < end; i++)
                {
                    elements.Add(i);
                }
                return new SeilArray(elements, SeilType.Int);
            }
            else if (args.Length == 2)
            {
                // range(start, end) -> start부터 end-1까지
                var start = Convert.ToInt32(args[0]);
                var end = Convert.ToInt32(args[1]);
                var elements = new List<object?>();
                for (int i = start; i < end; i++)
                {
                    elements.Add(i);
                }
                return new SeilArray(elements, SeilType.Int);
            }
            else if (args.Length == 3)
            {
                // range(start, end, step) -> start부터 end-1까지 step씩
                var start = Convert.ToInt32(args[0]);
                var end = Convert.ToInt32(args[1]);
                var step = Convert.ToInt32(args[2]);
                var elements = new List<object?>();
                
                if (step > 0)
                {
                    for (int i = start; i < end; i += step)
                    {
                        elements.Add(i);
                    }
                }
                else if (step < 0)
                {
                    for (int i = start; i > end; i += step)
                    {
                        elements.Add(i);
                    }
                }
                else
                {
                    throw new SeilRuntimeException("range의 step은 0이 될 수 없습니다");
                }
                
                return new SeilArray(elements, SeilType.Int);
            }
            else
            {
                throw new SeilRuntimeException("range 함수는 1~3개의 인수를 받습니다");
            }
        }));
        
        // 배열 생성 함수 (반복값)
        SetVariable("repeat", new Func<object?[], object?>(args =>
        {
            if (args.Length != 2)
                throw new SeilRuntimeException("repeat 함수는 인수를 2개 받습니다 (값, 횟수)");
            
            var value = args[0];
            var count = Convert.ToInt32(args[1]);
            var elements = new List<object?>();
            
            for (int i = 0; i < count; i++)
            {
                elements.Add(value);
            }
            
            return new SeilArray(elements, SeilType.Any);
        }));
        
        // 사전의 키만 순회하는 함수
        SetVariable("keys_only", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("keys_only 함수는 인수를 1개만 받습니다");
            
            if (args[0] is SeilDictionary dict)
            {
                return dict.GetKeys();
            }
            
            throw new SeilRuntimeException("keys_only 함수는 사전에만 사용할 수 있습니다");
        }));
        
        // 사전의 값만 순회하는 함수
        SetVariable("values_only", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("values_only 함수는 인수를 1개만 받습니다");
            
            if (args[0] is SeilDictionary dict)
            {
                return dict.GetValues();
            }
            
            throw new SeilRuntimeException("values_only 함수는 사전에만 사용할 수 있습니다");
        }));
        
        // 배열 인덱스와 값을 함께 제공하는 함수 (Python의 enumerate와 유사)
        SetVariable("enumerate", new Func<object?[], object?>(args =>
        {
            if (args.Length == 0 || args.Length > 2)
                throw new SeilRuntimeException("enumerate 함수는 1~2개의 인수를 받습니다 (배열, [시작인덱스])");
            
            if (args[0] is not SeilArray array)
                throw new SeilRuntimeException("enumerate 함수는 배열에만 사용할 수 있습니다");
            
            var startIndex = args.Length > 1 ? Convert.ToInt32(args[1]) : 0;
            var elements = new List<object?>();
            
            for (int i = 0; i < array.Length; i++)
            {
                var indexValuePair = new SeilArray([startIndex + i, array.Get(i)], SeilType.Any);
                elements.Add(indexValuePair);
            }
            
            return new SeilArray(elements, SeilType.Array);
        }));
        
        // === 입력 함수들 (테스트 모드 지원) ===
        
        // 기본 입력 함수 (프롬프트 없이)
        SetVariable("input", new Func<object?[], object?>(args =>
        {
            if (args.Length > 1)
                throw new SeilRuntimeException("input 함수는 0~1개의 인수를 받습니다 ([프롬프트])");
            
            // 프롬프트가 있으면 출력
            if (args.Length == 1 && args[0] != null)
            {
                Console.Write(args[0].ToString());
            }
            
            // 테스트 모드에서는 기본값 반환
            if (IsTestMode())
            {
                return GetTestInput("input", "기본입력");
            }
            
            // UTF-8 인코딩 강제 설정
            if (Console.InputEncoding.CodePage != Encoding.UTF8.CodePage)
            {
                try
                {
                    Console.InputEncoding = Encoding.UTF8;
                }
                catch
                {
                    // 인코딩 설정 실패 시 무시 (일부 환경에서 설정 불가)
                }
            }
            
            var userInput = Console.ReadLine();
            return userInput ?? "";
        }));
        
        // 정수 입력 함수
        SetVariable("input_int", new Func<object?[], object?>(args =>
        {
            if (args.Length > 1)
                throw new SeilRuntimeException("input_int 함수는 0~1개의 인수를 받습니다 ([프롬프트])");
            
            // 테스트 모드에서는 기본값 반환
            if (IsTestMode())
            {
                return GetTestInput("input_int", 42);
            }
            
            while (true)
            {
                // 프롬프트가 있으면 출력
                if (args.Length == 1 && args[0] != null)
                {
                    Console.Write(args[0].ToString());
                }
                
                var userInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine("올바른 정수를 입력해주세요.");
                    continue;
                }
                
                if (int.TryParse(userInput.Trim(), out var result))
                {
                    return result;
                }
                
                Console.WriteLine("올바른 정수를 입력해주세요.");
            }
        }));
        
        // 실수 입력 함수
        SetVariable("input_float", new Func<object?[], object?>(args =>
        {
            if (args.Length > 1)
                throw new SeilRuntimeException("input_float 함수는 0~1개의 인수를 받습니다 ([프롬프트])");
            
            // 테스트 모드에서는 기본값 반환
            if (IsTestMode())
            {
                return GetTestInput("input_float", 3.14f);
            }
            
            while (true)
            {
                // 프롬프트가 있으면 출력
                if (args.Length == 1 && args[0] != null)
                {
                    Console.Write(args[0].ToString());
                }
                
                var userInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine("올바른 실수를 입력해주세요.");
                    continue;
                }
                
                if (float.TryParse(userInput.Trim(), out var result))
                {
                    return result;
                }
                
                Console.WriteLine("올바른 실수를 입력해주세요.");
            }
        }));
        
        // Boolean 입력 함수 (y/n, yes/no, true/false 지원)
        SetVariable("input_bool", new Func<object?[], object?>(args =>
        {
            if (args.Length > 1)
                throw new SeilRuntimeException("input_bool 함수는 0~1개의 인수를 받습니다 ([프롬프트])");
            
            // 테스트 모드에서는 기본값 반환
            if (IsTestMode())
            {
                return GetTestInput("input_bool", true);
            }
            
            while (true)
            {
                // 프롬프트가 있으면 출력
                if (args.Length == 1 && args[0] != null)
                {
                    Console.Write(args[0].ToString());
                }
                
                var userInput = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine("y/n, yes/no, true/false 중 하나를 입력해주세요.");
                    continue;
                }
                
                switch (userInput)
                {
                    case "y":
                    case "yes":
                    case "true":
                    case "1":
                        return true;
                    case "n":
                    case "no":
                    case "false":
                    case "0":
                        return false;
                    default:
                        Console.WriteLine("y/n, yes/no, true/false 중 하나를 입력해주세요.");
                        continue;
                }
            }
        }));
        
        // 선택지 입력 함수
        SetVariable("input_choice", new Func<object?[], object?>(args =>
        {
            if (args.Length < 1)
                throw new SeilRuntimeException("input_choice 함수는 최소 1개의 인수를 받습니다 (선택지배열, [프롬프트])");
            
            if (args[0] is not SeilArray choices)
                throw new SeilRuntimeException("첫 번째 인수는 선택지 배열이어야 합니다");
            
            // 테스트 모드에서는 첫 번째 선택지 반환
            if (IsTestMode())
            {
                return choices.Length > 0 ? choices.Get(0) : "첫번째선택지";
            }
            
            var prompt = args.Length > 1 ? args[1]?.ToString() : "선택하세요";
            
            while (true)
            {
                Console.WriteLine(prompt);
                for (int i = 0; i < choices.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {choices.Get(i)}");
                }
                Console.Write("번호를 입력하세요 (1-" + choices.Length + "): ");
                
                var userInput = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(userInput))
                {
                    Console.WriteLine("올바른 번호를 입력해주세요.");
                    continue;
                }
                
                if (int.TryParse(userInput.Trim(), out var choice) && 
                    choice >= 1 && choice <= choices.Length)
                {
                    return choices.Get(choice - 1);
                }
                
                Console.WriteLine("올바른 번호를 입력해주세요.");
            }
        }));
        
        // 비밀번호 입력 함수 (별표로 마스킹)
        SetVariable("input_password", new Func<object?[], object?>(args =>
        {
            if (args.Length > 1)
                throw new SeilRuntimeException("input_password 함수는 0~1개의 인수를 받습니다 ([프롬프트])");
            
            // 테스트 모드에서는 기본값 반환
            if (IsTestMode())
            {
                return GetTestInput("input_password", "password123");
            }
            
            // 프롬프트가 있으면 출력
            if (args.Length == 1 && args[0] != null)
            {
                Console.Write(args[0].ToString());
            }
            
            var password = new StringBuilder();
            ConsoleKeyInfo key;
            
            do
            {
                key = Console.ReadKey(true);
                
                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            } while (key.Key != ConsoleKey.Enter);
            
            Console.WriteLine();
            return password.ToString();
        }));
        
        // 여러 줄 입력 함수
        SetVariable("input_multiline", new Func<object?[], object?>(args =>
        {
            if (args.Length > 2)
                throw new SeilRuntimeException("input_multiline 함수는 0~2개의 인수를 받습니다 ([프롬프트], [종료키워드])");
            
            // 테스트 모드에서는 기본값 반환
            if (IsTestMode())
            {
                return new SeilArray(["첫번째줄", "두번째줄", "세번째줄"], SeilType.String);
            }
            
            var prompt = args.Length > 0 ? args[0]?.ToString() : "여러 줄을 입력하세요 (빈 줄에서 Enter로 종료):";
            var endKeyword = args.Length > 1 ? args[1]?.ToString() : "";
            
            Console.WriteLine(prompt);
            if (!string.IsNullOrEmpty(endKeyword))
            {
                Console.WriteLine($"'{endKeyword}'를 입력하면 종료됩니다.");
            }
            
            var lines = new List<object?>();
            
            while (true)
            {
                var line = Console.ReadLine();
                
                if (string.IsNullOrEmpty(endKeyword))
                {
                    // 빈 줄로 종료
                    if (string.IsNullOrWhiteSpace(line))
                        break;
                }
                else
                {
                    // 특정 키워드로 종료
                    if (line?.Trim() == endKeyword)
                        break;
                }
                
                lines.Add(line ?? "");
            }
            
            return new SeilArray(lines, SeilType.String);
        }));
        
        // 문자열을 타입에 맞게 변환하는 함수
        SetVariable("parse_int", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("parse_int 함수는 인수를 1개 받습니다 (문자열)");
            
            var str = args[0]?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(str))
                throw new SeilRuntimeException("빈 문자열은 정수로 변환할 수 없습니다");
            
            if (int.TryParse(str.Trim(), out var result))
                return result;
            
            throw new SeilRuntimeException($"'{str}'는 올바른 정자가 아닙니다");
        }));
        
        SetVariable("parse_float", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("parse_float 함수는 인수를 1개 받습니다 (문자열)");
            
            var str = args[0]?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(str))
                throw new SeilRuntimeException("빈 문자열은 실수로 변환할 수 없습니다");
            
            if (float.TryParse(str.Trim(), out var result))
                return result;
            
            throw new SeilRuntimeException($"'{str}'는 올바른 실수가 아닙니다");
        }));
        
        SetVariable("parse_bool", new Func<object?[], object?>(args =>
        {
            if (args.Length != 1)
                throw new SeilRuntimeException("parse_bool 함수는 인수를 1개 받습니다 (문자열)");
            
            var str = args[0]?.ToString()?.Trim().ToLowerInvariant() ?? "";
            if (string.IsNullOrWhiteSpace(str))
                throw new SeilRuntimeException("빈 문자열은 불린으로 변환할 수 없습니다");
            
            return str switch
            {
                "true" or "yes" or "y" or "1" => true,
                "false" or "no" or "n" or "0" => false,
                _ => throw new SeilRuntimeException($"'{str}'는 올바른 불린 값이 아닙니다")
            };
        }));
    }
    
    // 테스트 모드 지원
    private static bool _isTestMode = false;
    private static readonly Dictionary<string, object?> _testInputs = new();
    
    /// <summary>
    /// 테스트 모드 설정
    /// </summary>
    public static void SetTestMode(bool isTestMode, Dictionary<string, object?>? testInputs = null)
    {
        _isTestMode = isTestMode;
        if (testInputs != null)
        {
            _testInputs.Clear();
            foreach (var kvp in testInputs)
            {
                _testInputs[kvp.Key] = kvp.Value;
            }
        }
    }
    
    private static bool IsTestMode() => _isTestMode;
    
    private static object? GetTestInput(string inputType, object? defaultValue)
    {
        if (_testInputs.TryGetValue(inputType, out var value))
        {
            return value;
        }
        return defaultValue;
    }
    
    private object? CallFunction(SeilFunction function, object?[] arguments)
    {
        if (arguments.Length != function.Parameters.Length)
        {
            throw new SeilRuntimeException($"함수 {function.Name}의 매개변수 개수가 맞지 않습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"));
        }
        
        PushScope();
        try
        {
            // 매개변수 바인딩
            for (int i = 0; i < function.Parameters.Length; i++)
            {
                SetVariable(function.Parameters[i].Name, arguments[i]!);
            }
            
            return Visit(function.Body);
        }
        catch (ReturnException returnEx)
        {
            return returnEx.Value;
        }
        finally
        {
            PopScope();
        }
    }
    
    // 산술 연산 처리 메서드들
    private object Add(object? left, object? right)
    {
        return (left, right) switch
        {
            // 숫자 연산
            (int l, int r) => (object)(l + r),
            (float l, float r) => (object)(l + r),
            (int l, float r) => (object)(l + r),
            (float l, int r) => (object)(l + r),
            
            // 문자열 연결
            (string l, string r) => (object)(l + r),
            
            // 문자열과 숫자 자동 변환 (왼쪽이 문자열)
            (string l, int r) => (object)(l + r.ToString()),
            (string l, float r) => (object)(l + r.ToString()),
            (string l, bool r) => (object)(l + r.ToString()),
            (string l, _) => (object)(l + (right?.ToString() ?? "null")),
            
            // 문자열과 숫자 자동 변환 (오른쪽이 문자열)
            (int l, string r) => (object)(l.ToString() + r),
            (float l, string r) => (object)(l.ToString() + r),
            (bool l, string r) => (object)(l.ToString() + r),
            (_, string r) => (object)((left?.ToString() ?? "null") + r),
            
            _ => throw new SeilRuntimeException($"+ 연산자 지원되지 않는 타입: {left?.GetType().Name ?? "null"} + {right?.GetType().Name ?? "null"}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    }
    
    private object Subtract(object? left, object? right)
    {
        return (left, right) switch
        {
            (int l, int r) => (object)(l - r),
            (float l, float r) => (object)(l - r),
            (int l, float r) => (object)(l - r),
            (float l, int r) => (object)(l - r),
            _ => throw new SeilRuntimeException($"- 연산자 지원되지 않는 타입: {left?.GetType()} - {right?.GetType()}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    }
    
    private object Multiply(object? left, object? right)
    {
        return (left, right) switch
        {
            (int l, int r) => (object)(l * r),
            (float l, float r) => (object)(l * r),
            (int l, float r) => (object)(l * r),
            (float l, int r) => (object)(l * r),
            _ => throw new SeilRuntimeException($"* 연산자 지원되지 않는 타입: {left?.GetType()} * {right?.GetType()}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    }
    
    private object Divide(object? left, object? right)
    {
        return (left, right) switch
        {
            (int l, int r) => r != 0 ? (object)(l / r) : throw new SeilRuntimeException("0으로 나눌 수 없습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다")),
            (float l, float r) => Math.Abs(r) > float.Epsilon ? (object)(l / r) : throw new SeilRuntimeException("0으로 나눌 수 없습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다")),
            (int l, float r) => Math.Abs(r) > float.Epsilon ? (object)(l / r) : throw new SeilRuntimeException("0으로 나눌 수 없습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다")),
            (float l, int r) => r != 0 ? (object)(l / r) : throw new SeilRuntimeException("0으로 나눌 수 없습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다")),
            _ => throw new SeilRuntimeException($"/ 연산자 지원되지 않는 타입: {left?.GetType()} / {right?.GetType()}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    }
    
    private object Modulo(object? left, object? right)
    {
        return (left, right) switch
        {
            (int l, int r) => r != 0 ? (object)(l % r) : throw new SeilRuntimeException("0으로 나눌 수 없습니다", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다")),
            _ => throw new SeilRuntimeException($"% 연산자 지원되지 않는 타입: {left?.GetType()} % {right?.GetType()}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    }
    
    private object Negate(object? operand)
    {
        return operand switch
        {
            int i => (object)(-i),
            float f => (object)(-f),
            _ => throw new SeilRuntimeException($"- 연산자 지원되지 않는 타입: {operand?.GetType()}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    }
    
    private int Compare(object? left, object? right) =>
        (left, right) switch
        {
            (int l, int r) => l.CompareTo(r),
            (float l, float r) => l.CompareTo(r),
            (int l, float r) => l.CompareTo(r),
            (float l, int r) => l.CompareTo(r),
            (string l, string r) => string.Compare(l, r, StringComparison.Ordinal),
            _ => throw new SeilRuntimeException($"비교 할 수없는 타입: {left?.GetType()} <-> {right?.GetType()}", _currentNode ?? throw new InvalidOperationException("현재 노드가 없습니다"))
        };
    
    private bool IsTruthy(object? value) =>
        value switch
        {
            null => false,
            bool b => b,
            int i => i != 0,
            float f => Math.Abs(f) > float.Epsilon,
            string s => !string.IsNullOrEmpty(s),
            _ => true
        };
}

/// <summary>
/// Seil 함수 표현
/// </summary>
public record SeilFunction(string Name, Parameter[] Parameters, BlockNode Body);

/// <summary>
/// Seil 구조체 인스턴스
/// </summary>
public sealed class SeilStructInstance
{
    public string TypeName { get; }
    private readonly Dictionary<string, object?> _fields = new();
    
    public SeilStructInstance(string typeName, StructField[] fields)
    {
        TypeName = typeName;
        
        // 필드 초기화
        foreach (var field in fields)
        {
            _fields[field.Name] = GetDefaultValue(field.Type);
        }
    }
    
    public void SetField(string name, object? value)
    {
        _fields[name] = value;
    }
    
    public object? GetField(string name)
    {
        return _fields.TryGetValue(name, out var value) ? value : null;
    }
    
    private static object? GetDefaultValue(SeilType type) => type switch
    {
        SeilType.Int => 0,
        SeilType.Float => 0.0f,
        SeilType.String => "",
        SeilType.Bool => false,
        _ => null
    };
    
    public override string ToString()
    {
        var fields = string.Join(", ", _fields.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
        return $"{TypeName} {{ {fields} }}";
    }
}

/// <summary>
/// 런타임 예외
/// </summary>
public class SeilRuntimeException : Exception
{
    public int Line { get; }
    public int Column { get; }
    
    public SeilRuntimeException(string message) : base(message)
    {
        Line = 0;
        Column = 0;
    }
    
    public SeilRuntimeException(string message, int line, int column) : base(message)
    {
        Line = line;
        Column = column;
    }
    
    public SeilRuntimeException(string message, AstNode node) : base(message)
    {
        Line = node.Line;
        Column = node.Column;
    }
    
    public SeilRuntimeException(string message, (int Line, int Column) position) : base(message)
    {
        Line = position.Line;
        Column = position.Column;
    }
}

/// <summary>
/// Return 문 처리를 위한
/// </summary>
internal class ReturnException : Exception
{
    public object? Value { get; }
    
    public ReturnException(object? value)
    {
        Value = value;
    }
}

/// <summary>
/// Seil 배열 클래스 - Native AOT 호환
/// </summary>
public sealed class SeilArray
{
    private readonly List<object?> _elements;
    public SeilType ElementType { get; }
    public int Length => _elements.Count;
    
    public SeilArray(IEnumerable<object?> elements, SeilType elementType)
    {
        _elements = new List<object?>(elements);
        ElementType = elementType;
    }
    
    public SeilArray(SeilType elementType) : this([], elementType)
    {
    }
    
    public object? Get(int index)
    {
        if (index < 0 || index >= _elements.Count)
        {
            throw new SeilRuntimeException($"배열 인덱스 범위 초과: {index} (길이: {_elements.Count})");
        }
        return _elements[index];
    }
    
    public void Set(int index, object? value)
    {
        if (index < 0 || index >= _elements.Count)
        {
            throw new SeilRuntimeException($"배열 인덱스 범위 초과: {index} (길이: {_elements.Count})");
        }
        _elements[index] = value;
    }
    
    public void Add(object? value)
    {
        _elements.Add(value);
    }
    
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _elements.Count)
        {
            throw new SeilRuntimeException($"배열 인덱스 범위 초과: {index} (길이: {_elements.Count})");
        }
        _elements.RemoveAt(index);
    }
    
    public SeilArray Slice(int start, int end)
    {
        start = Math.Max(0, start);
        end = Math.Min(_elements.Count, end);
        
        if (start > end)
        {
            throw new SeilRuntimeException($"잘못된 슬라이스 범위: [{start}:{end}]");
        }
        
        var slicedElements = _elements.GetRange(start, end - start);
        return new SeilArray(slicedElements, ElementType);
    }
    
    public override string ToString()
    {
        var elements = string.Join(", ", _elements.Select(e => e?.ToString() ?? "null"));
        return $"[{elements}]";
    }
}

/// <summary>
/// Seil 사전 클래스 - Native AOT 호환
/// </summary>
public sealed class SeilDictionary
{
    private readonly Dictionary<object, object?> _dict = new(new ObjectEqualityComparer());
    public SeilType KeyType { get; }
    public SeilType ValueType { get; }
    public int Count => _dict.Count;
    
    public SeilDictionary(SeilType keyType, SeilType valueType)
    {
        KeyType = keyType;
        ValueType = valueType;
    }
    
    public object? Get(object key)
    {
        if (_dict.TryGetValue(key, out var value))
        {
            return value;
        }
        throw new SeilRuntimeException($"키를 찾을 수 없습니다: {key}");
    }
    
    public void Set(object key, object? value)
    {
        _dict[key] = value;
    }
    
    public bool Contains(object key)
    {
        return _dict.ContainsKey(key);
    }
    
    public void Remove(object key)
    {
        if (!_dict.Remove(key))
        {
            throw new SeilRuntimeException($"키를 찾을 수 없습니다: {key}");
        }
    }
    
    public SeilArray GetKeys()
    {
        return new SeilArray(_dict.Keys, KeyType);
    }
    
    public SeilArray GetValues()
    {
        return new SeilArray(_dict.Values, ValueType);
    }
    
    public override string ToString()
    {
        var pairs = string.Join(", ", _dict.Select(kvp => $"{kvp.Key}: {kvp.Value ?? "null"}"));
        return $"{{{pairs}}}";
    }
}

/// <summary>
/// Native AOT 호환 객체 비교자
/// </summary>
public sealed class ObjectEqualityComparer : IEqualityComparer<object>
{
    public new bool Equals(object? x, object? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;
        
        // 타입이 다르면 false
        if (x.GetType() != y.GetType()) return false;
        
        return x switch
        {
            int intX when y is int intY => intX == intY,
            float floatX when y is float floatY => Math.Abs(floatX - floatY) < float.Epsilon,
            string strX when y is string strY => strX == strY,
            bool boolX when y is bool boolY => boolX == boolY,
            _ => x.Equals(y)
        };
    }
    
    public int GetHashCode(object obj)
    {
        return obj?.GetHashCode() ?? 0;
    }
}