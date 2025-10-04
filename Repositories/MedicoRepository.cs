using Microsoft.EntityFrameworkCore;
using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories
{
    public class MedicoRepository : IMedicoRepository
    {

        // DbContext -> Repository
        private readonly TurnosContext _context;

        public MedicoRepository(TurnosContext context)
        {
            _context = context;
        }

        // Metodos
        public async Task<List<TMedico>> GetAll()
        {
            return await _context.TMedicos.ToListAsync();
        }
    }
}
