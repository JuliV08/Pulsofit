using Npgsql;

namespace Pulsofit.DAL
{
    public class Conexion
    {
        private readonly IConfiguration _config;

        public Conexion(IConfiguration config)
        {
            _config = config;
        }

        public NpgsqlConnection ObtenerConexion()
        {
            return new NpgsqlConnection(_config.GetConnectionString("PulsofitDB"));
        }
    }
}
