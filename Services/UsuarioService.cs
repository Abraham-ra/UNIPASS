using MySql.Data.MySqlClient;
using UNIPASS.Models;

namespace UNIPASS.Services
{
    public class UsuarioService
    {
        private readonly string _connectionString;

        public UsuarioService(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("MySqlConnection");
        }

        public void CrearUsuario(Usuario usuario)
        {
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                INSERT INTO tbl_usuarios
                (Matricula, Nombre, Password, Rol, ID_GRUPO)
                VALUES
                (@matricula, @nombre, @password, @rol, @idGrupo)";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@matricula", usuario.Matricula);
            cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@password", usuario.Password);
            cmd.Parameters.AddWithValue("@rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@idGrupo", (object?)usuario.ID_GRUPO ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public List<Usuario> ObtenerUsuarios()
        {
            List<Usuario> usuarios = new();

            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT
                    ID_USUARIO,
                    Matricula,
                    Nombre,
                    Password,
                    Rol,
                    ID_GRUPO
                FROM tbl_usuarios";

            using var cmd = new MySqlCommand(sql, conn);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                usuarios.Add(new Usuario
                {
                    ID_USUARIO = Convert.ToInt32(reader["ID_USUARIO"]),
                    Matricula = reader["Matricula"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Password = reader["Password"].ToString(),
                    Rol = reader["Rol"].ToString(),
                    ID_GRUPO = reader["ID_GRUPO"] == DBNull.Value ? null : Convert.ToInt32(reader["ID_GRUPO"])
                });
            }

            return usuarios;
        }

        public Usuario ObtenerUsuarioPorId(int id)
        {
            Usuario usuario = null;

            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT
                    ID_USUARIO,
                    Matricula,
                    Nombre,
                    Password,
                    Rol,
                    ID_GRUPO
                FROM tbl_usuarios
                WHERE ID_USUARIO = @id";


            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                usuario = new Usuario
                {
                    ID_USUARIO = Convert.ToInt32(reader["ID_USUARIO"]),
                    Matricula = reader["Matricula"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Password = reader["Password"].ToString(),
                    Rol = reader["Rol"].ToString(),
                    ID_GRUPO = reader["ID_GRUPO"] == DBNull.Value ? null : Convert.ToInt32(reader["ID_GRUPO"])
                };
            }

            return usuario;
        }

        public List<Usuario> ObtenerAlumnosPorGrupo(int idGrupo)
        {
            List<Usuario> usuarios = new();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"
                SELECT
                    ID_USUARIO,
                    Matricula,
                    Nombre,
                    Password,
                    Rol,
                    ID_GRUPO
                FROM tbl_usuarios
                WHERE Rol = 'Alumno'
                  AND ID_GRUPO = @idGrupo
                ORDER BY Nombre";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idGrupo", idGrupo);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                usuarios.Add(new Usuario
                {
                    ID_USUARIO = Convert.ToInt32(reader["ID_USUARIO"]),
                    Matricula = reader["Matricula"].ToString(),
                    Nombre = reader["Nombre"].ToString(),
                    Password = reader["Password"].ToString(),
                    Rol = reader["Rol"].ToString(),
                    ID_GRUPO = reader["ID_GRUPO"] == DBNull.Value ? null : Convert.ToInt32(reader["ID_GRUPO"])
                });
            }

            return usuarios;
        }

        public void ActualizarUsuario(Usuario usuario)
        {
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                UPDATE tbl_usuarios
                SET
                    Matricula = @matricula,
                    Nombre = @nombre,
                    Password = @password,
                    Rol = @rol,
                    ID_GRUPO
                WHERE ID_USUARIO = @id";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", usuario.ID_USUARIO);
            cmd.Parameters.AddWithValue("@matricula", usuario.Matricula);
            cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@password", usuario.Password);
            cmd.Parameters.AddWithValue("@rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@idGrupo", (object?)usuario.ID_GRUPO ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void EliminarUsuario(int id)
        {
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql =
                @"DELETE FROM tbl_usuarios
                WHERE ID_USUARIO = @id";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}