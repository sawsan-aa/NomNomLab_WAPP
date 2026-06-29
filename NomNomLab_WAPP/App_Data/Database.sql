-- ============================================================
-- Nom Nom Lab - database create + seed script
-- Run with Setup-Database.bat (it passes the App_Data path in).
-- This makes NomNomLab.mdf inside App_Data and then detaches it
-- so the website can attach it again by itself when it runs.
-- ============================================================

USE [master];
GO

-- start fresh every time we run the setup.
-- if the .mdf is sitting on disk but not attached, attach it first so we can
-- drop it cleanly (DROP DATABASE deletes the files for us).
IF DB_ID('NomNomLab') IS NULL
BEGIN
    BEGIN TRY
        CREATE DATABASE [NomNomLab] ON (FILENAME = '$(DbPath)\NomNomLab.mdf') FOR ATTACH;
    END TRY
    BEGIN CATCH
    END CATCH
END

IF DB_ID('NomNomLab') IS NOT NULL
BEGIN
    ALTER DATABASE [NomNomLab] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [NomNomLab];
END
GO

CREATE DATABASE [NomNomLab] ON PRIMARY
    (NAME = 'NomNomLab_data', FILENAME = '$(DbPath)\NomNomLab.mdf')
    LOG ON
    (NAME = 'NomNomLab_log', FILENAME = '$(DbPath)\NomNomLab_log.ldf');
GO

USE [NomNomLab];
GO

-- ---------- TABLES ----------

CREATE TABLE Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(20) NOT NULL,
    PermissionsJson NVARCHAR(200)
);

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(80) NOT NULL,
    Email NVARCHAR(120) NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    Salt NVARCHAR(50) NOT NULL,
    Role NVARCHAR(20) NOT NULL,            -- kid / parent / chef / admin
    Age INT NULL,
    AvatarType NVARCHAR(20) NULL,
    AvatarValue NVARCHAR(40) NULL,
    Points INT NOT NULL DEFAULT 0,
    StreakDays INT NOT NULL DEFAULT 0,
    LinkedParentId INT NULL,               -- a kid points to their parent
    IsActive BIT NOT NULL DEFAULT 1,
    JoinedAt DATETIME NOT NULL DEFAULT GETDATE(),
    LastActiveDate DATETIME NULL
);

CREATE TABLE Labs (
    LabId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(80) NOT NULL,
    Description NVARCHAR(300),
    OrderNo INT NOT NULL,
    ThemeColor NVARCHAR(20),
    IconName NVARCHAR(20),
    LockedByAdmin BIT NOT NULL DEFAULT 0
);

CREATE TABLE Sessions (
    SessionId INT IDENTITY(1,1) PRIMARY KEY,
    LabId INT NOT NULL,
    OrderNo INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Summary NVARCHAR(300),
    Type NVARCHAR(20) NOT NULL,            -- instructions / activeCooking
    RequiresParentVerification BIT NOT NULL DEFAULT 0,
    AllowsDishPhoto BIT NOT NULL DEFAULT 0,
    LockedByAdmin BIT NOT NULL DEFAULT 0,
    AuthorChefId INT NULL,
    IconName NVARCHAR(40) NULL
);

CREATE TABLE Interactions (
    InteractionId INT IDENTITY(1,1) PRIMARY KEY,
    SessionId INT NOT NULL,
    Kind NVARCHAR(30) NOT NULL,            -- dragDrop / tapSequence / sequencing / liquidMeasure / ovenDial
    Prompt NVARCHAR(200),
    DataJson NVARCHAR(MAX)
);

CREATE TABLE StepVideos (
    StepId INT IDENTITY(1,1) PRIMARY KEY,
    SessionId INT NOT NULL,
    OrderNo INT NOT NULL,
    StepText NVARCHAR(300),
    VideoUrl NVARCHAR(200),
    IllustrationRef NVARCHAR(40)
);

CREATE TABLE Recipes (
    RecipeId INT IDENTITY(1,1) PRIMARY KEY,
    SessionId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    Servings INT NOT NULL DEFAULT 1
);

CREATE TABLE RecipeIngredients (
    IngredientId INT IDENTITY(1,1) PRIMARY KEY,
    RecipeId INT NOT NULL,
    Name NVARCHAR(80) NOT NULL,
    Amount NVARCHAR(40),
    Unit NVARCHAR(30)
);

