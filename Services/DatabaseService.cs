using Microsoft.Data.Sqlite;
using CalculatorJournal.Models;
using System.Collections.Generic;

namespace CalculatorJournal.Services;

public class DatabaseService
{
    private readonly string _connectionString = "Data Source=history.db";

    public DatabaseService()
    {
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText =
        @"CREATE TABLE IF NOT EXISTS History (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Expression TEXT NOT NULL,
            Result TEXT NOT NULL
        );";

        cmd.ExecuteNonQuery();
    }

    public void Save(string expr, string res)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText =
        "INSERT INTO History (Expression, Result) VALUES ($e, $r)";

        cmd.Parameters.AddWithValue("$e", expr);
        cmd.Parameters.AddWithValue("$r", res);

        cmd.ExecuteNonQuery();
    }

    public List<CalculationRecord> GetAll()
    {
        var list = new List<CalculationRecord>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Expression, Result FROM History";

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new CalculationRecord
            {
                Id = reader.GetInt32(0),
                Expression = reader.GetString(1),
                Result = reader.GetString(2)
            });
        }

        return list;
    }
}