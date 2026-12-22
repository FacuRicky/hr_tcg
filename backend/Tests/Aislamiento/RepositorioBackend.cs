using System.Xml.Linq;

namespace HeroRealms.Tests.Aislamiento;

/// <summary>Localiza <c>backend/</c> desde el directorio de salida de los tests y lee sus proyectos.</summary>
internal static class RepositorioBackend
{
    private const string MarcaDeSolucion = "HeroRealms.slnx";

    public static readonly string Raiz = Localizar();

    /// <summary>Todos los .csproj de backend/, sin los de bin/ ni obj/.</summary>
    public static IReadOnlyList<string> TodosLosProyectos() =>
        Directory.EnumerateFiles(Raiz, "*.csproj", SearchOption.AllDirectories)
            .Where(EsFuente)
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToList();

    public static XDocument CargarProyecto(string nombreDeProyecto)
    {
        var ruta = Path.Combine(Raiz, nombreDeProyecto, nombreDeProyecto + ".csproj");
        Assert.True(File.Exists(ruta), $"No existe {ruta}");
        return XDocument.Load(ruta);
    }

    private static bool EsFuente(string ruta)
    {
        var normal = ruta.Replace('\\', '/');
        return !normal.Contains("/bin/", StringComparison.Ordinal)
            && !normal.Contains("/obj/", StringComparison.Ordinal);
    }

    private static string Localizar()
    {
        var actual = new DirectoryInfo(AppContext.BaseDirectory);
        while (actual is not null)
        {
            if (File.Exists(Path.Combine(actual.FullName, MarcaDeSolucion)))
            {
                return actual.FullName;
            }

            actual = actual.Parent;
        }

        throw new InvalidOperationException(
            $"No se encontro {MarcaDeSolucion} subiendo desde {AppContext.BaseDirectory}.");
    }
}
