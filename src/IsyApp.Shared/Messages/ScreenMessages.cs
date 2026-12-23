namespace IsyApp.Shared.Messages;

/// <summary>Zona de la pantalla que cambió, codificada en JPEG.</summary>
public sealed record ScreenTile(int X, int Y, int Width, int Height, byte[] Jpeg);

public sealed record ScreenFrame(
    Guid SessionId, long Sequence, int ScreenWidth, int ScreenHeight, IReadOnlyList<ScreenTile> Tiles);
