namespace MetaWeaveScript.Execution;

internal sealed partial class MetaWeaveScriptExecutionSession
{
    private readonly Dictionary<string, ExistsPlan> existsPlans = new(StringComparer.Ordinal);
    private readonly HashSet<string> shortCircuitOperators = new(StringComparer.Ordinal);
    private readonly Dictionary<(RuntimeRowset, int), MetaWeaveScriptValueKind?> columnKinds = [];

    private RuntimeResolvedColumnReference? TryGetResolvedColumn(ScalarExpression expression) =>
        TryGetDirectColumnReference(expression) is { } column
            ? resolvedColumns.GetValueOrDefault(column.Id)
            : null;

    private bool IsSimpleProjection(ScalarExpression expression) =>
        TryGetResolvedColumn(expression) is not null || LiteralKind(expression).HasValue;

    private MetaWeaveScriptValueKind? LiteralKind(ScalarExpression expression)
    {
        var primary = navigator.TrySubtype<PrimaryExpression>(expression.Id);
        var value = primary is null ? null : navigator.TrySubtype<ValueExpression>(primary.Id);
        var literal = value is null ? null : navigator.TrySubtype<Literal>(value.Id);
        if (literal is null)
        {
            return null;
        }

        if (navigator.TrySubtype<StringLiteral>(literal.Id) is not null)
        {
            return MetaWeaveScriptValueKind.String;
        }

        if (navigator.TrySubtype<NullLiteral>(literal.Id) is not null)
        {
            return MetaWeaveScriptValueKind.Null;
        }

        return TryGetIntegerLiteralValue(expression).HasValue ? MetaWeaveScriptValueKind.Integer : null;
    }

    // Hash equality alone would silently turn a comparison between unlike kinds
    // into a miss. Only skip evaluations proven safe for the entire input.
    private int? SafeComparisonDepth(
        BooleanComparisonExpression comparison,
        ScalarExpression left,
        ScalarExpression right,
        RuntimeFrame frame)
    {
        if (comparison.ComparisonType is not ("Equals" or "NotEqualToBrackets" or
            "GreaterThan" or "GreaterThanOrEqualTo" or "LessThan" or "LessThanOrEqualTo"))
        {
            return null;
        }

        var first = TryGetResolvedColumn(left);
        var second = TryGetResolvedColumn(right);
        var leftKind = first is null ? LiteralKind(left) : ColumnKind(first, frame);
        var rightKind = second is null ? LiteralKind(right) : ColumnKind(second, frame);
        if (!leftKind.HasValue || !rightKind.HasValue ||
            (leftKind != rightKind && leftKind != MetaWeaveScriptValueKind.Null && rightKind != MetaWeaveScriptValueKind.Null))
        {
            return null;
        }

        return Math.Max(first?.ScopeDepth ?? 0, second?.ScopeDepth ?? 0);
    }

