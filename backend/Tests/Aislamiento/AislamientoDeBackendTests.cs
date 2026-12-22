using System.Reflection;
using System.Xml.Linq;

namespace HeroRealms.Tests.Aislamiento;

/// <summary>
/// Chequeos de aislamiento de backend/ sobre el codigo real (ADR 001, secciones 3.3 y 5).
/// No cubren un criterio CA-NNN: son requisitos de arquitectura. Cada test cita su regla del ADR.
///
/// Limitacion de GetReferencedAssemblies: el compilador omite de los metadatos las referencias que
/// el codigo no usa. Con los ensamblados vacios (solo AssemblyMarker) la lista no trae ningun
/// HeroRealms.* ni Godot*, asi que las pruebas por reflexion hoy no pueden fallar. Se dejan para que
/// protejan en cuanto haya codigo. Las pruebas que si distinguen hoy leen los .csproj.
/// </summary>
public class AislamientoDeBackendTests
{
    public static TheoryData<string> Ensamblados() => new()
    {
        "HeroRealms.Rules",
        "HeroRealms.Protocol",
        "HeroRealms.Server",
        "HeroRealms.Ai",
    };

    private static Assembly Cargar(string nombre) => nombre switch
    {
        "HeroRealms.Rules" => typeof(HeroRealms.Rules.AssemblyMarker).Assembly,
        "HeroRealms.Protocol" => typeof(HeroRealms.Protocol.AssemblyMarker).Assembly,
        "HeroRealms.Server" => typeof(HeroRealms.Server.AssemblyMarker).Assembly,
        "HeroRealms.Ai" => typeof(HeroRealms.Ai.AssemblyMarker).Assembly,
        _ => throw new ArgumentOutOfRangeException(nameof(nombre), nombre, null),
    };

    // ADR 001, 3.3 regla 1 y seccion 5: GetReferencedAssemblies no debe traer nada que empiece por Godot.
    // Por reflexion: hoy no puede fallar (ver limitacion en el resumen de la clase).
    [Theory]
    [MemberData(nameof(Ensamblados))]
    public void Regla1_EnsambladoNoReferenciaGodot_ReflexionSinCodigoAun(string nombre)
    {
        var ensamblado = Cargar(nombre);

        Assert.Equal(nombre, ensamblado.GetName().Name);
        var godot = ChequeosDeAislamiento.ReferenciasGodot(
            ChequeosDeAislamiento.NombresReferenciados(ensamblado));
        Assert.True(godot.Count == 0, $"{nombre} referencia Godot: {string.Join(", ", godot)}");
    }

    // ADR 001, 3.3 regla 1: ningun .csproj ni .props de backend/ trae SDK, paquete o referencia de Godot.
    // Este si distingue hoy, porque lee lo declarado y no lo que el compilador dejo en los metadatos.
    [Fact]
    public void Regla1_NingunProyectoDeBackendDeclaraGodot()
    {
        var proyectos = RepositorioBackend.TodosLosProyectos();
        Assert.NotEmpty(proyectos);

        var archivos = proyectos.Append(Path.Combine(RepositorioBackend.Raiz, "Directory.Build.props")).ToList();
        var hallazgos = new List<string>();
        foreach (var archivo in archivos)
        {
            Assert.True(File.Exists(archivo), $"No existe {archivo}");
            hallazgos.AddRange(
                ChequeosDeAislamiento.GodotEnProyecto(XDocument.Load(archivo))
                    .Select(h => $"{Path.GetRelativePath(RepositorioBackend.Raiz, archivo)}: {h}"));
        }

        Assert.True(hallazgos.Count == 0, "Referencias a Godot en backend/:\n" + string.Join("\n", hallazgos));
    }

    // ADR 001, 3.4 (tabla de componentes): cada proyecto depende solo de lo que dice la tabla.
    // Rules no depende de nada; Protocol, de Rules; Server, de Rules y Protocol; Ai, solo de Protocol.
    [Theory]
    [InlineData("Rules", new string[0])]
    [InlineData("Protocol", new[] { "Rules" })]
    [InlineData("Server", new[] { "Protocol", "Rules" })]
    [InlineData("Ai", new[] { "Protocol" })]
    public void Componentes_ReferenciasDeProyectoSegunElAdr(string proyecto, string[] esperadas)
    {
        var reales = ChequeosDeAislamiento.ProyectosReferenciados(RepositorioBackend.CargarProyecto(proyecto));

        Assert.Equal(esperadas.OrderBy(n => n, StringComparer.Ordinal), reales);
    }

    // ADR 001, 3.4 y enmienda T-007: Ai no referencia Rules ni Server, ni siquiera de forma transitiva
    // al compilar. Protocol depende de Rules, asi que sin DisableTransitiveProjectReferences la IA
    // podria usar tipos del motor y leer la mano rival.
    [Fact]
    public void Ai_NoVeElMotorNiElServidor_PorProyectoYSinReferenciasTransitivas()
    {
        var ai = RepositorioBackend.CargarProyecto("Ai");

        var referencias = ChequeosDeAislamiento.ProyectosReferenciados(ai);
        Assert.DoesNotContain("Rules", referencias);
        Assert.DoesNotContain("Server", referencias);
        Assert.True(
            ChequeosDeAislamiento.PropiedadVerdadera(ai, "DisableTransitiveProjectReferences"),
            "Ai.csproj debe tener DisableTransitiveProjectReferences=true para no ver Rules a traves de Protocol.");
    }

    // Complemento por reflexion de la prueba anterior. Hoy no distingue nada (ensamblado vacio);
    // protege cuando Ai tenga codigo y el compilador deje sus referencias en los metadatos.
    [Fact]
    public void Ai_ReflexionNoListaRulesNiServer_SinCodigoAun()
    {
        var referenciados = ChequeosDeAislamiento.NombresReferenciados(typeof(HeroRealms.Ai.AssemblyMarker).Assembly);

        Assert.DoesNotContain("HeroRealms.Rules", referenciados);
        Assert.DoesNotContain("HeroRealms.Server", referenciados);
    }
}
