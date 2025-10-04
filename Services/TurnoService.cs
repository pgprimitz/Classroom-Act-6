using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories;

namespace TurnosConsultorioMedico.Services
{
    public class TurnoService : ITurnoService
    {
        // Repository -> Services

        private readonly ITurnoRepository _repository;

        public TurnoService(ITurnoRepository repository)
        {
            _repository = repository;
        }

        // Metodos
        public async Task<List<TTurno>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<int> GetByFilters(string fecha, string hora, int matricula)
        {
            return await _repository.GetByFilters(fecha, hora, matricula);
        }

        public async Task<bool> Save(TTurno detalleTurno)
        {
            return await _repository.Save(detalleTurno);
        }
    }
}
