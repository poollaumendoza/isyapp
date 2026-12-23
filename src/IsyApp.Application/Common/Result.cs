namespace IsyApp.Application.Common;

public enum Error
{
    None,
    InvalidData,
    DeviceNotFound,
    InvalidPairingCode,
    NotTrusted,
    HostOffline,
    SessionNotFound,
    Conflict
}

public readonly record struct Result<T>(T? Value, Error Error)
{
    public bool IsSuccess => Error == Error.None;
    public static Result<T> Ok(T value) => new(value, Error.None);
    public static Result<T> Fail(Error error) => new(default, error);
}
