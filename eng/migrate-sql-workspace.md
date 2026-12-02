# Copying a legacy SQL workspace

The `554c4b5` CLI reads the SQL workspace format with `nvarchar(450)` primary and foreign keys. Use it to take an XML snapshot, then use the current CLI to create a fresh SQL database from the snapshot. Keep the original database and descriptor until the copy has been verified.

For a database created by the intermediate exact-ordinal build (`498393d`, `Latin1_General_100_BIN2` text keys), use that build as `$oldMeta`. Its native relationship columns already require the target's casing.

1. Stop edits for the snapshot interval. Run `eng/sql-identity-reference-audit.sql` against the source database. It lists each referencing record, the stored reference spelling, and the target record spelling. It assumes the `dbo` workspace schema. Adjust `@schema` when importing a different source schema.
2. Set `META_OLD_SQL` and `META_NEW_SQL` in the environment to the source and destination connection strings. The destination must be a **new database** whose name matches the input model name at creation. Keep the two executable paths distinct.
3. Use new paths for the XML snapshot, SQL descriptor, and readback. Run each command after its predecessor succeeds.

```powershell
& $oldMeta import sql dbo --connection-env META_OLD_SQL --output-xml .\snapshot
& $newMeta create --source-workspace .\snapshot --with-instances --sql .\new-sql --connection-env META_NEW_SQL
& $newMeta create --source-workspace .\new-sql --with-instances --xml .\readback
```

The old import resolves each FK using its existing relationship. For example, a stored `ROOT` pointing to an authored `Root` becomes `Root` in the snapshot. Review the audit results before accepting this spelling change. The new representation compares record identities exactly, including case.

To keep both databases on one server when the source occupies the model's name, create the destination under a fresh physical name. In place of the second command above, run these four commands. Substitute the original logical model name for `Sales` and the fresh destination catalog for `SalesNext`. The two model renames act on staging and the new descriptor, leaving the source database intact.

```powershell
& $newMeta create --xml .\staging --source-workspace .\snapshot --with-instances
& $newMeta model rename-model Sales SalesNext --workspace .\staging
& $newMeta create --sql .\new-sql --connection-env META_NEW_SQL --source-workspace .\staging --with-instances
& $newMeta model rename-model SalesNext Sales --workspace .\new-sql
```

Verify the snapshot and readback. The following comparison checks the same file set and bytes for the generated model and instance XML. Run it immediately after creating the snapshot and readback with the commands above.

```powershell
function Get-XmlFingerprint($path) {
    $root = (Resolve-Path -LiteralPath $path).Path
    Get-ChildItem -LiteralPath $root -Recurse -File -Filter '*.xml' |
        Sort-Object FullName |
        ForEach-Object {
            $_.FullName.Substring($root.Length + 1) + ' ' + (Get-FileHash -LiteralPath $_.FullName).Hash
        }
}
$differences = Compare-Object @(Get-XmlFingerprint .\snapshot) @(Get-XmlFingerprint .\readback) -CaseSensitive
if ($differences) { $differences; throw 'Inspect the differing model or instance XML before switching.' }
```

The comparison also reports differences in XML formatting and row ordering. For those cases verify the exact model definitions, record IDs, values, and relationship targets before selecting the new descriptor. Retain the source backup and original descriptor for rollback.

## Editing the new workspace in SQL

Write the complete Unicode string to `Id` or to the relationship column, for example `ParentId`. Use Unicode parameters or `N'Månad'` literals. Exact case and Unicode composition matter. Read and join those columns directly. SQL Server maintains the persisted 32-byte SHA-256 columns and enforces the foreign keys. A query that needs the physical index can join `child.[$ParentId] = parent.[$Id]`. Referential integrity assumes distinct IDs have distinct SHA-256 digests.

Meta sets the required session options when opening a SQL workspace. A separate editing client can use the same settings.

```sql
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
```

Use valid Meta IDs for direct edits. SQL rejects an empty primary ID or one ending in a space. Meta also checks leading and trailing whitespace, control characters and malformed Unicode on read. Long keys require a server that accepts more than 8,000 input bytes for `HASHBYTES`. Microsoft documents that limit for SQL Server 2014 and earlier. [HASHBYTES documentation](https://learn.microsoft.com/en-us/sql/t-sql/functions/hashbytes-transact-sql)
