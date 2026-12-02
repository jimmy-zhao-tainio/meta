using System.Security.Cryptography;
using System.Text;
using Meta.Operations.Domain;

namespace Meta.Surfaces.Sql;

internal static class SqlWorkspaceContract
{
    public const string Schema = "dbo";

    public const string CaseInsensitiveCollation =
        "Latin1_General_100_CI_AS_SC";

    public const string PropertySqlType = "NVARCHAR(MAX)";
    public const string IdentityCollation = "Latin1_General_100_BIN2";
    public const string IdentitySqlType = "NVARCHAR(MAX) COLLATE " + IdentityCollation;
    // BIN2 still pads trailing U+0020 for string equality. Excluding these on
    // the parent key makes joins on visible IDs agree with the digest FK.
    public const string IdentityCheckExpression =
        "DATALENGTH([Id]) > 0 AND DATALENGTH([Id]) = DATALENGTH(RTRIM([Id]))";
    public const string IndexedColumnSetOptions =
        "SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON; SET NUMERIC_ROUNDABORT OFF;";

    public const string LogicalModelNameProperty = "Meta.ModelName";

    public static string KeyColumn(string logicalColumn)
    {
        // '$' is outside Meta's structural-name alphabet. Keep even a
        // 128-character logical FK name within SQL Server's identifier limit.
        if (logicalColumn.Length < MetaName.MaximumLength)
        {
            return "$" + logicalColumn;
        }
        return "$" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(logicalColumn.ToUpperInvariant())));
    }

    public static string KeyExpression(string sqlOperand) =>
        $"CONVERT(binary(32), HASHBYTES('SHA2_256', {sqlOperand}))";
}
