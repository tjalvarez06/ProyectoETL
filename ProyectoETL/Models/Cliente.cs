using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoETL.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string? Email { get; set; }

        public Cliente(int idCliente, string nombre, string? email)
        {
            IdCliente = idCliente; Nombre = nombre; Email = email;
        }
    }
}
