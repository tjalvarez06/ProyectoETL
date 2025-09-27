
using System.Collections.Generic;
using ProyectoETL.Models;

namespace ProyectoETL.Interfaces
{
    public interface ILectorDatos
    {
        (List<Cliente> clientes,
         List<Producto> productos,
         List<Fuente> fuentes,
         List<Survey> encuestas,
         List<ComentarioSocial> sociales,
         List<ResenaWeb> resenas)
        LeerArchivos(string carpetaDatos);
    }
}
