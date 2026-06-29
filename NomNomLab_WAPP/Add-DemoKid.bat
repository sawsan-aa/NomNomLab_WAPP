@echo off
REM ===========================================================
REM  Nom Nom Lab - add the finished "Chef Mia" demo account
REM  This does NOT wipe your database. It only adds (or refreshes)
REM  one account, so everything you already made is kept.
REM  Please stop the website first, then double click this file.
REM ===========================================================

echo Adding the Chef Mia demo account...
echo (If the website is running, please stop it first.)

set "DbPath=%~dp0App_Data"

sqlcmd -S "(LocalDB)\MSSQLLocalDB" -f 65001 -i "%~dp0App_Data\Add-DemoKid.sql"

echo.
echo Done. Log in as  mia@nomnomlab.com  /  Kid123!
pause
