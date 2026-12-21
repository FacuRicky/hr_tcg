using Godot;

namespace HrTcg.Presentation;

/// <summary>
/// Capa de presentacion de cartas (ADR 001, seccion 3.12). Recibe los datos de
/// una carta y produce el nodo visual. El arte provisional (dibujado por codigo)
/// y el arte definitivo son dos implementaciones de esta interfaz, sin tocar
/// escenas de juego ni logica. El cliente solo muestra lo que envia el servidor.
/// El parametro se reemplaza por el DTO de carta del contrato en T-025.
/// </summary>
public interface ICardRenderer
{
    /// <summary>Crea el nodo visual de la carta con el identificador dado.</summary>
    Control Render(string cardId);
}
