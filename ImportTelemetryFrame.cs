namespace ParameterDataLib
{
    /// <summary>
    /// A frame from an imported Pcap, sent on the import topic (telemetry-import).
    /// IsNormal is set per upload and applies to the whole flight.
    /// </summary>
    public class ImportTelemetryFrame
    {
        public required TelemetryFrame Frame { get; init; }

        public required bool IsNormal { get; init; }
    }
}
