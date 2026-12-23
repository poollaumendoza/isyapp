IF OBJECT_ID(N'dbo.Devices') IS NULL
CREATE TABLE dbo.Devices
(
    Id          uniqueidentifier  NOT NULL CONSTRAINT PK_Devices PRIMARY KEY,
    PublicCode  char(9)           NOT NULL CONSTRAINT UQ_Devices_PublicCode UNIQUE,
    Name        nvarchar(100)     NOT NULL,
    PublicKey   varchar(1000)     NOT NULL,
    CreatedAt   datetimeoffset    NOT NULL,
    LastSeenAt  datetimeoffset    NOT NULL
);
GO
IF OBJECT_ID(N'dbo.PairingCodes') IS NULL
CREATE TABLE dbo.PairingCodes
(
    Id            uniqueidentifier NOT NULL CONSTRAINT PK_PairingCodes PRIMARY KEY,
    HostDeviceId  uniqueidentifier NOT NULL
        CONSTRAINT UQ_PairingCodes_Host UNIQUE
        CONSTRAINT FK_PairingCodes_Host REFERENCES dbo.Devices (Id),
    CodeHash      char(64)         NOT NULL,
    ExpiresAt     datetimeoffset   NOT NULL,
    UsedAt        datetimeoffset   NULL,
    Attempts      int              NOT NULL
);
GO
IF OBJECT_ID(N'dbo.TrustedViewers') IS NULL
CREATE TABLE dbo.TrustedViewers
(
    HostDeviceId    uniqueidentifier NOT NULL CONSTRAINT FK_Trusted_Host REFERENCES dbo.Devices (Id),
    ViewerDeviceId  uniqueidentifier NOT NULL CONSTRAINT FK_Trusted_Viewer REFERENCES dbo.Devices (Id),
    Permissions     int              NOT NULL,
    PairedAt        datetimeoffset   NOT NULL,
    RevokedAt       datetimeoffset   NULL,
    CONSTRAINT PK_TrustedViewers PRIMARY KEY (HostDeviceId, ViewerDeviceId)
);
GO
IF OBJECT_ID(N'dbo.RemoteSessions') IS NULL
CREATE TABLE dbo.RemoteSessions
(
    Id              uniqueidentifier NOT NULL CONSTRAINT PK_RemoteSessions PRIMARY KEY,
    HostDeviceId    uniqueidentifier NOT NULL CONSTRAINT FK_Sessions_Host REFERENCES dbo.Devices (Id),
    ViewerDeviceId  uniqueidentifier NOT NULL CONSTRAINT FK_Sessions_Viewer REFERENCES dbo.Devices (Id),
    Permissions     int              NOT NULL,
    Status          int              NOT NULL,
    RequestedAt     datetimeoffset   NOT NULL,
    StartedAt       datetimeoffset   NULL,
    EndedAt         datetimeoffset   NULL
);
GO
CREATE OR ALTER PROCEDURE dbo.Device_GetById @Id uniqueidentifier AS
    SET NOCOUNT ON;
    SELECT Id, PublicCode, Name, PublicKey, CreatedAt, LastSeenAt FROM dbo.Devices WHERE Id = @Id;
GO
CREATE OR ALTER PROCEDURE dbo.Device_GetByPublicCode @PublicCode varchar(20) AS
    SET NOCOUNT ON;
    SELECT Id, PublicCode, Name, PublicKey, CreatedAt, LastSeenAt FROM dbo.Devices WHERE PublicCode = @PublicCode;
GO
CREATE OR ALTER PROCEDURE dbo.Device_TryAdd
    @Id uniqueidentifier, @PublicCode char(9), @Name nvarchar(100), @PublicKey varchar(1000),
    @CreatedAt datetimeoffset, @LastSeenAt datetimeoffset
AS
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT dbo.Devices (Id, PublicCode, Name, PublicKey, CreatedAt, LastSeenAt)
        VALUES (@Id, @PublicCode, @Name, @PublicKey, @CreatedAt, @LastSeenAt);
        SELECT 1;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() NOT IN (2601, 2627) THROW;
        SELECT 0;
    END CATCH
GO
CREATE OR ALTER PROCEDURE dbo.PairingCode_Replace
    @Id uniqueidentifier, @HostDeviceId uniqueidentifier, @CodeHash char(64), @ExpiresAt datetimeoffset
