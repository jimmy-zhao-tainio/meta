// Derived from the modeled contract. Keep outside authored workspace source sets.
#nullable enable
namespace MetaWeave;
public sealed class MetaWeaveWorkspaceBinding : global::Meta.TypedModels.ITypedWorkspaceBinding<global::MetaWeave.MetaWeaveModel>
{
    public global::MetaWeave.MetaWeaveModel Read(global::Meta.Operations.Domain.InMemoryWorkspace state)
    {
        global::System.ArgumentNullException.ThrowIfNull(state);
        if (!string.Equals(state.Model.Name, "MetaWeave", global::System.StringComparison.Ordinal))
            throw new global::System.InvalidOperationException("This binding requires the 'MetaWeave' model.");
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        var typed = new global::MetaWeave.MetaWeaveModel();
        var index0 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BinaryQueryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpression"))
        {
            var row = new global::MetaWeave.BinaryQueryExpression
            {
                Id = source.Id
            };
            typed.BinaryQueryExpressionList.Add(row);
            index0.Add(source.Id, row);
        }

        var index1 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BinaryQueryExpressionFirstQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionFirstQueryExpressionLink"))
        {
            var row = new global::MetaWeave.BinaryQueryExpressionFirstQueryExpressionLink
            {
                Id = source.Id
            };
            typed.BinaryQueryExpressionFirstQueryExpressionLinkList.Add(row);
            index1.Add(source.Id, row);
        }

        var index2 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BinaryQueryExpressionSecondQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionSecondQueryExpressionLink"))
        {
            var row = new global::MetaWeave.BinaryQueryExpressionSecondQueryExpressionLink
            {
                Id = source.Id
            };
            typed.BinaryQueryExpressionSecondQueryExpressionLinkList.Add(row);
            index2.Add(source.Id, row);
        }

        var index3 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanBinaryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpression"))
        {
            var row = new global::MetaWeave.BooleanBinaryExpression
            {
                Id = source.Id
            };
            row.BinaryExpressionType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "BinaryExpressionType");
            typed.BooleanBinaryExpressionList.Add(row);
            index3.Add(source.Id, row);
        }

        var index4 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanBinaryExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionFirstExpressionLink"))
        {
            var row = new global::MetaWeave.BooleanBinaryExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanBinaryExpressionFirstExpressionLinkList.Add(row);
            index4.Add(source.Id, row);
        }

        var index5 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanBinaryExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionSecondExpressionLink"))
        {
            var row = new global::MetaWeave.BooleanBinaryExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanBinaryExpressionSecondExpressionLinkList.Add(row);
            index5.Add(source.Id, row);
        }

        var index6 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanComparisonExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpression"))
        {
            var row = new global::MetaWeave.BooleanComparisonExpression
            {
                Id = source.Id
            };
            row.ComparisonType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ComparisonType");
            typed.BooleanComparisonExpressionList.Add(row);
            index6.Add(source.Id, row);
        }

        var index7 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanComparisonExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionFirstExpressionLink"))
        {
            var row = new global::MetaWeave.BooleanComparisonExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanComparisonExpressionFirstExpressionLinkList.Add(row);
            index7.Add(source.Id, row);
        }

        var index8 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanComparisonExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionSecondExpressionLink"))
        {
            var row = new global::MetaWeave.BooleanComparisonExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanComparisonExpressionSecondExpressionLinkList.Add(row);
            index8.Add(source.Id, row);
        }

        var index9 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanExpression"))
        {
            var row = new global::MetaWeave.BooleanExpression
            {
                Id = source.Id
            };
            typed.BooleanExpressionList.Add(row);
            index9.Add(source.Id, row);
        }

