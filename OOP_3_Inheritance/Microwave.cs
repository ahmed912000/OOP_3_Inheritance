

namespace OOP_3_Inheritance
{
    internal class Microwave :Appliance
    {

        //Wattage (> 0), HasGrill, Timer (≥ 0).

        public int Wattage { get;private set; }
        public int Timer { get; private set; }
        public bool HasGrill { get; set; }

        public void SetWattage(int watt)
        {
            if (watt > 0) { Wattage = watt; }
            else
            {
                Console.WriteLine("invalid wattage");
            }
        }
        public void SetTimer(int time)
        {
            if (time >= 0) { Timer = time; }
            else
            {
                Console.WriteLine("invalid time");
            }
        }
        public Microwave(int wattage,int timer,bool hasGrill,string brand, string model, int powerUsage) : base(brand, model, powerUsage)
        {
            SetWattage(wattage);
            SetTimer(timer);
            HasGrill = hasGrill;
        }
        public void Heat()
        {
            Console.WriteLine($"Heating for {Timer} minutes at {Wattage} watts");
        }
        public void Grill()
        {
            Console.WriteLine($"{(HasGrill? "Grilling food": "Nogrill available")}"  );
        }
        public void Stop()
        {
            Console.WriteLine("Microwave stopped");
        }
        ~Microwave()
        {
            Console.WriteLine("Microwave destroyed");
        }
    }
}
