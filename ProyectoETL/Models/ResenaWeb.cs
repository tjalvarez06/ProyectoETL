using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoETL.Models
{
    public class ResenaWeb
    {
        public string IdReview { get; set; }
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }
        public DateTime? Fecha { get; set; }
        public string? Comentario { get; set; }
        public byte? Rating { get; set; }

        public ResenaWeb(string idReview, int idCliente, int idProducto,
                         DateTime? fecha, string? comentario, byte? rating)
        {
            IdReview = idReview; IdCliente = idCliente; IdProducto = idProducto;
            Fecha = fecha; Comentario = comentario; Rating = rating;
        }

    }
}
