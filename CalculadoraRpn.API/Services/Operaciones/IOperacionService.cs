using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Dtos.Operaciones;
using CalculadoraRpn.API.Dtos.Operadores;

namespace CalculadoraRpn.API.Services.Operaciones
{
    public interface IOperacionService
    {
        /// <summary>Evalúa y guarda la expresión (válida o inválida) con sus pasos.</summary>
        Task<ResponseDto<OperacionDetalleDto>> EvaluarAsync(EvaluarDto dto);

        /// <summary>Historial de operaciones, de la más reciente a la más antigua.</summary>
        Task<ResponseDto<List<OperacionDto>>> ListarAsync();

        /// <summary>Una operación con sus pasos.</summary>
        Task<ResponseDto<OperacionDetalleDto>> ObtenerAsync(Guid id);

        /// <summary>Elimina una operación junto con sus pasos.</summary>
        Task<ResponseDto<OperacionActionResponseDto>> EliminarAsync(Guid id);

        /// <summary>Operadores soportados con su símbolo y descripción.</summary>
        ResponseDto<List<OperadorDto>> ObtenerOperadores();
    }
}
