using Npgsql;
using Pulsofit.Models;

namespace Pulsofit.DAL
{
    public class RolDAL
    {
        private readonly Conexion _conexion;

        public RolDAL(Conexion conexion)
        {
            _conexion = conexion;
        }

        public List<Rol> ListarRoles()
        {
            var lista = new List<Rol>();
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT id, nombre, descripcion FROM roles ORDER BY id";
            using var cmd = new NpgsqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Rol
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Nombre = reader["nombre"].ToString()!,
                    Descripcion = reader["descripcion"] == DBNull.Value ? null : reader["descripcion"].ToString()
                });
            }
            return lista;
        }

        public Rol? ObtenerPorId(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT id, nombre, descripcion FROM roles WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Rol
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Nombre = reader["nombre"].ToString()!,
                    Descripcion = reader["descripcion"] == DBNull.Value ? null : reader["descripcion"].ToString()
                };
            }
            return null;
        }

        public bool ExisteRol(string nombre, int excludeId = 0)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT COUNT(*) FROM roles WHERE nombre = @Nombre AND id != @ExcludeId";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@ExcludeId", excludeId);
            conn.Open();
            return Convert.ToInt64(cmd.ExecuteScalar()!) > 0;
        }

        public bool InsertarRol(Rol rol)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "INSERT INTO roles (nombre, descripcion) VALUES (@Nombre, @Descripcion)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", string.IsNullOrEmpty(rol.Descripcion) ? DBNull.Value : (object)rol.Descripcion);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ActualizarRol(Rol rol)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "UPDATE roles SET nombre = @Nombre, descripcion = @Descripcion WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Nombre", rol.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", string.IsNullOrEmpty(rol.Descripcion) ? DBNull.Value : (object)rol.Descripcion);
            cmd.Parameters.AddWithValue("@Id", rol.Id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarRol(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "DELETE FROM roles WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
