using IsyApp.Application.Abstractions;
using IsyApp.Application.Common;
using IsyApp.Domain.Sessions;

namespace IsyApp.Application.Sessions;

/// <summary>El Host confirma que ya está transmitiendo.</summary>
public sealed class StartSession(ISessionRepository sessions, TimeProvider clock)
{
    public async Task<Result<RemoteSession>> ExecuteAsync(Guid hostDeviceId, Guid sessionId, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(sessionId, ct);
        if (session is null || session.HostDeviceId != hostDeviceId)
            return Result<RemoteSession>.Fail(Error.SessionNotFound);

        if (!session.TryStart(clock.GetUtcNow()))
            return Result<RemoteSession>.Fail(Error.Conflict);

        await sessions.UpdateAsync(session, ct);
        return Result<RemoteSession>.Ok(session);
    }
}
