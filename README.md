# BlueLedger Expense Tracker

BlueLedger is a Windows desktop app for recording expenses, keeping monthly budgets, and reviewing spending in a clear dashboard. It is built with C# Windows Forms and SQL Server.

## Features

- Add, edit, and delete expense transactions
- Record category, description, amount, payment method, and date
- Filter transactions by year, month, category, and search text
- Set and update a budget for each month
- View monthly budget, spending, and remaining balance
- Compare budget and spending across the selected year
- Review spending by category
- Export the current filtered transaction list to CSV
- Switch between blue themed light and dark modes; the choice is saved for the next launch

## Requirements

- Windows
- Visual Studio with the .NET desktop development workload
- .NET Framework 4.7.2 targeting pack
- SQL Server or SQL Server LocalDB

## Set up the database

1. Create a database named `ExpenseTrackerDB` in SQL Server.
2. Run [`database/schema.sql`](database/schema.sql) against that database. It creates the tables and adds starter categories when they are missing.
3. In `Expense Tracker/App.config`, update the `ExpenseDb` connection string for your SQL Server instance. The default uses LocalDB:

   ```xml
   <add name="ExpenseDb"
        connectionString="Server=(localdb)\MSSQLLocalDB;Database=ExpenseTrackerDB;Trusted_Connection=True;"
        providerName="System.Data.SqlClient" />
   ```

For SQL Server Express, replace the server value with your instance name, such as `localhost\SQLEXPRESS`. Keep credentials and machine-specific connection settings out of public commits.

## Run

1. Open `Expense Tracker.sln` in Visual Studio.
2. Restore the packages if Visual Studio prompts you.
3. Set `Expense Tracker` as the startup project and run it.

The database tables used by the application are `Categories`, `Expenses`, and `Budgets`. If a database connection fails on launch, check the `ExpenseDb` connection string and confirm that the schema has been applied.

## Project layout

```text
Expense Tracker/
├── Data/DbHelper.cs
├── Forms/
├── Models/Expense.cs
├── App.config
└── Expense Tracker.csproj
database/
└── schema.sql
```



