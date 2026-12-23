namespace IsyApp.Domain.Sessions;

public sealed class RemoteSession
{
    public required Guid Id { get; init; }
    public required Guid HostDeviceId { get; init; }
    public required Guid ViewerDeviceId { get; init; }
    public required SessionPermissions Permissions { get; init; }
    public required DateTimeOffset RequestedAt { get; init; }
    public SessionStatus Status { get; set; } = SessionStatus.Pending;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? EndedAt { get; set; }

    public bool Involves(Guid deviceId) => deviceId == HostDeviceId || deviceId == ViewerDeviceId;

    public bool TryStart(DateTimeOffset now)
    {
        if (Status != SessionStatus.Pending) return false;
        Status = SessionStatus.Active;
        StartedAt = now;
        return true;
    }

    public bool TryClose(DateTimeOffset now)
    {
        if (Status is SessionStatus.Ended or SessionStatus.Rejected) return false;
        Status = Status == SessionStatus.Pending ? SessionStatus.Rejected : SessionStatus.Ended;
        EndedAt = now;
        return true;
    }
}
