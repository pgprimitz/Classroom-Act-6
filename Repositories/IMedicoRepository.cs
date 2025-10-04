using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories
{
    public interface IMedicoRepository
    {
        Task<List<TMedico>> GetAll();
    }
}
