# Nom Nom Lab 🦊

A kids' cooking learning platform (Duolingo-style) built with **ASP.NET Web Forms (C#, .NET Framework 4.7.2)** and **SQL Server LocalDB**.

Module: WAPP (Web Application Development).

## How to run it

1. **Set up the database** (only needed once, or whenever you want fresh data):
   - Double-click **`NomNomLab_WAPP/Setup-Database.bat`**.
   - It creates `App_Data/NomNomLab.mdf` on your LocalDB and fills it with the demo data.
   - (It uses `sqlcmd`, which comes with SQL Server / LocalDB.)
2. **Open** `NomNomLab_WAPP.slnx` in Visual Studio 2022.
3. **Press F5** to run. The site opens at the login page.

> The `.mdf`/`.ldf` database files are not stored in git (they are big and machine
> specific). Just run the setup script again on a new machine.

## Demo logins

| Role   | Email                   | Password    |
|--------|-------------------------|-------------|
| Admin  | admin@nomnomlab.com     | Admin123!   |
| Chef   | chef@nomnomlab.com      | Chef123!    |
| Parent | parent@nomnomlab.com    | Parent123!  |
| Kid    | kid@nomnomlab.com       | Kid123!     |
| Kid 2  | sam@nomnomlab.com       | Kid123!     |

After login everyone lands on `Default.aspx`, which sends them to their own area.

## How it is built

- **Login / roles:** Forms Authentication. The role is kept in the login cookie and
  re-built in `Global.asax`. Each role folder is locked down in `Web.config` with
  `<location>` rules (a kid can't open the Admin folder, etc.).
- **Database:** plain ADO.NET (`SqlConnection` / `SqlCommand`). All the database code
  goes through one small helper, `Code/Db.cs`, so the pages stay simple.
- **Game rules:** points, streaks, badges and lab unlocking live in
  `Code/Gamification.cs` so they work the same everywhere.
- **Look:** one stylesheet, `Content/site.css`. Each role has its own master page in
  `MasterPages/` (Kid, Parent, Chef, Admin, plus Public for login and Print for the
  certificate / recipe card).

## Team & branches

Work was split by area, one branch per person:

| Branch          | Member  | Area(s)                         |
|-----------------|---------|---------------------------------|
| `Child/Sawsan`  | Sawsan  | Login/Register, Kid area, Admin |
| `Parent/Sirui`  | Sirui   | Parent area                     |
| `Chef/Candy`    | Candy   | Chef area                       |

`master` holds the shared foundation (database, master pages, helpers) that everyone
branches from, and the finished areas are merged back into it.
