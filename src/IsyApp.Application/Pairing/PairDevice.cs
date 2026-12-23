using IsyApp.Application.Abstractions;
using IsyApp.Application.Common;
using IsyApp.Domain.Pairing;
using IsyApp.Domain.Sessions;

namespace IsyApp.Application.Pairing;

public sealed class PairDevice(IDeviceRepository devices, IPairingRepository pairings, TimeProvider clock)
{
    /// <param name="viewerDeviceId">Equipo ya autenticado que quiere vincularse.</param>
    public async Task<Result<TrustedViewer>> ExecuteAsync(
        Guid viewerDeviceId, string hostPublicCode, string code, CancellationToken ct)
    {
        var host = await devices.GetByPublicCodeAsync(hostPublicCode, ct);
        if (host is null || host.Id == viewerDeviceId)
            return Result<TrustedViewer>.Fail(Error.InvalidPairingCode);

        var now = clock.GetUtcNow();
        var pairing = await pairings.RegisterAttemptAsync(host.Id, ct);

        if (pairing is null
            || !pairing.IsUsable(now)
            || !PairingCodeHasher.Matches(code, pairing.CodeHash)
            || !await pairings.TryConsumeCodeAsync(pairing.Id, now, ct))
            return Result<TrustedViewer>.Fail(Error.InvalidPairingCode);

        var trust = new TrustedViewer
        {
            HostDeviceId = host.Id,
            ViewerDeviceId = viewerDeviceId,
            Permissions = SessionPermissions.All,
            PairedAt = now
        };
        await pairings.SaveTrustAsync(trust, ct);

        return Result<TrustedViewer>.Ok(trust);
    }
}
