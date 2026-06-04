namespace GS_C_.Domain.Entities
{
    public class Farm
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

        public string Owner { get; private set; }

        public double AreaHec { get; private set; }

        public string Location { get; private set; }

        public DateTime RegisterDate { get; private set; }

        public List<SensorReading> Readings { get; private set; } = new();

        public Farm(string name, string owner, double areaHec, string location)
        {
            Name = name;
            Owner = owner;
            AreaHec = areaHec;
            Location = location;
            RegisterDate = DateTime.UtcNow;
        }
    }
}
