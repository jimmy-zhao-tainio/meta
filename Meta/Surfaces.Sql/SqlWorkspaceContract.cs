using Meta.Operations.Domain;

namespace Meta.Surfaces.Sql;

internal static class SqlWorkspaceContract
{
    public const string Schema = "dbo";

    public const string IdentityCollation =
        "Latin1_General_100_BIN2";

    public const string PropertySqlType = "NVARCHAR(MAX)";
    public const int MaximumIdentityLength = 450;

    public const string LogicalModelNameProperty = "Meta.ModelName";

    public static string IdentitySqlType { get; } =
        $"NVARCHAR({MaximumIdentityLength}) COLLATE {IdentityCollation}";

    public static string RequireIdentity(string value, string description)
    {
        MetaIdentity.Require(value, description);
        if (value.Length > MaximumIdentityLength)
        {
            throw new InvalidOperationException(
                $"{description} SQL workspace record identities cannot exceed {MaximumIdentityLength} UTF-16 code units.");
        }

        return value;
    }
}
