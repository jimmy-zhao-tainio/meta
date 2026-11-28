#nullable enable
using System;
using System.Collections.Generic;

namespace MetaWeave;

public sealed partial class BinaryQueryExpression
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class BinaryQueryExpressionFirstQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public BinaryQueryExpression BinaryQueryExpression { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class BinaryQueryExpressionSecondQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public BinaryQueryExpression BinaryQueryExpression { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class BooleanBinaryExpression
{
    public string Id { get; set; } = null!;
    public string? BinaryExpressionType { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanBinaryExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanBinaryExpression BooleanBinaryExpression { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanBinaryExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanBinaryExpression BooleanBinaryExpression { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanComparisonExpression
{
    public string Id { get; set; } = null!;
    public string? ComparisonType { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanComparisonExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanComparisonExpression BooleanComparisonExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanComparisonExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanComparisonExpression BooleanComparisonExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class BooleanIsNullExpression
{
    public string Id { get; set; } = null!;
    public string? IsNot { get; set; }
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanIsNullExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanIsNullExpression BooleanIsNullExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class BooleanNotExpression
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanNotExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public BooleanNotExpression BooleanNotExpression { get; set; } = null!;
}

public sealed partial class BooleanParenthesisExpression
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class BooleanParenthesisExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public BooleanParenthesisExpression BooleanParenthesisExpression { get; set; } = null!;
}

public sealed partial class CaseExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class CaseExpressionElseExpressionLink
{
    public string Id { get; set; } = null!;
    public CaseExpression CaseExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class CoalesceExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class CoalesceExpressionExpressionsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public CoalesceExpression CoalesceExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ColumnReferenceExpression
{
    public string Id { get; set; } = null!;
    public string? ColumnType { get; set; }
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ColumnReferenceExpressionMultiPartIdentifierLink
{
    public string Id { get; set; } = null!;
    public ColumnReferenceExpression ColumnReferenceExpression { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
}

public sealed partial class CommonTableExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class CommonTableExpressionExpressionNameLink
{
    public string Id { get; set; } = null!;
    public CommonTableExpression CommonTableExpression { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class CommonTableExpressionQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public CommonTableExpression CommonTableExpression { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class DataTypeReference
{
    public string Id { get; set; } = null!;
}

public sealed partial class DataTypeReferenceNameLink
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class Direction
{
    public string Id { get; set; } = null!;
    public string TargetModelName { get; set; } = null!;
    public Weave Weave { get; set; } = null!;
}

public sealed partial class DirectionRelation
{
    public string Id { get; set; } = null!;
    public Direction Direction { get; set; } = null!;
    public SelectStatement SelectStatement { get; set; } = null!;
}

public sealed partial class DirectionRequirement
{
    public string Id { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string Message { get; set; } = null!;
    public Direction Direction { get; set; } = null!;
    public SelectStatement SelectStatement { get; set; } = null!;
}

public sealed partial class DirectionSourceWorkspace
{
    public string Id { get; set; } = null!;
    public string ModelName { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Direction Direction { get; set; } = null!;
}

public sealed partial class DirectionStringParameter
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public Direction Direction { get; set; } = null!;
}

public sealed partial class ExistsPredicate
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class ExistsPredicateSubqueryLink
{
    public string Id { get; set; } = null!;
    public ExistsPredicate ExistsPredicate { get; set; } = null!;
    public ScalarSubquery ScalarSubquery { get; set; } = null!;
}

public sealed partial class ExpressionGroupingSpecification
{
    public string Id { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class ExpressionGroupingSpecificationExpressionLink
{
    public string Id { get; set; } = null!;
    public ExpressionGroupingSpecification ExpressionGroupingSpecification { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ExpressionWithSortOrder
{
    public string Id { get; set; } = null!;
    public string? SortOrder { get; set; }
}

public sealed partial class ExpressionWithSortOrderExpressionLink
{
    public string Id { get; set; } = null!;
    public ExpressionWithSortOrder ExpressionWithSortOrder { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class FromClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class FromClauseTableReferencesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public FromClause FromClause { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class FunctionCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class FunctionCallFunctionNameLink
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class FunctionCallOverClauseLink
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public OverClause OverClause { get; set; } = null!;
}

public sealed partial class FunctionCallParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public FunctionCall FunctionCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class FunctionCallWithinGroupOrderByClauseLink
{
    public string Id { get; set; } = null!;
    public FunctionCall FunctionCall { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
}

public sealed partial class GlobalFunctionTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class GlobalFunctionTableReferenceNameLink
{
    public string Id { get; set; } = null!;
    public GlobalFunctionTableReference GlobalFunctionTableReference { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
}

public sealed partial class GlobalFunctionTableReferenceParametersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public GlobalFunctionTableReference GlobalFunctionTableReference { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class GroupByClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class GroupByClauseGroupingSpecificationsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public GroupByClause GroupByClause { get; set; } = null!;
    public GroupingSpecification GroupingSpecification { get; set; } = null!;
}

public sealed partial class GroupingSpecification
{
    public string Id { get; set; } = null!;
}

public sealed partial class Identifier
{
    public string Id { get; set; } = null!;
    public string? QuoteType { get; set; }
    public string? Value { get; set; }
}

public sealed partial class IdentifierOrValueExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class IdentifierOrValueExpressionIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public IdentifierOrValueExpression IdentifierOrValueExpression { get; set; } = null!;
}

public sealed partial class IIfCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class IIfCallElseExpressionLink
{
    public string Id { get; set; } = null!;
    public IIfCall IIfCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class IIfCallPredicateLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public IIfCall IIfCall { get; set; } = null!;
}

public sealed partial class IIfCallThenExpressionLink
{
    public string Id { get; set; } = null!;
    public IIfCall IIfCall { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class InlineDerivedTable
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class InlineDerivedTableRowValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public InlineDerivedTable InlineDerivedTable { get; set; } = null!;
    public RowValue RowValue { get; set; } = null!;
}

public sealed partial class InPredicate
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class InPredicateExpressionLink
{
    public string Id { get; set; } = null!;
    public InPredicate InPredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class InPredicateValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public InPredicate InPredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class IntegerLiteral
{
    public string Id { get; set; } = null!;
    public Literal Literal { get; set; } = null!;
}

public sealed partial class JoinTableReference
{
    public string Id { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class JoinTableReferenceFirstTableReferenceLink
{
    public string Id { get; set; } = null!;
    public JoinTableReference JoinTableReference { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class JoinTableReferenceSecondTableReferenceLink
{
    public string Id { get; set; } = null!;
    public JoinTableReference JoinTableReference { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class LikePredicate
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
}

public sealed partial class LikePredicateFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public LikePredicate LikePredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class LikePredicateSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public LikePredicate LikePredicate { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class Literal
{
    public string Id { get; set; } = null!;
    public string? Value { get; set; }
    public ValueExpression ValueExpression { get; set; } = null!;
}

public sealed partial class MultiPartIdentifier
{
    public string Id { get; set; } = null!;
}

public sealed partial class MultiPartIdentifierIdentifiersItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
}

public sealed partial class NamedTableReference
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class NamedTableReferenceSchemaObjectLink
{
    public string Id { get; set; } = null!;
    public NamedTableReference NamedTableReference { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class NullIfExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class NullIfExpressionFirstExpressionLink
{
    public string Id { get; set; } = null!;
    public NullIfExpression NullIfExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class NullIfExpressionSecondExpressionLink
{
    public string Id { get; set; } = null!;
    public NullIfExpression NullIfExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class NullLiteral
{
    public string Id { get; set; } = null!;
    public Literal Literal { get; set; } = null!;
}

public sealed partial class OrderByClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class OrderByClauseOrderByElementsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public ExpressionWithSortOrder ExpressionWithSortOrder { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
}

public sealed partial class OverClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class OverClauseOrderByClauseLink
{
    public string Id { get; set; } = null!;
    public OrderByClause OrderByClause { get; set; } = null!;
    public OverClause OverClause { get; set; } = null!;
}

public sealed partial class OverClausePartitionsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public OverClause OverClause { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ParameterizedDataTypeReference
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
}

public sealed partial class ParameterReferenceExpression
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public ValueExpression ValueExpression { get; set; } = null!;
}

public sealed partial class ParenthesisExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ParenthesisExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public ParenthesisExpression ParenthesisExpression { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class PrimaryExpression
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class QualifiedJoin
{
    public string Id { get; set; } = null!;
    public string? QualifiedJoinType { get; set; }
    public JoinTableReference JoinTableReference { get; set; } = null!;
}

public sealed partial class QualifiedJoinSearchConditionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public QualifiedJoin QualifiedJoin { get; set; } = null!;
}

public sealed partial class QueryDerivedTable
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class QueryDerivedTableQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryDerivedTable QueryDerivedTable { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QueryExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class QueryParenthesisExpression
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QueryParenthesisExpressionQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
    public QueryParenthesisExpression QueryParenthesisExpression { get; set; } = null!;
}

public sealed partial class QuerySpecification
{
    public string Id { get; set; } = null!;
    public string? UniqueRowFilter { get; set; }
    public QueryExpression QueryExpression { get; set; } = null!;
}

public sealed partial class QuerySpecificationFromClauseLink
{
    public string Id { get; set; } = null!;
    public FromClause FromClause { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
}

public sealed partial class QuerySpecificationGroupByClauseLink
{
    public string Id { get; set; } = null!;
    public GroupByClause GroupByClause { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
}

public sealed partial class QuerySpecificationSelectElementsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public QuerySpecification QuerySpecification { get; set; } = null!;
    public SelectElement SelectElement { get; set; } = null!;
}

public sealed partial class QuerySpecificationWhereClauseLink
{
    public string Id { get; set; } = null!;
    public QuerySpecification QuerySpecification { get; set; } = null!;
    public WhereClause WhereClause { get; set; } = null!;
}

public sealed partial class RowValue
{
    public string Id { get; set; } = null!;
}

public sealed partial class RowValueColumnValuesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public RowValue RowValue { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
}

public sealed partial class ScalarExpression
{
    public string Id { get; set; } = null!;
}

public sealed partial class ScalarSubquery
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class ScalarSubqueryQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
    public ScalarSubquery ScalarSubquery { get; set; } = null!;
}

public sealed partial class SchemaObjectName
{
    public string Id { get; set; } = null!;
    public MultiPartIdentifier MultiPartIdentifier { get; set; } = null!;
}

public sealed partial class SchemaObjectNameBaseIdentifierLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public SchemaObjectName SchemaObjectName { get; set; } = null!;
}

public sealed partial class SearchedCaseExpression
{
    public string Id { get; set; } = null!;
    public CaseExpression CaseExpression { get; set; } = null!;
}

public sealed partial class SearchedCaseExpressionWhenClausesItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public SearchedCaseExpression SearchedCaseExpression { get; set; } = null!;
    public SearchedWhenClause SearchedWhenClause { get; set; } = null!;
}

public sealed partial class SearchedWhenClause
{
    public string Id { get; set; } = null!;
    public WhenClause WhenClause { get; set; } = null!;
}

public sealed partial class SearchedWhenClauseWhenExpressionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public SearchedWhenClause SearchedWhenClause { get; set; } = null!;
}

public sealed partial class SelectElement
{
    public string Id { get; set; } = null!;
}

public sealed partial class SelectScalarExpression
{
    public string Id { get; set; } = null!;
    public SelectElement SelectElement { get; set; } = null!;
}

public sealed partial class SelectScalarExpressionColumnNameLink
{
    public string Id { get; set; } = null!;
    public IdentifierOrValueExpression IdentifierOrValueExpression { get; set; } = null!;
    public SelectScalarExpression SelectScalarExpression { get; set; } = null!;
}

public sealed partial class SelectScalarExpressionExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public SelectScalarExpression SelectScalarExpression { get; set; } = null!;
}

public sealed partial class SelectStatement
{
    public string Id { get; set; } = null!;
    public StatementWithCtes StatementWithCtes { get; set; } = null!;
}

public sealed partial class SelectStatementQueryExpressionLink
{
    public string Id { get; set; } = null!;
    public QueryExpression QueryExpression { get; set; } = null!;
    public SelectStatement SelectStatement { get; set; } = null!;
}

public sealed partial class SqlDataTypeReference
{
    public string Id { get; set; } = null!;
    public string? SqlDataTypeOption { get; set; }
    public ParameterizedDataTypeReference ParameterizedDataTypeReference { get; set; } = null!;
}

public sealed partial class StatementWithCtes
{
    public string Id { get; set; } = null!;
    public TSqlStatement TSqlStatement { get; set; } = null!;
}

public sealed partial class StatementWithCtesWithCtesLink
{
    public string Id { get; set; } = null!;
    public StatementWithCtes StatementWithCtes { get; set; } = null!;
    public WithCtes WithCtes { get; set; } = null!;
}

public sealed partial class StringLiteral
{
    public string Id { get; set; } = null!;
    public Literal Literal { get; set; } = null!;
}

public sealed partial class TableReference
{
    public string Id { get; set; } = null!;
}

public sealed partial class TableReferenceWithAlias
{
    public string Id { get; set; } = null!;
    public TableReference TableReference { get; set; } = null!;
}

public sealed partial class TableReferenceWithAliasAliasLink
{
    public string Id { get; set; } = null!;
    public Identifier Identifier { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class TableReferenceWithAliasAndColumns
{
    public string Id { get; set; } = null!;
    public TableReferenceWithAlias TableReferenceWithAlias { get; set; } = null!;
}

public sealed partial class TableReferenceWithAliasAndColumnsColumnsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public Identifier Identifier { get; set; } = null!;
    public TableReferenceWithAliasAndColumns TableReferenceWithAliasAndColumns { get; set; } = null!;
}

public sealed partial class Transformation
{
    public string Id { get; set; } = null!;
    public string TargetEntityName { get; set; } = null!;
    public Direction Direction { get; set; } = null!;
    public SelectStatement SelectStatement { get; set; } = null!;
}

public sealed partial class TryConvertCall
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class TryConvertCallDataTypeLink
{
    public string Id { get; set; } = null!;
    public DataTypeReference DataTypeReference { get; set; } = null!;
    public TryConvertCall TryConvertCall { get; set; } = null!;
}

public sealed partial class TryConvertCallParameterLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public TryConvertCall TryConvertCall { get; set; } = null!;
}

public sealed partial class TSqlStatement
{
    public string Id { get; set; } = null!;
}

public sealed partial class UnqualifiedJoin
{
    public string Id { get; set; } = null!;
    public string? UnqualifiedJoinType { get; set; }
    public JoinTableReference JoinTableReference { get; set; } = null!;
}

public sealed partial class ValueExpression
{
    public string Id { get; set; } = null!;
    public PrimaryExpression PrimaryExpression { get; set; } = null!;
}

public sealed partial class Weave
{
    public string Id { get; set; } = null!;
}

public sealed partial class WhenClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class WhenClauseThenExpressionLink
{
    public string Id { get; set; } = null!;
    public ScalarExpression ScalarExpression { get; set; } = null!;
    public WhenClause WhenClause { get; set; } = null!;
}

public sealed partial class WhereClause
{
    public string Id { get; set; } = null!;
}

public sealed partial class WhereClauseSearchConditionLink
{
    public string Id { get; set; } = null!;
    public BooleanExpression BooleanExpression { get; set; } = null!;
    public WhereClause WhereClause { get; set; } = null!;
}

public sealed partial class WithCtes
{
    public string Id { get; set; } = null!;
}

public sealed partial class WithCtesCommonTableExpressionsItem
{
    public string Id { get; set; } = null!;
    public string? Ordinal { get; set; }
    public CommonTableExpression CommonTableExpression { get; set; } = null!;
    public WithCtes WithCtes { get; set; } = null!;
}

public sealed partial class MetaWeaveModel
{
    public static MetaWeaveModel CreateEmpty() => new();

    public List<BinaryQueryExpression> BinaryQueryExpressionList { get; set; } = new();
    public RecordCollection<BinaryQueryExpression> BinaryQueryExpressions => new(this, static model => model.BinaryQueryExpressionList, static record => record.Id);

    public List<BinaryQueryExpressionFirstQueryExpressionLink> BinaryQueryExpressionFirstQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<BinaryQueryExpressionFirstQueryExpressionLink> BinaryQueryExpressionFirstQueryExpressionLinks => new(this, static model => model.BinaryQueryExpressionFirstQueryExpressionLinkList, static record => record.Id);

    public List<BinaryQueryExpressionSecondQueryExpressionLink> BinaryQueryExpressionSecondQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<BinaryQueryExpressionSecondQueryExpressionLink> BinaryQueryExpressionSecondQueryExpressionLinks => new(this, static model => model.BinaryQueryExpressionSecondQueryExpressionLinkList, static record => record.Id);

    public List<BooleanBinaryExpression> BooleanBinaryExpressionList { get; set; } = new();
    public RecordCollection<BooleanBinaryExpression> BooleanBinaryExpressions => new(this, static model => model.BooleanBinaryExpressionList, static record => record.Id);

    public List<BooleanBinaryExpressionFirstExpressionLink> BooleanBinaryExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanBinaryExpressionFirstExpressionLink> BooleanBinaryExpressionFirstExpressionLinks => new(this, static model => model.BooleanBinaryExpressionFirstExpressionLinkList, static record => record.Id);

    public List<BooleanBinaryExpressionSecondExpressionLink> BooleanBinaryExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanBinaryExpressionSecondExpressionLink> BooleanBinaryExpressionSecondExpressionLinks => new(this, static model => model.BooleanBinaryExpressionSecondExpressionLinkList, static record => record.Id);

    public List<BooleanComparisonExpression> BooleanComparisonExpressionList { get; set; } = new();
    public RecordCollection<BooleanComparisonExpression> BooleanComparisonExpressions => new(this, static model => model.BooleanComparisonExpressionList, static record => record.Id);

    public List<BooleanComparisonExpressionFirstExpressionLink> BooleanComparisonExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanComparisonExpressionFirstExpressionLink> BooleanComparisonExpressionFirstExpressionLinks => new(this, static model => model.BooleanComparisonExpressionFirstExpressionLinkList, static record => record.Id);

    public List<BooleanComparisonExpressionSecondExpressionLink> BooleanComparisonExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanComparisonExpressionSecondExpressionLink> BooleanComparisonExpressionSecondExpressionLinks => new(this, static model => model.BooleanComparisonExpressionSecondExpressionLinkList, static record => record.Id);

    public List<BooleanExpression> BooleanExpressionList { get; set; } = new();
    public RecordCollection<BooleanExpression> BooleanExpressions => new(this, static model => model.BooleanExpressionList, static record => record.Id);

    public List<BooleanIsNullExpression> BooleanIsNullExpressionList { get; set; } = new();
    public RecordCollection<BooleanIsNullExpression> BooleanIsNullExpressions => new(this, static model => model.BooleanIsNullExpressionList, static record => record.Id);

    public List<BooleanIsNullExpressionExpressionLink> BooleanIsNullExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanIsNullExpressionExpressionLink> BooleanIsNullExpressionExpressionLinks => new(this, static model => model.BooleanIsNullExpressionExpressionLinkList, static record => record.Id);

    public List<BooleanNotExpression> BooleanNotExpressionList { get; set; } = new();
    public RecordCollection<BooleanNotExpression> BooleanNotExpressions => new(this, static model => model.BooleanNotExpressionList, static record => record.Id);

    public List<BooleanNotExpressionExpressionLink> BooleanNotExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanNotExpressionExpressionLink> BooleanNotExpressionExpressionLinks => new(this, static model => model.BooleanNotExpressionExpressionLinkList, static record => record.Id);

    public List<BooleanParenthesisExpression> BooleanParenthesisExpressionList { get; set; } = new();
    public RecordCollection<BooleanParenthesisExpression> BooleanParenthesisExpressions => new(this, static model => model.BooleanParenthesisExpressionList, static record => record.Id);

    public List<BooleanParenthesisExpressionExpressionLink> BooleanParenthesisExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<BooleanParenthesisExpressionExpressionLink> BooleanParenthesisExpressionExpressionLinks => new(this, static model => model.BooleanParenthesisExpressionExpressionLinkList, static record => record.Id);

    public List<CaseExpression> CaseExpressionList { get; set; } = new();
    public RecordCollection<CaseExpression> CaseExpressions => new(this, static model => model.CaseExpressionList, static record => record.Id);

    public List<CaseExpressionElseExpressionLink> CaseExpressionElseExpressionLinkList { get; set; } = new();
    public RecordCollection<CaseExpressionElseExpressionLink> CaseExpressionElseExpressionLinks => new(this, static model => model.CaseExpressionElseExpressionLinkList, static record => record.Id);

    public List<CoalesceExpression> CoalesceExpressionList { get; set; } = new();
    public RecordCollection<CoalesceExpression> CoalesceExpressions => new(this, static model => model.CoalesceExpressionList, static record => record.Id);

    public List<CoalesceExpressionExpressionsItem> CoalesceExpressionExpressionsItemList { get; set; } = new();
    public RecordCollection<CoalesceExpressionExpressionsItem> CoalesceExpressionExpressionsItems => new(this, static model => model.CoalesceExpressionExpressionsItemList, static record => record.Id);

    public List<ColumnReferenceExpression> ColumnReferenceExpressionList { get; set; } = new();
    public RecordCollection<ColumnReferenceExpression> ColumnReferenceExpressions => new(this, static model => model.ColumnReferenceExpressionList, static record => record.Id);

    public List<ColumnReferenceExpressionMultiPartIdentifierLink> ColumnReferenceExpressionMultiPartIdentifierLinkList { get; set; } = new();
    public RecordCollection<ColumnReferenceExpressionMultiPartIdentifierLink> ColumnReferenceExpressionMultiPartIdentifierLinks => new(this, static model => model.ColumnReferenceExpressionMultiPartIdentifierLinkList, static record => record.Id);

    public List<CommonTableExpression> CommonTableExpressionList { get; set; } = new();
    public RecordCollection<CommonTableExpression> CommonTableExpressions => new(this, static model => model.CommonTableExpressionList, static record => record.Id);

    public List<CommonTableExpressionExpressionNameLink> CommonTableExpressionExpressionNameLinkList { get; set; } = new();
    public RecordCollection<CommonTableExpressionExpressionNameLink> CommonTableExpressionExpressionNameLinks => new(this, static model => model.CommonTableExpressionExpressionNameLinkList, static record => record.Id);

    public List<CommonTableExpressionQueryExpressionLink> CommonTableExpressionQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<CommonTableExpressionQueryExpressionLink> CommonTableExpressionQueryExpressionLinks => new(this, static model => model.CommonTableExpressionQueryExpressionLinkList, static record => record.Id);

    public List<DataTypeReference> DataTypeReferenceList { get; set; } = new();
    public RecordCollection<DataTypeReference> DataTypeReferences => new(this, static model => model.DataTypeReferenceList, static record => record.Id);

    public List<DataTypeReferenceNameLink> DataTypeReferenceNameLinkList { get; set; } = new();
    public RecordCollection<DataTypeReferenceNameLink> DataTypeReferenceNameLinks => new(this, static model => model.DataTypeReferenceNameLinkList, static record => record.Id);

    public List<Direction> DirectionList { get; set; } = new();
    public RecordCollection<Direction> Directions => new(this, static model => model.DirectionList, static record => record.Id);

    public List<DirectionRelation> DirectionRelationList { get; set; } = new();
    public RecordCollection<DirectionRelation> DirectionRelations => new(this, static model => model.DirectionRelationList, static record => record.Id);

    public List<DirectionRequirement> DirectionRequirementList { get; set; } = new();
    public RecordCollection<DirectionRequirement> DirectionRequirements => new(this, static model => model.DirectionRequirementList, static record => record.Id);

    public List<DirectionSourceWorkspace> DirectionSourceWorkspaceList { get; set; } = new();
    public RecordCollection<DirectionSourceWorkspace> DirectionSourceWorkspaces => new(this, static model => model.DirectionSourceWorkspaceList, static record => record.Id);

    public List<DirectionStringParameter> DirectionStringParameterList { get; set; } = new();
    public RecordCollection<DirectionStringParameter> DirectionStringParameters => new(this, static model => model.DirectionStringParameterList, static record => record.Id);

    public List<ExistsPredicate> ExistsPredicateList { get; set; } = new();
    public RecordCollection<ExistsPredicate> ExistsPredicates => new(this, static model => model.ExistsPredicateList, static record => record.Id);

    public List<ExistsPredicateSubqueryLink> ExistsPredicateSubqueryLinkList { get; set; } = new();
    public RecordCollection<ExistsPredicateSubqueryLink> ExistsPredicateSubqueryLinks => new(this, static model => model.ExistsPredicateSubqueryLinkList, static record => record.Id);

    public List<ExpressionGroupingSpecification> ExpressionGroupingSpecificationList { get; set; } = new();
    public RecordCollection<ExpressionGroupingSpecification> ExpressionGroupingSpecifications => new(this, static model => model.ExpressionGroupingSpecificationList, static record => record.Id);

    public List<ExpressionGroupingSpecificationExpressionLink> ExpressionGroupingSpecificationExpressionLinkList { get; set; } = new();
    public RecordCollection<ExpressionGroupingSpecificationExpressionLink> ExpressionGroupingSpecificationExpressionLinks => new(this, static model => model.ExpressionGroupingSpecificationExpressionLinkList, static record => record.Id);

    public List<ExpressionWithSortOrder> ExpressionWithSortOrderList { get; set; } = new();
    public RecordCollection<ExpressionWithSortOrder> ExpressionWithSortOrders => new(this, static model => model.ExpressionWithSortOrderList, static record => record.Id);

    public List<ExpressionWithSortOrderExpressionLink> ExpressionWithSortOrderExpressionLinkList { get; set; } = new();
    public RecordCollection<ExpressionWithSortOrderExpressionLink> ExpressionWithSortOrderExpressionLinks => new(this, static model => model.ExpressionWithSortOrderExpressionLinkList, static record => record.Id);

    public List<FromClause> FromClauseList { get; set; } = new();
    public RecordCollection<FromClause> FromClauses => new(this, static model => model.FromClauseList, static record => record.Id);

    public List<FromClauseTableReferencesItem> FromClauseTableReferencesItemList { get; set; } = new();
    public RecordCollection<FromClauseTableReferencesItem> FromClauseTableReferencesItems => new(this, static model => model.FromClauseTableReferencesItemList, static record => record.Id);

    public List<FunctionCall> FunctionCallList { get; set; } = new();
    public RecordCollection<FunctionCall> FunctionCalls => new(this, static model => model.FunctionCallList, static record => record.Id);

    public List<FunctionCallFunctionNameLink> FunctionCallFunctionNameLinkList { get; set; } = new();
    public RecordCollection<FunctionCallFunctionNameLink> FunctionCallFunctionNameLinks => new(this, static model => model.FunctionCallFunctionNameLinkList, static record => record.Id);

    public List<FunctionCallOverClauseLink> FunctionCallOverClauseLinkList { get; set; } = new();
    public RecordCollection<FunctionCallOverClauseLink> FunctionCallOverClauseLinks => new(this, static model => model.FunctionCallOverClauseLinkList, static record => record.Id);

    public List<FunctionCallParametersItem> FunctionCallParametersItemList { get; set; } = new();
    public RecordCollection<FunctionCallParametersItem> FunctionCallParametersItems => new(this, static model => model.FunctionCallParametersItemList, static record => record.Id);

    public List<FunctionCallWithinGroupOrderByClauseLink> FunctionCallWithinGroupOrderByClauseLinkList { get; set; } = new();
    public RecordCollection<FunctionCallWithinGroupOrderByClauseLink> FunctionCallWithinGroupOrderByClauseLinks => new(this, static model => model.FunctionCallWithinGroupOrderByClauseLinkList, static record => record.Id);

    public List<GlobalFunctionTableReference> GlobalFunctionTableReferenceList { get; set; } = new();
    public RecordCollection<GlobalFunctionTableReference> GlobalFunctionTableReferences => new(this, static model => model.GlobalFunctionTableReferenceList, static record => record.Id);

    public List<GlobalFunctionTableReferenceNameLink> GlobalFunctionTableReferenceNameLinkList { get; set; } = new();
    public RecordCollection<GlobalFunctionTableReferenceNameLink> GlobalFunctionTableReferenceNameLinks => new(this, static model => model.GlobalFunctionTableReferenceNameLinkList, static record => record.Id);

    public List<GlobalFunctionTableReferenceParametersItem> GlobalFunctionTableReferenceParametersItemList { get; set; } = new();
    public RecordCollection<GlobalFunctionTableReferenceParametersItem> GlobalFunctionTableReferenceParametersItems => new(this, static model => model.GlobalFunctionTableReferenceParametersItemList, static record => record.Id);

    public List<GroupByClause> GroupByClauseList { get; set; } = new();
    public RecordCollection<GroupByClause> GroupByClauses => new(this, static model => model.GroupByClauseList, static record => record.Id);

    public List<GroupByClauseGroupingSpecificationsItem> GroupByClauseGroupingSpecificationsItemList { get; set; } = new();
    public RecordCollection<GroupByClauseGroupingSpecificationsItem> GroupByClauseGroupingSpecificationsItems => new(this, static model => model.GroupByClauseGroupingSpecificationsItemList, static record => record.Id);

    public List<GroupingSpecification> GroupingSpecificationList { get; set; } = new();
    public RecordCollection<GroupingSpecification> GroupingSpecifications => new(this, static model => model.GroupingSpecificationList, static record => record.Id);

    public List<Identifier> IdentifierList { get; set; } = new();
    public RecordCollection<Identifier> Identifiers => new(this, static model => model.IdentifierList, static record => record.Id);

    public List<IdentifierOrValueExpression> IdentifierOrValueExpressionList { get; set; } = new();
    public RecordCollection<IdentifierOrValueExpression> IdentifierOrValueExpressions => new(this, static model => model.IdentifierOrValueExpressionList, static record => record.Id);

    public List<IdentifierOrValueExpressionIdentifierLink> IdentifierOrValueExpressionIdentifierLinkList { get; set; } = new();
    public RecordCollection<IdentifierOrValueExpressionIdentifierLink> IdentifierOrValueExpressionIdentifierLinks => new(this, static model => model.IdentifierOrValueExpressionIdentifierLinkList, static record => record.Id);

    public List<IIfCall> IIfCallList { get; set; } = new();
    public RecordCollection<IIfCall> IIfCalls => new(this, static model => model.IIfCallList, static record => record.Id);

    public List<IIfCallElseExpressionLink> IIfCallElseExpressionLinkList { get; set; } = new();
    public RecordCollection<IIfCallElseExpressionLink> IIfCallElseExpressionLinks => new(this, static model => model.IIfCallElseExpressionLinkList, static record => record.Id);

    public List<IIfCallPredicateLink> IIfCallPredicateLinkList { get; set; } = new();
    public RecordCollection<IIfCallPredicateLink> IIfCallPredicateLinks => new(this, static model => model.IIfCallPredicateLinkList, static record => record.Id);

    public List<IIfCallThenExpressionLink> IIfCallThenExpressionLinkList { get; set; } = new();
    public RecordCollection<IIfCallThenExpressionLink> IIfCallThenExpressionLinks => new(this, static model => model.IIfCallThenExpressionLinkList, static record => record.Id);

    public List<InlineDerivedTable> InlineDerivedTableList { get; set; } = new();
    public RecordCollection<InlineDerivedTable> InlineDerivedTables => new(this, static model => model.InlineDerivedTableList, static record => record.Id);

    public List<InlineDerivedTableRowValuesItem> InlineDerivedTableRowValuesItemList { get; set; } = new();
    public RecordCollection<InlineDerivedTableRowValuesItem> InlineDerivedTableRowValuesItems => new(this, static model => model.InlineDerivedTableRowValuesItemList, static record => record.Id);

    public List<InPredicate> InPredicateList { get; set; } = new();
    public RecordCollection<InPredicate> InPredicates => new(this, static model => model.InPredicateList, static record => record.Id);

    public List<InPredicateExpressionLink> InPredicateExpressionLinkList { get; set; } = new();
    public RecordCollection<InPredicateExpressionLink> InPredicateExpressionLinks => new(this, static model => model.InPredicateExpressionLinkList, static record => record.Id);

    public List<InPredicateValuesItem> InPredicateValuesItemList { get; set; } = new();
    public RecordCollection<InPredicateValuesItem> InPredicateValuesItems => new(this, static model => model.InPredicateValuesItemList, static record => record.Id);

    public List<IntegerLiteral> IntegerLiteralList { get; set; } = new();
    public RecordCollection<IntegerLiteral> IntegerLiterals => new(this, static model => model.IntegerLiteralList, static record => record.Id);

    public List<JoinTableReference> JoinTableReferenceList { get; set; } = new();
    public RecordCollection<JoinTableReference> JoinTableReferences => new(this, static model => model.JoinTableReferenceList, static record => record.Id);

    public List<JoinTableReferenceFirstTableReferenceLink> JoinTableReferenceFirstTableReferenceLinkList { get; set; } = new();
    public RecordCollection<JoinTableReferenceFirstTableReferenceLink> JoinTableReferenceFirstTableReferenceLinks => new(this, static model => model.JoinTableReferenceFirstTableReferenceLinkList, static record => record.Id);

    public List<JoinTableReferenceSecondTableReferenceLink> JoinTableReferenceSecondTableReferenceLinkList { get; set; } = new();
    public RecordCollection<JoinTableReferenceSecondTableReferenceLink> JoinTableReferenceSecondTableReferenceLinks => new(this, static model => model.JoinTableReferenceSecondTableReferenceLinkList, static record => record.Id);

    public List<LikePredicate> LikePredicateList { get; set; } = new();
    public RecordCollection<LikePredicate> LikePredicates => new(this, static model => model.LikePredicateList, static record => record.Id);

    public List<LikePredicateFirstExpressionLink> LikePredicateFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<LikePredicateFirstExpressionLink> LikePredicateFirstExpressionLinks => new(this, static model => model.LikePredicateFirstExpressionLinkList, static record => record.Id);

    public List<LikePredicateSecondExpressionLink> LikePredicateSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<LikePredicateSecondExpressionLink> LikePredicateSecondExpressionLinks => new(this, static model => model.LikePredicateSecondExpressionLinkList, static record => record.Id);

    public List<Literal> LiteralList { get; set; } = new();
    public RecordCollection<Literal> Literals => new(this, static model => model.LiteralList, static record => record.Id);

    public List<MultiPartIdentifier> MultiPartIdentifierList { get; set; } = new();
    public RecordCollection<MultiPartIdentifier> MultiPartIdentifiers => new(this, static model => model.MultiPartIdentifierList, static record => record.Id);

    public List<MultiPartIdentifierIdentifiersItem> MultiPartIdentifierIdentifiersItemList { get; set; } = new();
    public RecordCollection<MultiPartIdentifierIdentifiersItem> MultiPartIdentifierIdentifiersItems => new(this, static model => model.MultiPartIdentifierIdentifiersItemList, static record => record.Id);

    public List<NamedTableReference> NamedTableReferenceList { get; set; } = new();
    public RecordCollection<NamedTableReference> NamedTableReferences => new(this, static model => model.NamedTableReferenceList, static record => record.Id);

    public List<NamedTableReferenceSchemaObjectLink> NamedTableReferenceSchemaObjectLinkList { get; set; } = new();
    public RecordCollection<NamedTableReferenceSchemaObjectLink> NamedTableReferenceSchemaObjectLinks => new(this, static model => model.NamedTableReferenceSchemaObjectLinkList, static record => record.Id);

    public List<NullIfExpression> NullIfExpressionList { get; set; } = new();
    public RecordCollection<NullIfExpression> NullIfExpressions => new(this, static model => model.NullIfExpressionList, static record => record.Id);

    public List<NullIfExpressionFirstExpressionLink> NullIfExpressionFirstExpressionLinkList { get; set; } = new();
    public RecordCollection<NullIfExpressionFirstExpressionLink> NullIfExpressionFirstExpressionLinks => new(this, static model => model.NullIfExpressionFirstExpressionLinkList, static record => record.Id);

    public List<NullIfExpressionSecondExpressionLink> NullIfExpressionSecondExpressionLinkList { get; set; } = new();
    public RecordCollection<NullIfExpressionSecondExpressionLink> NullIfExpressionSecondExpressionLinks => new(this, static model => model.NullIfExpressionSecondExpressionLinkList, static record => record.Id);

    public List<NullLiteral> NullLiteralList { get; set; } = new();
    public RecordCollection<NullLiteral> NullLiterals => new(this, static model => model.NullLiteralList, static record => record.Id);

    public List<OrderByClause> OrderByClauseList { get; set; } = new();
    public RecordCollection<OrderByClause> OrderByClauses => new(this, static model => model.OrderByClauseList, static record => record.Id);

    public List<OrderByClauseOrderByElementsItem> OrderByClauseOrderByElementsItemList { get; set; } = new();
    public RecordCollection<OrderByClauseOrderByElementsItem> OrderByClauseOrderByElementsItems => new(this, static model => model.OrderByClauseOrderByElementsItemList, static record => record.Id);

    public List<OverClause> OverClauseList { get; set; } = new();
    public RecordCollection<OverClause> OverClauses => new(this, static model => model.OverClauseList, static record => record.Id);

    public List<OverClauseOrderByClauseLink> OverClauseOrderByClauseLinkList { get; set; } = new();
    public RecordCollection<OverClauseOrderByClauseLink> OverClauseOrderByClauseLinks => new(this, static model => model.OverClauseOrderByClauseLinkList, static record => record.Id);

    public List<OverClausePartitionsItem> OverClausePartitionsItemList { get; set; } = new();
    public RecordCollection<OverClausePartitionsItem> OverClausePartitionsItems => new(this, static model => model.OverClausePartitionsItemList, static record => record.Id);

    public List<ParameterizedDataTypeReference> ParameterizedDataTypeReferenceList { get; set; } = new();
    public RecordCollection<ParameterizedDataTypeReference> ParameterizedDataTypeReferences => new(this, static model => model.ParameterizedDataTypeReferenceList, static record => record.Id);

    public List<ParameterReferenceExpression> ParameterReferenceExpressionList { get; set; } = new();
    public RecordCollection<ParameterReferenceExpression> ParameterReferenceExpressions => new(this, static model => model.ParameterReferenceExpressionList, static record => record.Id);

    public List<ParenthesisExpression> ParenthesisExpressionList { get; set; } = new();
    public RecordCollection<ParenthesisExpression> ParenthesisExpressions => new(this, static model => model.ParenthesisExpressionList, static record => record.Id);

    public List<ParenthesisExpressionExpressionLink> ParenthesisExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<ParenthesisExpressionExpressionLink> ParenthesisExpressionExpressionLinks => new(this, static model => model.ParenthesisExpressionExpressionLinkList, static record => record.Id);

    public List<PrimaryExpression> PrimaryExpressionList { get; set; } = new();
    public RecordCollection<PrimaryExpression> PrimaryExpressions => new(this, static model => model.PrimaryExpressionList, static record => record.Id);

    public List<QualifiedJoin> QualifiedJoinList { get; set; } = new();
    public RecordCollection<QualifiedJoin> QualifiedJoins => new(this, static model => model.QualifiedJoinList, static record => record.Id);

    public List<QualifiedJoinSearchConditionLink> QualifiedJoinSearchConditionLinkList { get; set; } = new();
    public RecordCollection<QualifiedJoinSearchConditionLink> QualifiedJoinSearchConditionLinks => new(this, static model => model.QualifiedJoinSearchConditionLinkList, static record => record.Id);

    public List<QueryDerivedTable> QueryDerivedTableList { get; set; } = new();
    public RecordCollection<QueryDerivedTable> QueryDerivedTables => new(this, static model => model.QueryDerivedTableList, static record => record.Id);

    public List<QueryDerivedTableQueryExpressionLink> QueryDerivedTableQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<QueryDerivedTableQueryExpressionLink> QueryDerivedTableQueryExpressionLinks => new(this, static model => model.QueryDerivedTableQueryExpressionLinkList, static record => record.Id);

    public List<QueryExpression> QueryExpressionList { get; set; } = new();
    public RecordCollection<QueryExpression> QueryExpressions => new(this, static model => model.QueryExpressionList, static record => record.Id);

    public List<QueryParenthesisExpression> QueryParenthesisExpressionList { get; set; } = new();
    public RecordCollection<QueryParenthesisExpression> QueryParenthesisExpressions => new(this, static model => model.QueryParenthesisExpressionList, static record => record.Id);

    public List<QueryParenthesisExpressionQueryExpressionLink> QueryParenthesisExpressionQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<QueryParenthesisExpressionQueryExpressionLink> QueryParenthesisExpressionQueryExpressionLinks => new(this, static model => model.QueryParenthesisExpressionQueryExpressionLinkList, static record => record.Id);

    public List<QuerySpecification> QuerySpecificationList { get; set; } = new();
    public RecordCollection<QuerySpecification> QuerySpecifications => new(this, static model => model.QuerySpecificationList, static record => record.Id);

    public List<QuerySpecificationFromClauseLink> QuerySpecificationFromClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationFromClauseLink> QuerySpecificationFromClauseLinks => new(this, static model => model.QuerySpecificationFromClauseLinkList, static record => record.Id);

    public List<QuerySpecificationGroupByClauseLink> QuerySpecificationGroupByClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationGroupByClauseLink> QuerySpecificationGroupByClauseLinks => new(this, static model => model.QuerySpecificationGroupByClauseLinkList, static record => record.Id);

    public List<QuerySpecificationSelectElementsItem> QuerySpecificationSelectElementsItemList { get; set; } = new();
    public RecordCollection<QuerySpecificationSelectElementsItem> QuerySpecificationSelectElementsItems => new(this, static model => model.QuerySpecificationSelectElementsItemList, static record => record.Id);

    public List<QuerySpecificationWhereClauseLink> QuerySpecificationWhereClauseLinkList { get; set; } = new();
    public RecordCollection<QuerySpecificationWhereClauseLink> QuerySpecificationWhereClauseLinks => new(this, static model => model.QuerySpecificationWhereClauseLinkList, static record => record.Id);

    public List<RowValue> RowValueList { get; set; } = new();
    public RecordCollection<RowValue> RowValues => new(this, static model => model.RowValueList, static record => record.Id);

    public List<RowValueColumnValuesItem> RowValueColumnValuesItemList { get; set; } = new();
    public RecordCollection<RowValueColumnValuesItem> RowValueColumnValuesItems => new(this, static model => model.RowValueColumnValuesItemList, static record => record.Id);

    public List<ScalarExpression> ScalarExpressionList { get; set; } = new();
    public RecordCollection<ScalarExpression> ScalarExpressions => new(this, static model => model.ScalarExpressionList, static record => record.Id);

    public List<ScalarSubquery> ScalarSubqueryList { get; set; } = new();
    public RecordCollection<ScalarSubquery> ScalarSubquerys => new(this, static model => model.ScalarSubqueryList, static record => record.Id);

    public List<ScalarSubqueryQueryExpressionLink> ScalarSubqueryQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<ScalarSubqueryQueryExpressionLink> ScalarSubqueryQueryExpressionLinks => new(this, static model => model.ScalarSubqueryQueryExpressionLinkList, static record => record.Id);

    public List<SchemaObjectName> SchemaObjectNameList { get; set; } = new();
    public RecordCollection<SchemaObjectName> SchemaObjectNames => new(this, static model => model.SchemaObjectNameList, static record => record.Id);

    public List<SchemaObjectNameBaseIdentifierLink> SchemaObjectNameBaseIdentifierLinkList { get; set; } = new();
    public RecordCollection<SchemaObjectNameBaseIdentifierLink> SchemaObjectNameBaseIdentifierLinks => new(this, static model => model.SchemaObjectNameBaseIdentifierLinkList, static record => record.Id);

    public List<SearchedCaseExpression> SearchedCaseExpressionList { get; set; } = new();
    public RecordCollection<SearchedCaseExpression> SearchedCaseExpressions => new(this, static model => model.SearchedCaseExpressionList, static record => record.Id);

    public List<SearchedCaseExpressionWhenClausesItem> SearchedCaseExpressionWhenClausesItemList { get; set; } = new();
    public RecordCollection<SearchedCaseExpressionWhenClausesItem> SearchedCaseExpressionWhenClausesItems => new(this, static model => model.SearchedCaseExpressionWhenClausesItemList, static record => record.Id);

    public List<SearchedWhenClause> SearchedWhenClauseList { get; set; } = new();
    public RecordCollection<SearchedWhenClause> SearchedWhenClauses => new(this, static model => model.SearchedWhenClauseList, static record => record.Id);

    public List<SearchedWhenClauseWhenExpressionLink> SearchedWhenClauseWhenExpressionLinkList { get; set; } = new();
    public RecordCollection<SearchedWhenClauseWhenExpressionLink> SearchedWhenClauseWhenExpressionLinks => new(this, static model => model.SearchedWhenClauseWhenExpressionLinkList, static record => record.Id);

    public List<SelectElement> SelectElementList { get; set; } = new();
    public RecordCollection<SelectElement> SelectElements => new(this, static model => model.SelectElementList, static record => record.Id);

    public List<SelectScalarExpression> SelectScalarExpressionList { get; set; } = new();
    public RecordCollection<SelectScalarExpression> SelectScalarExpressions => new(this, static model => model.SelectScalarExpressionList, static record => record.Id);

    public List<SelectScalarExpressionColumnNameLink> SelectScalarExpressionColumnNameLinkList { get; set; } = new();
    public RecordCollection<SelectScalarExpressionColumnNameLink> SelectScalarExpressionColumnNameLinks => new(this, static model => model.SelectScalarExpressionColumnNameLinkList, static record => record.Id);

    public List<SelectScalarExpressionExpressionLink> SelectScalarExpressionExpressionLinkList { get; set; } = new();
    public RecordCollection<SelectScalarExpressionExpressionLink> SelectScalarExpressionExpressionLinks => new(this, static model => model.SelectScalarExpressionExpressionLinkList, static record => record.Id);

    public List<SelectStatement> SelectStatementList { get; set; } = new();
    public RecordCollection<SelectStatement> SelectStatements => new(this, static model => model.SelectStatementList, static record => record.Id);

    public List<SelectStatementQueryExpressionLink> SelectStatementQueryExpressionLinkList { get; set; } = new();
    public RecordCollection<SelectStatementQueryExpressionLink> SelectStatementQueryExpressionLinks => new(this, static model => model.SelectStatementQueryExpressionLinkList, static record => record.Id);

    public List<SqlDataTypeReference> SqlDataTypeReferenceList { get; set; } = new();
    public RecordCollection<SqlDataTypeReference> SqlDataTypeReferences => new(this, static model => model.SqlDataTypeReferenceList, static record => record.Id);

    public List<StatementWithCtes> StatementWithCtesList { get; set; } = new();
    public RecordCollection<StatementWithCtes> StatementWithCtess => new(this, static model => model.StatementWithCtesList, static record => record.Id);

    public List<StatementWithCtesWithCtesLink> StatementWithCtesWithCtesLinkList { get; set; } = new();
    public RecordCollection<StatementWithCtesWithCtesLink> StatementWithCtesWithCtesLinks => new(this, static model => model.StatementWithCtesWithCtesLinkList, static record => record.Id);

    public List<StringLiteral> StringLiteralList { get; set; } = new();
    public RecordCollection<StringLiteral> StringLiterals => new(this, static model => model.StringLiteralList, static record => record.Id);

    public List<TableReference> TableReferenceList { get; set; } = new();
    public RecordCollection<TableReference> TableReferences => new(this, static model => model.TableReferenceList, static record => record.Id);

    public List<TableReferenceWithAlias> TableReferenceWithAliasList { get; set; } = new();
    public RecordCollection<TableReferenceWithAlias> TableReferenceWithAliass => new(this, static model => model.TableReferenceWithAliasList, static record => record.Id);

    public List<TableReferenceWithAliasAliasLink> TableReferenceWithAliasAliasLinkList { get; set; } = new();
    public RecordCollection<TableReferenceWithAliasAliasLink> TableReferenceWithAliasAliasLinks => new(this, static model => model.TableReferenceWithAliasAliasLinkList, static record => record.Id);

    public List<TableReferenceWithAliasAndColumns> TableReferenceWithAliasAndColumnsList { get; set; } = new();
    public RecordCollection<TableReferenceWithAliasAndColumns> TableReferenceWithAliasAndColumnss => new(this, static model => model.TableReferenceWithAliasAndColumnsList, static record => record.Id);

    public List<TableReferenceWithAliasAndColumnsColumnsItem> TableReferenceWithAliasAndColumnsColumnsItemList { get; set; } = new();
    public RecordCollection<TableReferenceWithAliasAndColumnsColumnsItem> TableReferenceWithAliasAndColumnsColumnsItems => new(this, static model => model.TableReferenceWithAliasAndColumnsColumnsItemList, static record => record.Id);

    public List<Transformation> TransformationList { get; set; } = new();
    public RecordCollection<Transformation> Transformations => new(this, static model => model.TransformationList, static record => record.Id);

    public List<TryConvertCall> TryConvertCallList { get; set; } = new();
    public RecordCollection<TryConvertCall> TryConvertCalls => new(this, static model => model.TryConvertCallList, static record => record.Id);

    public List<TryConvertCallDataTypeLink> TryConvertCallDataTypeLinkList { get; set; } = new();
    public RecordCollection<TryConvertCallDataTypeLink> TryConvertCallDataTypeLinks => new(this, static model => model.TryConvertCallDataTypeLinkList, static record => record.Id);

    public List<TryConvertCallParameterLink> TryConvertCallParameterLinkList { get; set; } = new();
    public RecordCollection<TryConvertCallParameterLink> TryConvertCallParameterLinks => new(this, static model => model.TryConvertCallParameterLinkList, static record => record.Id);

    public List<TSqlStatement> TSqlStatementList { get; set; } = new();
    public RecordCollection<TSqlStatement> TSqlStatements => new(this, static model => model.TSqlStatementList, static record => record.Id);

    public List<UnqualifiedJoin> UnqualifiedJoinList { get; set; } = new();
    public RecordCollection<UnqualifiedJoin> UnqualifiedJoins => new(this, static model => model.UnqualifiedJoinList, static record => record.Id);

    public List<ValueExpression> ValueExpressionList { get; set; } = new();
    public RecordCollection<ValueExpression> ValueExpressions => new(this, static model => model.ValueExpressionList, static record => record.Id);

    public List<Weave> WeaveList { get; set; } = new();
    public RecordCollection<Weave> Weaves => new(this, static model => model.WeaveList, static record => record.Id);

    public List<WhenClause> WhenClauseList { get; set; } = new();
    public RecordCollection<WhenClause> WhenClauses => new(this, static model => model.WhenClauseList, static record => record.Id);

    public List<WhenClauseThenExpressionLink> WhenClauseThenExpressionLinkList { get; set; } = new();
    public RecordCollection<WhenClauseThenExpressionLink> WhenClauseThenExpressionLinks => new(this, static model => model.WhenClauseThenExpressionLinkList, static record => record.Id);

    public List<WhereClause> WhereClauseList { get; set; } = new();
    public RecordCollection<WhereClause> WhereClauses => new(this, static model => model.WhereClauseList, static record => record.Id);

    public List<WhereClauseSearchConditionLink> WhereClauseSearchConditionLinkList { get; set; } = new();
    public RecordCollection<WhereClauseSearchConditionLink> WhereClauseSearchConditionLinks => new(this, static model => model.WhereClauseSearchConditionLinkList, static record => record.Id);

    public List<WithCtes> WithCtesList { get; set; } = new();
    public RecordCollection<WithCtes> WithCtess => new(this, static model => model.WithCtesList, static record => record.Id);

    public List<WithCtesCommonTableExpressionsItem> WithCtesCommonTableExpressionsItemList { get; set; } = new();
    public RecordCollection<WithCtesCommonTableExpressionsItem> WithCtesCommonTableExpressionsItems => new(this, static model => model.WithCtesCommonTableExpressionsItemList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaWeaveModel model,
        global::System.Func<MetaWeaveModel, List<T>> getRecords,
        global::System.Func<T, string> getId) : IReadOnlyList<T>
    {
        private List<T> Records => getRecords(model);

        public int Count => Records.Count;
        public T this[int index] => Records[index];
        public T this[string id]
        {
            get
            {
                foreach (var record in Records)
                {
                    if (global::System.StringComparer.OrdinalIgnoreCase.Equals(getId(record), id))
                        return record;
                }

                throw new KeyNotFoundException($"Record '{id}' was not found.");
            }
        }

        public void Add(T record) => Records.Add(record);
        public IEnumerator<T> GetEnumerator() => Records.GetEnumerator();
        global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() =>
            GetEnumerator();
    }
}

public static partial class MetaWeaveInstance
{
    public static MetaWeaveModel Create()
    {
        var model = MetaWeaveModel.CreateEmpty();

        return model;
    }
}
