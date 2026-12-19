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
    [InlineData("workspace.meta")]
    public async Task ReadLockDuringPublicationPreservesEveryShardOnWindows(string lockedPath)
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

    public void Dispose() => Directory.Delete(root, recursive: true);
}
