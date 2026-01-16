using Solicitudes.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solicitudes.Domain.Entities;
using Solicitudes.Domain.Enums;

namespace Solicitudes.Application.Services
{
    public class SolicitudService
    {
        private readonly ISolicitudRepository _repository;

        public SolicitudService (ISolicitudRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> CrearAsync(string descripcion)
        {
            var solicitud = new Solicitud(descripcion);
            await _repository.AddAsync(solicitud);
            await _repository.SaveChangesAsync();
            return solicitud.Id;
        }

        public async Task<Solicitud?> ObtenerAsync(Guid id)
            => await _repository.GetByIdAsync(id);

        public async Task CambiarEstadoAsync(Guid id, EstadoSolicitud estado)
        {
            var solicitud = await _repository.GetByIdAsync(id)
                ?? throw new Exception("Solicitud no encontrada");

            solicitud.CambiarEstado(estado);
            await _repository.SaveChangesAsync();
        }
    }
}
