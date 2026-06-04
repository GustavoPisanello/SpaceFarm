using GS_C_.Domain.Enums;
using System.Text.Json.Serialization;

namespace GS_C_.Domain.Entities
{
    public class RemoteSensor: SpaceEquipment
    {
        public SensorType SensorType { get; set; }

        public double MinLimit { get; set; }

        public double MaxLimit { get; set; }

        [JsonIgnore]
        public int SatelliteId { get; set; }

        public RemoteSensor(string name, string registerCode, DateTime launchDate, SensorType sensorType, double minLimit, double maxLimit, int satelliteId) : base(name, registerCode, launchDate)
        {
            SensorType = sensorType;
            MaxLimit = maxLimit;
            MinLimit = minLimit;
            SatelliteId = satelliteId;
        }

        public override string getDescription()
        {
            return $"Sensor {Name} do tipo {SensorType}, range [{MinLimit} - {MaxLimit}].";
        }

        public bool IsOutOfBounds(double value)
        {
            return value < MinLimit || value > MaxLimit;
        }
    }
}
