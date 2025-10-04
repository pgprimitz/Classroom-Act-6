using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Services
{
    public interface IMedicoService
    {
        Task<List<TMedico>> GetAll();
    }
}
