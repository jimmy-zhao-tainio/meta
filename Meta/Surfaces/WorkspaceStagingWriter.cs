namespace Meta.Surfaces;

internal static class WorkspaceStagingWriter
{
    public static void SaveByStagingConfiguredPaths(
        string workspaceRoot,
        string modelPath,
        string instanceDirectoryPath,
        string descriptor,
        Action<string> writeModel,
        Action<string> writeInstances)
    {
        var transaction = Path.Combine(workspaceRoot, ".__workspace-staging." + Guid.NewGuid().ToString("N"));
        var staged = Path.Combine(transaction, "new");
        var backup = Path.Combine(transaction, "original");
        var model = Path.GetRelativePath(workspaceRoot, modelPath);
        var instances = Path.GetRelativePath(workspaceRoot, instanceDirectoryPath);
        var stagedModel = Path.Combine(staged, model);
        var stagedInstances = Path.Combine(staged, instances);
        var stagedDescriptor = Path.Combine(staged, WorkspaceMetaFile.FileName);
        var undo = new Stack<Action>(4);
        var preserveRecovery = false;

        // Record only completed moves. An unsuccessful move leaves its source alone.
        void Move(string source, string destination, Action<string, string> move)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            move(source, destination);
            undo.Push(() => move(destination, source));
        }

        Directory.CreateDirectory(staged);
        try
        {
            File.WriteAllText(stagedDescriptor, descriptor);
            writeModel(stagedModel);
            writeInstances(stagedInstances);

            if (File.Exists(instanceDirectoryPath))
            {
                throw new IOException($"Expected an instance directory at '{instanceDirectoryPath}', found a file.");
            }

            if (File.Exists(modelPath))
            {
                Move(modelPath, Path.Combine(backup, model), File.Move);
            }

            if (Directory.Exists(instanceDirectoryPath))
            {
                Move(instanceDirectoryPath, Path.Combine(backup, instances), Directory.Move);
            }

            Move(stagedModel, modelPath, File.Move);
            if (Directory.Exists(stagedInstances))
            {
                Move(stagedInstances, instanceDirectoryPath, Directory.Move);
            }

            // Publish the descriptor last. No user-owned .bak file is involved.
            File.Move(stagedDescriptor, Path.Combine(workspaceRoot, WorkspaceMetaFile.FileName), overwrite: true);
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
                Directory.Delete(transaction, recursive: true);
            }
        }
    }
}
