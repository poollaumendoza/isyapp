using IsyApp.Domain.Sessions;

namespace IsyApp.Application.Abstractions;

/// <summary>Comunicación del servidor con los equipos conectados.</summary>
public interface IHostGateway
{
    bool IsOnline(Guid deviceId);
    Task NotifySessionRequestedAsync(RemoteSession session, CancellationToken ct);
    Task NotifySessionClosedAsync(RemoteSession session, CancellationToken ct);
}
