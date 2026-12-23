using System.Data.Common;
using IsyApp.Application.Abstractions;
using IsyApp.Domain.Pairing;
using IsyApp.Domain.Sessions;

namespace IsyApp.Infrastructure.Data;

public sealed class SqlPairingRepository(IDbConnectionFactory db) : IPairingRepository
{
    public Task ReplaceCodeAsync(PairingCode code, CancellationToken ct) =>
        db.ExecuteAsync("dbo.PairingCode_Replace", ct,
            ("Id", code.Id),
            ("HostDeviceId", code.HostDeviceId),
            ("CodeHash", code.CodeHash),
            ("ExpiresAt", code.ExpiresAt));

    public Task<PairingCode?> RegisterAttemptAsync(Guid hostDeviceId, CancellationToken ct) =>
        db.SingleAsync("dbo.PairingCode_RegisterAttempt", MapCode, ct, ("HostDeviceId", hostDeviceId));

    public Task<bool> TryConsumeCodeAsync(Guid codeId, DateTimeOffset usedAt, CancellationToken ct) =>
        db.SucceededAsync("dbo.PairingCode_TryConsume", ct, ("Id", codeId), ("UsedAt", usedAt));

    public Task SaveTrustAsync(TrustedViewer trust, CancellationToken ct) =>
        db.ExecuteAsync("dbo.TrustedViewer_Save", ct,
            ("HostDeviceId", trust.HostDeviceId),
            ("ViewerDeviceId", trust.ViewerDeviceId),
            ("Permissions", (int)trust.Permissions),
            ("PairedAt", trust.PairedAt),
            ("RevokedAt", trust.RevokedAt));

    public Task<TrustedViewer?> GetTrustAsync(Guid hostDeviceId, Guid viewerDeviceId, CancellationToken ct) =>
        db.SingleAsync("dbo.TrustedViewer_Get", MapTrust, ct,
            ("HostDeviceId", hostDeviceId), ("ViewerDeviceId", viewerDeviceId));

    private static PairingCode MapCode(DbDataReader r) => new()
    {
        Id = r.GetGuid(r.GetOrdinal("Id")),
        HostDeviceId = r.GetGuid(r.GetOrdinal("HostDeviceId")),
        CodeHash = r.GetString(r.GetOrdinal("CodeHash")),
        ExpiresAt = r.GetOffset("ExpiresAt"),
        UsedAt = r.GetNullableOffset("UsedAt"),
        Attempts = r.GetInt32(r.GetOrdinal("Attempts"))
    };

    private static TrustedViewer MapTrust(DbDataReader r) => new()
    {
        HostDeviceId = r.GetGuid(r.GetOrdinal("HostDeviceId")),
        ViewerDeviceId = r.GetGuid(r.GetOrdinal("ViewerDeviceId")),
        Permissions = (SessionPermissions)r.GetInt32(r.GetOrdinal("Permissions")),
        PairedAt = r.GetOffset("PairedAt"),
        RevokedAt = r.GetNullableOffset("RevokedAt")
    };
}
