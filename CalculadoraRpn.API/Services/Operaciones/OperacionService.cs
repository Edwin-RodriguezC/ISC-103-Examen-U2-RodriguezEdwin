using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Dtos.Operaciones;
using CalculadoraRpn.API.Dtos.Operadores;
using CalculadoraRpn.API.Mappers;
using CalculadoraRpn.API.Services.Rpn;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Services.Operaciones
{
    public class OperacionService : IOperacionService
    {
        private const string MensajeEvaluada = "La expresión fue evaluada correctamente.";
        private const string MensajeEncontrada = "El registro ha sido encontrado correctamente.";
        private const string MensajeNoEncontrada = "La operación no ha sido encontrada.";
        private const string MensajeEliminada = "La operación ha sido eliminada correctamente.";

        private readonly CalculadoraDbContext _context;
        private readonly IRpnService _rpnService;

        // Las dependencias llegan por constructor (inyección de dependencias).
        public OperacionService(CalculadoraDbContext context, IRpnService rpnService)
        {
            _context = context;
            _rpnService = rpnService;
        }

        public async Task<ResponseDto<OperacionDetalleDto>> EvaluarAsync(EvaluarDto dto)
        {
            var expresion = dto.Expresion.Trim();

            // 1. Evaluar con el motor RPN. 2. Guardar SIEMPRE, sea válida o inválida.
            var resultado = _rpnService.Evaluar(expresion);
            var entity = OperacionMapper.ResultadoToEntity(expresion, resultado);

            _context.Operaciones.Add(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<OperacionDetalleDto>
            {
                StatusCode = resultado.EsValida ? StatusCodes.Status200OK : StatusCodes.Status400BadRequest,
                Status = resultado.EsValida,
                Message = resultado.EsValida ? MensajeEvaluada : resultado.MensajeError,
                Data = OperacionMapper.EntityToDetalleDto(entity)
            };
        }

        public async Task<ResponseDto<List<OperacionDto>>> ListarAsync()
        {
            var entities = await _context.Operaciones
                .AsNoTracking()
                .OrderByDescending(o => o.CreateDate)
                .ToListAsync();

            return new ResponseDto<List<OperacionDto>>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = MensajeEncontrada,
                Data = OperacionMapper.ListEntityToListDto(entities)
            };
        }

        public async Task<ResponseDto<OperacionDetalleDto>> ObtenerAsync(Guid id)
        {
            var entity = await _context.Operaciones
                .AsNoTracking()
                .Include(o => o.Pasos)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (entity is null)
            {
                return new ResponseDto<OperacionDetalleDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = MensajeNoEncontrada
                };
            }

            return new ResponseDto<OperacionDetalleDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = MensajeEncontrada,
                Data = OperacionMapper.EntityToDetalleDto(entity)
            };
        }

        public async Task<ResponseDto<OperacionActionResponseDto>> EliminarAsync(Guid id)
        {
            var entity = await _context.Operaciones
                .Include(o => o.Pasos)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (entity is null)
            {
                return new ResponseDto<OperacionActionResponseDto>
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Status = false,
                    Message = MensajeNoEncontrada
                };
            }

            // Los pasos se eliminan junto con la operación (cascada configurada en el DbContext).
            _context.Operaciones.Remove(entity);
            await _context.SaveChangesAsync();

            return new ResponseDto<OperacionActionResponseDto>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = MensajeEliminada,
                Data = OperacionMapper.EntityToActionResponseDto(entity)
            };
        }

        public ResponseDto<List<OperadorDto>> ObtenerOperadores()
        {
            return new ResponseDto<List<OperadorDto>>
            {
                StatusCode = StatusCodes.Status200OK,
                Status = true,
                Message = MensajeEncontrada,
                Data = OperadorMapper.ListOperadoresToListDto(_rpnService.ObtenerOperadores())
            };
        }
    }
}
