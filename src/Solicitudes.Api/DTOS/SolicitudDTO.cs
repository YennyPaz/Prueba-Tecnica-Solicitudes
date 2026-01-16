using Solicitudes.Domain.Enums;

namespace Solicitudes.Api.DTOS
{
    public record SolicitudDTO
        (Guid Id,
        DateTime FechaCreacion,
        EstadoSolicitud Estado,
        string Descripcion

        );
}
