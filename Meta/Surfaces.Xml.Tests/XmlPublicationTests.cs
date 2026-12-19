using Meta.Operations;
using Meta.Operations.Domain;

namespace Meta.Surfaces.Xml.Tests;

public sealed class XmlPublicationTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("meta-xml-save-").FullName;

    [Fact]
    public async Task RejectedTextLeavesTheOriginalWorkspaceIntact()
    {
        await XmlWorkspaceWriter.WriteNewAsync(WorkspaceTestData.BuildState(), root);
        await using var opened = await XmlWorkspaceReader.OpenAsync(root);
        var original = Snapshot();

        await Assert.ThrowsAsync<ArgumentException>(async () =>
            await opened.ExecuteAsync([new Operation.SetProperty("Node", "child", "RequiredText", "bad\u0001value")]));

        await AssertUnchanged(original, opened);
    }

    [Theory]
    [InlineData("instances/Node.xml")]
    [InlineData("model.xml")]
    [InlineData("workspace.meta")]
    public async Task ReadOnlyFileRejectsSaveBeforePublicationAndAllowsRetry(string relativePath)
    {
        await XmlWorkspaceWriter.WriteNewAsync(WorkspaceTestData.BuildState(), root);
        await using var opened = await XmlWorkspaceReader.OpenAsync(root);
        var original = Snapshot();
        var file = new FileInfo(Path.Combine(root, relativePath));
        var change = new Operation.SetProperty("Node", "child", "RequiredText", "Changed");
        file.IsReadOnly = true;
        try
        {
            var failure = await Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
                await opened.ExecuteAsync([change]));
            await AssertUnchanged(original, opened);
            Assert.Contains(file.Name, failure.Message);
            Assert.Contains("read-only", failure.Message);
            file.Refresh();
            Assert.True(file.IsReadOnly);
        }
        finally
        {
            file.IsReadOnly = false;
        }

        await opened.ExecuteAsync([change]);
        await using var reloaded = await XmlWorkspaceReader.OpenAsync(root);
        Assert.Equal("Changed", (await reloaded.ReadRecordAsync("Node", "child"))!.Values["RequiredText"]);
        Assert.Equal(reloaded.Fingerprint, opened.Fingerprint);
    }

    [Fact]
    public async Task SaveLeavesFilesOutsideTheShardSetInPlace()
    {
        await XmlWorkspaceWriter.WriteNewAsync(WorkspaceTestData.BuildState(), root);
        await using var opened = await XmlWorkspaceReader.OpenAsync(root);
        var archive = Directory.CreateDirectory(Path.Combine(opened.InstanceDirectoryPath, "archive"));
        var nested = Path.Combine(archive.FullName, "Node.xml");
        var backup = new FileInfo(Path.Combine(opened.InstanceDirectoryPath, "Node.xml.bak"));
        File.WriteAllText(nested, "unrelated");
        File.WriteAllText(backup.FullName, "protected");
        backup.IsReadOnly = true;

        await opened.ExecuteAsync([new Operation.SetProperty("Node", "child", "RequiredText", "Changed")]);

        Assert.Equal("unrelated", File.ReadAllText(nested));
        Assert.Equal("protected", File.ReadAllText(backup.FullName));
        backup.Refresh();
        Assert.True(backup.IsReadOnly);
        Assert.Empty(Directory.GetDirectories(root, ".__workspace-*"));
        await using var reloaded = await XmlWorkspaceReader.OpenAsync(root);
        Assert.Equal("Changed", (await reloaded.ReadRecordAsync("Node", "child"))!.Values["RequiredText"]);
    }

    [Theory]
    [InlineData("instances/Node.xml", false)]
    [InlineData("workspace.meta", false)]
    [InlineData("workspace.meta", true)]
    public async Task ReadLockDuringPublicationPreservesEveryShardOnWindows(string lockedPath, bool sharedDirectory)
    {
        // Unix permits renaming a directory containing an open file.
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var state = WorkspaceTestData.BuildState();
        state.Model.Entities.Add(new GenericEntity { Name = "Other" });
        state.Instance.GetOrCreateEntityRecords("Other").Add(new GenericRecord { Id = "keep" });
        await XmlWorkspaceWriter.WriteNewAsync(state, root);
        await using var opened = await XmlWorkspaceReader.OpenAsync(root);
        if (sharedDirectory)
        {
            File.WriteAllText(Path.Combine(opened.InstanceDirectoryPath, "notes.txt"), "keep");
        }

        var original = Snapshot();

        using (File.Open(Path.Combine(root, lockedPath), FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            var failure = await Record.ExceptionAsync(async () =>
                await opened.ExecuteAsync([new Operation.RenameModel("RoundTrip", "Changed")]));
            // Windows can deny the directory rename or the final descriptor replacement.
            Assert.True(failure is IOException or UnauthorizedAccessException, failure?.ToString());
        }

        await AssertUnchanged(original, opened);
    }

    [Fact]
    public async Task SuccessfulSavePreservesAnExistingDescriptorBackup()
    {
        await XmlWorkspaceWriter.WriteNewAsync(WorkspaceTestData.BuildState(), root);
        var backup = Path.Combine(root, "workspace.meta.bak");
        byte[] contents = [0, 1, 2, 255];
        File.WriteAllBytes(backup, contents);
        await using var opened = await XmlWorkspaceReader.OpenAsync(root);
        const string changed = " \u00e5\u00e4\u00f6\r\n<changed> ";
        await opened.ExecuteAsync([new Operation.SetProperty("Node", "child", "RequiredText", changed)]);

        Assert.Equal(contents, File.ReadAllBytes(backup));
        await using var reloaded = await XmlWorkspaceReader.OpenAsync(root);
        Assert.Equal(changed, (await reloaded.ReadRecordAsync("Node", "child"))!.Values["RequiredText"]);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(opened.State, reloaded.State));
    }

    private Dictionary<string, byte[]> Snapshot() =>
        Directory.GetFiles(root, "*", SearchOption.AllDirectories).ToDictionary(path => path, File.ReadAllBytes);

    private async Task AssertUnchanged(Dictionary<string, byte[]> original, OpenedXmlWorkspace opened)
    {
        var current = Snapshot();
        Assert.Equal(original.Keys.Order(), current.Keys.Order());
        foreach (var (path, contents) in original)
        {
            Assert.Equal(contents, current[path]);
        }

        Assert.Empty(Directory.GetDirectories(root, ".__workspace-*"));
        await using var reloaded = await XmlWorkspaceReader.OpenAsync(root);
        Assert.Null(InMemoryWorkspaceComparer.FindDifference(opened.State, reloaded.State));
        Assert.Equal(opened.Fingerprint, reloaded.Fingerprint);
    }

    public void Dispose()
    {
        foreach (var file in new DirectoryInfo(root).EnumerateFiles("*", SearchOption.AllDirectories))
        {
            if (file.IsReadOnly)
            {
                file.IsReadOnly = false;
            }
        }

        Directory.Delete(root, recursive: true);
    }
}
