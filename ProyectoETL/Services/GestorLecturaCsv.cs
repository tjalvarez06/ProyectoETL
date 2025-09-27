using System.Globalization;
using ProyectoETL.Interfaces;
using ProyectoETL.Models;

namespace ProyectoETL.Services
{
    public class GestorLecturaCsv : ILectorDatos
    {
        private static List<string> SplitCsvLine(string line)
        {
            var result = new List<string>();
            if (line == null) return result;

            bool inQuotes = false;
            var cur = new System.Text.StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {

                        cur.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(cur.ToString());
                    cur.Clear();
                }
                else
                {
                    cur.Append(c);
                }
            }
            result.Add(cur.ToString());
            return result;
        }

        private static List<Dictionary<string, string?>> ReadCsv(string path, Dictionary<string, string>? headerAliases = null)
        {
            var rows = new List<Dictionary<string, string?>>();
            using var sr = new StreamReader(path);
            string? headerLine = sr.ReadLine();
            if (headerLine == null) return rows;

            var headers = SplitCsvLine(headerLine).Select(h => h.Trim()).ToList();

            // alias de encabezados (ej: Categoría -> Categoria)
            if (headerAliases is not null)
            {
                for (int i = 0; i < headers.Count; i++)
                {
                    if (headerAliases.TryGetValue(headers[i], out var mapped))
                        headers[i] = mapped;
                }
            }

            string? line;
            while ((line = sr.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var fields = SplitCsvLine(line);
                var dic = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < headers.Count; i++)
                {
                    string key = headers[i];
                    string? val = (i < fields.Count) ? fields[i] : null;
                    dic[key] = string.IsNullOrWhiteSpace(val) ? null : val!.Trim();
                }
                rows.Add(dic);
            }
            return rows;
        }

