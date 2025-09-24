namespace OOP_3_Inheritance
{
    internal class Appliance
    {

        public string Brand { get;private set; }
        public string Model { get; private set; }
        public int PowerUsage { get; private set; }
        public Appliance(string brand, string model, int powerUsage)
        {
            SetBrand(brand); 
            SetModel(model);
            SetPowerUsage(powerUsage);
        }
        public void SetBrand(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                Console.WriteLine("invalid brand");
                return;
            }
            Brand = brand;
        }
        public void SetModel(string model) 
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                Console.WriteLine("invalid model");
                return;
            }
            Model = model;
        }
        public void SetPowerUsage(int usage)
        {
            if (usage<0)
            {
                Console.WriteLine("invalid usage");
                return;
            }
            PowerUsage = usage;
        }
        public void TurnOn()
        {
            Console.WriteLine($"Appliance {Brand} - {Model} is now ON");
        }
        public void TurnOff()
        {
            Console.WriteLine($"Appliance {Brand} - {Model} is now OFF");
        }
        public void ShowInfo()
        {
            Console.WriteLine($"The Appliance {Brand} - {Model} it's Power Usage {PowerUsage}");
        }

        ~Appliance()
        {
            Console.WriteLine($"Appliance {Brand} - {Model} destroyed");
        }


    }
}
