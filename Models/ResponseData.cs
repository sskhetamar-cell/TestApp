using System.Text.Json.Serialization;

namespace TestApp.Models
{
    public class ResponseData
    {
        [JsonPropertyName("Code")]
        public int Code { get; set; }

        [JsonPropertyName("Message")]
        public dynamic Message { get; set; }

    }
}
