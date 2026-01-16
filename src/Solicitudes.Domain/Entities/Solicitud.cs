using Solicitudes.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitudes.Domain.Entities
{
    public class Solicitud
    {
        public Guid Id { get; private set; }
        public DateTime FechaCreacion { get; private set; }
        public EstadoSolicitud Estado { get; private set; }
        public string Descripcion { get; private set; }

        private Solicitud() { } 

        public Solicitud(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción es obligatoria");

            Id = Guid.NewGuid();
            FechaCreacion = DateTime.UtcNow;
            Estado = EstadoSolicitud.Creada;
            Descripcion = descripcion;
        }

        public void CambiarEstado(EstadoSolicitud nuevoEstado)
        {
            if (Estado == EstadoSolicitud.Rechazada)
                throw new InvalidOperationException("No se puede cambiar una solicitud rechazada");

            if (Estado == EstadoSolicitud.Aprobada)
                throw new InvalidOperationException("No se puede cambiar una solicitud aprobada");

            Estado = nuevoEstado;
        }
    }
}