    private MetaWeaveScriptValueKind? ColumnKind(RuntimeResolvedColumnReference column, RuntimeFrame frame)
    {
        for (var depth = 0; depth < column.ScopeDepth; depth++)
        {
            frame = frame.Parent!;
        }

        var rows = frame.Local.Sources[column.SourceName].Shape.StableRows;
        if (rows is null)
        {
            return null;
        }

        var key = (rows, column.ColumnOrdinal);
        if (columnKinds.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var kind = MetaWeaveScriptValueKind.Null;
        foreach (var row in rows.Rows)
        {
            var value = row.Values[column.ColumnOrdinal];
            if (value.IsNull)
            {
                continue;
            }

            if (kind != MetaWeaveScriptValueKind.Null && kind != value.Kind)
            {
                return columnKinds[key] = null;
            }

            kind = value.Kind;
        }

        return columnKinds[key] = kind;
    }

    private ExistsPlan PrepareExists(IReadOnlyList<RuntimeLocalRow> rows, BooleanExpression? predicate, bool invariant)
    {
        var keys = new List<CorrelationKey>();
        var filters = new List<BooleanExpression>();
        if (predicate is not null)
        {
            CollectConjuncts(predicate);
        }

        return new ExistsPlan(rows, keys, filters, invariant);

        void CollectConjuncts(BooleanExpression expression)
        {
            if (navigator.TrySubtype<BooleanParenthesisExpression>(expression.Id) is { } parenthesis)
            {
                CollectConjuncts(navigator.RequireOwnerLink<BooleanParenthesisExpressionExpressionLink>(
                    parenthesis.Id, "BooleanParenthesisExpression.Expression").BooleanExpression);
                return;
            }

            if (navigator.TrySubtype<BooleanBinaryExpression>(expression.Id) is { BinaryExpressionType: "And" } conjunction)
            {
                CollectConjuncts(navigator.RequireOwnerLink<BooleanBinaryExpressionFirstExpressionLink>(
                    conjunction.Id, "BooleanBinaryExpression.FirstExpression").BooleanExpression);
                CollectConjuncts(navigator.RequireOwnerLink<BooleanBinaryExpressionSecondExpressionLink>(
                    conjunction.Id, "BooleanBinaryExpression.SecondExpression").BooleanExpression);
                return;
            }

            if (navigator.TrySubtype<BooleanComparisonExpression>(expression.Id) is { ComparisonType: "Equals" } comparison)
            {
                var left = TryGetResolvedColumn(navigator.RequireOwnerLink<BooleanComparisonExpressionFirstExpressionLink>(
                    comparison.Id, "BooleanComparisonExpression.FirstExpression").ScalarExpression);
                var right = TryGetResolvedColumn(navigator.RequireOwnerLink<BooleanComparisonExpressionSecondExpressionLink>(
                    comparison.Id, "BooleanComparisonExpression.SecondExpression").ScalarExpression);
                if (right is { ScopeDepth: 0 } && left is { ScopeDepth: > 0 })
                {
                    (left, right) = (right, left);
                }

                if (left is { ScopeDepth: 0 } && right is { ScopeDepth: > 0 })
                {
                    keys.Add(new CorrelationKey(left, right with { ScopeDepth = right.ScopeDepth - 1 }, comparison.Id));
                    return;
                }
            }

            filters.Add(expression);
        }
    }

    private sealed record CorrelationKey(
        RuntimeResolvedColumnReference Local,
        RuntimeResolvedColumnReference Outer,
        string SyntaxId);

    private sealed class ExistsPlan(
        IReadOnlyList<RuntimeLocalRow> rows,
        IReadOnlyList<CorrelationKey> keys,
        IReadOnlyList<BooleanExpression> filters,
        bool invariant)
    {
        private Dictionary<RuntimeRow, List<RuntimeLocalRow>>? index;
        private bool? invariantResult;

        public bool Matches(MetaWeaveScriptExecutionSession session, RuntimeEvaluationContext context)
        {
            if (rows.Count == 0)
            {
                return false;
            }

            if (invariant)
            {
                return invariantResult ??= AnyMatch(rows, session, context);
            }

            if (keys.Count == 0)
            {
                return AnyMatch(rows, session, context);
            }

            var values = new MetaWeaveScriptValue[keys.Count];
            for (var i = 0; i < keys.Count; i++)
            {
                values[i] = ReadResolvedColumn(keys[i].Outer, context.Frame, keys[i].SyntaxId);
                if (values[i].IsNull)
                {
                    return false;
                }
            }

            index ??= BuildIndex();
            return index.TryGetValue(new RuntimeRow(values), out var matches) && AnyMatch(matches, session, context);
        }

        private Dictionary<RuntimeRow, List<RuntimeLocalRow>> BuildIndex()
        {
            var result = new Dictionary<RuntimeRow, List<RuntimeLocalRow>>(RuntimeRowEqualityComparer.Instance);
            foreach (var row in rows)
            {
                var values = new MetaWeaveScriptValue[keys.Count];
                for (var i = 0; i < keys.Count; i++)
                {
                    values[i] = ReadLocalColumn(row, keys[i].Local, keys[i].SyntaxId);
                }

                if (Array.Exists(values, static value => value.IsNull))
                {
                    continue;
                }

                var key = new RuntimeRow(values);
                if (!result.TryGetValue(key, out var bucket))
                {
                    bucket = [];
                    result.Add(key, bucket);
                }

                bucket.Add(row);
            }

            return result;
        }

        private bool AnyMatch(
            IReadOnlyList<RuntimeLocalRow> candidates,
            MetaWeaveScriptExecutionSession session,
            RuntimeEvaluationContext context)
        {
            if (filters.Count == 0)
            {
                return candidates.Count != 0;
            }

            foreach (var row in candidates)
            {
                var inner = new RuntimeEvaluationContext(
                    new RuntimeFrame(row, context.Frame),
                    context.VisibleCommonTableExpressionOrdinal);
                if (PassesFilters(session, inner))
                {
                    return true;
                }
            }

            return false;
        }

        private bool PassesFilters(MetaWeaveScriptExecutionSession session, RuntimeEvaluationContext context)
        {
            for (var i = 0; i < filters.Count; i++)
            {
                if (session.EvaluateBooleanExpression(filters[i], context) != RuntimeTruth.True)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
