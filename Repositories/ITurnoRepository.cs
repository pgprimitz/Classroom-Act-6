using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Repositories
{
    public interface ITurnoRepository
    {
        Task<List<TTurno>> GetAll();
        Task<int> GetByFilters(string fecha, string hora, int matricula);
        Task<bool> Save(TTurno detalleTurno);
    }
}
