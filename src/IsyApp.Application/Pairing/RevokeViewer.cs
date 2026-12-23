using IsyApp.Application.Abstractions;
using IsyApp.Application.Common;

namespace IsyApp.Application.Pairing;

public sealed class RevokeViewer(IPairingRepository pairings, TimeProvider clock)
{
    public async Task<Result<bool>> ExecuteAsync(Guid hostDeviceId, Guid viewerDeviceId, CancellationToken ct)
    {
        var trust = await pairings.GetTrustAsync(hostDeviceId, viewerDeviceId, ct);
        if (trust is null || !trust.IsActive)
            return Result<bool>.Fail(Error.NotTrusted);

        trust.RevokedAt = clock.GetUtcNow();
        await pairings.SaveTrustAsync(trust, ct);
        return Result<bool>.Ok(true);
    }
}
