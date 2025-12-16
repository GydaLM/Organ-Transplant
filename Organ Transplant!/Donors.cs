namespace Organ_Transplant
{
    internal class Donors
    {
        public string Name { get; private set; }
        public string BloodType { get; private set; }
        public int AmtOfKidneys { get; private set; }
        public bool Donating { get; private set; }

        public Donors(string name, string bloodType, int amtOfKidneys, bool donating)
        {
            Name = name;
            BloodType = bloodType;
            AmtOfKidneys = amtOfKidneys;
            Donating = donating;
        }
    }
}
