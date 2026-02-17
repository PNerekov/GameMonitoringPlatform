
GO
/* === Roles (Admin/User) === */
CREATE TABLE Role (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);
GO
INSERT INTO Role (Name) VALUES
('Admin'),
('User');
GO
/* === Gamers (users) === */
CREATE TABLE Gamer (
    Id                INT IDENTITY(1,1) PRIMARY KEY,
    Username          NVARCHAR(50)  NOT NULL UNIQUE,
    Email             NVARCHAR(256) NOT NULL UNIQUE,
    PwdHash           NVARCHAR(256) NOT NULL,
    PwdSalt           NVARCHAR(256) NOT NULL,
    FirstName         NVARCHAR(100) NOT NULL,
    LastName          NVARCHAR(100) NOT NULL,
    Phone             NVARCHAR(50)  NULL,
    RoleId            INT NOT NULL,
    CONSTRAINT FK_Gamer_Role FOREIGN KEY (RoleId) REFERENCES Role(Id)
);

GO
/* === GameType (1–N with Game) === */
CREATE TABLE GameType (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(512) NULL
);
GO
INSERT INTO GameType (Name, Description) VALUES
('Singleplayer', 'Solo experience'),
('Multiplayer',  'Multiple players compete or cooperate'),
('Co-op',        'Collaborative multiplayer');
GO
/* === Genre (M–N with Game) === */
CREATE TABLE Genre (
    Id   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(512) NULL
);
GO
INSERT INTO Genre (Name, Description) VALUES
('Action',     'Combat-focused'),
('RPG',        'Character progression'),
('Strategy',   'Plan and execute'),
('Simulation', 'Sim/management'),
('Adventure',  'Story/exploration');
GO
/* === Game (primary entity) === */
CREATE TABLE Game (
    Id                 INT IDENTITY(1,1) PRIMARY KEY,
    Name               NVARCHAR(256) NOT NULL UNIQUE,
    Description        NVARCHAR(MAX) NOT NULL,
    ReleaseYear        INT NOT NULL,
    AvgPlaytimeMinutes INT NOT NULL,
    Studio             NVARCHAR(256) NOT NULL,
    CoverImageUrl      NVARCHAR(512) NULL,
    GameTypeId         INT NOT NULL
        CONSTRAINT FK_Game_GameType REFERENCES GameType(Id),
    CreatedAt          DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt          DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
CREATE INDEX IX_Game_Name        ON Game (Name);
CREATE INDEX IX_Game_GameTypeId  ON Game (GameTypeId);
CREATE INDEX IX_Game_ReleaseYear ON Game (ReleaseYear);
GO
INSERT INTO Game (Name, Description, ReleaseYear, AvgPlaytimeMinutes, Studio, CoverImageUrl, GameTypeId)
VALUES
('Star Realms', 'Fast-paced space combat card game on PC', 2020, 45, 'White Wizard', NULL, 2),
('Mystic Quest','Exploration-forward indie adventure',    2023, 120,'IndieStudio',  NULL, 1);
GO
/* === GameGenre (M–N bridge) === */
CREATE TABLE GameGenre (
    GameId  INT NOT NULL,
    GenreId INT NOT NULL,
    CONSTRAINT PK_GameGenre PRIMARY KEY (GameId, GenreId),
    CONSTRAINT FK_GameGenre_Game  FOREIGN KEY (GameId)  REFERENCES Game(Id)  ON DELETE CASCADE,
    CONSTRAINT FK_GameGenre_Genre FOREIGN KEY (GenreId) REFERENCES Genre(Id)
);
GO
-- Link genres
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g JOIN Genre ge ON ge.Name IN ('Strategy','Action') WHERE g.Name='Star Realms';
INSERT INTO GameGenre (GameId, GenreId)
SELECT g.Id, ge.Id FROM Game g JOIN Genre ge ON ge.Name IN ('Adventure','RPG') WHERE g.Name='Mystic Quest';
GO
/* === Review (ratings + optional approval) === */
CREATE TABLE Review (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    GamerId   INT NOT NULL
        CONSTRAINT FK_Review_Gamer REFERENCES Gamer(Id),
    GameId    INT NOT NULL
        CONSTRAINT FK_Review_Game  REFERENCES Game(Id),
    Rating    TINYINT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Title     NVARCHAR(256) NULL,
    Body      NVARCHAR(MAX) NULL,
    Approved  BIT NULL, -- NULL = pending, 1 = approved, 0 = rejected
    CreatedAt DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UX_Review_Gamer_Game UNIQUE (GamerId, GameId)
);
GO
CREATE INDEX IX_Review_GameId   ON Review (GameId);
CREATE INDEX IX_Review_GamerId  ON Review (GamerId);
CREATE INDEX IX_Review_Approved ON Review (Approved);
GO
/* === Log table (for CRUD logging) === */
CREATE TABLE Log (
    Id        BIGINT IDENTITY(1,1) PRIMARY KEY,
    Timestamp DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME(),
    Level     NVARCHAR(20) NOT NULL,
    Message   NVARCHAR(1024) NOT NULL
);
GO
ALTER TABLE Gamer
ADD ResetToken NVARCHAR(200) NULL,
    ResetTokenExpires DATETIME2 NULL;
GO
	IF NOT EXISTS(SELECT 1 FROM GameType WHERE Name='Singleplayer')
INSERT INTO GameType (Name, Description) VALUES ('Singleplayer', 'Solo experience');
IF NOT EXISTS(SELECT 1 FROM GameType WHERE Name='Multiplayer')
INSERT INTO GameType (Name, Description) VALUES ('Multiplayer',  'Multiple players compete or cooperate');
IF NOT EXISTS(SELECT 1 FROM GameType WHERE Name='Co-op')
INSERT INTO GameType (Name, Description) VALUES ('Co-op',        'Collaborative multiplayer');
IF NOT EXISTS(SELECT 1 FROM GameType WHERE Name='Console')
INSERT INTO GameType (Name, Description) VALUES ('Console',      'Home/handheld console');
IF NOT EXISTS(SELECT 1 FROM GameType WHERE Name='Mobile')
INSERT INTO GameType (Name, Description) VALUES ('Mobile',       'Phone/tablet');
GO

GO
INSERT INTO Game (Name, Description, ReleaseYear, AvgPlaytimeMinutes, Studio, GameTypeId, CoverImageUrl, CreatedAt, UpdatedAt) VALUES
('Game 1', 'Dummy description for Game 1', 1970, 120, 'Studio A', 1, 'https://example.com/covers/game1.jpg', GETDATE(), GETDATE()),
('Game 2', 'Dummy description for Game 2', 1971, 200, 'Studio B', 2, 'https://example.com/covers/game2.jpg', GETDATE(), GETDATE()),
('Game 3', 'Dummy description for Game 3', 1972, 95, 'Studio C', 3, 'https://example.com/covers/game3.jpg', GETDATE(), GETDATE()),
('Game 4', 'Dummy description for Game 4', 1973, 300, 'Studio D', 4, 'https://example.com/covers/game4.jpg', GETDATE(), GETDATE()),
('Game 5', 'Dummy description for Game 5', 1974, 150, 'Studio E', 5, 'https://example.com/covers/game5.jpg', GETDATE(), GETDATE()),
('Game 6', 'Dummy description for Game 6', 1975, 250, 'Studio F', 1, 'https://example.com/covers/game6.jpg', GETDATE(), GETDATE()),
('Game 7', 'Dummy description for Game 7', 1976, 180, 'Studio G', 2, 'https://example.com/covers/game7.jpg', GETDATE(), GETDATE()),
('Game 8', 'Dummy description for Game 8', 1977, 400, 'Studio H', 3, 'https://example.com/covers/game8.jpg', GETDATE(), GETDATE()),
('Game 9', 'Dummy description for Game 9', 1978, 60, 'Studio I', 4, 'https://example.com/covers/game9.jpg', GETDATE(), GETDATE()),
('Game 10', 'Dummy description for Game 10', 1979, 350, 'Studio J', 5, 'https://example.com/covers/game10.jpg', GETDATE(), GETDATE()),
('Game 11', 'Dummy description for Game 11', 1980, 500, 'Studio K', 1, 'https://example.com/covers/game11.jpg', GETDATE(), GETDATE()),
('Game 12', 'Dummy description for Game 12', 1981, 220, 'Studio L', 2, 'https://example.com/covers/game12.jpg', GETDATE(), GETDATE()),
('Game 13', 'Dummy description for Game 13', 1982, 175, 'Studio M', 3, 'https://example.com/covers/game13.jpg', GETDATE(), GETDATE()),
('Game 14', 'Dummy description for Game 14', 1983, 80, 'Studio N', 4, 'https://example.com/covers/game14.jpg', GETDATE(), GETDATE()),
('Game 15', 'Dummy description for Game 15', 1984, 270, 'Studio O', 5, 'https://example.com/covers/game15.jpg', GETDATE(), GETDATE()),
('Game 16', 'Dummy description for Game 16', 1985, 60, 'Studio P', 1, 'https://example.com/covers/game16.jpg', GETDATE(), GETDATE()),
('Game 17', 'Dummy description for Game 17', 1986, 90, 'Studio Q', 2, 'https://example.com/covers/game17.jpg', GETDATE(), GETDATE()),
('Game 18', 'Dummy description for Game 18', 1987, 310, 'Studio R', 3, 'https://example.com/covers/game18.jpg', GETDATE(), GETDATE()),
('Game 19', 'Dummy description for Game 19', 1988, 440, 'Studio S', 4, 'https://example.com/covers/game19.jpg', GETDATE(), GETDATE()),
('Game 20', 'Dummy description for Game 20', 1989, 120, 'Studio T', 5, 'https://example.com/covers/game20.jpg', GETDATE(), GETDATE()),
('Game 21', 'Dummy description for Game 21', 1990, 200, 'Studio U', 1, 'https://example.com/covers/game21.jpg', GETDATE(), GETDATE()),
('Game 22', 'Dummy description for Game 22', 1991, 250, 'Studio V', 2, 'https://example.com/covers/game22.jpg', GETDATE(), GETDATE()),
('Game 23', 'Dummy description for Game 23', 1992, 130, 'Studio W', 3, 'https://example.com/covers/game23.jpg', GETDATE(), GETDATE()),
('Game 24', 'Dummy description for Game 24', 1993, 95, 'Studio X', 4, 'https://example.com/covers/game24.jpg', GETDATE(), GETDATE()),
('Game 25', 'Dummy description for Game 25', 1994, 180, 'Studio Y', 5, 'https://example.com/covers/game25.jpg', GETDATE(), GETDATE()),
('Game 26', 'Dummy description for Game 26', 1995, 275, 'Studio Z', 1, 'https://example.com/covers/game26.jpg', GETDATE(), GETDATE()),
('Game 27', 'Dummy description for Game 27', 1996, 145, 'Studio A', 2, 'https://example.com/covers/game27.jpg', GETDATE(), GETDATE()),
('Game 28', 'Dummy description for Game 28', 1997, 350, 'Studio B', 3, 'https://example.com/covers/game28.jpg', GETDATE(), GETDATE()),
('Game 29', 'Dummy description for Game 29', 1998, 490, 'Studio C', 4, 'https://example.com/covers/game29.jpg', GETDATE(), GETDATE()),
('Game 30', 'Dummy description for Game 30', 1999, 410, 'Studio D', 5, 'https://example.com/covers/game30.jpg', GETDATE(), GETDATE()),
('Game 31', 'Dummy description for Game 31', 2000, 220, 'Studio E', 1, 'https://example.com/covers/game31.jpg', GETDATE(), GETDATE()),
('Game 32', 'Dummy description for Game 32', 2001, 140, 'Studio F', 2, 'https://example.com/covers/game32.jpg', GETDATE(), GETDATE()),
('Game 33', 'Dummy description for Game 33', 2002, 190, 'Studio G', 3, 'https://example.com/covers/game33.jpg', GETDATE(), GETDATE()),
('Game 34', 'Dummy description for Game 34', 2003, 250, 'Studio H', 4, 'https://example.com/covers/game34.jpg', GETDATE(), GETDATE()),
('Game 35', 'Dummy description for Game 35', 2004, 60, 'Studio I', 5, 'https://example.com/covers/game35.jpg', GETDATE(), GETDATE()),
('Game 36', 'Dummy description for Game 36', 2005, 320, 'Studio J', 1, 'https://example.com/covers/game36.jpg', GETDATE(), GETDATE()),
('Game 37', 'Dummy description for Game 37', 2006, 150, 'Studio K', 2, 'https://example.com/covers/game37.jpg', GETDATE(), GETDATE()),
('Game 38', 'Dummy description for Game 38', 2007, 260, 'Studio L', 3, 'https://example.com/covers/game38.jpg', GETDATE(), GETDATE()),
('Game 39', 'Dummy description for Game 39', 2008, 370, 'Studio M', 4, 'https://example.com/covers/game39.jpg', GETDATE(), GETDATE()),
('Game 40', 'Dummy description for Game 40', 2009, 480, 'Studio N', 5, 'https://example.com/covers/game40.jpg', GETDATE(), GETDATE()),
('Game 41', 'Dummy description for Game 41', 2010, 200, 'Studio O', 1, 'https://example.com/covers/game41.jpg', GETDATE(), GETDATE()),
('Game 42', 'Dummy description for Game 42', 2011, 180, 'Studio P', 2, 'https://example.com/covers/game42.jpg', GETDATE(), GETDATE()),
('Game 43', 'Dummy description for Game 43', 2012, 75, 'Studio Q', 3, 'https://example.com/covers/game43.jpg', GETDATE(), GETDATE()),
('Game 44', 'Dummy description for Game 44', 2013, 400, 'Studio R', 4, 'https://example.com/covers/game44.jpg', GETDATE(), GETDATE()),
('Game 45', 'Dummy description for Game 45', 2014, 360, 'Studio S', 5, 'https://example.com/covers/game45.jpg', GETDATE(), GETDATE()),
('Game 46', 'Dummy description for Game 46', 2015, 140, 'Studio T', 1, 'https://example.com/covers/game46.jpg', GETDATE(), GETDATE()),
('Game 47', 'Dummy description for Game 47', 2016, 200, 'Studio U', 2, 'https://example.com/covers/game47.jpg', GETDATE(), GETDATE()),
('Game 48', 'Dummy description for Game 48', 2017, 310, 'Studio V', 3, 'https://example.com/covers/game48.jpg', GETDATE(), GETDATE()),
('Game 49', 'Dummy description for Game 49', 2018, 275, 'Studio W', 4, 'https://example.com/covers/game49.jpg', GETDATE(), GETDATE()),
('Game 50', 'Dummy description for Game 50', 2019, 330, 'Studio X', 5, 'https://example.com/covers/game50.jpg', GETDATE(), GETDATE()),
('Game 51', 'Dummy description for Game 51', 2020, 95, 'Studio Y', 1, 'https://example.com/covers/game51.jpg', GETDATE(), GETDATE()),
('Game 52', 'Dummy description for Game 52', 2021, 150, 'Studio Z', 2, 'https://example.com/covers/game52.jpg', GETDATE(), GETDATE()),
('Game 53', 'Dummy description for Game 53', 2022, 230, 'Studio A', 3, 'https://example.com/covers/game53.jpg', GETDATE(), GETDATE()),
('Game 54', 'Dummy description for Game 54', 2023, 450, 'Studio B', 4, 'https://example.com/covers/game54.jpg', GETDATE(), GETDATE()),
('Game 55', 'Dummy description for Game 55', 1970, 180, 'Studio C', 5, 'https://example.com/covers/game55.jpg', GETDATE(), GETDATE()),
('Game 56', 'Dummy description for Game 56', 1971, 120, 'Studio D', 1, 'https://example.com/covers/game56.jpg', GETDATE(), GETDATE()),
('Game 57', 'Dummy description for Game 57', 1972, 260, 'Studio E', 2, 'https://example.com/covers/game57.jpg', GETDATE(), GETDATE()),
('Game 58', 'Dummy description for Game 58', 1973, 75, 'Studio F', 3, 'https://example.com/covers/game58.jpg', GETDATE(), GETDATE()),
('Game 59', 'Dummy description for Game 59', 1974, 300, 'Studio G', 4, 'https://example.com/covers/game59.jpg', GETDATE(), GETDATE()),
('Game 60', 'Dummy description for Game 60', 1975, 400, 'Studio H', 5, 'https://example.com/covers/game60.jpg', GETDATE(), GETDATE()),
('Game 61', 'Dummy description for Game 61', 1976, 220, 'Studio I', 1, 'https://example.com/covers/game61.jpg', GETDATE(), GETDATE()),
('Game 62', 'Dummy description for Game 62', 1977, 310, 'Studio J', 2, 'https://example.com/covers/game62.jpg', GETDATE(), GETDATE()),
('Game 63', 'Dummy description for Game 63', 1978, 130, 'Studio K', 3, 'https://example.com/covers/game63.jpg', GETDATE(), GETDATE()),
('Game 64', 'Dummy description for Game 64', 1979, 95, 'Studio L', 4, 'https://example.com/covers/game64.jpg', GETDATE(), GETDATE()),
('Game 65', 'Dummy description for Game 65', 1980, 250, 'Studio M', 5, 'https://example.com/covers/game65.jpg', GETDATE(), GETDATE()),
('Game 66', 'Dummy description for Game 66', 1981, 280, 'Studio N', 1, 'https://example.com/covers/game66.jpg', GETDATE(), GETDATE()),
('Game 67', 'Dummy description for Game 67', 1982, 120, 'Studio O', 2, 'https://example.com/covers/game67.jpg', GETDATE(), GETDATE()),
('Game 68', 'Dummy description for Game 68', 1983, 320, 'Studio P', 3, 'https://example.com/covers/game68.jpg', GETDATE(), GETDATE()),
('Game 69', 'Dummy description for Game 69', 1984, 175, 'Studio Q', 4, 'https://example.com/covers/game69.jpg', GETDATE(), GETDATE()),
('Game 70', 'Dummy description for Game 70', 1985, 470, 'Studio R', 5, 'https://example.com/covers/game70.jpg', GETDATE(), GETDATE()),
('Game 71', 'Dummy description for Game 71', 1986, 330, 'Studio S', 1, 'https://example.com/covers/game71.jpg', GETDATE(), GETDATE()),
('Game 72', 'Dummy description for Game 72', 1987, 115, 'Studio T', 2, 'https://example.com/covers/game72.jpg', GETDATE(), GETDATE()),
('Game 73', 'Dummy description for Game 73', 1988, 280, 'Studio U', 3, 'https://example.com/covers/game73.jpg', GETDATE(), GETDATE()),
('Game 74', 'Dummy description for Game 74', 1989, 230, 'Studio V', 4, 'https://example.com/covers/game74.jpg', GETDATE(), GETDATE()),
('Game 75', 'Dummy description for Game 75', 1990, 410, 'Studio W', 5, 'https://example.com/covers/game75.jpg', GETDATE(), GETDATE()),
('Game 76', 'Dummy description for Game 76', 1991, 170, 'Studio X', 1, 'https://example.com/covers/game76.jpg', GETDATE(), GETDATE()),
('Game 77', 'Dummy description for Game 77', 1992, 140, 'Studio Y', 2, 'https://example.com/covers/game77.jpg', GETDATE(), GETDATE()),
('Game 78', 'Dummy description for Game 78', 1993, 275, 'Studio Z', 3, 'https://example.com/covers/game78.jpg', GETDATE(), GETDATE()),
('Game 79', 'Dummy description for Game 79', 1994, 85, 'Studio A', 4, 'https://example.com/covers/game79.jpg', GETDATE(), GETDATE()),
('Game 80', 'Dummy description for Game 80', 1995, 145, 'Studio B', 5, 'https://example.com/covers/game80.jpg', GETDATE(), GETDATE()),
('Game 81', 'Dummy description for Game 81', 1996, 315, 'Studio C', 1, 'https://example.com/covers/game81.jpg', GETDATE(), GETDATE()),
('Game 82', 'Dummy description for Game 82', 1997, 490, 'Studio D', 2, 'https://example.com/covers/game82.jpg', GETDATE(), GETDATE()),
('Game 83', 'Dummy description for Game 83', 1998, 200, 'Studio E', 3, 'https://example.com/covers/game83.jpg', GETDATE(), GETDATE()),
('Game 84', 'Dummy description for Game 84', 1999, 360, 'Studio F', 4, 'https://example.com/covers/game84.jpg', GETDATE(), GETDATE()),
('Game 85', 'Dummy description for Game 85', 2000, 280, 'Studio G', 5, 'https://example.com/covers/game85.jpg', GETDATE(), GETDATE()),
('Game 86', 'Dummy description for Game 86', 2001, 440, 'Studio H', 1, 'https://example.com/covers/game86.jpg', GETDATE(), GETDATE()),
('Game 87', 'Dummy description for Game 87', 2002, 150, 'Studio I', 2, 'https://example.com/covers/game87.jpg', GETDATE(), GETDATE()),
('Game 88', 'Dummy description for Game 88', 2003, 115, 'Studio J', 3, 'https://example.com/covers/game88.jpg', GETDATE(), GETDATE()),
('Game 89', 'Dummy description for Game 89', 2004, 335, 'Studio K', 4, 'https://example.com/covers/game89.jpg', GETDATE(), GETDATE()),
('Game 90', 'Dummy description for Game 90', 2005, 270, 'Studio L', 5, 'https://example.com/covers/game90.jpg', GETDATE(), GETDATE()),
('Game 91', 'Dummy description for Game 91', 2006, 360, 'Studio M', 1, 'https://example.com/covers/game91.jpg', GETDATE(), GETDATE()),
('Game 92', 'Dummy description for Game 92', 2007, 90, 'Studio N', 2, 'https://example.com/covers/game92.jpg', GETDATE(), GETDATE()),
('Game 93', 'Dummy description for Game 93', 2008, 130, 'Studio O', 3, 'https://example.com/covers/game93.jpg', GETDATE(), GETDATE()),
('Game 94', 'Dummy description for Game 94', 2009, 295, 'Studio P', 4, 'https://example.com/covers/game94.jpg', GETDATE(), GETDATE()),
('Game 95', 'Dummy description for Game 95', 2010, 240, 'Studio Q', 5, 'https://example.com/covers/game95.jpg', GETDATE(), GETDATE()),
('Game 96', 'Dummy description for Game 96', 2011, 180, 'Studio R', 1, 'https://example.com/covers/game96.jpg', GETDATE(), GETDATE()),
('Game 97', 'Dummy description for Game 97', 2012, 150, 'Studio S', 2, 'https://example.com/covers/game97.jpg', GETDATE(), GETDATE()),
('Game 98', 'Dummy description for Game 98', 2013, 310, 'Studio T', 3, 'https://example.com/covers/game98.jpg', GETDATE(), GETDATE()),
('Game 99', 'Dummy description for Game 99', 2014, 220, 'Studio U', 4, 'https://example.com/covers/game99.jpg', GETDATE(), GETDATE()),
('Game 100', 'Dummy description for Game 100', 2015, 175, 'Studio V', 5, 'https://example.com/covers/game100.jpg', GETDATE(), GETDATE());
GO
