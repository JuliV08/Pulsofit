using Npgsql;
using Pulsofit.Models;

namespace Pulsofit.DAL
{
    public class UsuarioDAL
    {
        private readonly Conexion _conexion;

        public UsuarioDAL(Conexion conexion)
        {
            _conexion = conexion;
        }

        public bool ValidarUsuario(string username, string password)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT contrasena FROM usuarios WHERE usuario = @Usuario";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Usuario", username);
            conn.Open();
            var hash = cmd.ExecuteScalar()?.ToString();
            if (hash == null) return false;
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        public Usuario? ObtenerPorUsername(string username)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = @"SELECT u.id, u.usuario, u.rolid, r.nombre AS nombrerol
                             FROM usuarios u
                             LEFT JOIN roles r ON u.rolid = r.id
                             WHERE u.usuario = @Usuario";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Usuario", username);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Usuario
                {
                    Id = Convert.ToInt32(reader["id"]),
                    NombreUsuario = reader["usuario"].ToString()!,
                    RolId = reader["rolid"] == DBNull.Value ? null : Convert.ToInt32(reader["rolid"]),
                    NombreRol = reader["nombrerol"] == DBNull.Value ? null : reader["nombrerol"].ToString()
                };
            }
            return null;
        }

        public List<Usuario> ListarUsuarios()
        {
            var lista = new List<Usuario>();
            using var conn = _conexion.ObtenerConexion();
            string query = @"SELECT u.id, u.usuario, u.rolid, r.nombre AS nombrerol
                             FROM usuarios u
                             LEFT JOIN roles r ON u.rolid = r.id
                             ORDER BY u.id";
            using var cmd = new NpgsqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    Id = Convert.ToInt32(reader["id"]),
                    NombreUsuario = reader["usuario"].ToString()!,
                    RolId = reader["rolid"] == DBNull.Value ? null : Convert.ToInt32(reader["rolid"]),
                    NombreRol = reader["nombrerol"] == DBNull.Value ? "Sin rol" : reader["nombrerol"].ToString()
                });
            }
            return lista;
        }

        public Usuario? ObtenerPorId(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = @"SELECT u.id, u.usuario, u.rolid, r.nombre AS nombrerol
                             FROM usuarios u
                             LEFT JOIN roles r ON u.rolid = r.id
                             WHERE u.id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Usuario
                {
                    Id = Convert.ToInt32(reader["id"]),
                    NombreUsuario = reader["usuario"].ToString()!,
                    RolId = reader["rolid"] == DBNull.Value ? null : Convert.ToInt32(reader["rolid"]),
                    NombreRol = reader["nombrerol"] == DBNull.Value ? null : reader["nombrerol"].ToString()
                };
            }
            return null;
        }

        public bool ExisteUsuario(string username, int excludeId = 0)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT COUNT(*) FROM usuarios WHERE usuario = @Usuario AND id != @ExcludeId";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Usuario", username);
            cmd.Parameters.AddWithValue("@ExcludeId", excludeId);
            conn.Open();
            return Convert.ToInt64(cmd.ExecuteScalar()!) > 0;
        }

        public bool InsertarUsuario(string username, string passwordHash, int? rolId)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "INSERT INTO usuarios (usuario, contrasena, rolid) VALUES (@Usuario, @Contrasena, @RolId)";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Usuario", username);
            cmd.Parameters.AddWithValue("@Contrasena", passwordHash);
            cmd.Parameters.AddWithValue("@RolId", rolId.HasValue ? (object)rolId.Value : DBNull.Value);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ActualizarUsuario(int id, string username, int? rolId)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "UPDATE usuarios SET usuario = @Usuario, rolid = @RolId WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Usuario", username);
            cmd.Parameters.AddWithValue("@RolId", rolId.HasValue ? (object)rolId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ActualizarPassword(int id, string passwordHash)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "UPDATE usuarios SET contrasena = @Contrasena WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Contrasena", passwordHash);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarUsuario(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "DELETE FROM usuarios WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
