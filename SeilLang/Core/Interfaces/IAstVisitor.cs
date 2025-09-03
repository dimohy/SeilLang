namespace SeilLang.Core.Interfaces;

/// <summary>
/// AST 방문자 패턴 인터페이스
/// </summary>
public interface IAstVisitor<out T>
{
    T Visit(Ast.AstNode node);
    T VisitLiteral(Ast.LiteralNode node);
    T VisitVariable(Ast.VariableNode node);
    T VisitBinaryOperation(Ast.BinaryOperationNode node);
    T VisitUnaryOperation(Ast.UnaryOperationNode node);
    T VisitFunctionCall(Ast.FunctionCallNode node);
    T VisitMemberAccess(Ast.MemberAccessNode node);
    T VisitMethodCall(Ast.MethodCallNode node);
    T VisitFunctionDeclaration(Ast.FunctionDeclarationNode node);
    T VisitIfStatement(Ast.IfStatementNode node);
    T VisitForLoop(Ast.ForLoopNode node);
    T VisitForInLoop(Ast.ForInLoopNode node); // 새로운 for-in 루프 방문자
    T VisitWhileLoop(Ast.WhileLoopNode node);
    T VisitMatchExpression(Ast.MatchExpressionNode node);
    T VisitRangePattern(Ast.RangePatternNode node);
    T VisitBlock(Ast.BlockNode node);
    T VisitReturn(Ast.ReturnNode node);
    T VisitVariableDeclaration(Ast.VariableDeclarationNode node);
    T VisitAssignment(Ast.AssignmentNode node);
    T VisitConditionalExpression(Ast.ConditionalExpressionNode node);
    
    // 배열 및 사전 방문자 메서드
    T VisitArrayLiteral(Ast.ArrayLiteralNode node);
    T VisitDictionaryLiteral(Ast.DictionaryLiteralNode node);
    T VisitIndexAccess(Ast.IndexAccessNode node);
    T VisitIndexAssignment(Ast.IndexAssignmentNode node);
    T VisitSlice(Ast.SliceNode node);
    
    // 보간 문자열 방문자 메서드
    T VisitInterpolatedString(Ast.InterpolatedStringNode node);
    
    // Trait 시스템 방문자 메서드
    T VisitTraitDeclaration(Ast.TraitDeclarationNode node);
    T VisitTraitImplementation(Ast.TraitImplementationNode node);
    T VisitStructDeclaration(Ast.StructDeclarationNode node);
    T VisitSelfType(Ast.SelfTypeNode node);
    T VisitTraitMethodCall(Ast.TraitMethodCallNode node);
}