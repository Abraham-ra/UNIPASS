using MySql.Data.MySqlClient;
using UNIPASS.Models;

namespace UNIPASS.Services
{
    public class AsistenciaService
    {
        private readonly string _connectionString;
        private readonly UsuarioService _usuarioService;

        public AsistenciaService(IConfiguration configuration, UsuarioService usuarioService)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
            _usuarioService = usuarioService;
        }

        public void GuardarAsistencia(int idUsuario, int idMateria, DateTime fecha, bool asistio)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            try
            {
                string deleteSql = @"
                    DELETE FROM tbl_asistencias
                    WHERE ID_USUARIO = @idUsuario
                      AND ID_MATERIA = @idMateria
                      AND Fecha = @fecha";

                using var deleteCmd = new MySqlCommand(deleteSql, conn, tx);
                deleteCmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                deleteCmd.Parameters.AddWithValue("@idMateria", idMateria);
                deleteCmd.Parameters.AddWithValue("@fecha", fecha.Date);
                deleteCmd.ExecuteNonQuery();

                string insertSql = @"
                    INSERT INTO tbl_asistencias
                    (ID_USUARIO, ID_MATERIA, Fecha, Asistio)
                    VALUES
                    (@idUsuario, @idMateria, @fecha, @asistio)";

                using var insertCmd = new MySqlCommand(insertSql, conn, tx);
                insertCmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                insertCmd.Parameters.AddWithValue("@idMateria", idMateria);
                insertCmd.Parameters.AddWithValue("@fecha", fecha.Date);
                insertCmd.Parameters.AddWithValue("@asistio", asistio ? 1 : 0);
                insertCmd.ExecuteNonQuery();

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<dynamic> ObtenerAsistenciasPorMatricula(string matricula)
        {
            List<dynamic> asistencias = new();

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = @"
                SELECT
                    m.NombreMateria,
                    a.Fecha,
                    a.Asistio
                FROM tbl_asistencias a
                INNER JOIN tbl_usuarios u
                    ON a.ID_USUARIO = u.ID_USUARIO
                INNER JOIN tbl_materias m
                    ON a.ID_MATERIA = m.ID_MATERIA
                WHERE u.Matricula = @matricula
                ORDER BY a.Fecha DESC";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@matricula", matricula);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                asistencias.Add(new
                {
                    NombreMateria = reader["NombreMateria"].ToString(),
                    Fecha = Convert.ToDateTime(reader["Fecha"]),
                    Asistio = Convert.ToBoolean(reader["Asistio"])
                });
            }

