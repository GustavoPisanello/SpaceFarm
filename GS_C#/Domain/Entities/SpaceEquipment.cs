namespace GS_C_.Domain.Entities
{
    public abstract class SpaceEquipment
    {
        public int Id { get; protected set; }
        public string Name { get; protected set; }

        public string RegisterCode { get; protected set; }

        public DateTime LaunchDate { get; protected set; }

        public bool Active { get; protected set; }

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
