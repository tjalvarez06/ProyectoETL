using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoETL.Models
{
    public class ComentarioSocial
    {
        public string IdComentario { get; set; }
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Comentario { get; set; }
        public string? Fuente { get; set; }

        public ComentarioSocial(string idComentario, int idCliente, int idProducto,
                                DateTime? fecha, string? comentario, string? fuente)
        {
            IdComentario = idComentario; IdCliente = idCliente; IdProducto = idProducto;
            Fecha = fecha; Comentario = comentario; Fuente = fuente;
        }

    }
}
