using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Repositories;

namespace TurnosConsultorioMedico.Services
{
    public class MedicoService : IMedicoService
    {

        // Repository -> Service
        private readonly IMedicoRepository _repository;

        public MedicoService(IMedicoRepository repository)
        {
            _repository = repository;
        }

        // Metodos
        public async Task<List<TMedico>> GetAll()
        {
            return await _repository.GetAll();
        }
    }
}
