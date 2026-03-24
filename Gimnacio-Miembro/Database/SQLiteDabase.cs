using Microsoft.Data.Sqlite;

namespace GimnasioMiembro.Database
{
    public class SqliteDatabase
    {
        private readonly string _connectionPath;

        public SqliteDatabase(string dbPath)
        {
            _connectionPath = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionPath);
            connection.Open();
            return connection;
        }

        private void InitializeDatabase()
        {
            using var connection = GetConnection();
            string sql = @"
                PRAGMA foreign_keys = ON;
                CREATE TABLE IF NOT EXISTS Miembro (
                    nombre_completo TEXT NOT NULL,
                    cedula TEXT PRIMARY KEY,
                    telefono TEXT
                );";
            using var command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();
        }
    }
}