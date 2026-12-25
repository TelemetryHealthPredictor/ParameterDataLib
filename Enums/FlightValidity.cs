using System.Text.Json.Serialization;

namespace ParameterDataLib.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FlightValidity
    {
        Unknown,
        Valid,
        Invalid
    }
}
