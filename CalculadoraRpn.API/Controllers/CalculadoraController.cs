using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Dtos.Operaciones;
using CalculadoraRpn.API.Dtos.Operadores;
using CalculadoraRpn.API.Services.Operaciones;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRpn.API.Controllers
{
    /// <summary>Solo recibe la solicitud, llama al servicio y devuelve su respuesta con el código HTTP del servicio.</summary>
    [ApiController]
    [Route("api/calculadora")]
    public class CalculadoraController : ControllerBase
    {
        private readonly IOperacionService _operacionService;

        public CalculadoraController(IOperacionService operacionService)
        {
            _operacionService = operacionService;
        }

        [HttpPost("evaluar")]
        [ProducesResponseType(typeof(ResponseDto<OperacionDetalleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseDto<OperacionDetalleDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> Evaluar([FromBody] EvaluarDto dto)
        {
            var response = await _operacionService.EvaluarAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("operaciones")]
        [ProducesResponseType(typeof(ResponseDto<List<OperacionDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ResponseDto<List<OperacionDto>>>> GetOperaciones()
        {
            var response = await _operacionService.ListarAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("operaciones/{id:guid}")]
        [ProducesResponseType(typeof(ResponseDto<OperacionDetalleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseDto<OperacionDetalleDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ResponseDto<OperacionDetalleDto>>> GetOperacion(Guid id)
        {
            var response = await _operacionService.ObtenerAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("operaciones/{id:guid}")]
        [ProducesResponseType(typeof(ResponseDto<OperacionActionResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseDto<OperacionActionResponseDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ResponseDto<OperacionActionResponseDto>>> DeleteOperacion(Guid id)
        {
            var response = await _operacionService.EliminarAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("operadores")]
        [ProducesResponseType(typeof(ResponseDto<List<OperadorDto>>), StatusCodes.Status200OK)]
        public ActionResult<ResponseDto<List<OperadorDto>>> GetOperadores()
        {
            var response = _operacionService.ObtenerOperadores();
            return StatusCode(response.StatusCode, response);
        }
    }
}
