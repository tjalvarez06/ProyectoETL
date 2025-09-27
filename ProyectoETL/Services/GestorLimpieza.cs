using ProyectoETL.Interfaces;
using ProyectoETL.Models;

namespace ProyectoETL.Services
{
    public class GestorLimpieza : ILimpiadorDatos
    {
        public (List<Cliente> clientes,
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
            List<ResenaWeb> resenas)
        {
            // Quita duplicados
            clientes = clientes.GroupBy(c => c.IdCliente).Select(g => g.First()).ToList();
            productos = productos.GroupBy(p => p.IdProducto).Select(g => g.First()).ToList();
            fuentes = fuentes.GroupBy(f => f.Nombre, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();
            encuestas = encuestas.GroupBy(e => e.IdOpinion).Select(g => g.First()).ToList();
            sociales = sociales.GroupBy(s => s.IdComentario).Select(g => g.First()).ToList();
            resenas = resenas.GroupBy(r => r.IdReview).Select(g => g.First()).ToList();

            // Normalizaciones
            foreach (var c in clientes)
                c.Email = string.IsNullOrWhiteSpace(c.Email) ? null : c.Email!.Trim().ToLowerInvariant();

            foreach (var p in productos)
                p.Categoria = string.IsNullOrWhiteSpace(p.Categoria) ? "Desconocida" : p.Categoria!.Trim();

            // 3) Sets para validar FK
            var clientSet = clientes.Select(c => c.IdCliente).ToHashSet();
            var prodSet = productos.Select(p => p.IdProducto).ToHashSet();
            var fuenteSet = new HashSet<string>(fuentes.Select(f => f.Nombre), StringComparer.OrdinalIgnoreCase);

            foreach (var f in encuestas.Select(e => e.Fuente).Concat(sociales.Select(s => s.Fuente)))
                if (!string.IsNullOrWhiteSpace(f) && !fuenteSet.Contains(f!))
                {
                    fuentes.Add(new Fuente(f!, null, null));
                    fuenteSet.Add(f!);
                }

            // Filtrar
            encuestas = encuestas
                .Where(e => clientSet.Contains(e.IdCliente) &&
                            prodSet.Contains(e.IdProducto) &&
                            (string.IsNullOrWhiteSpace(e.Fuente) || fuenteSet.Contains(e.Fuente)))
                .ToList();

            sociales = sociales
                .Where(s => clientSet.Contains(s.IdCliente) &&
                            prodSet.Contains(s.IdProducto) &&
                            (string.IsNullOrWhiteSpace(s.Fuente) || fuenteSet.Contains(s.Fuente!)))
                .ToList();

            resenas = resenas
                .Where(r => clientSet.Contains(r.IdCliente) && prodSet.Contains(r.IdProducto))
                .ToList();

            return (clientes, productos, fuentes, encuestas, sociales, resenas);
        }
    }
}
