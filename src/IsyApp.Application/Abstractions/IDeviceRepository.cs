using IsyApp.Domain.Devices;

namespace IsyApp.Application.Abstractions;

public interface IDeviceRepository
{
    Task<Device?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Device?> GetByPublicCodeAsync(string publicCode, CancellationToken ct);
    /// <returns>false si el código público ya existe.</returns>
    Task<bool> TryAddAsync(Device device, CancellationToken ct);
}
