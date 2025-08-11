using JC.Consulta.BL.Interface;
using JC.Consulta.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace JC.Consulta.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InsertaController : ControllerBase
    {
        private readonly IBusinessServices _businessServices;

        public InsertaController(IBusinessServices businessServices)
        {
            _businessServices = businessServices;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Participantes participante)
        {
            if (participante == null)
            {
                return BadRequest("Participante no puede estar vacio.");
            }
            try
            {
                await _businessServices.AddParticipanteAsync(participante);
                return Ok("Participante Registrado");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
