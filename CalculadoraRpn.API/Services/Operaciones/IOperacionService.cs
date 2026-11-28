using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Dtos.Operaciones;
using CalculadoraRpn.API.Dtos.Operadores;

namespace CalculadoraRpn.API.Services.Operaciones
{
    public interface IOperacionService
    {
        //Evalúa y guarda la expresión valida o invalida
        Task<ResponseDto<OperacionDetalleDto>> EvaluarAsync(EvaluarDto dto);

        //Historial de operaciones.
        Task<ResponseDto<List<OperacionDto>>> ListarAsync();

        //Una operación con sus pasos.
        Task<ResponseDto<OperacionDetalleDto>> ObtenerAsync(Guid id);

        //Elimina una operación junto con sus pasos.
        Task<ResponseDto<OperacionActionResponseDto>> EliminarAsync(Guid id);

        
        ResponseDto<List<OperadorDto>> ObtenerOperadores();
    }
}
