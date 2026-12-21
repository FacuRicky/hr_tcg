using Godot;

namespace HrTcg;

/// <summary>
/// Escena principal provisional del esqueleto. Solo muestra el nombre del juego.
/// </summary>
public partial class Main : Control
{
    public override void _Ready()
    {
        GD.Print("HR TCG: escena principal cargada");
    }
}