CREATE TABLE Quizzes (
    QuizId INT IDENTITY(1,1) PRIMARY KEY,
    SessionId INT NULL,
    LabId INT NULL,
    IsLabAssessment BIT NOT NULL DEFAULT 0,
    Title NVARCHAR(100),
    PassMark INT NOT NULL DEFAULT 60
);

CREATE TABLE QuizQuestions (
    QuestionId INT IDENTITY(1,1) PRIMARY KEY,
    QuizId INT NOT NULL,
    Text NVARCHAR(300) NOT NULL,
    ImageRef NVARCHAR(40) NULL,
    Options NVARCHAR(MAX) NOT NULL,        -- answers separated by a pipe |
    CorrectIndex INT NOT NULL,
    Explanation NVARCHAR(300) NULL
);

CREATE TABLE Progress (
    ProgressId INT IDENTITY(1,1) PRIMARY KEY,
    KidId INT NOT NULL,
    SessionId INT NULL,
    QuizId INT NULL,
    Status NVARCHAR(20) NOT NULL,          -- completed / passed / failed
    QuizScore INT NULL,
    CompletedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- when an admin unlocks a locked lesson for one specific kid, we add a row here
CREATE TABLE KidUnlocks (
    KidId INT NOT NULL,
    SessionId INT NOT NULL,
    PRIMARY KEY (KidId, SessionId)
);

CREATE TABLE DishSubmissions (
    SubmissionId INT IDENTITY(1,1) PRIMARY KEY,
    KidId INT NOT NULL,
    SessionId INT NOT NULL,
    PhotoPath NVARCHAR(200),
    Status NVARCHAR(20) NOT NULL DEFAULT 'pending',   -- pending / verified
    SubmittedAt DATETIME NOT NULL DEFAULT GETDATE(),
    VerifiedAt DATETIME NULL,
    ParentRating INT NULL,
    ParentComment NVARCHAR(300) NULL,
    ChefFeedback NVARCHAR(300) NULL
);

CREATE TABLE Badges (
    BadgeId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(60) NOT NULL,
    Description NVARCHAR(200),
    IconName NVARCHAR(20),
    UnlockCondition NVARCHAR(40)           -- a little code we check in C#
);

CREATE TABLE UserBadges (
    UserId INT NOT NULL,
    BadgeId INT NOT NULL,
    EarnedAt DATETIME NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (UserId, BadgeId)
);

CREATE TABLE Messages (
    MessageId INT IDENTITY(1,1) PRIMARY KEY,
    FromUserId INT NOT NULL,
    FromRole NVARCHAR(20),
    ToRole NVARCHAR(20),
    Kind NVARCHAR(30),
    Subject NVARCHAR(150),
    Body NVARCHAR(MAX),
    Reply NVARCHAR(MAX) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(20) NOT NULL DEFAULT 'unread'     -- unread / read / replied
);

-- a simple chat thread between a kid and their parent
CREATE TABLE ChatMessages (
    ChatId INT IDENTITY(1,1) PRIMARY KEY,
    KidId INT NOT NULL,
    FromRole NVARCHAR(20),        -- 'kid' or 'parent'
    Body NVARCHAR(500),
    AudioUrl NVARCHAR(200) NULL,  -- set when it's a recorded voice message
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ---------- SEED DATA ----------
-- we turn IDENTITY_INSERT on so we can pick the ids ourselves
-- and link the rows together easily.

SET IDENTITY_INSERT Roles ON;
INSERT INTO Roles (RoleId, Name, PermissionsJson) VALUES
 (1,'kid','doLessons'),
 (2,'parent','messageChef,verifyDishes'),
 (3,'chef','publishRecipes,reviewDishes'),
 (4,'admin','all');
SET IDENTITY_INSERT Roles OFF;

-- demo accounts (one per role). passwords are hashed (sha256 of salt:password).
-- admin@nomnomlab.com / Admin123!
-- chef@nomnomlab.com / Chef123!
-- parent@nomnomlab.com / Parent123!
-- kid@nomnomlab.com / Kid123!
SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId, Name, Email, PasswordHash, Salt, Role, Age, AvatarType, AvatarValue, Points, StreakDays, LinkedParentId, IsActive, LastActiveDate) VALUES
 (1,'Site Admin','admin@nomnomlab.com','a99167ee90a2ecd5785880cb8a6911144cd4259ecbc3be1902f6f1fad818bc7c','a1b2c3','admin',NULL,'emoji','fox',0,0,NULL,1,GETDATE()),
 (2,'Chef Ramy','chef@nomnomlab.com','4f75b22676069379f6ed7c2b784ae64e35114603ab2a3410b74c29111a34e5aa','d4e5f6','chef',NULL,'emoji','cook_Male',0,0,NULL,1,GETDATE()),
 (3,'Parent Pat','parent@nomnomlab.com','19e1436835b8d041e4dde33e56cdd0c2f38fc08d7a33d9886511eec51cd187ae','11aa22','parent',NULL,'emoji','child',0,0,NULL,1,GETDATE()),
 (4,'Kiddo Kim','kid@nomnomlab.com','8cd51b1c2300e44f51a19ebb44c5d4f89b156f28746242f70e227086330f12fb','99zz88','kid',9,'emoji','cat',150,3,3,1,GETDATE()),
 (5,'Sammy Sam','sam@nomnomlab.com','8cd51b1c2300e44f51a19ebb44c5d4f89b156f28746242f70e227086330f12fb','99zz88','kid',11,'emoji','tiger',50,1,3,1,GETDATE()),
 (6,'Chef Mia','mia@nomnomlab.com','8cd51b1c2300e44f51a19ebb44c5d4f89b156f28746242f70e227086330f12fb','99zz88','kid',10,'emoji','woman-cook',2380,24,3,1,GETDATE());
SET IDENTITY_INSERT Users OFF;
-- note: Sammy and Mia use the same password as Kiddo just for easy testing (Kid123!)
-- Chef Mia (id 6) is a finished-everything demo account, ready to claim the certificate

SET IDENTITY_INSERT Badges ON;
INSERT INTO Badges (BadgeId, Title, Description, IconName, UnlockCondition) VALUES
 (1,'Safety Star','Finished the Kitchen Safety lessons','star','LAB_1'),
 (2,'Squeaky Clean','Learned to wash up properly','soap','LAB_1'),
 (3,'Measuring Master','Got measuring just right','ruler','LAB_2'),
 (4,'First Recipe','Submitted your first dish photo','shallow-pan-of-food','FIRST_DISH'),
 (5,'Quiz Whiz','Got 100% on a quiz','brain','PERFECT_QUIZ'),
 (6,'Cold Kitchen Pro','Passed the Cold Kitchen lab','snowflake','LAB_2'),
 (7,'Warm Kitchen Pro','Passed the Warm Kitchen lab','fire','LAB_3'),
 (8,'Junior Chef','Finished all four labs','graduation-cap','ALL_LABS');
SET IDENTITY_INSERT Badges OFF;

SET IDENTITY_INSERT Labs ON;
INSERT INTO Labs (LabId, Title, Description, OrderNo, ThemeColor, IconName, LockedByAdmin) VALUES
 (1,'Kitchen Explorer','Learn kitchen safety and tools.',1,'#4A90D9','compass',0),
 (2,'Cold Kitchen','Measuring and no-cook recipes.',2,'#3FB6A8','snowflake',0),
 (3,'Warm Kitchen','Using the oven and stove safely.',3,'#F0883E','fire',0),
 (4,'Junior Chef','Put it all together!',4,'#9B6FD6','trophy',0);
SET IDENTITY_INSERT Labs OFF;

SET IDENTITY_INSERT Sessions ON;
INSERT INTO Sessions (SessionId, LabId, OrderNo, Title, Summary, Type, RequiresParentVerification, AllowsDishPhoto, LockedByAdmin, AuthorChefId) VALUES
 -- Lab 1
 (1,1,1,'Wash Your Hands','Learn the right way to wash your hands.','instructions',0,0,0,2),
 (2,1,2,'Kitchen Tools','Tap each tool to learn its job.','instructions',0,0,0,2),
 (3,1,3,'Safety First','Put the safety steps in order.','instructions',0,0,0,2),
 (4,1,4,'Make a Fruit Salad','Your first real recipe!','activeCooking',1,1,0,2),
 -- Lab 2
 (5,2,1,'Measuring Liquids','Fill the jug to the right line.','instructions',0,0,0,2),
 (6,2,2,'Cold Sandwich','Build a healthy sandwich.','activeCooking',1,1,0,2),
 (7,2,3,'Yogurt Parfait','Layer yogurt and fruit.','activeCooking',1,1,0,2),
 -- Lab 3
 (8,3,1,'Using the Oven','Set the oven dial to the right heat.','instructions',0,0,0,2),
 (9,3,2,'Scrambled Eggs','Cook eggs with an adult.','activeCooking',1,1,0,2),
 (10,3,3,'Toast and Beans','A warm easy meal.','activeCooking',1,1,0,2),
 -- Lab 4
 (11,4,1,'Plan a Meal','Drag the food groups onto the plate.','instructions',0,0,0,2),
 (12,4,2,'Mini Pizza','Make your own mini pizza.','activeCooking',1,1,0,2),
 (13,4,3,'Final Challenge','Cook a dish all by yourself.','activeCooking',1,1,0,2);
SET IDENTITY_INSERT Sessions OFF;

-- per session icons
UPDATE Sessions SET IconName='soap' WHERE SessionId=1;
UPDATE Sessions SET IconName='knife' WHERE SessionId=2;
UPDATE Sessions SET IconName='vest' WHERE SessionId=3;
UPDATE Sessions SET IconName='green-salad' WHERE SessionId=4;
UPDATE Sessions SET IconName='ruler' WHERE SessionId=5;
UPDATE Sessions SET IconName='sandwich' WHERE SessionId=6;
UPDATE Sessions SET IconName='yogurt' WHERE SessionId=7;
UPDATE Sessions SET IconName='thermometer' WHERE SessionId=8;
UPDATE Sessions SET IconName='shallow-pan-of-food' WHERE SessionId=9;
UPDATE Sessions SET IconName='pot-of-food' WHERE SessionId=10;
UPDATE Sessions SET IconName='compass' WHERE SessionId=11;
UPDATE Sessions SET IconName='pizza' WHERE SessionId=12;
UPDATE Sessions SET IconName='curry-rice' WHERE SessionId=13;


SET IDENTITY_INSERT Interactions ON;
INSERT INTO Interactions (InteractionId, SessionId, Kind, Prompt, DataJson) VALUES
 (1,1,'dragDrop','Drag the handwashing steps into the right order.','{"items":[{"icon":"potable-water","label":"Wet hands"},{"icon":"soap","label":"Add soap"},{"icon":"raised-hand","label":"Scrub for 20 seconds"},{"icon":"potable-water","label":"Rinse"},{"icon":"soap","label":"Dry hands"}]}'),
 (2,2,'tapSequence','Tap each tool to hear what it does.','{"items":[{"icon":"knife","label":"Knife - cuts food"},{"icon":"shallow-pan-of-food","label":"Spoon - stirs and scoops"},{"icon":"knife","label":"Fork - holds and mixes"},{"icon":"pot-of-food","label":"Bowl - holds food"}]}'),
 (3,3,'sequencing','Put the safety steps in the correct order.','{"items":["Tie back long hair","Wash your hands","Put on an apron","Ask an adult to help"]}'),
 (4,5,'liquidMeasure','Fill the jug to the target!','{"targetMl":250,"maxMl":500}'),
 (5,8,'ovenDial','Set the oven to the baking temperature!','{"targetC":180,"minC":100,"maxC":250}'),
 (6,11,'dragDrop','Drag a food from each group onto the plate.','{"items":[{"icon":"green-salad","label":"Fruit"},{"icon":"green-salad","label":"Vegetable"},{"icon":"sandwich","label":"Grain"},{"icon":"curry-rice","label":"Protein"}]}');
SET IDENTITY_INSERT Interactions OFF;

SET IDENTITY_INSERT Recipes ON;
INSERT INTO Recipes (RecipeId, SessionId, Title, Servings) VALUES
 (1,4,'Rainbow Fruit Salad',2),
 (2,6,'Healthy Cold Sandwich',1),
 (3,7,'Yogurt Parfait',1),
 (4,9,'Soft Scrambled Eggs',1),
 (5,10,'Toast and Beans',1),
 (6,12,'Mini Pizza',1),
 (7,13,'Chef Surprise',1);
SET IDENTITY_INSERT Recipes OFF;

SET IDENTITY_INSERT RecipeIngredients ON;
INSERT INTO RecipeIngredients (IngredientId, RecipeId, Name, Amount, Unit) VALUES
 (1,1,'Apple','1','piece'),
 (2,1,'Banana','1','piece'),
 (3,1,'Strawberries','5','pieces'),
 (4,1,'Orange','1','piece'),
 (5,1,'Honey','1','spoon'),
 (6,2,'Bread','2','slices'),
 (7,2,'Cheese','1','slice'),
 (8,2,'Lettuce','2','leaves'),
 (9,2,'Tomato','2','slices'),
 (10,3,'Yogurt','1','cup'),
 (11,3,'Berries','1','handful'),
 (12,3,'Granola','2','spoons'),
 (13,4,'Eggs','2','pieces'),
 (14,4,'Milk','2','spoons'),
 (15,4,'Butter','1','small spoon'),
 (16,5,'Bread','2','slices'),
 (17,5,'Baked beans','1','small can'),
 (18,6,'Pizza base','1','piece'),
 (19,6,'Tomato sauce','2','spoons'),
 (20,6,'Cheese','1','handful'),
 (21,7,'Your choice','-','-');
SET IDENTITY_INSERT RecipeIngredients OFF;

SET IDENTITY_INSERT StepVideos ON;
INSERT INTO StepVideos (StepId, SessionId, OrderNo, StepText, VideoUrl, IllustrationRef) VALUES
 (1,4,1,'Wash all the fruit.','','potable-water'),
 (2,4,2,'Ask an adult to help you cut the fruit into small pieces.','','knife'),
 (3,4,3,'Put all the fruit in a bowl.','','pot-of-food'),
 (4,4,4,'Drizzle a little honey and mix gently.','','pot-of-food'),
 (5,6,1,'Lay out two slices of bread.','','sandwich'),
 (6,6,2,'Add cheese, lettuce and tomato.','','sandwich'),
 (7,6,3,'Close the sandwich and cut in half.','','sandwich'),
 (8,9,1,'Crack the eggs into a bowl and add milk.','','shallow-pan-of-food'),
 (9,9,2,'Ask an adult to heat butter in a pan.','','shallow-pan-of-food'),
 (10,9,3,'Pour eggs in and stir slowly until soft.','','shallow-pan-of-food'),
 (11,12,1,'Spread tomato sauce on the base.','','green-salad'),
 (12,12,2,'Add cheese and your favourite toppings.','','sandwich'),
 (13,12,3,'Ask an adult to bake until the cheese melts.','','fire');
SET IDENTITY_INSERT StepVideos OFF;

SET IDENTITY_INSERT Quizzes ON;
INSERT INTO Quizzes (QuizId, SessionId, LabId, IsLabAssessment, Title, PassMark) VALUES
 (1,1,NULL,0,'Handwashing Quiz',60),
 (2,2,NULL,0,'Kitchen Tools Quiz',60),
 (3,5,NULL,0,'Measuring Quiz',60),
 (4,8,NULL,0,'Oven Quiz',60),
 (5,NULL,1,1,'Kitchen Explorer Assessment',60),
 (6,NULL,2,1,'Cold Kitchen Assessment',60),
 (7,NULL,3,1,'Warm Kitchen Assessment',60),
 (8,NULL,4,1,'Junior Chef Assessment',60);
SET IDENTITY_INSERT Quizzes OFF;

SET IDENTITY_INSERT QuizQuestions ON;
INSERT INTO QuizQuestions (QuestionId, QuizId, Text, Options, CorrectIndex, Explanation) VALUES
 (1,1,'How long should you scrub your hands?','About 5 seconds|About 20 seconds|You do not need to scrub',1,'20 seconds gets your hands really clean.'),
 (2,1,'When should you wash your hands?','Only after cooking|Before you start cooking|Never',1,'Always wash before you touch food.'),
 (3,2,'Which tool is used to cut food?','Spoon|Knife|Bowl',1,'A knife cuts - always ask an adult to help.'),
 (4,2,'What do we use a bowl for?','Holding food|Cutting food|Turning on the oven',0,'Bowls hold and mix food.'),
 (5,3,'How much is 250 ml on the jug?','Half of 500 ml|All of 500 ml|Two times 500 ml',0,'250 ml is half of 500 ml.'),
 (6,4,'A safe baking temperature is about?','50 C|180 C|400 C',1,'180 C is a common baking heat.'),
 -- Lab 1 assessment
 (7,5,'What do you do before cooking?','Wash hands|Eat the food|Run around',0,'Clean hands keep food safe.'),
 (8,5,'Who should help you use a knife?','Nobody|An adult|Your pet',1,'Always ask an adult.'),
 (9,5,'What is a bowl for?','Holding food|Cutting|Cleaning floors',0,'Bowls hold food.'),
 (10,5,'Long hair should be?','Loose|Tied back|Wet',1,'Tie hair back near food.'),
 -- Lab 2 assessment
 (11,6,'250 ml is how much of 500 ml?','Half|Double|None',0,'Half.'),
 (12,6,'A cold sandwich needs an oven?','Yes|No',1,'No cooking needed.'),
 (13,6,'What goes in a parfait?','Yogurt and fruit|Only water|Soap',0,'Yogurt and fruit.'),
 -- Lab 3 assessment
 (14,7,'Who turns on the oven?','You alone|An adult helps|The pet',1,'An adult helps.'),
 (15,7,'Scrambled eggs are cooked in a?','Pan|Bowl|Cup',0,'A pan on the stove.'),
 (16,7,'A safe bake heat is about?','180 C|500 C|10 C',0,'About 180 C.'),
 -- Lab 4 assessment
 (17,8,'A balanced plate has?','Only sweets|Different food groups|Only bread',1,'Mix the food groups.'),
 (18,8,'Before serving food you should?','Wash hands|Sneeze on it|Drop it',0,'Clean hands.'),
 (19,8,'A good junior chef always?','Skips safety|Asks an adult when needed|Makes a mess and leaves',1,'Stay safe and tidy.');
SET IDENTITY_INSERT QuizQuestions OFF;

-- extra fun cooking sessions (these use the remaining food icons)
SET IDENTITY_INSERT Sessions ON;
INSERT INTO Sessions (SessionId, LabId, OrderNo, Title, Summary, Type, RequiresParentVerification, AllowsDishPhoto, LockedByAdmin, AuthorChefId, IconName) VALUES
 (14,2,4,'Fruit Smoothie','Blend a cool fruity drink.','activeCooking',1,1,0,2,'cup-with-straw'),
 (15,2,5,'No-Bake Cookies','Make cookies with no oven.','activeCooking',1,1,0,2,'cookie'),
 (16,2,6,'Chocolate Treat','A little chocolate snack.','activeCooking',1,1,0,2,'chocolate-bar'),
 (17,3,4,'Fluffy Pancakes','Cook pancakes with an adult.','activeCooking',1,1,0,2,'pancakes'),
 (18,3,5,'Easy Pasta','Boil and mix simple pasta.','activeCooking',1,1,0,2,'pasta'),
 (19,4,4,'Mini Burger','Build a tiny burger.','activeCooking',1,1,0,2,'burger'),
 (20,4,5,'Decorate a Cupcake','Decorate a sweet cupcake.','activeCooking',1,1,0,2,'cupcake');
SET IDENTITY_INSERT Sessions OFF;

SET IDENTITY_INSERT Recipes ON;
INSERT INTO Recipes (RecipeId, SessionId, Title, Servings) VALUES
 (8,14,'Fruit Smoothie',1),(9,15,'No-Bake Cookies',2),(10,16,'Chocolate Treat',1),
 (11,17,'Fluffy Pancakes',2),(12,18,'Easy Pasta',1),(13,19,'Mini Burger',1),(14,20,'Cupcake',1);
SET IDENTITY_INSERT Recipes OFF;

SET IDENTITY_INSERT RecipeIngredients ON;
INSERT INTO RecipeIngredients (IngredientId, RecipeId, Name, Amount, Unit) VALUES
 (22,8,'Banana','1','piece'),(23,8,'Milk','1','cup'),(24,8,'Berries','1','handful'),
 (25,9,'Oats','1','cup'),(26,9,'Honey','2','spoons'),(27,9,'Cocoa','1','spoon'),
 (28,10,'Chocolate','2','squares'),(29,10,'Banana','1','piece'),
 (30,11,'Flour','1','cup'),(31,11,'Egg','1','piece'),(32,11,'Milk','1','cup'),
 (33,12,'Pasta','1','cup'),(34,12,'Tomato sauce','3','spoons'),
 (35,13,'Bun','1','piece'),(36,13,'Patty','1','piece'),(37,13,'Lettuce','1','leaf'),
 (38,14,'Cupcake','1','piece'),(39,14,'Frosting','1','spoon'),(40,14,'Sprinkles','1','pinch');
SET IDENTITY_INSERT RecipeIngredients OFF;

SET IDENTITY_INSERT StepVideos ON;
INSERT INTO StepVideos (StepId, SessionId, OrderNo, StepText, VideoUrl, IllustrationRef) VALUES
 (14,14,1,'Put fruit and milk in a blender.','','green-salad'),(15,14,2,'Ask an adult to blend it.','','cup-with-straw'),
 (16,15,1,'Mix oats, honey and cocoa.','','pot-of-food'),(17,15,2,'Roll into balls and chill.','','cookie'),
 (18,16,1,'Melt a little chocolate with an adult.','','fire'),(19,16,2,'Dip a banana and let it set.','','chocolate-bar'),
 (20,17,1,'Mix flour, egg and milk.','','pot-of-food'),(21,17,2,'Ask an adult to cook the pancakes.','','pancakes'),
 (22,18,1,'Ask an adult to boil the pasta.','','fire'),(23,18,2,'Mix in the tomato sauce.','','pasta'),
 (24,19,1,'Cook the patty with an adult.','','fire'),(25,19,2,'Build the burger in the bun.','','burger'),
 (26,20,1,'Spread frosting on the cupcake.','','cupcake'),(27,20,2,'Add sprinkles on top.','','cupcake');
SET IDENTITY_INSERT StepVideos OFF;

-- give Kiddo Kim (kid id 4) some progress so the demo looks alive
INSERT INTO Progress (KidId, SessionId, QuizId, Status, QuizScore, CompletedAt) VALUES
 (4,1,NULL,'completed',NULL,GETDATE()),
 (4,NULL,1,'passed',100,GETDATE()),
 (4,2,NULL,'completed',NULL,GETDATE()),
 (4,NULL,2,'passed',100,GETDATE()),
 (4,3,NULL,'completed',NULL,GETDATE());

-- one dish waiting for the parent to verify, plus one already verified
INSERT INTO DishSubmissions (KidId, SessionId, PhotoPath, Status, ParentRating, ParentComment, ChefFeedback) VALUES
 (4,4,'~/Uploads/demo_fruitsalad.jpg','pending',NULL,NULL,NULL),
 (5,4,'~/Uploads/demo_sandwich.jpg','verified',4,'Yummy, nice colours!','Great knife safety!');
UPDATE DishSubmissions SET VerifiedAt = GETDATE() WHERE Status = 'verified';

-- Kiddo already earned the Safety Star
INSERT INTO UserBadges (UserId, BadgeId) VALUES (4,1);

-- Chef Mia (id 6): finished every session and passed every lab assessment,
-- so her path is fully done and the Junior Chef certificate is ready to claim
INSERT INTO Progress (KidId, SessionId, Status, CompletedAt)
 SELECT 6, SessionId, 'completed', GETDATE() FROM Sessions;
INSERT INTO Progress (KidId, QuizId, Status, QuizScore, CompletedAt)
 SELECT 6, QuizId, 'passed', 100, GETDATE() FROM Quizzes WHERE IsLabAssessment = 1;
-- and give her all the badges (8 medals)
INSERT INTO UserBadges (UserId, BadgeId) SELECT 6, BadgeId FROM Badges;

-- a message from the parent to the chef
INSERT INTO Messages (FromUserId, FromRole, ToRole, Kind, Subject, Body, Status) VALUES
 (3,'parent','chef','question','Can my kid do Lab 2 early?','Hi Chef, my child is excited - can Lab 2 be unlocked sooner?','unread');
GO

-- a little demo chat between Kiddo (4) and Parent (3)
INSERT INTO ChatMessages (KidId, FromRole, Body) VALUES
 (4,'kid','Mum, I am making a fruit salad!'),
 (4,'parent','That is wonderful! Be careful with the knife.'),
 (4,'kid','Okay! Can I add honey?'),
 (4,'parent','Yes, just a little. Have fun!');
GO

-- detach so the website can attach the .mdf file itself
USE [master];
GO
EXEC sp_detach_db 'NomNomLab';
GO

PRINT 'Nom Nom Lab database created and seeded.';
GO
