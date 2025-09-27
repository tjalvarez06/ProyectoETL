using ProyectoETL.Interfaces;
using System.Data.SqlClient;
using ProyectoETL.Services;

namespace ProyectoETL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==== RUTA DE LOS CSV Y COONEXION DE BASE DE DATOS ====
            string carpetaDatos = @"C:\Users\tomas\My Drive\NEXTCLOUD\TOMAS\ITLA\Big Data (Electiva 1)\Proyectos\ProyectoETL\Data\"; // donde estaran los CSV
            string cadenaConexion = "data source=LAPTOP-4JPM46AN; initial catalog=dbProyectoETL; integrated security=true; TrustServerCertificate=true;";
            // ======================================================

            // Instancias
            ILectorDatos lector = new GestorLecturaCsv();
            ILimpiadorDatos limpiador = new GestorLimpieza();
            IAlmacenador almacenador = new GestorCargaSQL(cadenaConexion);

            // 1) EXTRACCION
            var (clientes, productos, fuentes, encuestas, sociales, resenas) = lector.LeerArchivos(carpetaDatos);
            Console.WriteLine($"EXTRAIDO: Clientes={clientes.Count}, Productos={productos.Count}, Fuentes={fuentes.Count}, Encuestas={encuestas.Count}, Sociales={sociales.Count}, Reseñas={resenas.Count}");

            // 2) TRANSFORMACION
            (clientes, productos, fuentes, encuestas, sociales, resenas) =
                limpiador.ValidarYNormalizar(clientes, productos, fuentes, encuestas, sociales, resenas);
            Console.WriteLine($"VALIDADO: Clientes={clientes.Count}, Productos={productos.Count}, Fuentes={fuentes.Count}, Encuestas={encuestas.Count}, Sociales={sociales.Count}, Reseñas={resenas.Count}");

            // 3) CARGA A LA BASE DE DATO
            almacenador.GuardarEnBaseDeDatos(clientes, productos, fuentes, encuestas, sociales, resenas);
            Console.WriteLine("Carga completada.");
        }
    }
}
