using System;
using System.Threading.Tasks;

namespace HrTcg.Net;

/// <summary>
/// Unica puerta del cliente hacia el servidor de partida (ADR 001, regla 4).
/// El cliente envia intenciones y recibe vistas y eventos; no calcula reglas.
/// Las implementaciones previstas son ENet con DTLS (invitado) y en memoria
/// (anfitrion y partida contra la IA). Solo dentro de ellas pueden aparecer
/// RPC de Godot. Los mensajes son los del contrato (<c>contract/</c>), en JSON.
/// Las firmas se concretan con los DTOs de <c>backend/Protocol/</c> en T-026.
/// </summary>
public interface IGameConnection
{
    /// <summary>Se dispara al recibir un mensaje del servidor, en JSON del contrato.</summary>
    event Action<string>? MessageReceived;

    /// <summary>Se dispara cuando la conexion se cierra o se pierde.</summary>
    event Action? Closed;

    /// <summary>Envia un mensaje del cliente al servidor, en JSON del contrato.</summary>
    Task SendAsync(string messageJson);

    /// <summary>Cierra la conexion.</summary>
    Task CloseAsync();
}
