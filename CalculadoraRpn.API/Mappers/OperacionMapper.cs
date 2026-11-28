using CalculadoraRpn.API.Dtos.Operaciones;
using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Services.Rpn;

namespace CalculadoraRpn.API.Mappers
{
    public static class OperacionMapper
    {
        /// <summary>Convierte el resultado del motor RPN en una entidad lista para guardar (con sus pasos).</summary>
        public static OperacionEntity ResultadoToEntity(string expresion, ResultadoRpn resultado)
        {
            var entity = new OperacionEntity
            {
                Expresion = expresion,
                Resultado = resultado.Resultado,
                EsValida = resultado.EsValida,
                MensajeError = resultado.MensajeError
            };

            foreach (var paso in resultado.Pasos)
            {
                entity.Pasos.Add(new PasoEntity
                {
                    Orden = paso.Orden,
                    Token = paso.Token,
                    EstadoPila = paso.EstadoPila,
                    OperacionId = entity.Id
                });
            }

            return entity;
        }

        public static OperacionDto EntityToDto(OperacionEntity entity)
        {
            return new OperacionDto
            {
                Id = entity.Id,
                Expresion = entity.Expresion,
                Resultado = entity.Resultado,
                EsValida = entity.EsValida,
                MensajeError = entity.MensajeError,
                FechaCreacion = entity.CreateDate
            };
        }

        public static List<OperacionDto> ListEntityToListDto(List<OperacionEntity> entities)
        {
            return entities.Select(EntityToDto).ToList();
        }

        public static OperacionDetalleDto EntityToDetalleDto(OperacionEntity entity)
        {
            return new OperacionDetalleDto
            {
                Id = entity.Id,
                Expresion = entity.Expresion,
                Resultado = entity.Resultado,
                EsValida = entity.EsValida,
                MensajeError = entity.MensajeError,
                FechaCreacion = entity.CreateDate,
                Pasos = entity.Pasos
                    .OrderBy(p => p.Orden)
                    .Select(PasoToDto)
                    .ToList()
            };
        }

        public static PasoDto PasoToDto(PasoEntity entity)
        {
            return new PasoDto
            {
                Orden = entity.Orden,
                Token = entity.Token,
                EstadoPila = entity.EstadoPila
            };
        }

        public static OperacionActionResponseDto EntityToActionResponseDto(OperacionEntity entity)
        {
            return new OperacionActionResponseDto { Id = entity.Id };
        }
    }
}
