using System.Data.SqlClient;
using ProyectoETL.Interfaces;
using ProyectoETL.Models;

namespace ProyectoETL.Services
{
    public class GestorCargaSQL : IAlmacenador
    {
        private readonly string _cadenaConexion;
        public GestorCargaSQL(string connectionString) => _cadenaConexion = connectionString;

        public void GuardarEnBaseDeDatos(
            List<Cliente> clientes,
            List<Producto> productos,
            List<Fuente> fuentes,
            List<Survey> encuestas,
            List<ComentarioSocial> sociales,
            List<ResenaWeb> resenas)
        {
            using var con = new SqlConnection(_cadenaConexion);
            con.Open();
            using var tx = con.BeginTransaction();

            // Limpiar base de datos
            Exec(con, tx, "DELETE FROM dbo.ResenasWeb");
            Exec(con, tx, "DELETE FROM dbo.ComentariosSociales");
            Exec(con, tx, "DELETE FROM dbo.Encuestas");
            Exec(con, tx, "DELETE FROM dbo.Fuentes");
            Exec(con, tx, "DELETE FROM dbo.Productos");
            Exec(con, tx, "DELETE FROM dbo.Clientes");


            foreach (var c in clientes)
                Exec(con, tx, "INSERT INTO dbo.Clientes(IdCliente,Nombre,Email) VALUES(@i,@n,@e)",
                    ("@i", c.IdCliente), ("@n", c.Nombre), ("@e", (object?)c.Email ?? DBNull.Value));

            foreach (var p in productos)
                Exec(con, tx, "INSERT INTO dbo.Productos(IdProducto,Nombre,Categoria) VALUES(@i,@n,@c)",
                    ("@i", p.IdProducto), ("@n", p.Nombre), ("@c", (object?)p.Categoria ?? DBNull.Value));

            foreach (var f in fuentes)
                Exec(con, tx, "INSERT INTO dbo.Fuentes(Fuente,IdFuente,FechaCarga) VALUES(@f,@id,@fe)",
                    ("@f", f.Nombre), ("@id", (object?)f.IdFuente ?? DBNull.Value),
                    ("@fe", (object?)f.FechaCarga ?? DBNull.Value));


            foreach (var e in encuestas)
                Exec(con, tx, @"INSERT INTO dbo.Encuestas
                                (IdOpinion,IdCliente,IdProducto,FechaEncuesta,Comentario,Clasificacion,Satisfaccion,Fuente)
                                VALUES(@id,@c,@p,@fe,@co,@cl,@sa,@fu)",
                    ("@id", e.IdOpinion), ("@c", e.IdCliente), ("@p", e.IdProducto),
                    ("@fe", e.Fecha == default ? (object)DBNull.Value : e.Fecha),
                    ("@co", (object?)e.Comentario ?? DBNull.Value),
                    ("@cl", (object?)e.Clasificación ?? DBNull.Value),
                    ("@sa", e.PuntajeSatisfacción == 0 ? (object)DBNull.Value : e.PuntajeSatisfacción),
                    ("@fu", string.IsNullOrWhiteSpace(e.Fuente) ? (object)DBNull.Value : e.Fuente));

            foreach (var s in sociales)
                Exec(con, tx, @"INSERT INTO dbo.ComentariosSociales
                                (IdComentario,IdCliente,IdProducto,Fecha,Comentario,Fuente)
                                VALUES(@id,@c,@p,@fe,@co,@fu)",
                    ("@id", s.IdComentario), ("@c", s.IdCliente), ("@p", s.IdProducto),
                    ("@fe", s.Fecha ?? (object)DBNull.Value),
                    ("@co", (object?)s.Comentario ?? DBNull.Value),
                    ("@fu", string.IsNullOrWhiteSpace(s.Fuente) ? (object)DBNull.Value : s.Fuente));

            foreach (var r in resenas)
                Exec(con, tx, @"INSERT INTO dbo.ResenasWeb
                                (IdReview,IdCliente,IdProducto,Fecha,Comentario,Rating)
                                VALUES(@id,@c,@p,@fe,@co,@ra)",
                    ("@id", r.IdReview), ("@c", r.IdCliente), ("@p", r.IdProducto),
                    ("@fe", r.Fecha ?? (object)DBNull.Value),
                    ("@co", (object?)r.Comentario ?? DBNull.Value),
                    ("@ra", (object?)r.Rating ?? DBNull.Value));

            tx.Commit();
        }

        //por alguna razon no me funciona con async/await, dejo esto como recordatorio para investigar
        private static void Exec(SqlConnection con, SqlTransaction tx, string sql, params (string, object)[] prms)
        {
            using var cmd = con.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = sql;
            foreach (var (n, v) in prms)
                cmd.Parameters.AddWithValue(n, v ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }
    }
}
