using System.Text.Json.Serialization;

namespace ParameterDataLib.Enums
{
    /// <summary>
    /// Whether a flight is known to be normal. Serialized as its name ("Valid", "Invalid", "Unknown").
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FlightValidity
    {
        // Not checked (e.g. every live flight)
        Unknown,

        // Known to be a normal flight
        Valid,

        // Known not to be a normal flight
        Invalid
    }
}
