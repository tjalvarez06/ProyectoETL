
using System.Collections.Generic;
using ProyectoETL.Models;

namespace ProyectoETL.Interfaces
{
    public interface ILimpiadorDatos
    {
        (List<Cliente> clientes,
         List<Producto> productos,
         List<Fuente> fuentes,
         List<Survey> encuestas,
         List<ComentarioSocial> sociales,
         List<ResenaWeb> resenas)
        ValidarYNormalizar(
            List<Cliente> clientes,
            List<Producto> productos,
            List<Fuente> fuentes,
            List<Survey> encuestas,
            List<ComentarioSocial> sociales,
            List<ResenaWeb> resenas);
    }
}