            return asistencias;
        }

        public List<AsistenciaAlumnoViewModel>ObtenerAsistenciasAlumno(string matricula)
        {
            List<AsistenciaAlumnoViewModel> lista = new();

            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT
                    m.NombreMateria,
                    a.Fecha,
                    a.Asistio
                FROM tbl_asistencias a
                INNER JOIN tbl_usuarios u
                    ON a.ID_USUARIO = u.ID_USUARIO
                INNER JOIN tbl_materias m
                    ON a.ID_MATERIA = m.ID_MATERIA
                WHERE u.Matricula = @matricula
                ORDER BY a.Fecha DESC";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@matricula",matricula);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new AsistenciaAlumnoViewModel
                {
                    NombreMateria = reader["NombreMateria"].ToString(),
                    Fecha = Convert.ToDateTime(reader["Fecha"]),
                    Asistio = Convert.ToBoolean(reader["Asistio"])
                });
            }

            return lista;
        }

        public List<AsistenciaAlumnoViewModel>ObtenerAsistenciasAlumnoPorMateria(string matricula,int idMateria)
        {
            List<AsistenciaAlumnoViewModel> lista = new();

            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT
                    m.NombreMateria,
                    a.Fecha,
                    a.Asistio
                FROM tbl_asistencias a
                INNER JOIN tbl_usuarios u
                    ON a.ID_USUARIO = u.ID_USUARIO
                INNER JOIN tbl_materias m
                    ON a.ID_MATERIA = m.ID_MATERIA
                WHERE u.Matricula = @matricula
                AND a.ID_MATERIA = @idMateria
                ORDER BY a.Fecha DESC";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@matricula",matricula);
            cmd.Parameters.AddWithValue("@idMateria",idMateria);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new AsistenciaAlumnoViewModel
                {
                    NombreMateria = reader["NombreMateria"].ToString(),
                    Fecha = Convert.ToDateTime(reader["Fecha"]),
                    Asistio = Convert.ToBoolean(reader["Asistio"])
                });
            }

            return lista;
        }

        public double ObtenerPorcentajeAsistencia(string matricula, int idMateria)
        {
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT
                    COUNT(*) AS Total,
                    SUM(CASE WHEN a.Asistio = 1 THEN 1 ELSE 0 END) AS Presentes
                FROM tbl_asistencias a
                INNER JOIN tbl_usuarios u
                    ON a.ID_USUARIO = u.ID_USUARIO
                WHERE u.Matricula = @matricula
                AND a.ID_MATERIA = @idMateria";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@matricula", matricula);
            cmd.Parameters.AddWithValue("@idMateria", idMateria);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                int total = reader["Total"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Total"]);
                int presentes = reader["Presentes"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Presentes"]);

                if (total == 0)
                    return 0;

                return (double)presentes / total * 100;
            }

            return 0;
        }

        public int ObtenerTotalFaltas(string matricula, int idMateria)
        {
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT COUNT(*)
                FROM tbl_asistencias a
                INNER JOIN tbl_usuarios u
                    ON a.ID_USUARIO = u.ID_USUARIO
                WHERE u.Matricula = @matricula
                AND a.ID_MATERIA = @idMateria
                AND a.Asistio = 0";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@matricula", matricula);
            cmd.Parameters.AddWithValue("@idMateria", idMateria);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<EstadoAlumnoViewModel>ObtenerEstadoGrupo(int idGrupo, int idMateria)
        {
            var resultado = new List<EstadoAlumnoViewModel>();
            var alumnos = _usuarioService.ObtenerAlumnosPorGrupo(idGrupo);

            foreach (var alumno in alumnos)
            {
                int faltas = ObtenerTotalFaltas(alumno.Matricula, idMateria);
                double porcentaje = ObtenerPorcentajeAsistencia(alumno.Matricula, idMateria);
                string estado;

                if (faltas >= 7)
                    estado = "Reprobado";
                else if (faltas >= 5)
                    estado = "Advertencia";
                else
                    estado = "Normal";

                resultado.Add(new EstadoAlumnoViewModel
                    {
                        Nombre = alumno.Nombre,
                        Faltas = faltas,
                        Porcentaje = porcentaje,
                        Estado = estado
                    });
            }

            return resultado.OrderBy(x => x.Estado == "Reprobado" ? 1 : x.Estado == "Advertencia" ? 2 : 3)
                .ThenByDescending(x => x.Faltas)
                .ToList();
        }

        public List<DateTime> ObtenerFechasAsistencia(int idMateria, int idGrupo)
        {
            var fechas = new List<DateTime>();
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT DISTINCT a.Fecha
                FROM tbl_asistencias a
                INNER JOIN tbl_usuarios u
                    ON a.ID_USUARIO = u.ID_USUARIO
                WHERE u.ID_GRUPO = @idGrupo
                AND a.ID_MATERIA = @idMateria
                ORDER BY a.Fecha DESC";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@idGrupo", idGrupo);
            cmd.Parameters.AddWithValue("@idMateria", idMateria);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                fechas.Add(
                    Convert.ToDateTime(
                        reader["Fecha"]));
            }

            return fechas;
        }

        public List<int> ObtenerAlumnosPresentes(int idMateria, int idGrupo, DateTime fecha)
        {
            var presentes = new List<int>();
            using var conn = new MySqlConnection(_connectionString);

            conn.Open();

            string sql = @"
                SELECT a.ID_USUARIO
                FROM tbl_asistencias a
                INNER JOIN tbl_usuarios u
                    ON a.ID_USUARIO = u.ID_USUARIO
                WHERE a.ID_MATERIA = @idMateria
                AND u.ID_GRUPO = @idGrupo
                AND a.Fecha = @fecha
                AND a.Asistio = 1";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@idMateria", idMateria);
            cmd.Parameters.AddWithValue("@idGrupo", idGrupo);
            cmd.Parameters.AddWithValue("@fecha", fecha.Date);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                presentes.Add(Convert.ToInt32(reader["ID_USUARIO"]));
            }

            return presentes;
        }
    }
}