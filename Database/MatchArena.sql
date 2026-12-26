IF DB_ID(N'MatchArenaDB') IS NULL
    CREATE DATABASE MatchArenaDB;
GO

USE MatchArenaDB;
GO

CREATE TABLE dbo.Player (
    PlayerID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Player PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL CONSTRAINT UQ_Player_Username UNIQUE,
    Region NVARCHAR(20) NOT NULL,
    SkillRating INT NOT NULL CONSTRAINT DF_Player_SkillRating DEFAULT (1000),
    Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Player_Status DEFAULT (N'Offline'),
    CONSTRAINT CK_Player_SkillRating CHECK (SkillRating >= 0)
);
GO

CREATE TABLE dbo.MatchmakingQueue (
    QueueEntryID BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MatchmakingQueue PRIMARY KEY,
    PlayerID INT NOT NULL CONSTRAINT FK_Queue_Player FOREIGN KEY REFERENCES dbo.Player(PlayerID),
    Region NVARCHAR(20) NOT NULL,
    SkillRating INT NOT NULL,
    JoinedAt DATETIME2(6) NOT NULL CONSTRAINT DF_Queue_JoinedAt DEFAULT (SYSUTCDATETIME()),
    Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Queue_Status DEFAULT (N'Waiting')
);
GO

CREATE INDEX IX_MatchmakingQueue_Region_Status
    ON dbo.MatchmakingQueue (Region, Status);
GO

CREATE TABLE dbo.Matche (
    MatchID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Matche PRIMARY KEY,
    Region NVARCHAR(20) NOT NULL,
    FormedAt DATETIME2(6) NOT NULL CONSTRAINT DF_Matche_FormedAt DEFAULT (SYSUTCDATETIME()),
    Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Matche_Status DEFAULT (N'InProgress')
);
GO

CREATE TABLE dbo.MatchParticipant (
    ParticipantID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MatchParticipant PRIMARY KEY,
    MatchID INT NOT NULL CONSTRAINT FK_Participant_Matche FOREIGN KEY REFERENCES dbo.Matche(MatchID),
    PlayerID INT NOT NULL CONSTRAINT FK_Participant_Player FOREIGN KEY REFERENCES dbo.Player(PlayerID),
    Team INT NOT NULL
);
GO

CREATE TABLE dbo.MatchResult (
    ResultID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MatchResult PRIMARY KEY,
    MatchID INT NOT NULL CONSTRAINT FK_Result_Matche FOREIGN KEY REFERENCES dbo.Matche(MatchID),
    WinningTeam INT NOT NULL,
    RecordedAt DATETIME2(6) NOT NULL CONSTRAINT DF_Result_RecordedAt DEFAULT (SYSUTCDATETIME())
);
GO

CREATE TABLE dbo.LeaderboardEntry (
    EntryID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_LeaderboardEntry PRIMARY KEY,
    PlayerID INT NOT NULL CONSTRAINT FK_Leaderboard_Player FOREIGN KEY REFERENCES dbo.Player(PlayerID),
    SkillRating INT NOT NULL,
    UpdatedAt DATETIME2(6) NOT NULL CONSTRAINT DF_Leaderboard_UpdatedAt DEFAULT (SYSUTCDATETIME())
);
GO

USE MatchArenaDB;
GO

-- 1. Player (15 rows)
INSERT INTO dbo.Player (Username, Region, SkillRating, Status)
VALUES
(N'arena_ace_01', N'AP-South', 1420, N'Online'),
(N'shadow_fox',  N'AP-South', 1350, N'InQueue'),
(N'nova_strike', N'EU-West',  1510, N'Online'),
(N'rift_walker', N'EU-West',  1220, N'Offline'),
(N'blitz_k',     N'NA-East',  1600, N'InMatch'),
(N'pixel_viper', N'NA-East',  1180, N'Online'),
(N'echo_blade',  N'AP-East',  1475, N'Offline'),
(N'zen_pulse',   N'AP-East',  1090, N'Online'),
(N'titan_v',     N'SA-East',  1310, N'InQueue'),
(N'kuro_byte',   N'AP-South', 1275, N'Offline'),
(N'spark_99',    N'EU-West',  1390, N'Online'),
(N'vortex_x',    N'NA-East',  1540, N'Offline'),
(N'luna_dash',   N'AP-East',  1160, N'InMatch'),
(N'apex_drift',  N'SA-East',  1440, N'Online'),
(N'cobalt_ray',  N'AP-South', 1050, N'Offline');
GO

