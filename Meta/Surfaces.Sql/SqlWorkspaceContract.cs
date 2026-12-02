using Meta.Operations.Domain;

namespace Meta.Surfaces.Sql;

internal static class SqlWorkspaceContract
{
    public const string Schema = "dbo";

    public const string CaseInsensitiveCollation =
        "Latin1_General_100_CI_AS_SC";

    public const string PropertySqlType = "NVARCHAR(MAX)";
    public const int MaximumIdentityLength = 450;

    public const string LogicalModelNameProperty = "Meta.ModelName";

    public static string IdentitySqlType { get; } =
        $"NVARCHAR({MaximumIdentityLength}) COLLATE {CaseInsensitiveCollation}";

    public static string RequireIdentity(string value, string description)
    {
        MetaIdentity.Require(value, description);
        if (value.Length > MaximumIdentityLength)
        {
            throw new InvalidOperationException(
                $"{description} SQL workspace record identities cannot exceed {MaximumIdentityLength} UTF-16 code units.");
        }

        // The text PK and FKs use a linguistic collation. Beyond ASCII it can
        // equate two IDs which the workspace's ordinal comparer distinguishes.
        if (!System.Text.Ascii.IsValid(value))
        {
            throw new InvalidOperationException(
                $"{description} The SQL workspace's {CaseInsensitiveCollation} text keys support only ASCII record identities.");
        }

        return value;
    }
}
