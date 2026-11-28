using System.Text.Json.Serialization;

namespace CalculadoraRpn.API.Dtos.Common
{
    /// <summary>Formato estándar de todas las respuestas: status, message y data.</summary>
    public class ResponseDto<T>
    {
        // El código HTTP lo decide el servicio; no se serializa en el cuerpo.
        [JsonIgnore]
        public int StatusCode { get; set; }

        public bool Status { get; set; }

        public string? Message { get; set; }

        public T? Data { get; set; }
    }
}
