@echo off
REM ===========================================================
REM  Nom Nom Lab - one click database setup
REM  Creates App_Data\NomNomLab.mdf on your LocalDB and seeds it.
REM  Just double click this file once before running the website.
REM ===========================================================

echo Setting up the Nom Nom Lab database...
echo (If the website is running, please stop it first.)

set "DbPath=%~dp0App_Data"

REM remove old database files so we can make a fresh one
if exist "%DbPath%\NomNomLab.mdf" del "%DbPath%\NomNomLab.mdf"
if exist "%DbPath%\NomNomLab_log.ldf" del "%DbPath%\NomNomLab_log.ldf"

sqlcmd -S "(LocalDB)\MSSQLLocalDB" -f 65001 -i "%~dp0App_Data\Database.sql"

echo.
echo Done. You can now run the website (press F5 in Visual Studio).
pause
