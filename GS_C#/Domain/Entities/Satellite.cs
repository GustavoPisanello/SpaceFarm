using GS_C_.Domain.Enums;
using System.Text.Json.Serialization;

namespace GS_C_.Domain.Entities
{
    public class Satellite : SpaceEquipment
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public OrbitType OrbitType { get; private set; }

        public double AltitudeKm { get; private set; }

        public List<RemoteSensor> Sensors { get; private set; } = new();

        public Satellite(string name, string registerCode, DateTime launchDate, OrbitType orbitType, double altitudeKm) : base(name, registerCode, launchDate)
        {
            RegisterCode = registerCode;
            AltitudeKm = altitudeKm;
        }

        public override string getDescription()
        {
            return $"Satélite {Name} em Órbita {OrbitType} a {AltitudeKm}Km de altitude.";
        }

        public void AddSensor(RemoteSensor remoteSensor)
        {
            if (remoteSensor is null) throw new ArgumentNullException(nameof(remoteSensor));
            Sensors.Add(remoteSensor);
        }
    }
}
