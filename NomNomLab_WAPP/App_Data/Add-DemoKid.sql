-- ============================================================
-- Nom Nom Lab - add the "Chef Mia" finished demo kid
-- Run with Add-DemoKid.bat. Unlike Database.sql this does NOT wipe
-- anything - it just adds (or refreshes) one account on the existing
-- database, so any data you already made is kept.
-- ============================================================

USE [master];
GO

-- the database file is normally detached when the website is stopped,
-- so attach it first (if it is not attached already).
IF DB_ID('NomNomLab') IS NULL
BEGIN
    BEGIN TRY
        CREATE DATABASE [NomNomLab] ON (FILENAME = '$(DbPath)\NomNomLab.mdf') FOR ATTACH;
    END TRY
    BEGIN CATCH
    END CATCH
END
GO

USE [NomNomLab];
GO

-- find Chef Mia, or create her if she is not there yet
DECLARE @kid INT;
SELECT @kid = UserId FROM Users WHERE Email = 'mia@nomnomlab.com';

IF @kid IS NULL
BEGIN
    INSERT INTO Users (Name, Email, PasswordHash, Salt, Role, Age, AvatarType, AvatarValue,
                       Points, StreakDays, LinkedParentId, IsActive, LastActiveDate)
    VALUES ('Chef Mia','mia@nomnomlab.com',
            '8cd51b1c2300e44f51a19ebb44c5d4f89b156f28746242f70e227086330f12fb','99zz88',
            'kid',10,'emoji','woman-cook',2380,24,3,1,GETDATE());
    SET @kid = SCOPE_IDENTITY();
END

-- make sure her stats look like the finished demo
UPDATE Users SET Points = 2380, StreakDays = 24, AvatarType = 'emoji',
                 AvatarValue = 'woman-cook', LinkedParentId = 3, IsActive = 1
WHERE UserId = @kid;

-- clear her old progress/badges so running this again is safe
DELETE FROM Progress   WHERE KidId  = @kid;
DELETE FROM UserBadges WHERE UserId = @kid;

-- every session finished, every lab assessment passed, all badges earned
INSERT INTO Progress (KidId, SessionId, Status, CompletedAt)
 SELECT @kid, SessionId, 'completed', GETDATE() FROM Sessions;
INSERT INTO Progress (KidId, QuizId, Status, QuizScore, CompletedAt)
 SELECT @kid, QuizId, 'passed', 100, GETDATE() FROM Quizzes WHERE IsLabAssessment = 1;
INSERT INTO UserBadges (UserId, BadgeId)
 SELECT @kid, BadgeId FROM Badges;

-- friendlier prompts that match the new game designs
UPDATE Interactions SET Prompt = 'Fill the jug to the target!'            WHERE Kind = 'liquidMeasure';
UPDATE Interactions SET Prompt = 'Set the oven to the baking temperature!' WHERE Kind = 'ovenDial';

PRINT 'Chef Mia is ready - log in as mia@nomnomlab.com / Kid123!';
GO

-- detach again so the website can attach the file itself next time it runs.
-- if the database is still in use we just leave it attached - that is fine,
-- the website will simply use the attached copy.
USE [master];
GO
BEGIN TRY
    EXEC sp_detach_db 'NomNomLab';
END TRY
BEGIN CATCH
    PRINT 'Database left attached (still in use) - that is okay, the website will use it.';
END CATCH
GO
