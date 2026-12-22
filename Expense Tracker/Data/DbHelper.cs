using Expense_Tracker.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper()
    {
        var setting = ConfigurationManager.ConnectionStrings["ExpenseDb"];
        if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            throw new InvalidOperationException("The ExpenseDb connection string is missing from App.config.");

        _connectionString = setting.ConnectionString;
    }

    public DataTable GetCategories()
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand("SELECT Id, Name FROM Categories ORDER BY Name", connection))
        using (var adapter = new SqlDataAdapter(command))
        {
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    public DataTable GetExpenses(int year, int? month, int? categoryId, string searchText)
    {
        var sql = @"
            SELECT e.Id, e.ExpenseDate, e.Amount, e.CategoryId,
                   COALESCE(c.Name, 'Uncategorized') AS CategoryName,
                   e.Description, e.PaymentMethod
            FROM Expenses e
            LEFT JOIN Categories c ON c.Id = e.CategoryId
            WHERE e.ExpenseDate >= @StartDate AND e.ExpenseDate < @EndDate";

        if (categoryId.HasValue)
            sql += " AND e.CategoryId = @CategoryId";

        if (!string.IsNullOrWhiteSpace(searchText))
            sql += " AND (e.Description LIKE @Search OR e.PaymentMethod LIKE @Search OR c.Name LIKE @Search)";

        sql += " ORDER BY e.ExpenseDate DESC, e.Id DESC";

        var startDate = month.HasValue
            ? new DateTime(year, month.Value, 1)
            : new DateTime(year, 1, 1);
        var endDate = month.HasValue ? startDate.AddMonths(1) : startDate.AddYears(1);

        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(sql, connection))
        using (var adapter = new SqlDataAdapter(command))
        {
            command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = startDate;
            command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = endDate;
            if (categoryId.HasValue)
                command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId.Value;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var term = searchText.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 4000).Value = "%" + term + "%";
            }

            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    public int InsertExpense(Expense expense)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(@"
            INSERT INTO Expenses (ExpenseDate, Amount, CategoryId, Description, PaymentMethod)
            OUTPUT INSERTED.Id
            VALUES (@Date, @Amount, @CategoryId, @Description, @PaymentMethod)", connection))
        {
            AddExpenseParameters(command, expense);
            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public void UpdateExpense(Expense expense)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(@"
            UPDATE Expenses
            SET ExpenseDate = @Date, Amount = @Amount, CategoryId = @CategoryId,
                Description = @Description, PaymentMethod = @PaymentMethod
            WHERE Id = @Id", connection))
        {
            AddExpenseParameters(command, expense);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = expense.Id;
            connection.Open();
            command.ExecuteNonQuery();
        }
    }

    public void DeleteExpense(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand("DELETE FROM Expenses WHERE Id = @Id", connection))
        {
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            connection.Open();
            command.ExecuteNonQuery();
        }
    }

    public decimal GetBudget(int month, int year)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand("SELECT Amount FROM Budgets WHERE Month = @Month AND Year = @Year", connection))
        {
            command.Parameters.Add("@Month", SqlDbType.Int).Value = month;
            command.Parameters.Add("@Year", SqlDbType.Int).Value = year;
            connection.Open();
            var result = command.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }
    }

    public decimal GetMonthlySpent(int month, int year)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(@"
            SELECT COALESCE(SUM(Amount), 0)
            FROM Expenses
            WHERE ExpenseDate >= @StartDate AND ExpenseDate < @EndDate", connection))
        {
            var startDate = new DateTime(year, month, 1);
            command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = startDate;
            command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = startDate.AddMonths(1);
            connection.Open();
            return Convert.ToDecimal(command.ExecuteScalar());
        }
    }

    public void InsertOrUpdateBudget(int month, int year, decimal amount)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(@"
            IF EXISTS (SELECT 1 FROM Budgets WHERE Month = @Month AND Year = @Year)
                UPDATE Budgets SET Amount = @Amount WHERE Month = @Month AND Year = @Year;
            ELSE
                INSERT INTO Budgets (Month, Year, Amount) VALUES (@Month, @Year, @Amount);", connection))
        {
            command.Parameters.Add("@Month", SqlDbType.Int).Value = month;
            command.Parameters.Add("@Year", SqlDbType.Int).Value = year;
            command.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amount;
            command.Parameters["@Amount"].Precision = 18;
            command.Parameters["@Amount"].Scale = 2;
            connection.Open();
            command.ExecuteNonQuery();
        }
    }

    public DataTable GetBudgetVsExpenses(int year)
    {
        using (var connection = new SqlConnection(_connectionString))
        using (var command = new SqlCommand(@"
            WITH Months AS
            (
                SELECT 1 AS Month UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
                UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8
                UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12
            ), MonthlyExpenses AS
            (
                SELECT MONTH(ExpenseDate) AS Month, SUM(Amount) AS Spent
                FROM Expenses
                WHERE ExpenseDate >= @StartDate AND ExpenseDate < @EndDate
                GROUP BY MONTH(ExpenseDate)
            )
            SELECT m.Month, COALESCE(b.Amount, 0) AS Budget, COALESCE(e.Spent, 0) AS Spent
            FROM Months m
            LEFT JOIN Budgets b ON b.Month = m.Month AND b.Year = @Year
            LEFT JOIN MonthlyExpenses e ON e.Month = m.Month
            ORDER BY m.Month", connection))
        using (var adapter = new SqlDataAdapter(command))
        {
            command.Parameters.Add("@Year", SqlDbType.Int).Value = year;
            command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = new DateTime(year, 1, 1);
            command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = new DateTime(year + 1, 1, 1);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    private static void AddExpenseParameters(SqlCommand command, Expense expense)
    {
        command.Parameters.Add("@Date", SqlDbType.DateTime).Value = expense.ExpenseDate;
        var amount = command.Parameters.Add("@Amount", SqlDbType.Decimal);
        amount.Precision = 18;
        amount.Scale = 2;
        amount.Value = expense.Amount;
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object)expense.CategoryId ?? DBNull.Value;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object)expense.Description ?? DBNull.Value;
        command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 100).Value = (object)expense.PaymentMethod ?? DBNull.Value;
    }
}
