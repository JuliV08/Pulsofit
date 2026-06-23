using Npgsql;
using Pulsofit.Models;

namespace Pulsofit.DAL
{
    public class VehiculoDAL
    {
        private readonly Conexion _conexion;

        public VehiculoDAL(Conexion conexion)
        {
            _conexion = conexion;
        }

        public List<Vehiculo> ListarVehiculos(string? filtroPatente = null)
        {
            var lista = new List<Vehiculo>();
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT id, marca, modelo, anio, patente, precio FROM vehiculos";
            if (!string.IsNullOrWhiteSpace(filtroPatente))
                query += " WHERE patente ILIKE @Filtro";
            query += " ORDER BY id";
            using var cmd = new NpgsqlCommand(query, conn);
            if (!string.IsNullOrWhiteSpace(filtroPatente))
                cmd.Parameters.AddWithValue("@Filtro", $"%{filtroPatente}%");
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapVehiculo(reader));
            }
            return lista;
        }

        public Vehiculo? ObtenerPorId(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT id, marca, modelo, anio, patente, precio FROM vehiculos WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read()) return MapVehiculo(reader);
            return null;
        }

        public bool ExistePatente(string patente, int excludeId = 0)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "SELECT COUNT(*) FROM vehiculos WHERE patente = @Patente AND id != @ExcludeId";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Patente", patente.ToUpper());
            cmd.Parameters.AddWithValue("@ExcludeId", excludeId);
            conn.Open();
            return Convert.ToInt64(cmd.ExecuteScalar()!) > 0;
        }

        public bool InsertarVehiculo(Vehiculo v)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "INSERT INTO vehiculos (marca, modelo, anio, patente, precio) VALUES (@Marca, @Modelo, @Anio, @Patente, @Precio)";
            using var cmd = new NpgsqlCommand(query, conn);
            MapParams(cmd, v);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ActualizarVehiculo(Vehiculo v)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "UPDATE vehiculos SET marca=@Marca, modelo=@Modelo, anio=@Anio, patente=@Patente, precio=@Precio WHERE id=@Id";
            using var cmd = new NpgsqlCommand(query, conn);
            MapParams(cmd, v);
            cmd.Parameters.AddWithValue("@Id", v.Id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool EliminarVehiculo(int id)
        {
            using var conn = _conexion.ObtenerConexion();
            string query = "DELETE FROM vehiculos WHERE id = @Id";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public int ContarVehiculos()
        {
            using var conn = _conexion.ObtenerConexion();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM vehiculos", conn);
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()!);
        }

        private static Vehiculo MapVehiculo(NpgsqlDataReader r) => new()
        {
            Id = Convert.ToInt32(r["id"]),
            Marca = r["marca"].ToString()!,
            Modelo = r["modelo"].ToString()!,
            Anio = Convert.ToInt32(r["anio"]),
            Patente = r["patente"].ToString()!,
            Precio = Convert.ToDecimal(r["precio"])
        };

        private static void MapParams(NpgsqlCommand cmd, Vehiculo v)
        {
            cmd.Parameters.AddWithValue("@Marca", v.Marca);
            cmd.Parameters.AddWithValue("@Modelo", v.Modelo);
            cmd.Parameters.AddWithValue("@Anio", v.Anio);
            cmd.Parameters.AddWithValue("@Patente", v.Patente.ToUpper());
            cmd.Parameters.AddWithValue("@Precio", v.Precio);
        }
    }
}
