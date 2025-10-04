using Microsoft.EntityFrameworkCore;
using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories
{
    public class TurnoRepository : ITurnoRepository
    {
        // DbContext -> Repository
        private readonly TurnosContext _context;

        public TurnoRepository(TurnosContext context)
        {
            _context = context;
        }

        // Metodos
        public Task<List<TTurno>> GetAll()
        {
            var detallesturnos = _context.TTurnos.Include(x => x.TDetallesTurnos).ToListAsync();

            return detallesturnos;
        }

        public async Task<bool> Save(TTurno Turnos)
        {
            var nuevoTurno = await _context.TTurnos.AddAsync(Turnos);

            if (nuevoTurno != null)
            {
                return _context.SaveChanges() > 0;
            }

            return false;
        }

        public async Task<int> GetByFilters(string fecha, string hora, int matricula)
        {
            int detalleFiltrado = await _context.TDetallesTurnos.Where(x => x.Fecha == fecha && x.Hora == hora && x.Matricula == matricula).CountAsync();

            return detalleFiltrado;
        }
    }
}
