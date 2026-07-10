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
namespace APP_PRUEBA.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;
    }
}