        var index10 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanIsNullExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpression"))
        {
            var row = new global::MetaWeave.BooleanIsNullExpression
            {
                Id = source.Id
            };
            row.IsNot = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "IsNot");
            typed.BooleanIsNullExpressionList.Add(row);
            index10.Add(source.Id, row);
        }

        var index11 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanIsNullExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpressionExpressionLink"))
        {
            var row = new global::MetaWeave.BooleanIsNullExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanIsNullExpressionExpressionLinkList.Add(row);
            index11.Add(source.Id, row);
        }

        var index12 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanNotExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpression"))
        {
            var row = new global::MetaWeave.BooleanNotExpression
            {
                Id = source.Id
            };
            typed.BooleanNotExpressionList.Add(row);
            index12.Add(source.Id, row);
        }

        var index13 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanNotExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpressionExpressionLink"))
        {
            var row = new global::MetaWeave.BooleanNotExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanNotExpressionExpressionLinkList.Add(row);
            index13.Add(source.Id, row);
        }

        var index14 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanParenthesisExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpression"))
        {
            var row = new global::MetaWeave.BooleanParenthesisExpression
            {
                Id = source.Id
            };
            typed.BooleanParenthesisExpressionList.Add(row);
            index14.Add(source.Id, row);
        }

        var index15 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.BooleanParenthesisExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpressionExpressionLink"))
        {
            var row = new global::MetaWeave.BooleanParenthesisExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.BooleanParenthesisExpressionExpressionLinkList.Add(row);
            index15.Add(source.Id, row);
        }

        var index16 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.CaseExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpression"))
        {
            var row = new global::MetaWeave.CaseExpression
            {
                Id = source.Id
            };
            typed.CaseExpressionList.Add(row);
            index16.Add(source.Id, row);
        }

        var index17 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.CaseExpressionElseExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpressionElseExpressionLink"))
        {
            var row = new global::MetaWeave.CaseExpressionElseExpressionLink
            {
                Id = source.Id
            };
            typed.CaseExpressionElseExpressionLinkList.Add(row);
            index17.Add(source.Id, row);
        }

        var index18 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.CoalesceExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpression"))
        {
            var row = new global::MetaWeave.CoalesceExpression
            {
                Id = source.Id
            };
            typed.CoalesceExpressionList.Add(row);
            index18.Add(source.Id, row);
        }

        var index19 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.CoalesceExpressionExpressionsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpressionExpressionsItem"))
        {
            var row = new global::MetaWeave.CoalesceExpressionExpressionsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.CoalesceExpressionExpressionsItemList.Add(row);
            index19.Add(source.Id, row);
        }

        var index20 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ColumnReferenceExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpression"))
        {
            var row = new global::MetaWeave.ColumnReferenceExpression
            {
                Id = source.Id
            };
            row.ColumnType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "ColumnType");
            typed.ColumnReferenceExpressionList.Add(row);
            index20.Add(source.Id, row);
        }

        var index21 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ColumnReferenceExpressionMultiPartIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpressionMultiPartIdentifierLink"))
        {
            var row = new global::MetaWeave.ColumnReferenceExpressionMultiPartIdentifierLink
            {
                Id = source.Id
            };
            typed.ColumnReferenceExpressionMultiPartIdentifierLinkList.Add(row);
            index21.Add(source.Id, row);
        }

        var index22 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.CommonTableExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpression"))
        {
            var row = new global::MetaWeave.CommonTableExpression
            {
                Id = source.Id
            };
            typed.CommonTableExpressionList.Add(row);
            index22.Add(source.Id, row);
        }

        var index23 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.CommonTableExpressionExpressionNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionExpressionNameLink"))
        {
            var row = new global::MetaWeave.CommonTableExpressionExpressionNameLink
            {
                Id = source.Id
            };
            typed.CommonTableExpressionExpressionNameLinkList.Add(row);
            index23.Add(source.Id, row);
        }

        var index24 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.CommonTableExpressionQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionQueryExpressionLink"))
        {
            var row = new global::MetaWeave.CommonTableExpressionQueryExpressionLink
            {
                Id = source.Id
            };
            typed.CommonTableExpressionQueryExpressionLinkList.Add(row);
            index24.Add(source.Id, row);
        }

        var index25 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.DataTypeReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataTypeReference"))
        {
            var row = new global::MetaWeave.DataTypeReference
            {
                Id = source.Id
            };
            typed.DataTypeReferenceList.Add(row);
            index25.Add(source.Id, row);
        }

        var index26 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.DataTypeReferenceNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataTypeReferenceNameLink"))
        {
            var row = new global::MetaWeave.DataTypeReferenceNameLink
            {
                Id = source.Id
            };
            typed.DataTypeReferenceNameLinkList.Add(row);
            index26.Add(source.Id, row);
        }

        var index27 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.Direction>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Direction"))
        {
            var row = new global::MetaWeave.Direction
            {
                Id = source.Id
            };
            row.TargetModelName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetModelName");
            typed.DirectionList.Add(row);
            index27.Add(source.Id, row);
        }

        var index28 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.DirectionRelation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionRelation"))
        {
            var row = new global::MetaWeave.DirectionRelation
            {
                Id = source.Id
            };
            typed.DirectionRelationList.Add(row);
            index28.Add(source.Id, row);
        }

        var index29 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.DirectionRequirement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionRequirement"))
        {
            var row = new global::MetaWeave.DirectionRequirement
            {
                Id = source.Id
            };
            row.Code = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Code");
            row.Message = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Message");
            typed.DirectionRequirementList.Add(row);
            index29.Add(source.Id, row);
        }

        var index30 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.DirectionSourceWorkspace>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionSourceWorkspace"))
        {
            var row = new global::MetaWeave.DirectionSourceWorkspace
            {
                Id = source.Id
            };
            row.ModelName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "ModelName");
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DirectionSourceWorkspaceList.Add(row);
            index30.Add(source.Id, row);
        }

        var index31 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.DirectionStringParameter>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionStringParameter"))
        {
            var row = new global::MetaWeave.DirectionStringParameter
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.DirectionStringParameterList.Add(row);
            index31.Add(source.Id, row);
        }

        var index32 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ExistsPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicate"))
        {
            var row = new global::MetaWeave.ExistsPredicate
            {
                Id = source.Id
            };
            typed.ExistsPredicateList.Add(row);
            index32.Add(source.Id, row);
        }

        var index33 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ExistsPredicateSubqueryLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicateSubqueryLink"))
        {
            var row = new global::MetaWeave.ExistsPredicateSubqueryLink
            {
                Id = source.Id
            };
            typed.ExistsPredicateSubqueryLinkList.Add(row);
            index33.Add(source.Id, row);
        }

        var index34 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ExpressionGroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecification"))
        {
            var row = new global::MetaWeave.ExpressionGroupingSpecification
            {
                Id = source.Id
            };
            typed.ExpressionGroupingSpecificationList.Add(row);
            index34.Add(source.Id, row);
        }

        var index35 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ExpressionGroupingSpecificationExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecificationExpressionLink"))
        {
            var row = new global::MetaWeave.ExpressionGroupingSpecificationExpressionLink
            {
                Id = source.Id
            };
            typed.ExpressionGroupingSpecificationExpressionLinkList.Add(row);
            index35.Add(source.Id, row);
        }

        var index36 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ExpressionWithSortOrder>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionWithSortOrder"))
        {
            var row = new global::MetaWeave.ExpressionWithSortOrder
            {
                Id = source.Id
            };
            row.SortOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SortOrder");
            typed.ExpressionWithSortOrderList.Add(row);
            index36.Add(source.Id, row);
        }

        var index37 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ExpressionWithSortOrderExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionWithSortOrderExpressionLink"))
        {
            var row = new global::MetaWeave.ExpressionWithSortOrderExpressionLink
            {
                Id = source.Id
            };
            typed.ExpressionWithSortOrderExpressionLinkList.Add(row);
            index37.Add(source.Id, row);
        }

        var index38 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.FromClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FromClause"))
        {
            var row = new global::MetaWeave.FromClause
            {
                Id = source.Id
            };
            typed.FromClauseList.Add(row);
            index38.Add(source.Id, row);
        }

        var index39 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.FromClauseTableReferencesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FromClauseTableReferencesItem"))
        {
            var row = new global::MetaWeave.FromClauseTableReferencesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.FromClauseTableReferencesItemList.Add(row);
            index39.Add(source.Id, row);
        }

        var index40 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.FunctionCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = new global::MetaWeave.FunctionCall
            {
                Id = source.Id
            };
            typed.FunctionCallList.Add(row);
            index40.Add(source.Id, row);
        }

        var index41 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.FunctionCallFunctionNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallFunctionNameLink"))
        {
            var row = new global::MetaWeave.FunctionCallFunctionNameLink
            {
                Id = source.Id
            };
            typed.FunctionCallFunctionNameLinkList.Add(row);
            index41.Add(source.Id, row);
        }

        var index42 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.FunctionCallOverClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallOverClauseLink"))
        {
            var row = new global::MetaWeave.FunctionCallOverClauseLink
            {
                Id = source.Id
            };
            typed.FunctionCallOverClauseLinkList.Add(row);
            index42.Add(source.Id, row);
        }

        var index43 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.FunctionCallParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallParametersItem"))
        {
            var row = new global::MetaWeave.FunctionCallParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.FunctionCallParametersItemList.Add(row);
            index43.Add(source.Id, row);
        }

        var index44 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.FunctionCallWithinGroupOrderByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallWithinGroupOrderByClauseLink"))
        {
            var row = new global::MetaWeave.FunctionCallWithinGroupOrderByClauseLink
            {
                Id = source.Id
            };
            typed.FunctionCallWithinGroupOrderByClauseLinkList.Add(row);
            index44.Add(source.Id, row);
        }

        var index45 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.GlobalFunctionTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReference"))
        {
            var row = new global::MetaWeave.GlobalFunctionTableReference
            {
                Id = source.Id
            };
            typed.GlobalFunctionTableReferenceList.Add(row);
            index45.Add(source.Id, row);
        }

        var index46 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.GlobalFunctionTableReferenceNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceNameLink"))
        {
            var row = new global::MetaWeave.GlobalFunctionTableReferenceNameLink
            {
                Id = source.Id
            };
            typed.GlobalFunctionTableReferenceNameLinkList.Add(row);
            index46.Add(source.Id, row);
        }

        var index47 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.GlobalFunctionTableReferenceParametersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceParametersItem"))
        {
            var row = new global::MetaWeave.GlobalFunctionTableReferenceParametersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.GlobalFunctionTableReferenceParametersItemList.Add(row);
            index47.Add(source.Id, row);
        }

        var index48 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.GroupByClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupByClause"))
        {
            var row = new global::MetaWeave.GroupByClause
            {
                Id = source.Id
            };
            typed.GroupByClauseList.Add(row);
            index48.Add(source.Id, row);
        }

        var index49 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.GroupByClauseGroupingSpecificationsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupByClauseGroupingSpecificationsItem"))
        {
            var row = new global::MetaWeave.GroupByClauseGroupingSpecificationsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.GroupByClauseGroupingSpecificationsItemList.Add(row);
            index49.Add(source.Id, row);
        }

        var index50 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.GroupingSpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupingSpecification"))
        {
            var row = new global::MetaWeave.GroupingSpecification
            {
                Id = source.Id
            };
            typed.GroupingSpecificationList.Add(row);
            index50.Add(source.Id, row);
        }

        var index51 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.Identifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Identifier"))
        {
            var row = new global::MetaWeave.Identifier
            {
                Id = source.Id
            };
            row.QuoteType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "QuoteType");
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Value");
            typed.IdentifierList.Add(row);
            index51.Add(source.Id, row);
        }

        var index52 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.IdentifierOrValueExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IdentifierOrValueExpression"))
        {
            var row = new global::MetaWeave.IdentifierOrValueExpression
            {
                Id = source.Id
            };
            typed.IdentifierOrValueExpressionList.Add(row);
            index52.Add(source.Id, row);
        }

        var index53 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.IdentifierOrValueExpressionIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IdentifierOrValueExpressionIdentifierLink"))
        {
            var row = new global::MetaWeave.IdentifierOrValueExpressionIdentifierLink
            {
                Id = source.Id
            };
            typed.IdentifierOrValueExpressionIdentifierLinkList.Add(row);
            index53.Add(source.Id, row);
        }

        var index54 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.IIfCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCall"))
        {
            var row = new global::MetaWeave.IIfCall
            {
                Id = source.Id
            };
            typed.IIfCallList.Add(row);
            index54.Add(source.Id, row);
        }

        var index55 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.IIfCallElseExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallElseExpressionLink"))
        {
            var row = new global::MetaWeave.IIfCallElseExpressionLink
            {
                Id = source.Id
            };
            typed.IIfCallElseExpressionLinkList.Add(row);
            index55.Add(source.Id, row);
        }

        var index56 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.IIfCallPredicateLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallPredicateLink"))
        {
            var row = new global::MetaWeave.IIfCallPredicateLink
            {
                Id = source.Id
            };
            typed.IIfCallPredicateLinkList.Add(row);
            index56.Add(source.Id, row);
        }

        var index57 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.IIfCallThenExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallThenExpressionLink"))
        {
            var row = new global::MetaWeave.IIfCallThenExpressionLink
            {
                Id = source.Id
            };
            typed.IIfCallThenExpressionLinkList.Add(row);
            index57.Add(source.Id, row);
        }

        var index58 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.InlineDerivedTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTable"))
        {
            var row = new global::MetaWeave.InlineDerivedTable
            {
                Id = source.Id
            };
            typed.InlineDerivedTableList.Add(row);
            index58.Add(source.Id, row);
        }

        var index59 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.InlineDerivedTableRowValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTableRowValuesItem"))
        {
            var row = new global::MetaWeave.InlineDerivedTableRowValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.InlineDerivedTableRowValuesItemList.Add(row);
            index59.Add(source.Id, row);
        }

        var index60 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.InPredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicate"))
        {
            var row = new global::MetaWeave.InPredicate
            {
                Id = source.Id
            };
            typed.InPredicateList.Add(row);
            index60.Add(source.Id, row);
        }

        var index61 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.InPredicateExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateExpressionLink"))
        {
            var row = new global::MetaWeave.InPredicateExpressionLink
            {
                Id = source.Id
            };
            typed.InPredicateExpressionLinkList.Add(row);
            index61.Add(source.Id, row);
        }

        var index62 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.InPredicateValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateValuesItem"))
        {
            var row = new global::MetaWeave.InPredicateValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.InPredicateValuesItemList.Add(row);
            index62.Add(source.Id, row);
        }

        var index63 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.IntegerLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IntegerLiteral"))
        {
            var row = new global::MetaWeave.IntegerLiteral
            {
                Id = source.Id
            };
            typed.IntegerLiteralList.Add(row);
            index63.Add(source.Id, row);
        }

        var index64 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.JoinTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReference"))
        {
            var row = new global::MetaWeave.JoinTableReference
            {
                Id = source.Id
            };
            typed.JoinTableReferenceList.Add(row);
            index64.Add(source.Id, row);
        }

        var index65 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.JoinTableReferenceFirstTableReferenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceFirstTableReferenceLink"))
        {
            var row = new global::MetaWeave.JoinTableReferenceFirstTableReferenceLink
            {
                Id = source.Id
            };
            typed.JoinTableReferenceFirstTableReferenceLinkList.Add(row);
            index65.Add(source.Id, row);
        }

        var index66 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.JoinTableReferenceSecondTableReferenceLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceSecondTableReferenceLink"))
        {
            var row = new global::MetaWeave.JoinTableReferenceSecondTableReferenceLink
            {
                Id = source.Id
            };
            typed.JoinTableReferenceSecondTableReferenceLinkList.Add(row);
            index66.Add(source.Id, row);
        }

        var index67 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.LikePredicate>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicate"))
        {
            var row = new global::MetaWeave.LikePredicate
            {
                Id = source.Id
            };
            typed.LikePredicateList.Add(row);
            index67.Add(source.Id, row);
        }

        var index68 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.LikePredicateFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateFirstExpressionLink"))
        {
            var row = new global::MetaWeave.LikePredicateFirstExpressionLink
            {
                Id = source.Id
            };
            typed.LikePredicateFirstExpressionLinkList.Add(row);
            index68.Add(source.Id, row);
        }

        var index69 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.LikePredicateSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateSecondExpressionLink"))
        {
            var row = new global::MetaWeave.LikePredicateSecondExpressionLink
            {
                Id = source.Id
            };
            typed.LikePredicateSecondExpressionLinkList.Add(row);
            index69.Add(source.Id, row);
        }

        var index70 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.Literal>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Literal"))
        {
            var row = new global::MetaWeave.Literal
            {
                Id = source.Id
            };
            row.Value = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Value");
            typed.LiteralList.Add(row);
            index70.Add(source.Id, row);
        }

        var index71 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.MultiPartIdentifier>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifier"))
        {
            var row = new global::MetaWeave.MultiPartIdentifier
            {
                Id = source.Id
            };
            typed.MultiPartIdentifierList.Add(row);
            index71.Add(source.Id, row);
        }

        var index72 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.MultiPartIdentifierIdentifiersItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierIdentifiersItem"))
        {
            var row = new global::MetaWeave.MultiPartIdentifierIdentifiersItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.MultiPartIdentifierIdentifiersItemList.Add(row);
            index72.Add(source.Id, row);
        }

        var index73 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.NamedTableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReference"))
        {
            var row = new global::MetaWeave.NamedTableReference
            {
                Id = source.Id
            };
            typed.NamedTableReferenceList.Add(row);
            index73.Add(source.Id, row);
        }

        var index74 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.NamedTableReferenceSchemaObjectLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReferenceSchemaObjectLink"))
        {
            var row = new global::MetaWeave.NamedTableReferenceSchemaObjectLink
            {
                Id = source.Id
            };
            typed.NamedTableReferenceSchemaObjectLinkList.Add(row);
            index74.Add(source.Id, row);
        }

        var index75 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.NullIfExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpression"))
        {
            var row = new global::MetaWeave.NullIfExpression
            {
                Id = source.Id
            };
            typed.NullIfExpressionList.Add(row);
            index75.Add(source.Id, row);
        }

        var index76 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.NullIfExpressionFirstExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionFirstExpressionLink"))
        {
            var row = new global::MetaWeave.NullIfExpressionFirstExpressionLink
            {
                Id = source.Id
            };
            typed.NullIfExpressionFirstExpressionLinkList.Add(row);
            index76.Add(source.Id, row);
        }

        var index77 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.NullIfExpressionSecondExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionSecondExpressionLink"))
        {
            var row = new global::MetaWeave.NullIfExpressionSecondExpressionLink
            {
                Id = source.Id
            };
            typed.NullIfExpressionSecondExpressionLinkList.Add(row);
            index77.Add(source.Id, row);
        }

        var index78 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.NullLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullLiteral"))
        {
            var row = new global::MetaWeave.NullLiteral
            {
                Id = source.Id
            };
            typed.NullLiteralList.Add(row);
            index78.Add(source.Id, row);
        }

        var index79 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.OrderByClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrderByClause"))
        {
            var row = new global::MetaWeave.OrderByClause
            {
                Id = source.Id
            };
            typed.OrderByClauseList.Add(row);
            index79.Add(source.Id, row);
        }

        var index80 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.OrderByClauseOrderByElementsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrderByClauseOrderByElementsItem"))
        {
            var row = new global::MetaWeave.OrderByClauseOrderByElementsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.OrderByClauseOrderByElementsItemList.Add(row);
            index80.Add(source.Id, row);
        }

        var index81 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.OverClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClause"))
        {
            var row = new global::MetaWeave.OverClause
            {
                Id = source.Id
            };
            typed.OverClauseList.Add(row);
            index81.Add(source.Id, row);
        }

        var index82 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.OverClauseOrderByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseOrderByClauseLink"))
        {
            var row = new global::MetaWeave.OverClauseOrderByClauseLink
            {
                Id = source.Id
            };
            typed.OverClauseOrderByClauseLinkList.Add(row);
            index82.Add(source.Id, row);
        }

        var index83 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.OverClausePartitionsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClausePartitionsItem"))
        {
            var row = new global::MetaWeave.OverClausePartitionsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.OverClausePartitionsItemList.Add(row);
            index83.Add(source.Id, row);
        }

        var index84 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ParameterizedDataTypeReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterizedDataTypeReference"))
        {
            var row = new global::MetaWeave.ParameterizedDataTypeReference
            {
                Id = source.Id
            };
            typed.ParameterizedDataTypeReferenceList.Add(row);
            index84.Add(source.Id, row);
        }

        var index85 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ParameterReferenceExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterReferenceExpression"))
        {
            var row = new global::MetaWeave.ParameterReferenceExpression
            {
                Id = source.Id
            };
            row.Name = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "Name");
            typed.ParameterReferenceExpressionList.Add(row);
            index85.Add(source.Id, row);
        }

        var index86 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ParenthesisExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpression"))
        {
            var row = new global::MetaWeave.ParenthesisExpression
            {
                Id = source.Id
            };
            typed.ParenthesisExpressionList.Add(row);
            index86.Add(source.Id, row);
        }

        var index87 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ParenthesisExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpressionExpressionLink"))
        {
            var row = new global::MetaWeave.ParenthesisExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.ParenthesisExpressionExpressionLinkList.Add(row);
            index87.Add(source.Id, row);
        }

        var index88 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.PrimaryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PrimaryExpression"))
        {
            var row = new global::MetaWeave.PrimaryExpression
            {
                Id = source.Id
            };
            typed.PrimaryExpressionList.Add(row);
            index88.Add(source.Id, row);
        }

        var index89 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QualifiedJoin>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoin"))
        {
            var row = new global::MetaWeave.QualifiedJoin
            {
                Id = source.Id
            };
            row.QualifiedJoinType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "QualifiedJoinType");
            typed.QualifiedJoinList.Add(row);
            index89.Add(source.Id, row);
        }

        var index90 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QualifiedJoinSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoinSearchConditionLink"))
        {
            var row = new global::MetaWeave.QualifiedJoinSearchConditionLink
            {
                Id = source.Id
            };
            typed.QualifiedJoinSearchConditionLinkList.Add(row);
            index90.Add(source.Id, row);
        }

        var index91 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QueryDerivedTable>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTable"))
        {
            var row = new global::MetaWeave.QueryDerivedTable
            {
                Id = source.Id
            };
            typed.QueryDerivedTableList.Add(row);
            index91.Add(source.Id, row);
        }

        var index92 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QueryDerivedTableQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTableQueryExpressionLink"))
        {
            var row = new global::MetaWeave.QueryDerivedTableQueryExpressionLink
            {
                Id = source.Id
            };
            typed.QueryDerivedTableQueryExpressionLinkList.Add(row);
            index92.Add(source.Id, row);
        }

        var index93 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QueryExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryExpression"))
        {
            var row = new global::MetaWeave.QueryExpression
            {
                Id = source.Id
            };
            typed.QueryExpressionList.Add(row);
            index93.Add(source.Id, row);
        }

        var index94 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QueryParenthesisExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpression"))
        {
            var row = new global::MetaWeave.QueryParenthesisExpression
            {
                Id = source.Id
            };
            typed.QueryParenthesisExpressionList.Add(row);
            index94.Add(source.Id, row);
        }

        var index95 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QueryParenthesisExpressionQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpressionQueryExpressionLink"))
        {
            var row = new global::MetaWeave.QueryParenthesisExpressionQueryExpressionLink
            {
                Id = source.Id
            };
            typed.QueryParenthesisExpressionQueryExpressionLinkList.Add(row);
            index95.Add(source.Id, row);
        }

        var index96 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QuerySpecification>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecification"))
        {
            var row = new global::MetaWeave.QuerySpecification
            {
                Id = source.Id
            };
            row.UniqueRowFilter = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "UniqueRowFilter");
            typed.QuerySpecificationList.Add(row);
            index96.Add(source.Id, row);
        }

        var index97 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QuerySpecificationFromClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationFromClauseLink"))
        {
            var row = new global::MetaWeave.QuerySpecificationFromClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationFromClauseLinkList.Add(row);
            index97.Add(source.Id, row);
        }

        var index98 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QuerySpecificationGroupByClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationGroupByClauseLink"))
        {
            var row = new global::MetaWeave.QuerySpecificationGroupByClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationGroupByClauseLinkList.Add(row);
            index98.Add(source.Id, row);
        }

        var index99 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QuerySpecificationSelectElementsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationSelectElementsItem"))
        {
            var row = new global::MetaWeave.QuerySpecificationSelectElementsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.QuerySpecificationSelectElementsItemList.Add(row);
            index99.Add(source.Id, row);
        }

        var index100 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.QuerySpecificationWhereClauseLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationWhereClauseLink"))
        {
            var row = new global::MetaWeave.QuerySpecificationWhereClauseLink
            {
                Id = source.Id
            };
            typed.QuerySpecificationWhereClauseLinkList.Add(row);
            index100.Add(source.Id, row);
        }

        var index101 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.RowValue>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowValue"))
        {
            var row = new global::MetaWeave.RowValue
            {
                Id = source.Id
            };
            typed.RowValueList.Add(row);
            index101.Add(source.Id, row);
        }

        var index102 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.RowValueColumnValuesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowValueColumnValuesItem"))
        {
            var row = new global::MetaWeave.RowValueColumnValuesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.RowValueColumnValuesItemList.Add(row);
            index102.Add(source.Id, row);
        }

        var index103 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ScalarExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarExpression"))
        {
            var row = new global::MetaWeave.ScalarExpression
            {
                Id = source.Id
            };
            typed.ScalarExpressionList.Add(row);
            index103.Add(source.Id, row);
        }

        var index104 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ScalarSubquery>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubquery"))
        {
            var row = new global::MetaWeave.ScalarSubquery
            {
                Id = source.Id
            };
            typed.ScalarSubqueryList.Add(row);
            index104.Add(source.Id, row);
        }

        var index105 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ScalarSubqueryQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubqueryQueryExpressionLink"))
        {
            var row = new global::MetaWeave.ScalarSubqueryQueryExpressionLink
            {
                Id = source.Id
            };
            typed.ScalarSubqueryQueryExpressionLinkList.Add(row);
            index105.Add(source.Id, row);
        }

        var index106 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SchemaObjectName>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectName"))
        {
            var row = new global::MetaWeave.SchemaObjectName
            {
                Id = source.Id
            };
            typed.SchemaObjectNameList.Add(row);
            index106.Add(source.Id, row);
        }

        var index107 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SchemaObjectNameBaseIdentifierLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectNameBaseIdentifierLink"))
        {
            var row = new global::MetaWeave.SchemaObjectNameBaseIdentifierLink
            {
                Id = source.Id
            };
            typed.SchemaObjectNameBaseIdentifierLinkList.Add(row);
            index107.Add(source.Id, row);
        }

        var index108 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SearchedCaseExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpression"))
        {
            var row = new global::MetaWeave.SearchedCaseExpression
            {
                Id = source.Id
            };
            typed.SearchedCaseExpressionList.Add(row);
            index108.Add(source.Id, row);
        }

        var index109 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SearchedCaseExpressionWhenClausesItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpressionWhenClausesItem"))
        {
            var row = new global::MetaWeave.SearchedCaseExpressionWhenClausesItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.SearchedCaseExpressionWhenClausesItemList.Add(row);
            index109.Add(source.Id, row);
        }

        var index110 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SearchedWhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClause"))
        {
            var row = new global::MetaWeave.SearchedWhenClause
            {
                Id = source.Id
            };
            typed.SearchedWhenClauseList.Add(row);
            index110.Add(source.Id, row);
        }

        var index111 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SearchedWhenClauseWhenExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClauseWhenExpressionLink"))
        {
            var row = new global::MetaWeave.SearchedWhenClauseWhenExpressionLink
            {
                Id = source.Id
            };
            typed.SearchedWhenClauseWhenExpressionLinkList.Add(row);
            index111.Add(source.Id, row);
        }

        var index112 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SelectElement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectElement"))
        {
            var row = new global::MetaWeave.SelectElement
            {
                Id = source.Id
            };
            typed.SelectElementList.Add(row);
            index112.Add(source.Id, row);
        }

        var index113 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SelectScalarExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpression"))
        {
            var row = new global::MetaWeave.SelectScalarExpression
            {
                Id = source.Id
            };
            typed.SelectScalarExpressionList.Add(row);
            index113.Add(source.Id, row);
        }

        var index114 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SelectScalarExpressionColumnNameLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionColumnNameLink"))
        {
            var row = new global::MetaWeave.SelectScalarExpressionColumnNameLink
            {
                Id = source.Id
            };
            typed.SelectScalarExpressionColumnNameLinkList.Add(row);
            index114.Add(source.Id, row);
        }

        var index115 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SelectScalarExpressionExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionExpressionLink"))
        {
            var row = new global::MetaWeave.SelectScalarExpressionExpressionLink
            {
                Id = source.Id
            };
            typed.SelectScalarExpressionExpressionLinkList.Add(row);
            index115.Add(source.Id, row);
        }

        var index116 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SelectStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatement"))
        {
            var row = new global::MetaWeave.SelectStatement
            {
                Id = source.Id
            };
            typed.SelectStatementList.Add(row);
            index116.Add(source.Id, row);
        }

        var index117 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SelectStatementQueryExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatementQueryExpressionLink"))
        {
            var row = new global::MetaWeave.SelectStatementQueryExpressionLink
            {
                Id = source.Id
            };
            typed.SelectStatementQueryExpressionLinkList.Add(row);
            index117.Add(source.Id, row);
        }

        var index118 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.SqlDataTypeReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlDataTypeReference"))
        {
            var row = new global::MetaWeave.SqlDataTypeReference
            {
                Id = source.Id
            };
            row.SqlDataTypeOption = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "SqlDataTypeOption");
            typed.SqlDataTypeReferenceList.Add(row);
            index118.Add(source.Id, row);
        }

        var index119 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.StatementWithCtes>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtes"))
        {
            var row = new global::MetaWeave.StatementWithCtes
            {
                Id = source.Id
            };
            typed.StatementWithCtesList.Add(row);
            index119.Add(source.Id, row);
        }

        var index120 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.StatementWithCtesWithCtesLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtesWithCtesLink"))
        {
            var row = new global::MetaWeave.StatementWithCtesWithCtesLink
            {
                Id = source.Id
            };
            typed.StatementWithCtesWithCtesLinkList.Add(row);
            index120.Add(source.Id, row);
        }

        var index121 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.StringLiteral>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StringLiteral"))
        {
            var row = new global::MetaWeave.StringLiteral
            {
                Id = source.Id
            };
            typed.StringLiteralList.Add(row);
            index121.Add(source.Id, row);
        }

        var index122 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TableReference>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReference"))
        {
            var row = new global::MetaWeave.TableReference
            {
                Id = source.Id
            };
            typed.TableReferenceList.Add(row);
            index122.Add(source.Id, row);
        }

        var index123 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TableReferenceWithAlias>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAlias"))
        {
            var row = new global::MetaWeave.TableReferenceWithAlias
            {
                Id = source.Id
            };
            typed.TableReferenceWithAliasList.Add(row);
            index123.Add(source.Id, row);
        }

        var index124 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TableReferenceWithAliasAliasLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAliasLink"))
        {
            var row = new global::MetaWeave.TableReferenceWithAliasAliasLink
            {
                Id = source.Id
            };
            typed.TableReferenceWithAliasAliasLinkList.Add(row);
            index124.Add(source.Id, row);
        }

        var index125 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TableReferenceWithAliasAndColumns>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumns"))
        {
            var row = new global::MetaWeave.TableReferenceWithAliasAndColumns
            {
                Id = source.Id
            };
            typed.TableReferenceWithAliasAndColumnsList.Add(row);
            index125.Add(source.Id, row);
        }

        var index126 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TableReferenceWithAliasAndColumnsColumnsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumnsColumnsItem"))
        {
            var row = new global::MetaWeave.TableReferenceWithAliasAndColumnsColumnsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.TableReferenceWithAliasAndColumnsColumnsItemList.Add(row);
            index126.Add(source.Id, row);
        }

        var index127 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.Transformation>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Transformation"))
        {
            var row = new global::MetaWeave.Transformation
            {
                Id = source.Id
            };
            row.TargetEntityName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredValue(source, "TargetEntityName");
            typed.TransformationList.Add(row);
            index127.Add(source.Id, row);
        }

        var index128 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TryConvertCall>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCall"))
        {
            var row = new global::MetaWeave.TryConvertCall
            {
                Id = source.Id
            };
            typed.TryConvertCallList.Add(row);
            index128.Add(source.Id, row);
        }

        var index129 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TryConvertCallDataTypeLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallDataTypeLink"))
        {
            var row = new global::MetaWeave.TryConvertCallDataTypeLink
            {
                Id = source.Id
            };
            typed.TryConvertCallDataTypeLinkList.Add(row);
            index129.Add(source.Id, row);
        }

        var index130 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TryConvertCallParameterLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallParameterLink"))
        {
            var row = new global::MetaWeave.TryConvertCallParameterLink
            {
                Id = source.Id
            };
            typed.TryConvertCallParameterLinkList.Add(row);
            index130.Add(source.Id, row);
        }

        var index131 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.TSqlStatement>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TSqlStatement"))
        {
            var row = new global::MetaWeave.TSqlStatement
            {
                Id = source.Id
            };
            typed.TSqlStatementList.Add(row);
            index131.Add(source.Id, row);
        }

        var index132 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.UnqualifiedJoin>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnqualifiedJoin"))
        {
            var row = new global::MetaWeave.UnqualifiedJoin
            {
                Id = source.Id
            };
            row.UnqualifiedJoinType = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "UnqualifiedJoinType");
            typed.UnqualifiedJoinList.Add(row);
            index132.Add(source.Id, row);
        }

        var index133 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.ValueExpression>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueExpression"))
        {
            var row = new global::MetaWeave.ValueExpression
            {
                Id = source.Id
            };
            typed.ValueExpressionList.Add(row);
            index133.Add(source.Id, row);
        }

        var index134 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.Weave>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Weave"))
        {
            var row = new global::MetaWeave.Weave
            {
                Id = source.Id
            };
            typed.WeaveList.Add(row);
            index134.Add(source.Id, row);
        }

        var index135 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.WhenClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClause"))
        {
            var row = new global::MetaWeave.WhenClause
            {
                Id = source.Id
            };
            typed.WhenClauseList.Add(row);
            index135.Add(source.Id, row);
        }

        var index136 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.WhenClauseThenExpressionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClauseThenExpressionLink"))
        {
            var row = new global::MetaWeave.WhenClauseThenExpressionLink
            {
                Id = source.Id
            };
            typed.WhenClauseThenExpressionLinkList.Add(row);
            index136.Add(source.Id, row);
        }

        var index137 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.WhereClause>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhereClause"))
        {
            var row = new global::MetaWeave.WhereClause
            {
                Id = source.Id
            };
            typed.WhereClauseList.Add(row);
            index137.Add(source.Id, row);
        }

        var index138 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.WhereClauseSearchConditionLink>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhereClauseSearchConditionLink"))
        {
            var row = new global::MetaWeave.WhereClauseSearchConditionLink
            {
                Id = source.Id
            };
            typed.WhereClauseSearchConditionLinkList.Add(row);
            index138.Add(source.Id, row);
        }

        var index139 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.WithCtes>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtes"))
        {
            var row = new global::MetaWeave.WithCtes
            {
                Id = source.Id
            };
            typed.WithCtesList.Add(row);
            index139.Add(source.Id, row);
        }

        var index140 = new global::System.Collections.Generic.Dictionary<string, global::MetaWeave.WithCtesCommonTableExpressionsItem>(global::Meta.Operations.Domain.MetaIdentity.Comparer);
        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtesCommonTableExpressionsItem"))
        {
            var row = new global::MetaWeave.WithCtesCommonTableExpressionsItem
            {
                Id = source.Id
            };
            row.Ordinal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.OptionalValue(source, "Ordinal");
            typed.WithCtesCommonTableExpressionsItemList.Add(row);
            index140.Add(source.Id, row);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpression"))
        {
            var row = index0[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionFirstQueryExpressionLink"))
        {
            var row = index1[source.Id];
            row.BinaryQueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryQueryExpressionId", index0);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BinaryQueryExpressionSecondQueryExpressionLink"))
        {
            var row = index2[source.Id];
            row.BinaryQueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BinaryQueryExpressionId", index0);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpression"))
        {
            var row = index3[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionFirstExpressionLink"))
        {
            var row = index4[source.Id];
            row.BooleanBinaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanBinaryExpressionId", index3);
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanBinaryExpressionSecondExpressionLink"))
        {
            var row = index5[source.Id];
            row.BooleanBinaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanBinaryExpressionId", index3);
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpression"))
        {
            var row = index6[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionFirstExpressionLink"))
        {
            var row = index7[source.Id];
            row.BooleanComparisonExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanComparisonExpressionId", index6);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanComparisonExpressionSecondExpressionLink"))
        {
            var row = index8[source.Id];
            row.BooleanComparisonExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanComparisonExpressionId", index6);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpression"))
        {
            var row = index10[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanIsNullExpressionExpressionLink"))
        {
            var row = index11[source.Id];
            row.BooleanIsNullExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanIsNullExpressionId", index10);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpression"))
        {
            var row = index12[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanNotExpressionExpressionLink"))
        {
            var row = index13[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
            row.BooleanNotExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanNotExpressionId", index12);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpression"))
        {
            var row = index14[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "BooleanParenthesisExpressionExpressionLink"))
        {
            var row = index15[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
            row.BooleanParenthesisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanParenthesisExpressionId", index14);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpression"))
        {
            var row = index16[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CaseExpressionElseExpressionLink"))
        {
            var row = index17[source.Id];
            row.CaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CaseExpressionId", index16);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpression"))
        {
            var row = index18[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CoalesceExpressionExpressionsItem"))
        {
            var row = index19[source.Id];
            row.CoalesceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CoalesceExpressionId", index18);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpression"))
        {
            var row = index20[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ColumnReferenceExpressionMultiPartIdentifierLink"))
        {
            var row = index21[source.Id];
            row.ColumnReferenceExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ColumnReferenceExpressionId", index20);
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index71);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionExpressionNameLink"))
        {
            var row = index23[source.Id];
            row.CommonTableExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CommonTableExpressionId", index22);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "CommonTableExpressionQueryExpressionLink"))
        {
            var row = index24[source.Id];
            row.CommonTableExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CommonTableExpressionId", index22);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DataTypeReferenceNameLink"))
        {
            var row = index26[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index25);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Direction"))
        {
            var row = index27[source.Id];
            row.Weave = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WeaveId", index134);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionRelation"))
        {
            var row = index28[source.Id];
            row.Direction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DirectionId", index27);
            row.SelectStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectStatementId", index116);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionRequirement"))
        {
            var row = index29[source.Id];
            row.Direction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DirectionId", index27);
            row.SelectStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectStatementId", index116);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionSourceWorkspace"))
        {
            var row = index30[source.Id];
            row.Direction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DirectionId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "DirectionStringParameter"))
        {
            var row = index31[source.Id];
            row.Direction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DirectionId", index27);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicate"))
        {
            var row = index32[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExistsPredicateSubqueryLink"))
        {
            var row = index33[source.Id];
            row.ExistsPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExistsPredicateId", index32);
            row.ScalarSubquery = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarSubqueryId", index104);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecification"))
        {
            var row = index34[source.Id];
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index50);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionGroupingSpecificationExpressionLink"))
        {
            var row = index35[source.Id];
            row.ExpressionGroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionGroupingSpecificationId", index34);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ExpressionWithSortOrderExpressionLink"))
        {
            var row = index37[source.Id];
            row.ExpressionWithSortOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionWithSortOrderId", index36);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FromClauseTableReferencesItem"))
        {
            var row = index39[source.Id];
            row.FromClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromClauseId", index38);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index122);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCall"))
        {
            var row = index40[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallFunctionNameLink"))
        {
            var row = index41[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index40);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallOverClauseLink"))
        {
            var row = index42[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index40);
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index81);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallParametersItem"))
        {
            var row = index43[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index40);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "FunctionCallWithinGroupOrderByClauseLink"))
        {
            var row = index44[source.Id];
            row.FunctionCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FunctionCallId", index40);
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index79);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReference"))
        {
            var row = index45[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index123);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceNameLink"))
        {
            var row = index46[source.Id];
            row.GlobalFunctionTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GlobalFunctionTableReferenceId", index45);
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GlobalFunctionTableReferenceParametersItem"))
        {
            var row = index47[source.Id];
            row.GlobalFunctionTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GlobalFunctionTableReferenceId", index45);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "GroupByClauseGroupingSpecificationsItem"))
        {
            var row = index49[source.Id];
            row.GroupByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupByClauseId", index48);
            row.GroupingSpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupingSpecificationId", index50);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IdentifierOrValueExpressionIdentifierLink"))
        {
            var row = index53[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
            row.IdentifierOrValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierOrValueExpressionId", index52);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCall"))
        {
            var row = index54[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallElseExpressionLink"))
        {
            var row = index55[source.Id];
            row.IIfCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IIfCallId", index54);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallPredicateLink"))
        {
            var row = index56[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
            row.IIfCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IIfCallId", index54);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IIfCallThenExpressionLink"))
        {
            var row = index57[source.Id];
            row.IIfCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IIfCallId", index54);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTable"))
        {
            var row = index58[source.Id];
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InlineDerivedTableRowValuesItem"))
        {
            var row = index59[source.Id];
            row.InlineDerivedTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InlineDerivedTableId", index58);
            row.RowValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowValueId", index101);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicate"))
        {
            var row = index60[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateExpressionLink"))
        {
            var row = index61[source.Id];
            row.InPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InPredicateId", index60);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "InPredicateValuesItem"))
        {
            var row = index62[source.Id];
            row.InPredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "InPredicateId", index60);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "IntegerLiteral"))
        {
            var row = index63[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index70);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReference"))
        {
            var row = index64[source.Id];
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index122);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceFirstTableReferenceLink"))
        {
            var row = index65[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index64);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index122);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "JoinTableReferenceSecondTableReferenceLink"))
        {
            var row = index66[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index64);
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index122);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicate"))
        {
            var row = index67[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateFirstExpressionLink"))
        {
            var row = index68[source.Id];
            row.LikePredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LikePredicateId", index67);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "LikePredicateSecondExpressionLink"))
        {
            var row = index69[source.Id];
            row.LikePredicate = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LikePredicateId", index67);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Literal"))
        {
            var row = index70[source.Id];
            row.ValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueExpressionId", index133);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "MultiPartIdentifierIdentifiersItem"))
        {
            var row = index72[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index71);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReference"))
        {
            var row = index73[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index123);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NamedTableReferenceSchemaObjectLink"))
        {
            var row = index74[source.Id];
            row.NamedTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NamedTableReferenceId", index73);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpression"))
        {
            var row = index75[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionFirstExpressionLink"))
        {
            var row = index76[source.Id];
            row.NullIfExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NullIfExpressionId", index75);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullIfExpressionSecondExpressionLink"))
        {
            var row = index77[source.Id];
            row.NullIfExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "NullIfExpressionId", index75);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "NullLiteral"))
        {
            var row = index78[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index70);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OrderByClauseOrderByElementsItem"))
        {
            var row = index80[source.Id];
            row.ExpressionWithSortOrder = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ExpressionWithSortOrderId", index36);
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index79);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClauseOrderByClauseLink"))
        {
            var row = index82[source.Id];
            row.OrderByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OrderByClauseId", index79);
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index81);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "OverClausePartitionsItem"))
        {
            var row = index83[source.Id];
            row.OverClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "OverClauseId", index81);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterizedDataTypeReference"))
        {
            var row = index84[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index25);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParameterReferenceExpression"))
        {
            var row = index85[source.Id];
            row.ValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ValueExpressionId", index133);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpression"))
        {
            var row = index86[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ParenthesisExpressionExpressionLink"))
        {
            var row = index87[source.Id];
            row.ParenthesisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParenthesisExpressionId", index86);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "PrimaryExpression"))
        {
            var row = index88[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoin"))
        {
            var row = index89[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index64);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QualifiedJoinSearchConditionLink"))
        {
            var row = index90[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
            row.QualifiedJoin = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QualifiedJoinId", index89);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTable"))
        {
            var row = index91[source.Id];
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryDerivedTableQueryExpressionLink"))
        {
            var row = index92[source.Id];
            row.QueryDerivedTable = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryDerivedTableId", index91);
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpression"))
        {
            var row = index94[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QueryParenthesisExpressionQueryExpressionLink"))
        {
            var row = index95[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
            row.QueryParenthesisExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryParenthesisExpressionId", index94);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecification"))
        {
            var row = index96[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationFromClauseLink"))
        {
            var row = index97[source.Id];
            row.FromClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "FromClauseId", index38);
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index96);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationGroupByClauseLink"))
        {
            var row = index98[source.Id];
            row.GroupByClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "GroupByClauseId", index48);
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index96);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationSelectElementsItem"))
        {
            var row = index99[source.Id];
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index96);
            row.SelectElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectElementId", index112);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "QuerySpecificationWhereClauseLink"))
        {
            var row = index100[source.Id];
            row.QuerySpecification = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QuerySpecificationId", index96);
            row.WhereClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhereClauseId", index137);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "RowValueColumnValuesItem"))
        {
            var row = index102[source.Id];
            row.RowValue = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "RowValueId", index101);
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubquery"))
        {
            var row = index104[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ScalarSubqueryQueryExpressionLink"))
        {
            var row = index105[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
            row.ScalarSubquery = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarSubqueryId", index104);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectName"))
        {
            var row = index106[source.Id];
            row.MultiPartIdentifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "MultiPartIdentifierId", index71);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SchemaObjectNameBaseIdentifierLink"))
        {
            var row = index107[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
            row.SchemaObjectName = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SchemaObjectNameId", index106);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpression"))
        {
            var row = index108[source.Id];
            row.CaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CaseExpressionId", index16);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedCaseExpressionWhenClausesItem"))
        {
            var row = index109[source.Id];
            row.SearchedCaseExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SearchedCaseExpressionId", index108);
            row.SearchedWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SearchedWhenClauseId", index110);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClause"))
        {
            var row = index110[source.Id];
            row.WhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhenClauseId", index135);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SearchedWhenClauseWhenExpressionLink"))
        {
            var row = index111[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
            row.SearchedWhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SearchedWhenClauseId", index110);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpression"))
        {
            var row = index113[source.Id];
            row.SelectElement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectElementId", index112);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionColumnNameLink"))
        {
            var row = index114[source.Id];
            row.IdentifierOrValueExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierOrValueExpressionId", index52);
            row.SelectScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectScalarExpressionId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectScalarExpressionExpressionLink"))
        {
            var row = index115[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
            row.SelectScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectScalarExpressionId", index113);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatement"))
        {
            var row = index116[source.Id];
            row.StatementWithCtes = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesId", index119);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SelectStatementQueryExpressionLink"))
        {
            var row = index117[source.Id];
            row.QueryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "QueryExpressionId", index93);
            row.SelectStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectStatementId", index116);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "SqlDataTypeReference"))
        {
            var row = index118[source.Id];
            row.ParameterizedDataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ParameterizedDataTypeReferenceId", index84);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtes"))
        {
            var row = index119[source.Id];
            row.TSqlStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TSqlStatementId", index131);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StatementWithCtesWithCtesLink"))
        {
            var row = index120[source.Id];
            row.StatementWithCtes = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "StatementWithCtesId", index119);
            row.WithCtes = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WithCtesId", index139);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "StringLiteral"))
        {
            var row = index121[source.Id];
            row.Literal = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "LiteralId", index70);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAlias"))
        {
            var row = index123[source.Id];
            row.TableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceId", index122);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAliasLink"))
        {
            var row = index124[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index123);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumns"))
        {
            var row = index125[source.Id];
            row.TableReferenceWithAlias = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasId", index123);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TableReferenceWithAliasAndColumnsColumnsItem"))
        {
            var row = index126[source.Id];
            row.Identifier = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "IdentifierId", index51);
            row.TableReferenceWithAliasAndColumns = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TableReferenceWithAliasAndColumnsId", index125);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "Transformation"))
        {
            var row = index127[source.Id];
            row.Direction = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DirectionId", index27);
            row.SelectStatement = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "SelectStatementId", index116);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCall"))
        {
            var row = index128[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallDataTypeLink"))
        {
            var row = index129[source.Id];
            row.DataTypeReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "DataTypeReferenceId", index25);
            row.TryConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryConvertCallId", index128);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "TryConvertCallParameterLink"))
        {
            var row = index130[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
            row.TryConvertCall = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "TryConvertCallId", index128);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "UnqualifiedJoin"))
        {
            var row = index132[source.Id];
            row.JoinTableReference = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "JoinTableReferenceId", index64);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "ValueExpression"))
        {
            var row = index133[source.Id];
            row.PrimaryExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "PrimaryExpressionId", index88);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhenClauseThenExpressionLink"))
        {
            var row = index136[source.Id];
            row.ScalarExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "ScalarExpressionId", index103);
            row.WhenClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhenClauseId", index135);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WhereClauseSearchConditionLink"))
        {
            var row = index138[source.Id];
            row.BooleanExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "BooleanExpressionId", index9);
            row.WhereClause = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WhereClauseId", index137);
        }

        foreach (var source in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Records(state, "WithCtesCommonTableExpressionsItem"))
        {
            var row = index140[source.Id];
            row.CommonTableExpression = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "CommonTableExpressionId", index22);
            row.WithCtes = global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequiredTarget(source, "WithCtesId", index139);
        }

        return typed;
    }

    public global::Meta.Operations.Domain.InMemoryWorkspace Write(global::MetaWeave.MetaWeaveModel model, global::Meta.Operations.Domain.GenericModel contract)
    {
        global::System.ArgumentNullException.ThrowIfNull(model);
        global::System.ArgumentNullException.ThrowIfNull(contract);
        var instance = new global::Meta.Operations.Domain.GenericInstance
        {
            ModelName = "MetaWeave"
        };
        var index0 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryQueryExpressionList, row => row.Id, "BinaryQueryExpression");
        var index1 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryQueryExpressionFirstQueryExpressionLinkList, row => row.Id, "BinaryQueryExpressionFirstQueryExpressionLink");
        var index2 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BinaryQueryExpressionSecondQueryExpressionLinkList, row => row.Id, "BinaryQueryExpressionSecondQueryExpressionLink");
        var index3 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanBinaryExpressionList, row => row.Id, "BooleanBinaryExpression");
        var index4 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanBinaryExpressionFirstExpressionLinkList, row => row.Id, "BooleanBinaryExpressionFirstExpressionLink");
        var index5 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanBinaryExpressionSecondExpressionLinkList, row => row.Id, "BooleanBinaryExpressionSecondExpressionLink");
        var index6 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanComparisonExpressionList, row => row.Id, "BooleanComparisonExpression");
        var index7 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanComparisonExpressionFirstExpressionLinkList, row => row.Id, "BooleanComparisonExpressionFirstExpressionLink");
        var index8 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanComparisonExpressionSecondExpressionLinkList, row => row.Id, "BooleanComparisonExpressionSecondExpressionLink");
        var index9 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanExpressionList, row => row.Id, "BooleanExpression");
        var index10 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanIsNullExpressionList, row => row.Id, "BooleanIsNullExpression");
        var index11 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanIsNullExpressionExpressionLinkList, row => row.Id, "BooleanIsNullExpressionExpressionLink");
        var index12 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanNotExpressionList, row => row.Id, "BooleanNotExpression");
        var index13 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanNotExpressionExpressionLinkList, row => row.Id, "BooleanNotExpressionExpressionLink");
        var index14 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanParenthesisExpressionList, row => row.Id, "BooleanParenthesisExpression");
        var index15 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.BooleanParenthesisExpressionExpressionLinkList, row => row.Id, "BooleanParenthesisExpressionExpressionLink");
        var index16 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CaseExpressionList, row => row.Id, "CaseExpression");
        var index17 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CaseExpressionElseExpressionLinkList, row => row.Id, "CaseExpressionElseExpressionLink");
        var index18 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CoalesceExpressionList, row => row.Id, "CoalesceExpression");
        var index19 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CoalesceExpressionExpressionsItemList, row => row.Id, "CoalesceExpressionExpressionsItem");
        var index20 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnReferenceExpressionList, row => row.Id, "ColumnReferenceExpression");
        var index21 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ColumnReferenceExpressionMultiPartIdentifierLinkList, row => row.Id, "ColumnReferenceExpressionMultiPartIdentifierLink");
        var index22 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CommonTableExpressionList, row => row.Id, "CommonTableExpression");
        var index23 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CommonTableExpressionExpressionNameLinkList, row => row.Id, "CommonTableExpressionExpressionNameLink");
        var index24 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.CommonTableExpressionQueryExpressionLinkList, row => row.Id, "CommonTableExpressionQueryExpressionLink");
        var index25 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataTypeReferenceList, row => row.Id, "DataTypeReference");
        var index26 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DataTypeReferenceNameLinkList, row => row.Id, "DataTypeReferenceNameLink");
        var index27 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DirectionList, row => row.Id, "Direction");
        var index28 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DirectionRelationList, row => row.Id, "DirectionRelation");
        var index29 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DirectionRequirementList, row => row.Id, "DirectionRequirement");
        var index30 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DirectionSourceWorkspaceList, row => row.Id, "DirectionSourceWorkspace");
        var index31 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.DirectionStringParameterList, row => row.Id, "DirectionStringParameter");
        var index32 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExistsPredicateList, row => row.Id, "ExistsPredicate");
        var index33 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExistsPredicateSubqueryLinkList, row => row.Id, "ExistsPredicateSubqueryLink");
        var index34 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionGroupingSpecificationList, row => row.Id, "ExpressionGroupingSpecification");
        var index35 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionGroupingSpecificationExpressionLinkList, row => row.Id, "ExpressionGroupingSpecificationExpressionLink");
        var index36 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionWithSortOrderList, row => row.Id, "ExpressionWithSortOrder");
        var index37 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ExpressionWithSortOrderExpressionLinkList, row => row.Id, "ExpressionWithSortOrderExpressionLink");
        var index38 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FromClauseList, row => row.Id, "FromClause");
        var index39 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FromClauseTableReferencesItemList, row => row.Id, "FromClauseTableReferencesItem");
        var index40 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallList, row => row.Id, "FunctionCall");
        var index41 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallFunctionNameLinkList, row => row.Id, "FunctionCallFunctionNameLink");
        var index42 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallOverClauseLinkList, row => row.Id, "FunctionCallOverClauseLink");
        var index43 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallParametersItemList, row => row.Id, "FunctionCallParametersItem");
        var index44 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.FunctionCallWithinGroupOrderByClauseLinkList, row => row.Id, "FunctionCallWithinGroupOrderByClauseLink");
        var index45 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GlobalFunctionTableReferenceList, row => row.Id, "GlobalFunctionTableReference");
        var index46 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GlobalFunctionTableReferenceNameLinkList, row => row.Id, "GlobalFunctionTableReferenceNameLink");
        var index47 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GlobalFunctionTableReferenceParametersItemList, row => row.Id, "GlobalFunctionTableReferenceParametersItem");
        var index48 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupByClauseList, row => row.Id, "GroupByClause");
        var index49 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupByClauseGroupingSpecificationsItemList, row => row.Id, "GroupByClauseGroupingSpecificationsItem");
        var index50 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.GroupingSpecificationList, row => row.Id, "GroupingSpecification");
        var index51 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierList, row => row.Id, "Identifier");
        var index52 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierOrValueExpressionList, row => row.Id, "IdentifierOrValueExpression");
        var index53 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IdentifierOrValueExpressionIdentifierLinkList, row => row.Id, "IdentifierOrValueExpressionIdentifierLink");
        var index54 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallList, row => row.Id, "IIfCall");
        var index55 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallElseExpressionLinkList, row => row.Id, "IIfCallElseExpressionLink");
        var index56 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallPredicateLinkList, row => row.Id, "IIfCallPredicateLink");
        var index57 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IIfCallThenExpressionLinkList, row => row.Id, "IIfCallThenExpressionLink");
        var index58 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InlineDerivedTableList, row => row.Id, "InlineDerivedTable");
        var index59 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InlineDerivedTableRowValuesItemList, row => row.Id, "InlineDerivedTableRowValuesItem");
        var index60 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InPredicateList, row => row.Id, "InPredicate");
        var index61 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InPredicateExpressionLinkList, row => row.Id, "InPredicateExpressionLink");
        var index62 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.InPredicateValuesItemList, row => row.Id, "InPredicateValuesItem");
        var index63 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.IntegerLiteralList, row => row.Id, "IntegerLiteral");
        var index64 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinTableReferenceList, row => row.Id, "JoinTableReference");
        var index65 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinTableReferenceFirstTableReferenceLinkList, row => row.Id, "JoinTableReferenceFirstTableReferenceLink");
        var index66 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.JoinTableReferenceSecondTableReferenceLinkList, row => row.Id, "JoinTableReferenceSecondTableReferenceLink");
        var index67 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LikePredicateList, row => row.Id, "LikePredicate");
        var index68 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LikePredicateFirstExpressionLinkList, row => row.Id, "LikePredicateFirstExpressionLink");
        var index69 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LikePredicateSecondExpressionLinkList, row => row.Id, "LikePredicateSecondExpressionLink");
        var index70 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.LiteralList, row => row.Id, "Literal");
        var index71 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiPartIdentifierList, row => row.Id, "MultiPartIdentifier");
        var index72 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.MultiPartIdentifierIdentifiersItemList, row => row.Id, "MultiPartIdentifierIdentifiersItem");
        var index73 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedTableReferenceList, row => row.Id, "NamedTableReference");
        var index74 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NamedTableReferenceSchemaObjectLinkList, row => row.Id, "NamedTableReferenceSchemaObjectLink");
        var index75 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullIfExpressionList, row => row.Id, "NullIfExpression");
        var index76 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullIfExpressionFirstExpressionLinkList, row => row.Id, "NullIfExpressionFirstExpressionLink");
        var index77 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullIfExpressionSecondExpressionLinkList, row => row.Id, "NullIfExpressionSecondExpressionLink");
        var index78 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.NullLiteralList, row => row.Id, "NullLiteral");
        var index79 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OrderByClauseList, row => row.Id, "OrderByClause");
        var index80 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OrderByClauseOrderByElementsItemList, row => row.Id, "OrderByClauseOrderByElementsItem");
        var index81 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClauseList, row => row.Id, "OverClause");
        var index82 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClauseOrderByClauseLinkList, row => row.Id, "OverClauseOrderByClauseLink");
        var index83 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.OverClausePartitionsItemList, row => row.Id, "OverClausePartitionsItem");
        var index84 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParameterizedDataTypeReferenceList, row => row.Id, "ParameterizedDataTypeReference");
        var index85 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParameterReferenceExpressionList, row => row.Id, "ParameterReferenceExpression");
        var index86 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParenthesisExpressionList, row => row.Id, "ParenthesisExpression");
        var index87 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ParenthesisExpressionExpressionLinkList, row => row.Id, "ParenthesisExpressionExpressionLink");
        var index88 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.PrimaryExpressionList, row => row.Id, "PrimaryExpression");
        var index89 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QualifiedJoinList, row => row.Id, "QualifiedJoin");
        var index90 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QualifiedJoinSearchConditionLinkList, row => row.Id, "QualifiedJoinSearchConditionLink");
        var index91 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryDerivedTableList, row => row.Id, "QueryDerivedTable");
        var index92 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryDerivedTableQueryExpressionLinkList, row => row.Id, "QueryDerivedTableQueryExpressionLink");
        var index93 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryExpressionList, row => row.Id, "QueryExpression");
        var index94 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryParenthesisExpressionList, row => row.Id, "QueryParenthesisExpression");
        var index95 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QueryParenthesisExpressionQueryExpressionLinkList, row => row.Id, "QueryParenthesisExpressionQueryExpressionLink");
        var index96 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationList, row => row.Id, "QuerySpecification");
        var index97 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationFromClauseLinkList, row => row.Id, "QuerySpecificationFromClauseLink");
        var index98 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationGroupByClauseLinkList, row => row.Id, "QuerySpecificationGroupByClauseLink");
        var index99 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationSelectElementsItemList, row => row.Id, "QuerySpecificationSelectElementsItem");
        var index100 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.QuerySpecificationWhereClauseLinkList, row => row.Id, "QuerySpecificationWhereClauseLink");
        var index101 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowValueList, row => row.Id, "RowValue");
        var index102 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.RowValueColumnValuesItemList, row => row.Id, "RowValueColumnValuesItem");
        var index103 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScalarExpressionList, row => row.Id, "ScalarExpression");
        var index104 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScalarSubqueryList, row => row.Id, "ScalarSubquery");
        var index105 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ScalarSubqueryQueryExpressionLinkList, row => row.Id, "ScalarSubqueryQueryExpressionLink");
        var index106 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectNameList, row => row.Id, "SchemaObjectName");
        var index107 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SchemaObjectNameBaseIdentifierLinkList, row => row.Id, "SchemaObjectNameBaseIdentifierLink");
        var index108 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedCaseExpressionList, row => row.Id, "SearchedCaseExpression");
        var index109 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedCaseExpressionWhenClausesItemList, row => row.Id, "SearchedCaseExpressionWhenClausesItem");
        var index110 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedWhenClauseList, row => row.Id, "SearchedWhenClause");
        var index111 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SearchedWhenClauseWhenExpressionLinkList, row => row.Id, "SearchedWhenClauseWhenExpressionLink");
        var index112 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectElementList, row => row.Id, "SelectElement");
        var index113 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectScalarExpressionList, row => row.Id, "SelectScalarExpression");
        var index114 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectScalarExpressionColumnNameLinkList, row => row.Id, "SelectScalarExpressionColumnNameLink");
        var index115 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectScalarExpressionExpressionLinkList, row => row.Id, "SelectScalarExpressionExpressionLink");
        var index116 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectStatementList, row => row.Id, "SelectStatement");
        var index117 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SelectStatementQueryExpressionLinkList, row => row.Id, "SelectStatementQueryExpressionLink");
        var index118 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.SqlDataTypeReferenceList, row => row.Id, "SqlDataTypeReference");
        var index119 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StatementWithCtesList, row => row.Id, "StatementWithCtes");
        var index120 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StatementWithCtesWithCtesLinkList, row => row.Id, "StatementWithCtesWithCtesLink");
        var index121 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.StringLiteralList, row => row.Id, "StringLiteral");
        var index122 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceList, row => row.Id, "TableReference");
        var index123 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasList, row => row.Id, "TableReferenceWithAlias");
        var index124 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasAliasLinkList, row => row.Id, "TableReferenceWithAliasAliasLink");
        var index125 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasAndColumnsList, row => row.Id, "TableReferenceWithAliasAndColumns");
        var index126 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TableReferenceWithAliasAndColumnsColumnsItemList, row => row.Id, "TableReferenceWithAliasAndColumnsColumnsItem");
        var index127 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TransformationList, row => row.Id, "Transformation");
        var index128 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryConvertCallList, row => row.Id, "TryConvertCall");
        var index129 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryConvertCallDataTypeLinkList, row => row.Id, "TryConvertCallDataTypeLink");
        var index130 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TryConvertCallParameterLinkList, row => row.Id, "TryConvertCallParameterLink");
        var index131 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.TSqlStatementList, row => row.Id, "TSqlStatement");
        var index132 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.UnqualifiedJoinList, row => row.Id, "UnqualifiedJoin");
        var index133 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.ValueExpressionList, row => row.Id, "ValueExpression");
        var index134 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WeaveList, row => row.Id, "Weave");
        var index135 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhenClauseList, row => row.Id, "WhenClause");
        var index136 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhenClauseThenExpressionLinkList, row => row.Id, "WhenClauseThenExpressionLink");
        var index137 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhereClauseList, row => row.Id, "WhereClause");
        var index138 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WhereClauseSearchConditionLinkList, row => row.Id, "WhereClauseSearchConditionLink");
        var index139 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WithCtesList, row => row.Id, "WithCtes");
        var index140 = global::Meta.TypedModels.TypedWorkspaceBindingValidation.Index(model.WithCtesCommonTableExpressionsItemList, row => row.Id, "WithCtesCommonTableExpressionsItem");
        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index0))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "BinaryQueryExpression.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryQueryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index1))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryQueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryQueryExpression, row.BinaryQueryExpression.Id, index0, "BinaryQueryExpressionFirstQueryExpressionLink.BinaryQueryExpression");
                target.RelationshipIds.Add("BinaryQueryExpressionId", row.BinaryQueryExpression.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "BinaryQueryExpressionFirstQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryQueryExpressionFirstQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index2))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryQueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BinaryQueryExpression, row.BinaryQueryExpression.Id, index0, "BinaryQueryExpressionSecondQueryExpressionLink.BinaryQueryExpression");
                target.RelationshipIds.Add("BinaryQueryExpressionId", row.BinaryQueryExpression.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "BinaryQueryExpressionSecondQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BinaryQueryExpressionSecondQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index3))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BinaryExpressionType is not null)
                target.Values.Add("BinaryExpressionType", row.BinaryExpressionType);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanBinaryExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanBinaryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index4))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanBinaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanBinaryExpression, row.BooleanBinaryExpression.Id, index3, "BooleanBinaryExpressionFirstExpressionLink.BooleanBinaryExpression");
                target.RelationshipIds.Add("BooleanBinaryExpressionId", row.BooleanBinaryExpression.Id);
            }

            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanBinaryExpressionFirstExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanBinaryExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index5))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanBinaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanBinaryExpression, row.BooleanBinaryExpression.Id, index3, "BooleanBinaryExpressionSecondExpressionLink.BooleanBinaryExpression");
                target.RelationshipIds.Add("BooleanBinaryExpressionId", row.BooleanBinaryExpression.Id);
            }

            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanBinaryExpressionSecondExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanBinaryExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index6))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ComparisonType is not null)
                target.Values.Add("ComparisonType", row.ComparisonType);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanComparisonExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanComparisonExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index7))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanComparisonExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanComparisonExpression, row.BooleanComparisonExpression.Id, index6, "BooleanComparisonExpressionFirstExpressionLink.BooleanComparisonExpression");
                target.RelationshipIds.Add("BooleanComparisonExpressionId", row.BooleanComparisonExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "BooleanComparisonExpressionFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanComparisonExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index8))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanComparisonExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanComparisonExpression, row.BooleanComparisonExpression.Id, index6, "BooleanComparisonExpressionSecondExpressionLink.BooleanComparisonExpression");
                target.RelationshipIds.Add("BooleanComparisonExpressionId", row.BooleanComparisonExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "BooleanComparisonExpressionSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanComparisonExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index9))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("BooleanExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index10))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IsNot is not null)
                target.Values.Add("IsNot", row.IsNot);
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanIsNullExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanIsNullExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index11))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanIsNullExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanIsNullExpression, row.BooleanIsNullExpression.Id, index10, "BooleanIsNullExpressionExpressionLink.BooleanIsNullExpression");
                target.RelationshipIds.Add("BooleanIsNullExpressionId", row.BooleanIsNullExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "BooleanIsNullExpressionExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanIsNullExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index12))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanNotExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanNotExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index13))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanNotExpressionExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.BooleanNotExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanNotExpression, row.BooleanNotExpression.Id, index12, "BooleanNotExpressionExpressionLink.BooleanNotExpression");
                target.RelationshipIds.Add("BooleanNotExpressionId", row.BooleanNotExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanNotExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index14))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanParenthesisExpression.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanParenthesisExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index15))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "BooleanParenthesisExpressionExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.BooleanParenthesisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanParenthesisExpression, row.BooleanParenthesisExpression.Id, index14, "BooleanParenthesisExpressionExpressionLink.BooleanParenthesisExpression");
                target.RelationshipIds.Add("BooleanParenthesisExpressionId", row.BooleanParenthesisExpression.Id);
            }

            instance.GetOrCreateEntityRecords("BooleanParenthesisExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index16))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "CaseExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CaseExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index17))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CaseExpression, row.CaseExpression.Id, index16, "CaseExpressionElseExpressionLink.CaseExpression");
                target.RelationshipIds.Add("CaseExpressionId", row.CaseExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "CaseExpressionElseExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CaseExpressionElseExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index18))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "CoalesceExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CoalesceExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index19))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.CoalesceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CoalesceExpression, row.CoalesceExpression.Id, index18, "CoalesceExpressionExpressionsItem.CoalesceExpression");
                target.RelationshipIds.Add("CoalesceExpressionId", row.CoalesceExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "CoalesceExpressionExpressionsItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CoalesceExpressionExpressionsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index20))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ColumnType is not null)
                target.Values.Add("ColumnType", row.ColumnType);
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "ColumnReferenceExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ColumnReferenceExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index21))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ColumnReferenceExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ColumnReferenceExpression, row.ColumnReferenceExpression.Id, index20, "ColumnReferenceExpressionMultiPartIdentifierLink.ColumnReferenceExpression");
                target.RelationshipIds.Add("ColumnReferenceExpressionId", row.ColumnReferenceExpression.Id);
            }

            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index71, "ColumnReferenceExpressionMultiPartIdentifierLink.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            instance.GetOrCreateEntityRecords("ColumnReferenceExpressionMultiPartIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index22))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("CommonTableExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index23))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CommonTableExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CommonTableExpression, row.CommonTableExpression.Id, index22, "CommonTableExpressionExpressionNameLink.CommonTableExpression");
                target.RelationshipIds.Add("CommonTableExpressionId", row.CommonTableExpression.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "CommonTableExpressionExpressionNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("CommonTableExpressionExpressionNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index24))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CommonTableExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CommonTableExpression, row.CommonTableExpression.Id, index22, "CommonTableExpressionQueryExpressionLink.CommonTableExpression");
                target.RelationshipIds.Add("CommonTableExpressionId", row.CommonTableExpression.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "CommonTableExpressionQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("CommonTableExpressionQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index25))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("DataTypeReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index26))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index25, "DataTypeReferenceNameLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index106, "DataTypeReferenceNameLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("DataTypeReferenceNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index27))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TargetModelName is not null)
                target.Values.Add("TargetModelName", row.TargetModelName);
            if (row.Weave is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Weave, row.Weave.Id, index134, "Direction.Weave");
                target.RelationshipIds.Add("WeaveId", row.Weave.Id);
            }

            instance.GetOrCreateEntityRecords("Direction").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index28))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Direction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Direction, row.Direction.Id, index27, "DirectionRelation.Direction");
                target.RelationshipIds.Add("DirectionId", row.Direction.Id);
            }

            if (row.SelectStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectStatement, row.SelectStatement.Id, index116, "DirectionRelation.SelectStatement");
                target.RelationshipIds.Add("SelectStatementId", row.SelectStatement.Id);
            }

            instance.GetOrCreateEntityRecords("DirectionRelation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index29))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Code is not null)
                target.Values.Add("Code", row.Code);
            if (row.Message is not null)
                target.Values.Add("Message", row.Message);
            if (row.Direction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Direction, row.Direction.Id, index27, "DirectionRequirement.Direction");
                target.RelationshipIds.Add("DirectionId", row.Direction.Id);
            }

            if (row.SelectStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectStatement, row.SelectStatement.Id, index116, "DirectionRequirement.SelectStatement");
                target.RelationshipIds.Add("SelectStatementId", row.SelectStatement.Id);
            }

            instance.GetOrCreateEntityRecords("DirectionRequirement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index30))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ModelName is not null)
                target.Values.Add("ModelName", row.ModelName);
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Direction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Direction, row.Direction.Id, index27, "DirectionSourceWorkspace.Direction");
                target.RelationshipIds.Add("DirectionId", row.Direction.Id);
            }

            instance.GetOrCreateEntityRecords("DirectionSourceWorkspace").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index31))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.Direction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Direction, row.Direction.Id, index27, "DirectionStringParameter.Direction");
                target.RelationshipIds.Add("DirectionId", row.Direction.Id);
            }

            instance.GetOrCreateEntityRecords("DirectionStringParameter").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index32))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "ExistsPredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ExistsPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index33))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExistsPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExistsPredicate, row.ExistsPredicate.Id, index32, "ExistsPredicateSubqueryLink.ExistsPredicate");
                target.RelationshipIds.Add("ExistsPredicateId", row.ExistsPredicate.Id);
            }

            if (row.ScalarSubquery is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarSubquery, row.ScalarSubquery.Id, index104, "ExistsPredicateSubqueryLink.ScalarSubquery");
                target.RelationshipIds.Add("ScalarSubqueryId", row.ScalarSubquery.Id);
            }

            instance.GetOrCreateEntityRecords("ExistsPredicateSubqueryLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index34))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index50, "ExpressionGroupingSpecification.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionGroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index35))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExpressionGroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExpressionGroupingSpecification, row.ExpressionGroupingSpecification.Id, index34, "ExpressionGroupingSpecificationExpressionLink.ExpressionGroupingSpecification");
                target.RelationshipIds.Add("ExpressionGroupingSpecificationId", row.ExpressionGroupingSpecification.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "ExpressionGroupingSpecificationExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionGroupingSpecificationExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index36))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SortOrder is not null)
                target.Values.Add("SortOrder", row.SortOrder);
            instance.GetOrCreateEntityRecords("ExpressionWithSortOrder").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index37))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ExpressionWithSortOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExpressionWithSortOrder, row.ExpressionWithSortOrder.Id, index36, "ExpressionWithSortOrderExpressionLink.ExpressionWithSortOrder");
                target.RelationshipIds.Add("ExpressionWithSortOrderId", row.ExpressionWithSortOrder.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "ExpressionWithSortOrderExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ExpressionWithSortOrderExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index38))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("FromClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index39))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.FromClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromClause, row.FromClause.Id, index38, "FromClauseTableReferencesItem.FromClause");
                target.RelationshipIds.Add("FromClauseId", row.FromClause.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index122, "FromClauseTableReferencesItem.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("FromClauseTableReferencesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index40))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "FunctionCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index41))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index40, "FunctionCallFunctionNameLink.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "FunctionCallFunctionNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallFunctionNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index42))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index40, "FunctionCallOverClauseLink.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index81, "FunctionCallOverClauseLink.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallOverClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index43))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index40, "FunctionCallParametersItem.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "FunctionCallParametersItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index44))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FunctionCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FunctionCall, row.FunctionCall.Id, index40, "FunctionCallWithinGroupOrderByClauseLink.FunctionCall");
                target.RelationshipIds.Add("FunctionCallId", row.FunctionCall.Id);
            }

            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index79, "FunctionCallWithinGroupOrderByClauseLink.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            instance.GetOrCreateEntityRecords("FunctionCallWithinGroupOrderByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index45))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index123, "GlobalFunctionTableReference.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("GlobalFunctionTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index46))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GlobalFunctionTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GlobalFunctionTableReference, row.GlobalFunctionTableReference.Id, index45, "GlobalFunctionTableReferenceNameLink.GlobalFunctionTableReference");
                target.RelationshipIds.Add("GlobalFunctionTableReferenceId", row.GlobalFunctionTableReference.Id);
            }

            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "GlobalFunctionTableReferenceNameLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            instance.GetOrCreateEntityRecords("GlobalFunctionTableReferenceNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index47))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.GlobalFunctionTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GlobalFunctionTableReference, row.GlobalFunctionTableReference.Id, index45, "GlobalFunctionTableReferenceParametersItem.GlobalFunctionTableReference");
                target.RelationshipIds.Add("GlobalFunctionTableReferenceId", row.GlobalFunctionTableReference.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "GlobalFunctionTableReferenceParametersItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("GlobalFunctionTableReferenceParametersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index48))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("GroupByClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index49))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.GroupByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupByClause, row.GroupByClause.Id, index48, "GroupByClauseGroupingSpecificationsItem.GroupByClause");
                target.RelationshipIds.Add("GroupByClauseId", row.GroupByClause.Id);
            }

            if (row.GroupingSpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupingSpecification, row.GroupingSpecification.Id, index50, "GroupByClauseGroupingSpecificationsItem.GroupingSpecification");
                target.RelationshipIds.Add("GroupingSpecificationId", row.GroupingSpecification.Id);
            }

            instance.GetOrCreateEntityRecords("GroupByClauseGroupingSpecificationsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index50))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("GroupingSpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index51))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QuoteType is not null)
                target.Values.Add("QuoteType", row.QuoteType);
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            instance.GetOrCreateEntityRecords("Identifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index52))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("IdentifierOrValueExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index53))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "IdentifierOrValueExpressionIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.IdentifierOrValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IdentifierOrValueExpression, row.IdentifierOrValueExpression.Id, index52, "IdentifierOrValueExpressionIdentifierLink.IdentifierOrValueExpression");
                target.RelationshipIds.Add("IdentifierOrValueExpressionId", row.IdentifierOrValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IdentifierOrValueExpressionIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index54))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "IIfCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index55))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IIfCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IIfCall, row.IIfCall.Id, index54, "IIfCallElseExpressionLink.IIfCall");
                target.RelationshipIds.Add("IIfCallId", row.IIfCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "IIfCallElseExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCallElseExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index56))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "IIfCallPredicateLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.IIfCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IIfCall, row.IIfCall.Id, index54, "IIfCallPredicateLink.IIfCall");
                target.RelationshipIds.Add("IIfCallId", row.IIfCall.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCallPredicateLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index57))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IIfCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IIfCall, row.IIfCall.Id, index54, "IIfCallThenExpressionLink.IIfCall");
                target.RelationshipIds.Add("IIfCallId", row.IIfCall.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "IIfCallThenExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("IIfCallThenExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index58))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index125, "InlineDerivedTable.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("InlineDerivedTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index59))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.InlineDerivedTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InlineDerivedTable, row.InlineDerivedTable.Id, index58, "InlineDerivedTableRowValuesItem.InlineDerivedTable");
                target.RelationshipIds.Add("InlineDerivedTableId", row.InlineDerivedTable.Id);
            }

            if (row.RowValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowValue, row.RowValue.Id, index101, "InlineDerivedTableRowValuesItem.RowValue");
                target.RelationshipIds.Add("RowValueId", row.RowValue.Id);
            }

            instance.GetOrCreateEntityRecords("InlineDerivedTableRowValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index60))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "InPredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("InPredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index61))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.InPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InPredicate, row.InPredicate.Id, index60, "InPredicateExpressionLink.InPredicate");
                target.RelationshipIds.Add("InPredicateId", row.InPredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "InPredicateExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("InPredicateExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index62))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.InPredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.InPredicate, row.InPredicate.Id, index60, "InPredicateValuesItem.InPredicate");
                target.RelationshipIds.Add("InPredicateId", row.InPredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "InPredicateValuesItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("InPredicateValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index63))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index70, "IntegerLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("IntegerLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index64))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index122, "JoinTableReference.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index65))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index64, "JoinTableReferenceFirstTableReferenceLink.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index122, "JoinTableReferenceFirstTableReferenceLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinTableReferenceFirstTableReferenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index66))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index64, "JoinTableReferenceSecondTableReferenceLink.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index122, "JoinTableReferenceSecondTableReferenceLink.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("JoinTableReferenceSecondTableReferenceLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index67))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "LikePredicate.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LikePredicate").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index68))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LikePredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LikePredicate, row.LikePredicate.Id, index67, "LikePredicateFirstExpressionLink.LikePredicate");
                target.RelationshipIds.Add("LikePredicateId", row.LikePredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "LikePredicateFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LikePredicateFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index69))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.LikePredicate is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.LikePredicate, row.LikePredicate.Id, index67, "LikePredicateSecondExpressionLink.LikePredicate");
                target.RelationshipIds.Add("LikePredicateId", row.LikePredicate.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "LikePredicateSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("LikePredicateSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index70))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Value is not null)
                target.Values.Add("Value", row.Value);
            if (row.ValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueExpression, row.ValueExpression.Id, index133, "Literal.ValueExpression");
                target.RelationshipIds.Add("ValueExpressionId", row.ValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("Literal").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index71))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("MultiPartIdentifier").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index72))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "MultiPartIdentifierIdentifiersItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index71, "MultiPartIdentifierIdentifiersItem.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            instance.GetOrCreateEntityRecords("MultiPartIdentifierIdentifiersItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index73))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index123, "NamedTableReference.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("NamedTableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index74))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NamedTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NamedTableReference, row.NamedTableReference.Id, index73, "NamedTableReferenceSchemaObjectLink.NamedTableReference");
                target.RelationshipIds.Add("NamedTableReferenceId", row.NamedTableReference.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index106, "NamedTableReferenceSchemaObjectLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("NamedTableReferenceSchemaObjectLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index75))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "NullIfExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("NullIfExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index76))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NullIfExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NullIfExpression, row.NullIfExpression.Id, index75, "NullIfExpressionFirstExpressionLink.NullIfExpression");
                target.RelationshipIds.Add("NullIfExpressionId", row.NullIfExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "NullIfExpressionFirstExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("NullIfExpressionFirstExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index77))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.NullIfExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.NullIfExpression, row.NullIfExpression.Id, index75, "NullIfExpressionSecondExpressionLink.NullIfExpression");
                target.RelationshipIds.Add("NullIfExpressionId", row.NullIfExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "NullIfExpressionSecondExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("NullIfExpressionSecondExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index78))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index70, "NullLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("NullLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index79))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("OrderByClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index80))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.ExpressionWithSortOrder is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ExpressionWithSortOrder, row.ExpressionWithSortOrder.Id, index36, "OrderByClauseOrderByElementsItem.ExpressionWithSortOrder");
                target.RelationshipIds.Add("ExpressionWithSortOrderId", row.ExpressionWithSortOrder.Id);
            }

            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index79, "OrderByClauseOrderByElementsItem.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            instance.GetOrCreateEntityRecords("OrderByClauseOrderByElementsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index81))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("OverClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index82))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.OrderByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OrderByClause, row.OrderByClause.Id, index79, "OverClauseOrderByClauseLink.OrderByClause");
                target.RelationshipIds.Add("OrderByClauseId", row.OrderByClause.Id);
            }

            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index81, "OverClauseOrderByClauseLink.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            instance.GetOrCreateEntityRecords("OverClauseOrderByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index83))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.OverClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.OverClause, row.OverClause.Id, index81, "OverClausePartitionsItem.OverClause");
                target.RelationshipIds.Add("OverClauseId", row.OverClause.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "OverClausePartitionsItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("OverClausePartitionsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index84))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index25, "ParameterizedDataTypeReference.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            instance.GetOrCreateEntityRecords("ParameterizedDataTypeReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index85))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Name is not null)
                target.Values.Add("Name", row.Name);
            if (row.ValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ValueExpression, row.ValueExpression.Id, index133, "ParameterReferenceExpression.ValueExpression");
                target.RelationshipIds.Add("ValueExpressionId", row.ValueExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParameterReferenceExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index86))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "ParenthesisExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParenthesisExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index87))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ParenthesisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParenthesisExpression, row.ParenthesisExpression.Id, index86, "ParenthesisExpressionExpressionLink.ParenthesisExpression");
                target.RelationshipIds.Add("ParenthesisExpressionId", row.ParenthesisExpression.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "ParenthesisExpressionExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ParenthesisExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index88))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "PrimaryExpression.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("PrimaryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index89))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QualifiedJoinType is not null)
                target.Values.Add("QualifiedJoinType", row.QualifiedJoinType);
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index64, "QualifiedJoin.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("QualifiedJoin").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index90))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "QualifiedJoinSearchConditionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.QualifiedJoin is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QualifiedJoin, row.QualifiedJoin.Id, index89, "QualifiedJoinSearchConditionLink.QualifiedJoin");
                target.RelationshipIds.Add("QualifiedJoinId", row.QualifiedJoin.Id);
            }

            instance.GetOrCreateEntityRecords("QualifiedJoinSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index91))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index125, "QueryDerivedTable.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("QueryDerivedTable").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index92))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryDerivedTable is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryDerivedTable, row.QueryDerivedTable.Id, index91, "QueryDerivedTableQueryExpressionLink.QueryDerivedTable");
                target.RelationshipIds.Add("QueryDerivedTableId", row.QueryDerivedTable.Id);
            }

            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "QueryDerivedTableQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryDerivedTableQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index93))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("QueryExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index94))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "QueryParenthesisExpression.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryParenthesisExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index95))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "QueryParenthesisExpressionQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            if (row.QueryParenthesisExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryParenthesisExpression, row.QueryParenthesisExpression.Id, index94, "QueryParenthesisExpressionQueryExpressionLink.QueryParenthesisExpression");
                target.RelationshipIds.Add("QueryParenthesisExpressionId", row.QueryParenthesisExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QueryParenthesisExpressionQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index96))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UniqueRowFilter is not null)
                target.Values.Add("UniqueRowFilter", row.UniqueRowFilter);
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "QuerySpecification.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecification").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index97))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.FromClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.FromClause, row.FromClause.Id, index38, "QuerySpecificationFromClauseLink.FromClause");
                target.RelationshipIds.Add("FromClauseId", row.FromClause.Id);
            }

            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index96, "QuerySpecificationFromClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationFromClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index98))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.GroupByClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.GroupByClause, row.GroupByClause.Id, index48, "QuerySpecificationGroupByClauseLink.GroupByClause");
                target.RelationshipIds.Add("GroupByClauseId", row.GroupByClause.Id);
            }

            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index96, "QuerySpecificationGroupByClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationGroupByClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index99))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index96, "QuerySpecificationSelectElementsItem.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            if (row.SelectElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectElement, row.SelectElement.Id, index112, "QuerySpecificationSelectElementsItem.SelectElement");
                target.RelationshipIds.Add("SelectElementId", row.SelectElement.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationSelectElementsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index100))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QuerySpecification is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QuerySpecification, row.QuerySpecification.Id, index96, "QuerySpecificationWhereClauseLink.QuerySpecification");
                target.RelationshipIds.Add("QuerySpecificationId", row.QuerySpecification.Id);
            }

            if (row.WhereClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhereClause, row.WhereClause.Id, index137, "QuerySpecificationWhereClauseLink.WhereClause");
                target.RelationshipIds.Add("WhereClauseId", row.WhereClause.Id);
            }

            instance.GetOrCreateEntityRecords("QuerySpecificationWhereClauseLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index101))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("RowValue").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index102))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.RowValue is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.RowValue, row.RowValue.Id, index101, "RowValueColumnValuesItem.RowValue");
                target.RelationshipIds.Add("RowValueId", row.RowValue.Id);
            }

            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "RowValueColumnValuesItem.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("RowValueColumnValuesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index103))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("ScalarExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index104))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "ScalarSubquery.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ScalarSubquery").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index105))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "ScalarSubqueryQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            if (row.ScalarSubquery is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarSubquery, row.ScalarSubquery.Id, index104, "ScalarSubqueryQueryExpressionLink.ScalarSubquery");
                target.RelationshipIds.Add("ScalarSubqueryId", row.ScalarSubquery.Id);
            }

            instance.GetOrCreateEntityRecords("ScalarSubqueryQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index106))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.MultiPartIdentifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.MultiPartIdentifier, row.MultiPartIdentifier.Id, index71, "SchemaObjectName.MultiPartIdentifier");
                target.RelationshipIds.Add("MultiPartIdentifierId", row.MultiPartIdentifier.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectName").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index107))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "SchemaObjectNameBaseIdentifierLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.SchemaObjectName is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SchemaObjectName, row.SchemaObjectName.Id, index106, "SchemaObjectNameBaseIdentifierLink.SchemaObjectName");
                target.RelationshipIds.Add("SchemaObjectNameId", row.SchemaObjectName.Id);
            }

            instance.GetOrCreateEntityRecords("SchemaObjectNameBaseIdentifierLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index108))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.CaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CaseExpression, row.CaseExpression.Id, index16, "SearchedCaseExpression.CaseExpression");
                target.RelationshipIds.Add("CaseExpressionId", row.CaseExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedCaseExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index109))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.SearchedCaseExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SearchedCaseExpression, row.SearchedCaseExpression.Id, index108, "SearchedCaseExpressionWhenClausesItem.SearchedCaseExpression");
                target.RelationshipIds.Add("SearchedCaseExpressionId", row.SearchedCaseExpression.Id);
            }

            if (row.SearchedWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SearchedWhenClause, row.SearchedWhenClause.Id, index110, "SearchedCaseExpressionWhenClausesItem.SearchedWhenClause");
                target.RelationshipIds.Add("SearchedWhenClauseId", row.SearchedWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedCaseExpressionWhenClausesItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index110))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.WhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenClause, row.WhenClause.Id, index135, "SearchedWhenClause.WhenClause");
                target.RelationshipIds.Add("WhenClauseId", row.WhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedWhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index111))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "SearchedWhenClauseWhenExpressionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.SearchedWhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SearchedWhenClause, row.SearchedWhenClause.Id, index110, "SearchedWhenClauseWhenExpressionLink.SearchedWhenClause");
                target.RelationshipIds.Add("SearchedWhenClauseId", row.SearchedWhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("SearchedWhenClauseWhenExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index112))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("SelectElement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index113))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SelectElement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectElement, row.SelectElement.Id, index112, "SelectScalarExpression.SelectElement");
                target.RelationshipIds.Add("SelectElementId", row.SelectElement.Id);
            }

            instance.GetOrCreateEntityRecords("SelectScalarExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index114))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.IdentifierOrValueExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.IdentifierOrValueExpression, row.IdentifierOrValueExpression.Id, index52, "SelectScalarExpressionColumnNameLink.IdentifierOrValueExpression");
                target.RelationshipIds.Add("IdentifierOrValueExpressionId", row.IdentifierOrValueExpression.Id);
            }

            if (row.SelectScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectScalarExpression, row.SelectScalarExpression.Id, index113, "SelectScalarExpressionColumnNameLink.SelectScalarExpression");
                target.RelationshipIds.Add("SelectScalarExpressionId", row.SelectScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SelectScalarExpressionColumnNameLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index115))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "SelectScalarExpressionExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.SelectScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectScalarExpression, row.SelectScalarExpression.Id, index113, "SelectScalarExpressionExpressionLink.SelectScalarExpression");
                target.RelationshipIds.Add("SelectScalarExpressionId", row.SelectScalarExpression.Id);
            }

            instance.GetOrCreateEntityRecords("SelectScalarExpressionExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index116))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtes is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtes, row.StatementWithCtes.Id, index119, "SelectStatement.StatementWithCtes");
                target.RelationshipIds.Add("StatementWithCtesId", row.StatementWithCtes.Id);
            }

            instance.GetOrCreateEntityRecords("SelectStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index117))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.QueryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.QueryExpression, row.QueryExpression.Id, index93, "SelectStatementQueryExpressionLink.QueryExpression");
                target.RelationshipIds.Add("QueryExpressionId", row.QueryExpression.Id);
            }

            if (row.SelectStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectStatement, row.SelectStatement.Id, index116, "SelectStatementQueryExpressionLink.SelectStatement");
                target.RelationshipIds.Add("SelectStatementId", row.SelectStatement.Id);
            }

            instance.GetOrCreateEntityRecords("SelectStatementQueryExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index118))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.SqlDataTypeOption is not null)
                target.Values.Add("SqlDataTypeOption", row.SqlDataTypeOption);
            if (row.ParameterizedDataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ParameterizedDataTypeReference, row.ParameterizedDataTypeReference.Id, index84, "SqlDataTypeReference.ParameterizedDataTypeReference");
                target.RelationshipIds.Add("ParameterizedDataTypeReferenceId", row.ParameterizedDataTypeReference.Id);
            }

            instance.GetOrCreateEntityRecords("SqlDataTypeReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index119))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TSqlStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TSqlStatement, row.TSqlStatement.Id, index131, "StatementWithCtes.TSqlStatement");
                target.RelationshipIds.Add("TSqlStatementId", row.TSqlStatement.Id);
            }

            instance.GetOrCreateEntityRecords("StatementWithCtes").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index120))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.StatementWithCtes is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.StatementWithCtes, row.StatementWithCtes.Id, index119, "StatementWithCtesWithCtesLink.StatementWithCtes");
                target.RelationshipIds.Add("StatementWithCtesId", row.StatementWithCtes.Id);
            }

            if (row.WithCtes is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WithCtes, row.WithCtes.Id, index139, "StatementWithCtesWithCtesLink.WithCtes");
                target.RelationshipIds.Add("WithCtesId", row.WithCtes.Id);
            }

            instance.GetOrCreateEntityRecords("StatementWithCtesWithCtesLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index121))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Literal is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Literal, row.Literal.Id, index70, "StringLiteral.Literal");
                target.RelationshipIds.Add("LiteralId", row.Literal.Id);
            }

            instance.GetOrCreateEntityRecords("StringLiteral").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index122))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("TableReference").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index123))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReference, row.TableReference.Id, index122, "TableReferenceWithAlias.TableReference");
                target.RelationshipIds.Add("TableReferenceId", row.TableReference.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAlias").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index124))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "TableReferenceWithAliasAliasLink.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index123, "TableReferenceWithAliasAliasLink.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAliasAliasLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index125))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TableReferenceWithAlias is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAlias, row.TableReferenceWithAlias.Id, index123, "TableReferenceWithAliasAndColumns.TableReferenceWithAlias");
                target.RelationshipIds.Add("TableReferenceWithAliasId", row.TableReferenceWithAlias.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAliasAndColumns").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index126))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.Identifier is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Identifier, row.Identifier.Id, index51, "TableReferenceWithAliasAndColumnsColumnsItem.Identifier");
                target.RelationshipIds.Add("IdentifierId", row.Identifier.Id);
            }

            if (row.TableReferenceWithAliasAndColumns is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TableReferenceWithAliasAndColumns, row.TableReferenceWithAliasAndColumns.Id, index125, "TableReferenceWithAliasAndColumnsColumnsItem.TableReferenceWithAliasAndColumns");
                target.RelationshipIds.Add("TableReferenceWithAliasAndColumnsId", row.TableReferenceWithAliasAndColumns.Id);
            }

            instance.GetOrCreateEntityRecords("TableReferenceWithAliasAndColumnsColumnsItem").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index127))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.TargetEntityName is not null)
                target.Values.Add("TargetEntityName", row.TargetEntityName);
            if (row.Direction is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.Direction, row.Direction.Id, index27, "Transformation.Direction");
                target.RelationshipIds.Add("DirectionId", row.Direction.Id);
            }

            if (row.SelectStatement is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.SelectStatement, row.SelectStatement.Id, index116, "Transformation.SelectStatement");
                target.RelationshipIds.Add("SelectStatementId", row.SelectStatement.Id);
            }

            instance.GetOrCreateEntityRecords("Transformation").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index128))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "TryConvertCall.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("TryConvertCall").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index129))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.DataTypeReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.DataTypeReference, row.DataTypeReference.Id, index25, "TryConvertCallDataTypeLink.DataTypeReference");
                target.RelationshipIds.Add("DataTypeReferenceId", row.DataTypeReference.Id);
            }

            if (row.TryConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryConvertCall, row.TryConvertCall.Id, index128, "TryConvertCallDataTypeLink.TryConvertCall");
                target.RelationshipIds.Add("TryConvertCallId", row.TryConvertCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryConvertCallDataTypeLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index130))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "TryConvertCallParameterLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.TryConvertCall is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.TryConvertCall, row.TryConvertCall.Id, index128, "TryConvertCallParameterLink.TryConvertCall");
                target.RelationshipIds.Add("TryConvertCallId", row.TryConvertCall.Id);
            }

            instance.GetOrCreateEntityRecords("TryConvertCallParameterLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index131))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("TSqlStatement").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index132))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.UnqualifiedJoinType is not null)
                target.Values.Add("UnqualifiedJoinType", row.UnqualifiedJoinType);
            if (row.JoinTableReference is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.JoinTableReference, row.JoinTableReference.Id, index64, "UnqualifiedJoin.JoinTableReference");
                target.RelationshipIds.Add("JoinTableReferenceId", row.JoinTableReference.Id);
            }

            instance.GetOrCreateEntityRecords("UnqualifiedJoin").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index133))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.PrimaryExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.PrimaryExpression, row.PrimaryExpression.Id, index88, "ValueExpression.PrimaryExpression");
                target.RelationshipIds.Add("PrimaryExpressionId", row.PrimaryExpression.Id);
            }

            instance.GetOrCreateEntityRecords("ValueExpression").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index134))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("Weave").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index135))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WhenClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index136))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.ScalarExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.ScalarExpression, row.ScalarExpression.Id, index103, "WhenClauseThenExpressionLink.ScalarExpression");
                target.RelationshipIds.Add("ScalarExpressionId", row.ScalarExpression.Id);
            }

            if (row.WhenClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhenClause, row.WhenClause.Id, index135, "WhenClauseThenExpressionLink.WhenClause");
                target.RelationshipIds.Add("WhenClauseId", row.WhenClause.Id);
            }

            instance.GetOrCreateEntityRecords("WhenClauseThenExpressionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index137))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WhereClause").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index138))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.BooleanExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.BooleanExpression, row.BooleanExpression.Id, index9, "WhereClauseSearchConditionLink.BooleanExpression");
                target.RelationshipIds.Add("BooleanExpressionId", row.BooleanExpression.Id);
            }

            if (row.WhereClause is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WhereClause, row.WhereClause.Id, index137, "WhereClauseSearchConditionLink.WhereClause");
                target.RelationshipIds.Add("WhereClauseId", row.WhereClause.Id);
            }

            instance.GetOrCreateEntityRecords("WhereClauseSearchConditionLink").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index139))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            instance.GetOrCreateEntityRecords("WithCtes").Add(target);
        }

        foreach (var row in global::Meta.TypedModels.TypedWorkspaceBindingValidation.Ordered(index140))
        {
            var target = new global::Meta.Operations.Domain.GenericRecord
            {
                Id = row.Id
            };
            if (row.Ordinal is not null)
                target.Values.Add("Ordinal", row.Ordinal);
            if (row.CommonTableExpression is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.CommonTableExpression, row.CommonTableExpression.Id, index22, "WithCtesCommonTableExpressionsItem.CommonTableExpression");
                target.RelationshipIds.Add("CommonTableExpressionId", row.CommonTableExpression.Id);
            }

            if (row.WithCtes is not null)
            {
                global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireCanonical(row.WithCtes, row.WithCtes.Id, index139, "WithCtesCommonTableExpressionsItem.WithCtes");
                target.RelationshipIds.Add("WithCtesId", row.WithCtes.Id);
            }

            instance.GetOrCreateEntityRecords("WithCtesCommonTableExpressionsItem").Add(target);
        }

        var state = new global::Meta.Operations.Domain.InMemoryWorkspace(contract.Clone(), instance);
        global::Meta.TypedModels.TypedWorkspaceBindingValidation.RequireValid(state);
        return state;
    }
}