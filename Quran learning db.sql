-- ================================
-- CREATE DATABASE
-- ================================

CREATE DATABASE QuranLearningSystem;
GO

USE QuranLearningSystem;
GO
-- ================================
-- USERS TABLE (Admin & User)
-- ================================
CREATE TABLE Users 
(
    -- UserId: Aqoonsiga gaarka ah ee user kasta
    -- IDENTITY -> si automatic ah ayuu u kordhaa (1,2,3...)
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    LastName  NVARCHAR(50) NOT NULL,

    -- FullName: magac buuxa (FirstName + LastName)
    -- AS -> computed column
    -- PERSISTED -> DB-ga ayuu si rasmi ah ugu kaydsan yahay
    FullName AS (FirstName + ' ' + LastName) PERSISTED,

    -- UserName: username-ka user-ka
    -- UNIQUE -> lama oggola labo user oo isku username ah
    UserName NVARCHAR(50) NOT NULL UNIQUE,

    -- Email: email-ka user-ka
    -- UNIQUE -> email walba hal user kaliya
    Email NVARCHAR(100) NOT NULL UNIQUE,

    -- PasswordHash: password-ka oo hashed ah (security)
    PasswordHash NVARCHAR(255) NOT NULL,

    -- CreatedAt: waqtiga user-ka la sameeyay
    -- GETDATE() -> waqtiga hadda jira
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Ku dar column Role
-- Role -> User ama Admin
-- DEFAULT 'User' -> haddii aan la sheegin, User ayuu noqonayaa
ALTER TABLE Users
ADD Role NVARCHAR(20) NOT NULL DEFAULT 'User';


-- ================================
-- INSERT ADMIN USER
-- ================================

-- Ku dar Admin default ah
INSERT INTO Users
(
    FirstName,
    LastName,
    UserName,
    Email,
    PasswordHash,
    CreatedAt,
    Role
)
VALUES
(
    'System',                 -- FirstName
    'Admin',                  -- LastName
    'admin',                  -- Username
    'admin@gmail.com',        -- Email
    '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4', -- Password hash
    GETDATE(),                -- Waqtiga la abuuray
    'Admin'                   -- Role = Admin
);


-- ================================
-- USER PROGRESS TABLE
-- ================================

-- Table-kan wuxuu kaydiyaa progress-ka user kasta
-- Surah kasta ayuu la socdaa
CREATE TABLE UserProgress
(
    -- ProgressId: aqoonsiga progress record-ka
    ProgressId INT IDENTITY(1,1) PRIMARY KEY,

    -- UserId: user-ka progress-kan iska leh
    UserId INT NOT NULL,

    -- SurahIndex: lambar tilmaamaya Surah (1–114)
    SurahIndex INT NOT NULL,

    -- Status:
    -- 0 = Untouched (lama bilaabin)
    -- 1 = InProgress (wuu dhex marayaa)
    -- 2 = Completed (waa la dhameeyay)
    Status INT NOT NULL,

    -- Foreign Key:
    -- UserProgress.UserId wuxuu ku xiranyahay Users.UserId
    -- si loo hubiyo in progress la gelin user jira oo kaliya
    CONSTRAINT FK_UserProgress_User
        FOREIGN KEY (UserId) REFERENCES Users(UserId)
);


-- ================================
-- VIEW USERS (TEST)
-- ================================

-- Eeg dhammaan users-ka
SELECT * FROM Users;
