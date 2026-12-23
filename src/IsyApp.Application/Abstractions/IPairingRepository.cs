using IsyApp.Domain.Pairing;

namespace IsyApp.Application.Abstractions;

public interface IPairingRepository
{
    /// <summary>Guarda el código e invalida los anteriores del mismo Host.</summary>
    Task ReplaceCodeAsync(PairingCode code, CancellationToken ct);

    /// <summary>Suma un intento y devuelve el código vigente, en una sola operación atómica.</summary>
    Task<PairingCode?> RegisterAttemptAsync(Guid hostDeviceId, CancellationToken ct);

    /// <returns>false si otro proceso ya lo usó.</returns>
    Task<bool> TryConsumeCodeAsync(Guid codeId, DateTimeOffset usedAt, CancellationToken ct);

    Task SaveTrustAsync(TrustedViewer trust, CancellationToken ct);
    Task<TrustedViewer?> GetTrustAsync(Guid hostDeviceId, Guid viewerDeviceId, CancellationToken ct);
}
