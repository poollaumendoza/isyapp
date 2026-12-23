namespace IsyApp.Domain.Sessions;

[Flags]
public enum SessionPermissions
{
    None = 0,
    View = 1,
    Control = 2,
    Clipboard = 4,
    Files = 8,
    All = View | Control | Clipboard | Files
}
