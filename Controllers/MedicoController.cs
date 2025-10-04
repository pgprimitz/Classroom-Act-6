using Microsoft.AspNetCore.Mvc;
using TurnosConsultorioMedico.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TurnosConsultorioMedico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        // Service -> Controller
        private readonly IMedicoService _service;

        public MedicoController(IMedicoService service)
        {
            _service = service;
        }

        // Metodos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var medicos = await _service.GetAll();

            try
            {
                return Ok(medicos);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al obtener los medicos");
            }
        }
    }
}
