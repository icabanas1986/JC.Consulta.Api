using JC.Consulta.Api.http;
using JC.Consulta.BL.Interface;
using JC.Consulta.BL.Services;
using Microsoft.AspNetCore.Mvc;

namespace JC.Consulta.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BusquedaController : ControllerBase
    {
        private readonly Client client;
        private readonly IBusinessServices _businessServices;
        public BusquedaController(Client _client,IBusinessServices businessServices) 
        {
            client = _client;
            _businessServices = businessServices;
        }

        [HttpGet]
        public async Task<ActionResult> Get(string cedula)
        {
            var response = await client.GetHttpClient(cedula);
            return Ok(response);
        }

        [HttpGet]
        [Route("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var response = await _businessServices.GetallAsync();
            return Ok(response);
        }
    }
}
