using IsyApp.Domain.Sessions;

namespace IsyApp.Application.Abstractions;

public interface ISessionRepository
{
    Task<RemoteSession?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(RemoteSession session, CancellationToken ct);
    Task UpdateAsync(RemoteSession session, CancellationToken ct);
}
