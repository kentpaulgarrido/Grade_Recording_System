using System.Data;
using MySqlConnector;

namespace KentPaulGradeDesktop;

public static class Database
{
    public static DataTable Table(string sql, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(AppConfig.ConnectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        using var adapter = new MySqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static int Execute(string sql, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(AppConfig.ConnectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        return command.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params MySqlParameter[] parameters)
    {
        using var connection = new MySqlConnection(AppConfig.ConnectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        return command.ExecuteScalar();
    }

    public static MySqlParameter P(string name, object? value)
    {
        return new MySqlParameter(name, value ?? DBNull.Value);
    }
}
