namespace IsyApp.Shared.Messages;

public enum MouseAction { Move, Down, Up, Wheel }

public enum MouseButton { None, Left, Right, Middle }

/// <summary>X e Y van de 0 a 1 para no depender de la resolución.</summary>
public sealed record MouseInput(
    Guid SessionId, MouseAction Action, MouseButton Button, double X, double Y, int WheelDelta);

public sealed record KeyInput(Guid SessionId, int VirtualKey, bool IsDown, bool IsExtended);
