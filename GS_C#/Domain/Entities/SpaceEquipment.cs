namespace GS_C_.Domain.Entities
{
    public abstract class SpaceEquipment
    {
        public int Id { get; private set; }
        public string Name { get; set; }

        public string RegisterCode { get; set; }

        public DateTime LaunchDate { get; set; }

        public bool Active { get; set; }

        protected SpaceEquipment(string name, string registerCode, DateTime launchDate)
        {
            Name = name;
            RegisterCode = registerCode;
            LaunchDate = launchDate;
            Active = true;
        }

        public abstract string getDescription();

        public void Deactivate() => Active = false;
        public void Activate() => Active = true;

        public int CalculateAgeInDays()
        {
            return (DateTime.UtcNow - LaunchDate).Days;
        }

    }
}
