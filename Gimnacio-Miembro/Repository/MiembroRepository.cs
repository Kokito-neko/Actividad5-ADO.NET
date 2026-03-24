using GimnasioMiembro.Database;
using GimnasioMiembro.Models;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace GimnasioMiembro.Repository
{
    public class MiembroRepository
    {
        private readonly SqliteDatabase _db;

        public MiembroRepository(SqliteDatabase db)
        {
            _db = db;
        }

        public void Insert(Miembro miembro)
        {
            using var connection = _db.GetConnection();
            string sql = "INSERT INTO Miembro (nombre_completo, cedula, telefono) VALUES (@nombre, @cedula, @telefono)";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@nombre", miembro.NombreCompleto);
            command.Parameters.AddWithValue("@cedula", miembro.Cedula);
            command.Parameters.AddWithValue("@telefono", miembro.Telefono);
            command.ExecuteNonQuery();
        }

        public List<Miembro> GetAll()
        {
            var miembros = new List<Miembro>();
            using var connection = _db.GetConnection();
            string sql = "SELECT * FROM Miembro";
            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                miembros.Add(new Miembro
                {
                    NombreCompleto = reader["nombre_completo"].ToString()!,
                    Cedula = reader["cedula"].ToString()!,
                    Telefono = reader["telefono"].ToString()!
                });
            }

            return miembros;
        }

        public Miembro? GetByCedula(string cedula)
        {
            using var connection = _db.GetConnection();
            string sql = "SELECT * FROM Miembro WHERE cedula = @cedula";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@cedula", cedula);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Miembro
                {
                    NombreCompleto = reader["nombre_completo"].ToString()!,
                    Cedula = reader["cedula"].ToString()!,
                    Telefono = reader["telefono"].ToString()!
                };
            }
            return null;
        }

        public void UpdateTelefono(string cedula, string nuevoTelefono)
        {
            using var connection = _db.GetConnection();
            string sql = "UPDATE Miembro SET telefono = @telefono WHERE cedula = @cedula";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@telefono", nuevoTelefono);
            command.Parameters.AddWithValue("@cedula", cedula);
            command.ExecuteNonQuery();
        }

        public void Delete(string cedula)
        {
            using var connection = _db.GetConnection();
            string sql = "DELETE FROM Miembro WHERE cedula = @cedula";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@cedula", cedula);
            command.ExecuteNonQuery();
        }
    }
}