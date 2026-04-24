using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebApiTaskManager.Helpers
{
    public class JsonDateOnlyConverter : JsonConverter<DateTime>
    {
        private readonly string _format;

        public JsonDateOnlyConverter(string format = "yyyy-MM-dd")
        {
            _format = format;
        }

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (DateTime.TryParse(reader.GetString(), out var date))
                return date;

            throw new JsonException($"Formato de fecha inválido. Se esperaba el formato {_format}.");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(_format));
        }
    }
}
