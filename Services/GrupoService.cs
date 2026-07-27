using MySql.Data.MySqlClient;
using UNIPASS.Models;

namespace UNIPASS.Services
{
    public class GrupoService
    {
        private readonly string _connectionString;

        public GrupoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        public List<Grupo> ObtenerGruposPorMateria(int idMateria)
        {
            List<Grupo> grupos = new();

            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT
                    g.ID_GRUPO,
                    g.NombreGrupo
                FROM tbl_grupos g
                INNER JOIN tbl_grupo_materia gm
                    ON g.ID_GRUPO = gm.ID_GRUPO
                WHERE gm.ID_MATERIA = @idMateria";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idMateria",idMateria);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                grupos.Add(new Grupo
                {
                    ID_GRUPO =
                        Convert.ToInt32(reader["ID_GRUPO"]),
                    NombreGrupo =
                        reader["NombreGrupo"].ToString()
                });
            }

            return grupos;
        }

        public Grupo? ObtenerGrupoPorId(int idGrupo)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"
                SELECT ID_GRUPO, NombreGrupo
                FROM tbl_grupos
                WHERE ID_GRUPO = @idGrupo
                LIMIT 1";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idGrupo", idGrupo);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Grupo
                {
                    ID_GRUPO = Convert.ToInt32(reader["ID_GRUPO"]),
                    NombreGrupo = reader["NombreGrupo"].ToString(),
                };
            }

            return null;
        }
    }
}