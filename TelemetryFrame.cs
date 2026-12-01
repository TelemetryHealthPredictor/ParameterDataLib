namespace ParameterDataLib
{
    /// <summary>
    /// One decoded packet's readings and the flight they belong to.
    /// Sent as-is on the live topic (telemetry-topic).
    /// </summary>
    public class TelemetryFrame
    {
        public required long FlightId { get; init; }

        public required ParameterData[] Batch { get; init; }
    }
}
