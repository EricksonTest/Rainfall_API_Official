using Rainfall_API.Domain;

namespace Rainfall_API.Support.TestData;

public interface IRainfallTestData
{
    void AddStation(RainfallStation station);
    void AddReadings(IEnumerable<RainfallReading> readings);
    IReadOnlyList<RainfallReading> ReadingsFor(string stationReference);
}
