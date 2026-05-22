using MySql.Data.MySqlClient;

namespace CafeShopInformationSystem;

/// <summary>
/// Public class that manages the MySQL database connection for the entire application.
/// All forms and data layers must use this class to obtain a connection.
/// </summary>
public class DatabaseConnection
{
    // ── Connection settings ──────────────────────────────────────────────────
    private const string Server   = "localhost";
    private const string Database = "cafe_shop";
    private const string User     = "root";
    private const string Password  = "12345678";
    private const uint   Port     = 3306;

    private static readonly string ConnectionString =
        $"Server={Server};Port={Port};Database={Database};Uid={User};Pwd={Password};CharSet=utf8mb4;";

    // ── Public factory ───────────────────────────────────────────────────────

    /// <summary>
    /// Opens and returns a new <see cref="MySqlConnection"/>.
    /// The caller is responsible for disposing it (use <c>using</c>).
    /// </summary>
    public static MySqlConnection GetConnection()
    {
        MySqlConnection connection = new(ConnectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Tests whether the database is reachable.
    /// Returns <c>true</c> on success, <c>false</c> otherwise.
    /// </summary>
    public static bool TestConnection(out string errorMessage)
    {
        errorMessage = string.Empty;
        try
        {
            using MySqlConnection connection = GetConnection();
            return connection.State == System.Data.ConnectionState.Open;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }
}
