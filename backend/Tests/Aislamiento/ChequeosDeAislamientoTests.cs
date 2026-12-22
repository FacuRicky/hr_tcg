using System.Xml.Linq;

namespace HeroRealms.Tests.Aislamiento;

/// <summary>
/// Pruebas de las propias funciones de chequeo, con datos simulados: demuestran que los chequeos de
/// AislamientoDeBackendTests fallan cuando deben (ADR 001, 3.3 regla 1 y 3.4).
/// </summary>
public class ChequeosDeAislamientoTests
{
    [Fact]
    public void ReferenciasGodot_DetectaNombresQueEmpiezanPorGodot()
    {
        var simuladas = new[] { "System.Runtime", "GodotSharp", "HeroRealms.Rules", "Godot.NET.Sdk", "godotsharpeditor" };

        var godot = ChequeosDeAislamiento.ReferenciasGodot(simuladas);

        Assert.Equal(new[] { "GodotSharp", "Godot.NET.Sdk", "godotsharpeditor" }, godot);
    }

    [Fact]
    public void ReferenciasGodot_NoMarcaEnsambladosQueSoloContienenLaPalabra()
    {
        var simuladas = new[] { "System.Runtime", "HeroRealms.Rules", "Newtonsoft.Godotless" };

        Assert.Empty(ChequeosDeAislamiento.ReferenciasGodot(simuladas));
    }

    [Fact]
    public void ReferenciasGodot_ConListaVaciaNoDevuelveNada()
    {
        Assert.Empty(ChequeosDeAislamiento.ReferenciasGodot(Array.Empty<string>()));
    }

    [Theory]
    [InlineData("<Project Sdk=\"Godot.NET.Sdk/4.7.2\" />")]
    [InlineData("<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><PackageReference Include=\"GodotSharp\" Version=\"4.7.2\" /></ItemGroup></Project>")]
    [InlineData("<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><Reference Include=\"GodotSharp\" /></ItemGroup></Project>")]
    [InlineData("<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><ProjectReference Include=\"..\\..\\frontend\\HrTcg.csproj\" /></ItemGroup></Project>")]
    [InlineData("<Project Sdk=\"Microsoft.NET.Sdk\"><Sdk Name=\"Godot.NET.Sdk\" Version=\"4.7.2\" /></Project>")]
    public void GodotEnProyecto_DetectaViolaciones(string xml)
    {
        var hallazgos = ChequeosDeAislamiento.GodotEnProyecto(XDocument.Parse(xml));

        Assert.NotEmpty(hallazgos);
    }

    [Fact]
    public void GodotEnProyecto_NoMarcaUnProyectoLimpio()
    {
        const string xml = "<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><ProjectReference Include=\"..\\Rules\\Rules.csproj\" />"
            + "<PackageReference Include=\"xunit.v3\" Version=\"4.0.4\" /></ItemGroup></Project>";

        Assert.Empty(ChequeosDeAislamiento.GodotEnProyecto(XDocument.Parse(xml)));
    }

    [Fact]
    public void ProyectosReferenciados_DevuelveNombresOrdenadosSinRutaNiExtension()
    {
        const string xml = "<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup>"
            + "<ProjectReference Include=\"..\\Server\\Server.csproj\" />"
            + "<ProjectReference Include=\"../Rules/Rules.csproj\" />"
            + "</ItemGroup></Project>";

        var proyectos = ChequeosDeAislamiento.ProyectosReferenciados(XDocument.Parse(xml));

        Assert.Equal(new[] { "Rules", "Server" }, proyectos);
    }

    [Fact]
    public void ProyectosReferenciados_AiQueReferenciaRulesSeVeEnLaLista()
    {
        // Simula un Ai.csproj que rompe la regla de ADR 001, 3.4: la lista contiene Rules.
        const string xml = "<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup>"
            + "<ProjectReference Include=\"..\\Protocol\\Protocol.csproj\" />"
            + "<ProjectReference Include=\"..\\Rules\\Rules.csproj\" />"
            + "</ItemGroup></Project>";

        var proyectos = ChequeosDeAislamiento.ProyectosReferenciados(XDocument.Parse(xml));

        Assert.Contains("Rules", proyectos);
        Assert.NotEqual(new[] { "Protocol" }, proyectos);
    }

    [Theory]
    [InlineData("<Project><PropertyGroup><DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences></PropertyGroup></Project>", true)]
    [InlineData("<Project><PropertyGroup><DisableTransitiveProjectReferences>false</DisableTransitiveProjectReferences></PropertyGroup></Project>", false)]
    [InlineData("<Project><PropertyGroup /></Project>", false)]
    public void PropiedadVerdadera_LeeElValorDeLaPropiedad(string xml, bool esperado)
    {
        var real = ChequeosDeAislamiento.PropiedadVerdadera(XDocument.Parse(xml), "DisableTransitiveProjectReferences");

        Assert.Equal(esperado, real);
    }
}
