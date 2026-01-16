using Microsoft.Data.SqlClient;

var connectionString = "Data Source=127.0.0.1,1433;Initial Catalog=master;User ID=sa;Password=TuPasswordSeguro*2026;TrustServerCertificate=True;Encrypt=False;Connection Timeout=30;";

Console.WriteLine($"Probando conexión con: {connectionString}");
Console.WriteLine();

try
{
    using var connection = new SqlConnection(connectionString);
    Console.WriteLine("Abriendo conexión...");
    connection.Open();
    Console.WriteLine("✓ Conexión exitosa!");

    using var command = connection.CreateCommand();
    command.CommandText = "SELECT @@VERSION";
    var result = command.ExecuteScalar();
    Console.WriteLine($"SQL Server Version: {result}");

    connection.Close();
    Console.WriteLine("Conexión cerrada correctamente.");
}
catch (Exception ex)
{
    Console.WriteLine($"✗ Error de conexión: {ex.Message}");
    if (ex.InnerException != null)
    {
        Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
    }
    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
}
