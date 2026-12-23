using System.Security.Cryptography;
using IsyApp.Application.Abstractions;
using IsyApp.Application.Common;
using IsyApp.Domain.Pairing;

namespace IsyApp.Application.Pairing;

public sealed class CreatePairingCode(IDeviceRepository devices, IPairingRepository pairings, TimeProvider clock)
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /// <param name="hostDeviceId">Equipo ya autenticado que pide el código.</param>
    public async Task<Result<string>> ExecuteAsync(Guid hostDeviceId, CancellationToken ct)
    {
        if (await devices.GetByIdAsync(hostDeviceId, ct) is null)
            return Result<string>.Fail(Error.DeviceNotFound);

        var code = RandomNumberGenerator.GetString(Alphabet, 8);

        await pairings.ReplaceCodeAsync(new PairingCode
        {
            Id = Guid.CreateVersion7(),
            HostDeviceId = hostDeviceId,
            CodeHash = PairingCodeHasher.Hash(code),
            ExpiresAt = clock.GetUtcNow() + PairingCode.Lifetime
        }, ct);

        return Result<string>.Ok(code);
    }
}
