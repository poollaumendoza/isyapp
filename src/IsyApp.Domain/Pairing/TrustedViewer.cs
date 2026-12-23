using IsyApp.Domain.Sessions;

namespace IsyApp.Domain.Pairing;

/// <summary>Autoriza a un Viewer a entrar a un Host sin aprobación manual.</summary>
public sealed class TrustedViewer
{
    public required Guid HostDeviceId { get; init; }
    public required Guid ViewerDeviceId { get; init; }
    public required SessionPermissions Permissions { get; set; }
    public required DateTimeOffset PairedAt { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }

    public bool IsActive => RevokedAt is null;
}
