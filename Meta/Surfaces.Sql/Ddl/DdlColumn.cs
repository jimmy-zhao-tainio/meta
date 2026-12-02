namespace Meta.Surfaces.Sql.Ddl;

public sealed class DdlColumn
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsNullable { get; set; }
    public string? PersistedExpression { get; set; }
    public string? CheckExpression { get; set; }
}
