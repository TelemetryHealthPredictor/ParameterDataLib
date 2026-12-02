using ParameterDataLib.Enums;

namespace ParameterDataLib
{
    /// <summary>
    /// A frame from an imported Pcap, sent on the import topic (telemetry-import).
    /// Validity is set per upload and applies to the whole flight.
    /// </summary>
    public class ImportTelemetryFrame
    {
        public required TelemetryFrame Frame { get; init; }

        public required FlightValidity Validity { get; init; }
    }
}
