namespace Meta.Surfaces;

internal static class WorkspaceStagingWriter
{
    public static void SaveByStagingConfiguredPaths(
        string workspaceRoot,
        string modelPath,
        string instanceDirectoryPath,
        Func<string, bool> isInstanceFile,
        string descriptor,
        Action<string> writeModel,
        Action<string> writeInstances)
    {
        var descriptorPath = Path.Combine(workspaceRoot, WorkspaceMetaFile.FileName);
        var transaction = Path.Combine(workspaceRoot, ".__workspace-staging." + Guid.NewGuid().ToString("N"));
        var staged = Path.Combine(transaction, "new");
        var backup = Path.Combine(transaction, "original");
        var model = Path.GetRelativePath(workspaceRoot, modelPath);
        var instances = Path.GetRelativePath(workspaceRoot, instanceDirectoryPath);
        var stagedModel = Path.Combine(staged, model);
        var stagedInstances = Path.Combine(staged, instances);
        var stagedDescriptor = Path.Combine(staged, WorkspaceMetaFile.FileName);
        var undo = new Stack<Action>();
        var preserveRecovery = false;

        // Record only completed moves. An unsuccessful move leaves its source alone.
        void Move(string source, string destination, Action<string, string> move)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            move(source, destination);
            undo.Push(() => move(destination, source));
        }

        void MoveInstances(DirectoryInfo source, string destination, FileInfo[]? files)
        {
            if (files == null)
            {
                Move(source.FullName, destination, Directory.Move);
                return;
            }

            foreach (var file in files)
            {
                Move(file.FullName, Path.Combine(destination, file.Name), File.Move);
            }
        }

        Directory.CreateDirectory(staged);
        try
        {
            File.WriteAllText(stagedDescriptor, descriptor);
            writeModel(stagedModel);
            writeInstances(stagedInstances);

            // Inspect the live paths after staging, before the first move. A rename can
            // succeed even when a read-only original cannot be removed later.
            RequireWritable(new FileInfo(descriptorPath));
            RequireWritable(new FileInfo(modelPath));
            var directory = new DirectoryInfo(instanceDirectoryPath);
            var (oldFiles, sharedDirectory) = InspectInstances(directory, isInstanceFile);

            if (File.Exists(modelPath))
            {
                Move(modelPath, Path.Combine(backup, model), File.Move);
            }

            if (directory.Exists)
            {
                MoveInstances(directory, Path.Combine(backup, instances), sharedDirectory ? oldFiles : null);
            }

            Move(stagedModel, modelPath, File.Move);
            var incoming = new DirectoryInfo(stagedInstances);
            if (incoming.Exists)
            {
                MoveInstances(incoming, instanceDirectoryPath, sharedDirectory ? incoming.GetFiles() : null);
            }

            // Publish the descriptor last. No user-owned .bak file is involved.
            File.Move(stagedDescriptor, descriptorPath, overwrite: true);
        }
        catch (Exception publicationFailure)
        {
            List<Exception>? failures = null;
            while (undo.TryPop(out var restore))
            {
                try
                {
                    restore();
                }
                catch (Exception failure)
                {
                    (failures ??= []).Add(failure);
                }
            }

            if (failures != null)
            {
                preserveRecovery = true;
                throw new WorkspacePublicationException(
                    workspaceRoot,
                    transaction,
                    publicationFailure,
                    new AggregateException(failures));
            }

            throw;
        }
        finally
        {
            if (!preserveRecovery)
            {
                TryCleanup(transaction);
            }
        }
    }

    private static (FileInfo[] Files, bool Shared) InspectInstances(
        DirectoryInfo directory,
        Func<string, bool> isInstanceFile)
    {
        if (File.Exists(directory.FullName))
        {
            throw new IOException($"Expected an instance directory at '{directory.FullName}', found a file.");
        }

        RejectLink(directory);
        var entries = directory.Exists ? directory.GetFileSystemInfos() : [];
        var files = entries.OfType<FileInfo>().Where(file => isInstanceFile(file.Name)).ToArray();
        foreach (var file in files)
        {
            RequireWritable(file);
        }

        // Only swap a directory when the workspace owns every entry in it.
        return (files, files.Length != entries.Length);
    }

    private static void RejectLink(FileSystemInfo entry)
    {
        if (entry.Exists && (entry.Attributes & FileAttributes.ReparsePoint) != 0 && entry.LinkTarget != null)
        {
            throw new IOException($"Cannot replace a linked workspace path. '{entry.FullName}' is a link.");
        }
    }

    internal static void RequireWritable(FileInfo file)
    {
        RejectLink(file);
        if (file.Exists && file.IsReadOnly)
        {
            throw new UnauthorizedAccessException($"Cannot save workspace. '{file.FullName}' is read-only.");
        }
    }

    internal static void TryCleanup(string directory)
    {
        try
        {
            Directory.Delete(directory, recursive: true);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            // Cleanup must neither undo a successful commit nor hide the original save error.
            System.Diagnostics.Trace.TraceWarning("Could not remove temporary workspace directory '{0}': {1}",
                directory, failure.Message);
        }
    }
}
