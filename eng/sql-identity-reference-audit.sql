-- Run against the legacy Meta SQL source before copying it. One output row
-- identifies a stored FK spelling that differs from its referenced record Id.
SET NOCOUNT ON;
DECLARE @schema sysname = N'dbo';
CREATE TABLE #spellings (
    SourceEntity sysname, SourceId nvarchar(450), RelationshipColumn sysname,
    StoredReference nvarchar(450), TargetEntity sysname, TargetId nvarchar(450)
);

DECLARE @source sysname, @column sysname, @target sysname, @sql nvarchar(max);
DECLARE relationships CURSOR LOCAL FAST_FORWARD FOR
    SELECT child.name, childColumn.name, parent.name
    FROM sys.foreign_key_columns AS fk
    JOIN sys.tables AS child ON child.object_id = fk.parent_object_id
    JOIN sys.tables AS parent ON parent.object_id = fk.referenced_object_id
    JOIN sys.columns AS childColumn ON childColumn.object_id = child.object_id
        AND childColumn.column_id = fk.parent_column_id
    JOIN sys.columns AS parentColumn ON parentColumn.object_id = parent.object_id
        AND parentColumn.column_id = fk.referenced_column_id
    WHERE child.schema_id = SCHEMA_ID(@schema) AND parent.schema_id = SCHEMA_ID(@schema)
        AND parentColumn.name = N'Id';
OPEN relationships;
FETCH NEXT FROM relationships INTO @source, @column, @target;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @sql = N'INSERT #spellings
        SELECT @source, s.Id, @column, s.' + QUOTENAME(@column) + N', @target, t.Id
        FROM ' + QUOTENAME(@schema) + N'.' + QUOTENAME(@source) + N' AS s
        JOIN ' + QUOTENAME(@schema) + N'.' + QUOTENAME(@target) + N' AS t
          ON s.' + QUOTENAME(@column) + N' = t.Id
        WHERE s.' + QUOTENAME(@column) + N' COLLATE Latin1_General_100_BIN2 <> t.Id
           OR DATALENGTH(s.' + QUOTENAME(@column) + N') <> DATALENGTH(t.Id);';
    EXEC sys.sp_executesql @sql, N'@source sysname, @column sysname, @target sysname',
         @source = @source, @column = @column, @target = @target;
    FETCH NEXT FROM relationships INTO @source, @column, @target;
END;
CLOSE relationships;
DEALLOCATE relationships;
SELECT SourceEntity, SourceId, RelationshipColumn, StoredReference, TargetEntity, TargetId
FROM #spellings ORDER BY SourceEntity, SourceId, RelationshipColumn;
DROP TABLE #spellings;
