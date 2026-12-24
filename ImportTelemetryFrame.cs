using ParameterDataLib.Enums;

namespace ParameterDataLib
{
    public class ImportTelemetryFrame
    {
        public required TelemetryFrame Frame { get; init; }

        public required FlightValidity Validity { get; init; }
    }
}
