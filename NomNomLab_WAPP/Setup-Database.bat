@echo off
REM ===========================================================
REM  Nom Nom Lab - one click database setup
REM  Creates App_Data\NomNomLab.mdf on your LocalDB and seeds it.
REM  Just double click this file once before running the website.
REM ===========================================================

echo Setting up the Nom Nom Lab database...

set "DbPath=%~dp0App_Data"
sqlcmd -S "(LocalDB)\MSSQLLocalDB" -i "%~dp0App_Data\Database.sql"

echo.
echo Done. You can now run the website (press F5 in Visual Studio).
pause
