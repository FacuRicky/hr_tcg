using System.Reflection;
using System.Xml.Linq;

namespace HeroRealms.Tests.Aislamiento;

/// <summary>
/// Funciones de chequeo de las reglas de aislamiento del ADR 001, secciones 3.3 y 5.
/// Son funciones puras sobre listas de nombres o sobre un XML de .csproj, para poder
/// probar con datos simulados que detectan la violacion (ver ChequeosDeAislamientoTests).
/// </summary>
internal static class ChequeosDeAislamiento
{
    public const string PrefijoGodot = "Godot";

    /// <summary>Nombres de ensamblado que empiezan por "Godot" (sin distinguir mayusculas).</summary>
    public static IReadOnlyList<string> ReferenciasGodot(IEnumerable<string> nombresDeEnsamblado) =>
        nombresDeEnsamblado
            .Where(n => n.StartsWith(PrefijoGodot, StringComparison.OrdinalIgnoreCase))
            .ToList();

    /// <summary>Nombres de los ensamblados que figuran en los metadatos de <paramref name="ensamblado"/>.</summary>
    public static IReadOnlyList<string> NombresReferenciados(Assembly ensamblado) =>
        ensamblado.GetReferencedAssemblies()
            .Select(r => r.Name ?? string.Empty)
            .ToList();

    /// <summary>
    /// Elementos de un .csproj (o .props) que traen Godot: SDK de Godot, paquetes o referencias de nombre
    /// Godot*, y referencias a proyectos de <c>frontend/</c> (que si dependen de Godot).
    /// </summary>
    public static IReadOnlyList<string> GodotEnProyecto(XDocument proyecto)
    {
        var hallazgos = new List<string>();
        var raiz = proyecto.Root;
        if (raiz is null)
        {
            return hallazgos;
        }

        var sdk = raiz.Attribute("Sdk")?.Value;
        if (sdk is not null && sdk.Contains(PrefijoGodot, StringComparison.OrdinalIgnoreCase))
        {
            hallazgos.Add($"Sdk={sdk}");
        }

        foreach (var elemento in raiz.Descendants())
        {
            var nombre = elemento.Name.LocalName;
            if (nombre == "Sdk")
            {
                var valor = elemento.Attribute("Name")?.Value;
                if (valor is not null && valor.Contains(PrefijoGodot, StringComparison.OrdinalIgnoreCase))
                {
                    hallazgos.Add($"Sdk Name={valor}");
                }
            }
            else if (nombre is "PackageReference" or "Reference" or "FrameworkReference")
            {
                var valor = elemento.Attribute("Include")?.Value ?? elemento.Attribute("Update")?.Value;
                if (valor is not null && valor.Contains(PrefijoGodot, StringComparison.OrdinalIgnoreCase))
                {
                    hallazgos.Add($"{nombre}={valor}");
                }
            }
            else if (nombre is "ProjectReference" or "Import")
            {
                var valor = (elemento.Attribute("Include") ?? elemento.Attribute("Project"))?.Value;
                if (valor is not null
                    && (valor.Contains(PrefijoGodot, StringComparison.OrdinalIgnoreCase)
                        || valor.Replace('\\', '/').Contains("frontend/", StringComparison.OrdinalIgnoreCase)))
                {
                    hallazgos.Add($"{nombre}={valor}");
                }
            }
        }

        return hallazgos;
    }

    /// <summary>Nombres de los proyectos referenciados con <c>ProjectReference</c> (sin ruta ni extension).</summary>
    public static IReadOnlyList<string> ProyectosReferenciados(XDocument proyecto) =>
        proyecto.Descendants()
            .Where(e => e.Name.LocalName == "ProjectReference")
            .Select(e => e.Attribute("Include")?.Value ?? string.Empty)
            .Select(ruta => Path.GetFileNameWithoutExtension(ruta.Replace('\\', '/')))
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToList();

    /// <summary>Valor booleano de una propiedad MSBuild del proyecto; false si no esta definida.</summary>
    public static bool PropiedadVerdadera(XDocument proyecto, string propiedad) =>
        proyecto.Descendants()
            .Where(e => e.Name.LocalName == propiedad)
            .Any(e => string.Equals(e.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase));
}
