using Npgsql;

namespace DirectoryService.Infrastructure.Postgres;

public sealed class DatabaseOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5432;
    public string Database { get; set; } = "directory_service";
    public string Username { get; set; } = "postgres";
    public string? Password { get; set; }

    public string GetConnectionString() => new NpgsqlConnectionStringBuilder
    {
        Host = Host,
        Port = Port,
        Database = Database,
        Username = Username,
        Password = Password
    }.ConnectionString;
}
