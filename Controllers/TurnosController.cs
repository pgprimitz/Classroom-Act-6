using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using TurnosConsultorioMedico.Models;
using TurnosConsultorioMedico.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TurnosConsultorioMedico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurnosController : ControllerBase
    {
        // Services -> Controller
        private readonly ITurnoService _service;

        public TurnosController(ITurnoService service)
        {
            _service = service;
        }

        // Metodos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var turnos = await _service.GetAll();

            try
            {
                return Ok(turnos);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al obtener los medicos");
            }
        }


        // Añadir uno nuevo
        [HttpPost]
        public async Task<IActionResult> Save(TTurno turnoGuardado)
        {
            var result = await _service.Save(turnoGuardado);

            try
            {
                return Ok(result);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al obtener los medicos");
            }
        }

        // Cuenta por fecha, hora y matricula
        [HttpGet("{fecha}/{hora}/{matricula}")]
        public async Task<IActionResult> GetByFilters(string fecha, string hora, int matricula)
        {
            int turnosFiltrados = await _service.GetByFilters(fecha, hora, matricula);

            try
            {
                return Ok("La cantidad de turnos es: " + turnosFiltrados);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al obtener los medicos");
            }
        }
    }
}
