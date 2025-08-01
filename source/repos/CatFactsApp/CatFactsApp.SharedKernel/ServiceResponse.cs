using System.Text.Json.Serialization;

namespace CatFactsApp.SharedKernel
{
    public class ServiceResponse
    {
        [JsonPropertyName("isSuccess")]
        public Boolean IsSuccess { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; }
        [JsonPropertyName("response")]
        public Object Response { get; set; }

        public ServiceResponse()
        {
            Message = "";
        }
    }
}
