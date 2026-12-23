using System.Data.Common;
using IsyApp.Application.Abstractions;
using IsyApp.Domain.Devices;

namespace IsyApp.Infrastructure.Data;

public sealed class SqlDeviceRepository(IDbConnectionFactory db) : IDeviceRepository
{
    public Task<Device?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.SingleAsync("dbo.Device_GetById", Map, ct, ("Id", id));

    public Task<Device?> GetByPublicCodeAsync(string publicCode, CancellationToken ct) =>
        db.SingleAsync("dbo.Device_GetByPublicCode", Map, ct, ("PublicCode", publicCode));

    public Task<bool> TryAddAsync(Device device, CancellationToken ct) =>
        db.SucceededAsync("dbo.Device_TryAdd", ct,
            ("Id", device.Id),
            ("PublicCode", device.PublicCode),
            ("Name", device.Name),
            ("PublicKey", device.PublicKey),
            ("CreatedAt", device.CreatedAt),
            ("LastSeenAt", device.LastSeenAt));

    private static Device Map(DbDataReader r) => new()
    {
        Id = r.GetGuid(r.GetOrdinal("Id")),
        PublicCode = r.GetString(r.GetOrdinal("PublicCode")),
        Name = r.GetString(r.GetOrdinal("Name")),
        PublicKey = r.GetString(r.GetOrdinal("PublicKey")),
        CreatedAt = r.GetOffset("CreatedAt"),
        LastSeenAt = r.GetOffset("LastSeenAt")
    };
}
