using Microsoft.Data.SqlClient;

namespace CodeExamples.BadCode;

public class DataProcessor
{
    private static readonly string connectionString = 
        "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";

    public List<int> ProcessData(List<string> data)
    {
        var result = new List<int>();
        foreach (var item in data)
        {
            if (!string.IsNullOrWhiteSpace(item))
            {
                if (int.TryParse(item, out int val))
                {
                    result.Add(val * 2);
                }
                else
                {
                    Console.WriteLine($"Error: Unable to parse '{item}' as integer.");
                }
            }
        }
        return result;
    }

    public void SaveToDatabase(List<int> items)
    {
        using var conn = new SqlConnection(connectionString);
        conn.Open();
        foreach (var item in items)
        {
            using var cmd = new SqlCommand("INSERT INTO Items (Value) VALUES (@value)", conn);
            cmd.Parameters.AddWithValue("@value", item);
            cmd.ExecuteNonQuery();
        }
    }

    public bool ValidateUser(string username, string password, bool isAdmin)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length < 4)
            return false;
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return false;
        if (isAdmin)
            return username == "admin" && password == "admin123";
        return true;
    }
}
