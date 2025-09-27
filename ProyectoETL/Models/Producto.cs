using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoETL.Models
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string? Categoria { get; set; }

        public Producto(int idProducto, string nombre, string? categoria)
        {
            IdProducto = idProducto; Nombre = nombre; Categoria = categoria;
        }
    }
}
