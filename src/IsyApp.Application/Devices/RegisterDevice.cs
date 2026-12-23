using System.Security.Cryptography;
using IsyApp.Application.Abstractions;
using IsyApp.Application.Common;
using IsyApp.Domain.Devices;

namespace IsyApp.Application.Devices;

public sealed class RegisterDevice(IDeviceRepository devices, TimeProvider clock)
{
    public async Task<Result<Device>> ExecuteAsync(string name, string publicKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100 || string.IsNullOrWhiteSpace(publicKey))
            return Result<Device>.Fail(Error.InvalidData);

        var now = clock.GetUtcNow();

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var device = new Device
            {
                Id = Guid.CreateVersion7(),
                PublicCode = RandomNumberGenerator.GetInt32(100_000_000, 1_000_000_000).ToString(),
                Name = name.Trim(),
                PublicKey = publicKey,
                CreatedAt = now,
                LastSeenAt = now
            };

            if (await devices.TryAddAsync(device, ct))
                return Result<Device>.Ok(device);
        }

        return Result<Device>.Fail(Error.Conflict);
    }
}
