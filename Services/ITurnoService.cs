using TurnosConsultorioMedico.Models;

namespace TurnosConsultorioMedico.Services
{
    public interface ITurnoService
    {
        Task<List<TTurno>> GetAll();
        Task<int> GetByFilters(string fecha, string hora, int matricula);
        Task<bool> Save(TTurno detalleTurno);
    }
}
