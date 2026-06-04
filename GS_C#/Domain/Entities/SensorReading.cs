namespace GS_C_.Domain.Entities
{
    public class SensorReading
    {
        public int Id { get; private set; }

        public int FarmId { get; private set; }

        public int SensorId { get; private set; }

        public double Value { get; private set; }

        public DateTime Timestamp { get; private set; }

        public bool generatedAlert { get; private set; }

        public SensorReading(int farmId, int sensorId, double value)
        {
            FarmId = farmId;
            SensorId = sensorId;
            Value = value;
            Timestamp = DateTime.UtcNow;
            generatedAlert = false;
        }

        public void triggerAlert() => generatedAlert = true;
    }
}
