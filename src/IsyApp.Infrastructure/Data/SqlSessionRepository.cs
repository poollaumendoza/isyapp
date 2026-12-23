using System.Data.Common;
using IsyApp.Application.Abstractions;
using IsyApp.Domain.Sessions;

namespace IsyApp.Infrastructure.Data;

public sealed class SqlSessionRepository(IDbConnectionFactory db) : ISessionRepository
{
    public Task<RemoteSession?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.SingleAsync("dbo.RemoteSession_GetById", Map, ct, ("Id", id));

    public Task AddAsync(RemoteSession session, CancellationToken ct) =>
        db.ExecuteAsync("dbo.RemoteSession_Add", ct,
            ("Id", session.Id),
            ("HostDeviceId", session.HostDeviceId),
            ("ViewerDeviceId", session.ViewerDeviceId),
            ("Permissions", (int)session.Permissions),
            ("Status", (int)session.Status),
            ("RequestedAt", session.RequestedAt));

    public Task<bool> TryUpdateAsync(RemoteSession session, SessionStatus expected, CancellationToken ct) =>
        db.SucceededAsync("dbo.RemoteSession_TryUpdate", ct,
            ("Id", session.Id),
            ("Expected", (int)expected),
            ("Status", (int)session.Status),
            ("StartedAt", session.StartedAt),
            ("EndedAt", session.EndedAt));

    private static RemoteSession Map(DbDataReader r) => new()
    {
        Id = r.GetGuid(r.GetOrdinal("Id")),
        HostDeviceId = r.GetGuid(r.GetOrdinal("HostDeviceId")),
        ViewerDeviceId = r.GetGuid(r.GetOrdinal("ViewerDeviceId")),
        Permissions = (SessionPermissions)r.GetInt32(r.GetOrdinal("Permissions")),
        Status = (SessionStatus)r.GetInt32(r.GetOrdinal("Status")),
        RequestedAt = r.GetOffset("RequestedAt"),
        StartedAt = r.GetNullableOffset("StartedAt"),
        EndedAt = r.GetNullableOffset("EndedAt")
    };
}
