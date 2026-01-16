using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solicitudes.Domain.Entities;

namespace Solicitudes.Application.Interfaces
{
    public interface ISolicitudRepository
    {
        Task<Solicitud?> GetByIdAsync(Guid id);
        Task AddAsync(Solicitud solicitud);
        Task SaveChangesAsync();
    }
}