-- 2. Matche (12 rows)
INSERT INTO dbo.Matche (Region, Status)
VALUES
(N'AP-South', N'Completed'),
(N'EU-West',  N'Completed'),
(N'NA-East',  N'InProgress'),
(N'AP-East',  N'Completed'),
(N'SA-East',  N'Completed'),
(N'AP-South', N'InProgress'),
(N'EU-West',  N'Completed'),
(N'NA-East',  N'Completed'),
(N'AP-East',  N'Completed'),
(N'SA-East',  N'InProgress'),
(N'AP-South', N'Completed'),
(N'EU-West',  N'Completed');
GO

-- 3. MatchParticipant (24 rows)
INSERT INTO dbo.MatchParticipant (MatchID, PlayerID, Team)
SELECT m.MatchID, p.PlayerID, ((ROW_NUMBER() OVER (ORDER BY m.MatchID, p.PlayerID) - 1) % 2) + 1
FROM dbo.Matche m
CROSS APPLY (SELECT TOP 2 PlayerID FROM dbo.Player ORDER BY NEWID()) p;
GO

-- 4. MatchResult (10 rows - for completed matches)
INSERT INTO dbo.MatchResult (MatchID, WinningTeam)
SELECT TOP 10 MatchID, ((MatchID % 2) + 1)
FROM dbo.Matche
WHERE Status = N'Completed'
ORDER BY MatchID;
GO

-- 5. LeaderboardEntry (15 rows)
INSERT INTO dbo.LeaderboardEntry (PlayerID, SkillRating)
SELECT PlayerID, SkillRating
FROM dbo.Player;
GO

-- 6. MatchmakingQueue (220 rows - highest-volume table)
;WITH Numbers AS (
    SELECT TOP (220) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a
    CROSS JOIN sys.all_objects b
)
INSERT INTO dbo.MatchmakingQueue (PlayerID, Region, SkillRating, JoinedAt, Status)
SELECT
    p.PlayerID,
    p.Region,
    p.SkillRating + ((n.n % 7) - 3) * 25,
    DATEADD(SECOND, -(n.n * 5), SYSUTCDATETIME()),
    CASE n.n % 3
        WHEN 0 THEN N'Matched'
        WHEN 1 THEN N'Waiting'
        ELSE N'Cancelled'
    END
FROM Numbers n
INNER JOIN dbo.Player p
    ON p.PlayerID = ((n.n - 1) % 15) + 1;
GO

-- Quick count check
SELECT N'Player' AS TableName, COUNT(*) AS [RowCount] FROM dbo.Player
UNION ALL SELECT N'MatchmakingQueue', COUNT(*) FROM dbo.MatchmakingQueue
UNION ALL SELECT N'Matche', COUNT(*) FROM dbo.Matche
UNION ALL SELECT N'MatchParticipant', COUNT(*) FROM dbo.MatchParticipant
UNION ALL SELECT N'MatchResult', COUNT(*) FROM dbo.MatchResult
UNION ALL SELECT N'LeaderboardEntry', COUNT(*) FROM dbo.LeaderboardEntry;

USE MatchArenaDB;
GO

-- 1. UNIQUE constraint test (duplicate username -> FAIL )
INSERT INTO dbo.Player (Username, Region, SkillRating, Status)
VALUES (N'arena_ace_01', N'AP-South', 1200, N'Online');

-- 2. CHECK constraint test (negative SkillRating -> FAIL )
INSERT INTO dbo.Player (Username, Region, SkillRating, Status)
VALUES (N'bad_rating_user', N'AP-South', -50, N'Online');

-- 3. FOREIGN KEY constraint test (invalid PlayerID -> FAIL)
INSERT INTO dbo.MatchmakingQueue (PlayerID, Region, SkillRating, Status)
VALUES (999999, N'AP-South', 1200, N'Waiting');

