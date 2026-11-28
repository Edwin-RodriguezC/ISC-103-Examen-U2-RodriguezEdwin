using System.Text.Json.Serialization;

namespace CalculadoraRpn.API.Dtos.Common
{
    //Formato Estandar De todas las respuestas
    public class ResponseDto<T>
    {
        // El código HTTP lo decide el servicio
        [JsonIgnore]
        public int StatusCode { get; set; }

        public bool Status { get; set; }

        public string? Message { get; set; }

        public T? Data { get; set; }
    }
}
