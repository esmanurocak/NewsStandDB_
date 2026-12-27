# NewsstandDB

DBMS course project, Group 6, Düzce University.
A database for the subscription records of a newspaper and magazine newsstand.
SQL Server back end, C# Windows Forms front end.

Group members: Edanur Bekrek, Edanur Tokar, Esmanur Ocak, Azra Duran

## Running the database

Open the files in the `Database` folder in SSMS and run them in this order:

1. `01_CreateTables.sql` - creates the database and the tables (deletes old data)
2. `02_Subscriptions.sql` (Bekrek)
3. `03_Customers.sql` (Ocak)
4. `04_Report1.sql` (Tokar)
5. `05_Report2.sql` (Duran)
6. `06_SampleData.sql` - sample data (it uses the triggers, so run it last)

If you run 01 again, run all the others again too.

Sample users: `Admin` / `Admin123`, and `selda`, `kerem`, `stajyer` with password `1234`.

ER diagram and schema are in the `Docs` folder (open with app.diagrams.net).

## Running the program

1. Run the database scripts first (see above).
2. Open `App/NewsstandApp.sln` in Visual Studio 2022. It needs the ".NET desktop development" workload (.NET Framework 4.8).
3. If your server is not `localhost\SQLEXPRESS`, change `Data Source` in `App/NewsstandApp/App.config` (for example `localhost`). Don't commit this change.
4. Press F5 and log in with `Admin` / `Admin123`.

## Notes

- Reports are saved as `.xls`. Excel says the file format and extension don't match, click Yes.
- Import/Export uses CSV files with `;`. A sample file is in `App/SampleFiles/customers_import.csv`.
- Backup writes `NewsstandDB.bak` to the backup folder of SQL Server. Restore reads the same file.
- Our procedures start with `usp_`. Don't use `sp_`, SQL Server looks for those in master first.