AS
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    DELETE dbo.PairingCodes WITH (UPDLOCK, HOLDLOCK) WHERE HostDeviceId = @HostDeviceId;
    INSERT dbo.PairingCodes (Id, HostDeviceId, CodeHash, ExpiresAt, UsedAt, Attempts)
    VALUES (@Id, @HostDeviceId, @CodeHash, @ExpiresAt, NULL, 0);
    COMMIT;
GO
CREATE OR ALTER PROCEDURE dbo.PairingCode_RegisterAttempt @HostDeviceId uniqueidentifier AS
    SET NOCOUNT ON;
    UPDATE dbo.PairingCodes
    SET Attempts = Attempts + 1
    OUTPUT inserted.Id, inserted.HostDeviceId, inserted.CodeHash,
           inserted.ExpiresAt, inserted.UsedAt, inserted.Attempts
    WHERE HostDeviceId = @HostDeviceId AND UsedAt IS NULL;
GO
CREATE OR ALTER PROCEDURE dbo.PairingCode_TryConsume @Id uniqueidentifier, @UsedAt datetimeoffset AS
    SET NOCOUNT ON;
    UPDATE dbo.PairingCodes SET UsedAt = @UsedAt WHERE Id = @Id AND UsedAt IS NULL;
    SELECT @@ROWCOUNT;
GO
CREATE OR ALTER PROCEDURE dbo.TrustedViewer_Save
    @HostDeviceId uniqueidentifier, @ViewerDeviceId uniqueidentifier, @Permissions int,
    @PairedAt datetimeoffset, @RevokedAt datetimeoffset = NULL
AS
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    UPDATE dbo.TrustedViewers WITH (UPDLOCK, HOLDLOCK)
    SET Permissions = @Permissions, PairedAt = @PairedAt, RevokedAt = @RevokedAt
    WHERE HostDeviceId = @HostDeviceId AND ViewerDeviceId = @ViewerDeviceId;
    IF @@ROWCOUNT = 0
        INSERT dbo.TrustedViewers (HostDeviceId, ViewerDeviceId, Permissions, PairedAt, RevokedAt)
        VALUES (@HostDeviceId, @ViewerDeviceId, @Permissions, @PairedAt, @RevokedAt);
    COMMIT;
GO
CREATE OR ALTER PROCEDURE dbo.TrustedViewer_Get
    @HostDeviceId uniqueidentifier, @ViewerDeviceId uniqueidentifier
AS
    SET NOCOUNT ON;
    SELECT HostDeviceId, ViewerDeviceId, Permissions, PairedAt, RevokedAt
    FROM dbo.TrustedViewers
    WHERE HostDeviceId = @HostDeviceId AND ViewerDeviceId = @ViewerDeviceId;
GO
CREATE OR ALTER PROCEDURE dbo.RemoteSession_GetById @Id uniqueidentifier AS
    SET NOCOUNT ON;
    SELECT Id, HostDeviceId, ViewerDeviceId, Permissions, Status, RequestedAt, StartedAt, EndedAt
    FROM dbo.RemoteSessions WHERE Id = @Id;
GO
CREATE OR ALTER PROCEDURE dbo.RemoteSession_Add
    @Id uniqueidentifier, @HostDeviceId uniqueidentifier, @ViewerDeviceId uniqueidentifier,
    @Permissions int, @Status int, @RequestedAt datetimeoffset
AS
    SET NOCOUNT ON;
    INSERT dbo.RemoteSessions (Id, HostDeviceId, ViewerDeviceId, Permissions, Status, RequestedAt)
    VALUES (@Id, @HostDeviceId, @ViewerDeviceId, @Permissions, @Status, @RequestedAt);
GO
CREATE OR ALTER PROCEDURE dbo.RemoteSession_TryUpdate
    @Id uniqueidentifier, @Expected int, @Status int,
    @StartedAt datetimeoffset = NULL, @EndedAt datetimeoffset = NULL
AS
    SET NOCOUNT ON;
    UPDATE dbo.RemoteSessions
    SET Status = @Status, StartedAt = @StartedAt, EndedAt = @EndedAt
    WHERE Id = @Id AND Status = @Expected;
    SELECT @@ROWCOUNT;
GO
