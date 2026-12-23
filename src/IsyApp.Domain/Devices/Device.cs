namespace IsyApp.Domain.Devices;

public sealed class Device
{
    public required Guid Id { get; init; }
    public required string PublicCode { get; init; }
    public required string Name { get; set; }
    /// <summary>Clave pública (SubjectPublicKeyInfo en Base64).</summary>
    public required string PublicKey { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset LastSeenAt { get; set; }
}
