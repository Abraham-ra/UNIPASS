using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;
using Mysqlx.Crud;

namespace UNIPASS.Services
{
    public class UsuarioSesion
    {
        public int ID_USUARIO { get; set; }
        public string Nombre { get; set; }
        public string Rol { get; set; }
        public int ID_GRUPO { get; set; }
    }

    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("MySqlConnection");
        }

        public UsuarioSesion? ObtenerRolUsuario(string matricula, string password)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"
                  SELECT ID_USUARIO, Nombre, Rol, ID_GRUPO
                  FROM tbl_usuarios
                  WHERE Matricula = @matricula
                  AND Password = @password
                  Limit 1";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@matricula", matricula);
            cmd.Parameters.AddWithValue("@password", password);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new UsuarioSesion
                {
                    ID_USUARIO = Convert.ToInt32(reader["ID_USUARIO"]),
                    Nombre = reader["Nombre"].ToString() ?? "",
                    Rol = reader["Rol"].ToString() ?? "",
                    ID_GRUPO = Convert.ToInt32(reader["ID_GRUPO"]),
                };
            }

            return null;
        }
    }
}