        private static int? ParseId(string? v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            v = v.Trim();

            if (v.Length > 1 && char.IsLetter(v[0]) && int.TryParse(v.AsSpan(1), out var n1)) return n1;
            if (int.TryParse(v, out var n2)) return n2;
            if (double.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out var d)) return (int)d;
            return null;
        }

        private static DateTime? ParseFecha(string? v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            var s = v.Trim();
            string[] fmts = { "yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "yyyy/MM/dd", "dd-MM-yyyy" };
            foreach (var f in fmts)
                if (DateTime.TryParseExact(s, f, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                    return dt.Date;
            if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt2))
                return dt2.Date;
            return null;
        }

        private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        private static byte? Clamp1to5(string? v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            if (byte.TryParse(v, out var b)) return (byte)Math.Clamp((int)b, 1, 5);
            if (int.TryParse(v, out var i)) return (byte)Math.Clamp(i, 1, 5);
            return null;
        }

        public (List<Cliente> clientes,
                List<Producto> productos,
                List<Fuente> fuentes,
                List<Survey> encuestas,
                List<ComentarioSocial> sociales,
                List<ResenaWeb> resenas)
        LeerArchivos(string carpetaDatos)
        {
            // Rutas
            string fClients = Path.Combine(carpetaDatos, "clients.csv");
            string fProducts = Path.Combine(carpetaDatos, "products.csv");
            string fSurveys = Path.Combine(carpetaDatos, "surveys_part1.csv");
            string fSocial = Path.Combine(carpetaDatos, "social_comments.csv");
            string fWeb = Path.Combine(carpetaDatos, "web_reviews.csv");
            string fFuentes = Path.Combine(carpetaDatos, "fuente_datos.csv");


            var aliasProd = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Categoría"] = "Categoria" // por si viene con tilde en el CSV
            };

            var clients = ReadCsv(fClients);
            var products = ReadCsv(fProducts, aliasProd);
            var social = ReadCsv(fSocial);
            var web = ReadCsv(fWeb);
            var fuentes = ReadCsv(fFuentes);


            var surveysRows = ReadCsv(fSurveys);
            var encuestas = new List<Survey>();
            foreach (var r in surveysRows)
            {
                var e = new Survey
                {
                    IdOpinion = ParseId(r.GetValueOrDefault("IdOpinion")) ?? 0,
                    IdCliente = ParseId(r.GetValueOrDefault("IdCliente")) ?? 0,
                    IdProducto = ParseId(r.GetValueOrDefault("IdProducto")) ?? 0,
                    Fecha = ParseFecha(r.GetValueOrDefault("Fecha")) ?? default,
                    Comentario = Clean(r.GetValueOrDefault("Comentario")) ?? "",
                    Clasificación = Clean(r.GetValueOrDefault("Clasificación")) ?? Clean(r.GetValueOrDefault("Clasificacion")) ?? "",
                    PuntajeSatisfacción = (Clamp1to5(r.GetValueOrDefault("PuntajeSatisfacción")) is byte b) ? b : 0,
                    Fuente = Clean(r.GetValueOrDefault("Fuente")) ?? ""
                };
                encuestas.Add(e);
            }


            var clientes = clients
                .Select(r =>
                {
                    var id = ParseId(r.GetValueOrDefault("IdCliente"));
                    if (id is null) return null;
                    return new Cliente(id.Value,
                        nombre: Clean(r.GetValueOrDefault("Nombre")) ?? $"Cliente_{id}",
                        email: Clean(r.GetValueOrDefault("Email"))?.ToLowerInvariant());
                })
                .Where(x => x != null).GroupBy(x => x!.IdCliente).Select(g => g.First()!).ToList();

            // Mapear productos
            var productos = products
                .Select(r =>
                {
                    var id = ParseId(r.GetValueOrDefault("IdProducto"));
                    if (id is null) return null;
                    return new Producto(id.Value,
                        nombre: Clean(r.GetValueOrDefault("Nombre")) ?? $"Producto_{id}",
                        categoria: Clean(r.GetValueOrDefault("Categoria")) ?? "Desconocida");
                })
                .Where(x => x != null).GroupBy(x => x!.IdProducto).Select(g => g.First()!).ToList();

            // Mapear fuentes
            var fuentesDim = new Dictionary<string, Fuente>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in fuentes)
            {
                var nombre = Clean(r.GetValueOrDefault("TipoFuente")) ??
                             Clean(r.GetValueOrDefault("Fuente")) ?? "Desconocida";
                if (!fuentesDim.ContainsKey(nombre))
                    fuentesDim[nombre] = new Fuente(
                        nombre: nombre,
                        idFuente: Clean(r.GetValueOrDefault("IdFuente")),
                        fechaCarga: ParseFecha(r.GetValueOrDefault("FechaCarga")));
            }

            // Mapear comentarios
            var sociales = social
                .Select(r => new ComentarioSocial(
                    idComentario: Clean(r.GetValueOrDefault("IdComment")) ?? Guid.NewGuid().ToString("N"),
                    idCliente: ParseId(r.GetValueOrDefault("IdCliente")) ?? -1,
                    idProducto: ParseId(r.GetValueOrDefault("IdProducto")) ?? -1,
                    fecha: ParseFecha(r.GetValueOrDefault("Fecha")),
                    comentario: Clean(r.GetValueOrDefault("Comentario")),
                    fuente: Clean(r.GetValueOrDefault("Fuente"))
                ))
                .GroupBy(x => x.IdComentario).Select(g => g.First()).ToList();

            // Mapear reseñas web
            byte? ParseRating(string? v) => Clamp1to5(v);
            var resenas = web
                .Select(r => new ResenaWeb(
                    idReview: Clean(r.GetValueOrDefault("IdReview")) ?? Guid.NewGuid().ToString("N"),
                    idCliente: ParseId(r.GetValueOrDefault("IdCliente")) ?? -1,
                    idProducto: ParseId(r.GetValueOrDefault("IdProducto")) ?? -1,
                    fecha: ParseFecha(r.GetValueOrDefault("Fecha")),
                    comentario: Clean(r.GetValueOrDefault("Comentario")),
                    rating: ParseRating(r.GetValueOrDefault("Rating"))
                ))
                .GroupBy(x => x.IdReview).Select(g => g.First()).ToList();

            return (clientes, productos, fuentesDim.Values.ToList(), encuestas, sociales, resenas);
        }
    }
}
