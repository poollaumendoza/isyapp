using IsyApp.Domain.Sessions;

namespace IsyApp.Application.Abstractions;

public interface ISessionRepository
{
    Task<RemoteSession?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(RemoteSession session, CancellationToken ct);
    /// <returns>false si el estado cambió desde que se leyó.</returns>
    Task<bool> TryUpdateAsync(RemoteSession session, SessionStatus expected, CancellationToken ct);
}
