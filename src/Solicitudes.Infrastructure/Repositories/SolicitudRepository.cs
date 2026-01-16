using Microsoft.EntityFrameworkCore;
using Solicitudes.Application;
using Solicitudes.Application.Interfaces;
using Solicitudes.Domain;
using Solicitudes.Domain.Entities;
using Solicitudes.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solicitudes.Infrastructure.Repositories
{
    public class SolicitudRepository : ISolicitudRepository
    {
        private readonly SolicitudDbContext _context;

        public SolicitudRepository (SolicitudDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Solicitud solicitud)
        {
              await _context.Solicitudes.AddAsync(solicitud);
        }

        public async Task<Solicitud?> GetByIdAsync(Guid id)
        {
           return await _context.Solicitudes.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
