namespace ParameterDataLib
{
    public class TelemetryFrame
    {
        public required long FlightId { get; init; }

        public required ParameterData[] Batch { get; init; }
    }
}
