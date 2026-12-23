namespace IsyApp.Domain.Pairing;

/// <summary>Código de un solo uso que muestra el Host para vincular un Viewer.</summary>
public sealed class PairingCode
{
    public const int MaxAttempts = 5;
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    public required Guid Id { get; init; }
    public required Guid HostDeviceId { get; init; }
    public required string CodeHash { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
    public DateTimeOffset? UsedAt { get; set; }
    public int Attempts { get; set; }

    /// <summary>Se evalúa después de contar el intento actual.</summary>
    public bool IsUsable(DateTimeOffset now) =>
        UsedAt is null && now < ExpiresAt && Attempts <= MaxAttempts;
}
