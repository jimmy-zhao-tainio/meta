namespace Meta.Surfaces;

public sealed class WorkspacePublicationException : IOException
{
    public WorkspacePublicationException(
        string workspacePath,
        string recoveryPath,
        Exception publicationFailure,
        Exception rollbackFailure)
        : base(
            $"Workspace publication failed for '{workspacePath}'. " +
            $"Rollback also failed: {rollbackFailure.Message}. " +
            $"Recovery files were preserved at '{recoveryPath}'.",
            new AggregateException(
                "Workspace publication and rollback failed.",
                publicationFailure,
                rollbackFailure))
    {
        WorkspacePath = workspacePath;
        RecoveryPath = recoveryPath;
        PublicationFailure = publicationFailure;
        RollbackFailure = rollbackFailure;
    }

    public string WorkspacePath { get; }

    public string RecoveryPath { get; }

    public Exception PublicationFailure { get; }

    public Exception RollbackFailure { get; }
}
