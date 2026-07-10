/*
╔══════════════════════════════════════════════════════════════╗
║               UNIVERSIDAD UNIMEX                            ║
║                                                             ║
║ Alumno   : Juan Carlos Prado Torres                         ║
║ Modalidad: Sabatino                                         ║
║ Materia  : Programación                                     ║
║ Proyecto : CRUD de Usuarios ASP.NET MVC con MySQL           ║
║ Fecha    : Julio 2026                                       ║
╚══════════════════════════════════════════════════════════════╝
*/
using APP_PRUEBA.Models;
using MySql.Data.MySqlClient;

namespace APP_PRUEBA.Services
{
    public class UsuarioService
    {
        private readonly string _connectionString;

        public UsuarioService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySqlConnection");
        }

        // Obtener todos los usuarios
        public List<Usuario> ObtenerUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            using (MySqlConnection conexion = new MySqlConnection(_connectionString))
            {
                conexion.Open();

                string sql = "SELECT id, nombre FROM usuarios";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Usuario
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = reader["nombre"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        // Agregar usuario
        public void AgregarUsuario(Usuario usuario)
        {
            using (MySqlConnection conexion = new MySqlConnection(_connectionString))
            {
                conexion.Open();

                string sql = "INSERT INTO usuarios (nombre) VALUES (@nombre)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Obtener un usuario por ID
        public Usuario ObtenerUsuarioPorId(int id)
        {
            Usuario usuario = new Usuario();

            using (MySqlConnection conexion = new MySqlConnection(_connectionString))
            {
                conexion.Open();

                string sql = "SELECT id, nombre FROM usuarios WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario.Id = Convert.ToInt32(reader["id"]);
                            usuario.Nombre = reader["nombre"].ToString();
                        }
                    }
                }
            }

            return usuario;
        }

        // Editar usuario
        public void EditarUsuario(Usuario usuario)
        {
            using (MySqlConnection conexion = new MySqlConnection(_connectionString))
            {
                conexion.Open();

                string sql = "UPDATE usuarios SET nombre = @nombre WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                    cmd.Parameters.AddWithValue("@id", usuario.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Eliminar usuario
        public void EliminarUsuario(int id)
        {
            using (MySqlConnection conexion = new MySqlConnection(_connectionString))
            {
                conexion.Open();

                string sql = "DELETE FROM usuarios WHERE id = @id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexion))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}