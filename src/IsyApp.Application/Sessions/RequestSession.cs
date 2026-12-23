using IsyApp.Application.Abstractions;
using IsyApp.Application.Common;
using IsyApp.Domain.Sessions;

namespace IsyApp.Application.Sessions;

public sealed class RequestSession(
    IDeviceRepository devices,
    IPairingRepository pairings,
    ISessionRepository sessions,
    IHostGateway gateway,
    TimeProvider clock)
{
    public async Task<Result<RemoteSession>> ExecuteAsync(
        Guid viewerDeviceId, string hostPublicCode, CancellationToken ct)
    {
        var host = await devices.GetByPublicCodeAsync(hostPublicCode, ct);
        if (host is null)
            return Result<RemoteSession>.Fail(Error.NotTrusted);

        var trust = await pairings.GetTrustAsync(host.Id, viewerDeviceId, ct);
        if (trust is null || !trust.IsActive)
            return Result<RemoteSession>.Fail(Error.NotTrusted);

        if (!gateway.IsOnline(host.Id))
            return Result<RemoteSession>.Fail(Error.HostOffline);

        var session = new RemoteSession
        {
            Id = Guid.CreateVersion7(),
            HostDeviceId = host.Id,
            ViewerDeviceId = viewerDeviceId,
            Permissions = trust.Permissions,
            RequestedAt = clock.GetUtcNow()
        };

        await sessions.AddAsync(session, ct);
        await gateway.NotifySessionRequestedAsync(session, ct);
        return Result<RemoteSession>.Ok(session);
    }
}
