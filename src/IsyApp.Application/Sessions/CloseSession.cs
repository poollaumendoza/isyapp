using IsyApp.Application.Abstractions;
using IsyApp.Application.Common;
using IsyApp.Domain.Sessions;

namespace IsyApp.Application.Sessions;

public sealed class CloseSession(ISessionRepository sessions, IHostGateway gateway, TimeProvider clock)
{
    public async Task<Result<RemoteSession>> ExecuteAsync(Guid callerDeviceId, Guid sessionId, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(sessionId, ct);
        if (session is null || !session.Involves(callerDeviceId))
            return Result<RemoteSession>.Fail(Error.SessionNotFound);

        var expected = session.Status;
        if (!session.TryClose(clock.GetUtcNow()))
            return Result<RemoteSession>.Fail(Error.Conflict);

        if (!await sessions.TryUpdateAsync(session, expected, ct))
            return Result<RemoteSession>.Fail(Error.Conflict);

        await gateway.NotifySessionClosedAsync(session, ct);
        return Result<RemoteSession>.Ok(session);
    }
}
