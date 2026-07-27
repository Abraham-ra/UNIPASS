using MySql.Data.MySqlClient;
using UNIPASS.Models;

namespace UNIPASS.Services
{
    public class MateriaService
    {
        private readonly string _connectionString;

        public MateriaService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        public List<Materia> ObtenerMaterias()
        {
            List<Materia> materias = new();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"
                SELECT ID_MATERIA, NombreMateria
                FROM tbl_materias
                ORDER BY ID_MATERIA";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                materias.Add(new Materia
                {
                    ID_MATERIA = Convert.ToInt32(reader["ID_MATERIA"]),
                    NombreMateria = reader["NombreMateria"].ToString()
                });
            }

            return materias;
        }

        public Materia? ObtenerMateriaPorId(int idMateria)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"
                SELECT ID_MATERIA, NombreMateria
                FROM tbl_materias
                WHERE ID_MATERIA = @idMateria
                LIMIT 1";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idMateria", idMateria);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Materia
                {
                    ID_MATERIA = Convert.ToInt32(reader["ID_MATERIA"]),
                    NombreMateria = reader["NombreMateria"].ToString()
                };
            }

            return null;
        }

        public List<Materia>ObtenerMateriasProfesor(int idUsuario)
        {
            List<Materia> materias = new();

            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT m.ID_MATERIA, m.NombreMateria
                FROM tbl_materias m
                INNER JOIN tbl_profesor_materia pm
                    ON m.ID_MATERIA = pm.ID_MATERIA
                WHERE pm.ID_USUARIO = @idUsuario
                ORDER BY m.NombreMateria";

            using var cmd =new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@idUsuario",idUsuario);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                materias.Add(new Materia
                {
                    ID_MATERIA = Convert.ToInt32(reader["ID_MATERIA"]),
                    NombreMateria = reader["NombreMateria"].ToString()
                });
            }

            return materias;
        }

        public List<Materia> ObtenerMateriasAlumno(int idGrupo)
        {
            List<Materia> materias = new();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"
                SELECT
                    m.ID_MATERIA,
                    m.NombreMateria
                FROM tbl_materias m
                INNER JOIN tbl_grupo_materia gm
                    ON m.ID_MATERIA = gm.ID_MATERIA
                WHERE gm.ID_GRUPO = @idGrupo
                ORDER BY m.NombreMateria";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@idGrupo", idGrupo);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                materias.Add(new Materia
                {
                    ID_MATERIA = Convert.ToInt32(reader["ID_MATERIA"]),
                    NombreMateria = reader["NombreMateria"].ToString()
                });
            }

            return materias;
        }
    }
}