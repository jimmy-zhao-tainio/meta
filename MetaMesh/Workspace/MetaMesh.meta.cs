#nullable enable
using System;
using System.Collections.Generic;

namespace MetaMesh;

public sealed partial class CSharpWorkspace
{
    public string Id { get; set; } = null!;
    public string Path { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

public sealed partial class Mesh
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public string? RootPath { get; set; }
}

public sealed partial class Operation
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string Name { get; set; } = null!;
    public Mesh Mesh { get; set; } = null!;
}

public sealed partial class OperationStep
{
    public string Id { get; set; } = null!;
    public string? Arguments { get; set; }
    public string? Description { get; set; }
    public string Executable { get; set; } = null!;
    public string? ExpectedExitCode { get; set; }
    public string Name { get; set; } = null!;
    public string? WorkingDirectory { get; set; }
    public Operation Operation { get; set; } = null!;
    public OperationStep? PreviousStep { get; set; }
}

public sealed partial class SqlWorkspace
{
    public string Id { get; set; } = null!;
    public string ConnectionEnvironmentVariable { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

public sealed partial class Workspace
{
    public string Id { get; set; } = null!;
    public string? Description { get; set; }
    public string? ModelName { get; set; }
    public string Name { get; set; } = null!;
    public Mesh Mesh { get; set; } = null!;
}

public sealed partial class XmlWorkspace
{
    public string Id { get; set; } = null!;
    public string Path { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

public sealed partial class MetaMeshModel
{
    public static MetaMeshModel CreateEmpty() => new();

    public List<CSharpWorkspace> CSharpWorkspaceList { get; set; } = new();
    public RecordCollection<CSharpWorkspace> CSharpWorkspaces => new(this, static model => model.CSharpWorkspaceList, static record => record.Id);

    public List<Mesh> MeshList { get; set; } = new();
    public RecordCollection<Mesh> Meshs => new(this, static model => model.MeshList, static record => record.Id);

    public List<Operation> OperationList { get; set; } = new();
    public RecordCollection<Operation> Operations => new(this, static model => model.OperationList, static record => record.Id);

    public List<OperationStep> OperationStepList { get; set; } = new();
    public RecordCollection<OperationStep> OperationSteps => new(this, static model => model.OperationStepList, static record => record.Id);

    public List<SqlWorkspace> SqlWorkspaceList { get; set; } = new();
    public RecordCollection<SqlWorkspace> SqlWorkspaces => new(this, static model => model.SqlWorkspaceList, static record => record.Id);

    public List<Workspace> WorkspaceList { get; set; } = new();
    public RecordCollection<Workspace> Workspaces => new(this, static model => model.WorkspaceList, static record => record.Id);

    public List<XmlWorkspace> XmlWorkspaceList { get; set; } = new();
    public RecordCollection<XmlWorkspace> XmlWorkspaces => new(this, static model => model.XmlWorkspaceList, static record => record.Id);

    public readonly struct RecordCollection<T>(
        MetaMeshModel model,
        global::System.Func<MetaMeshModel, List<T>> getRecords,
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

public static partial class MetaMeshInstance
{
    public static MetaMeshModel Create()
    {
        var model = MetaMeshModel.CreateEmpty();

        return model;
    }
}
