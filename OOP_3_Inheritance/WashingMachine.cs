

namespace OOP_3_Inheritance
{
    internal class WashingMachine : Appliance
    {
        public int Capacity { get;private set; }
        public int SpinSpeed { get; private set; }
        public  bool HasDryer { get; set; }

        public WashingMachine(int capacity,int speed, bool dryer,string brand, string model,int powerUsage):base(brand,model,powerUsage)
        {
            SetCapacity(capacity);
            SetSpeed(speed);
            HasDryer = dryer;
        }
        public void SetCapacity(int c)
        {
            if (c > 0)
            {
                Capacity = c;
            }
            else
            {
                Console.WriteLine("invalid capacity");
            }
        }
        public void SetSpeed(int s)
        {
            if (s > 0)
            {
                SpinSpeed = s;
            }
            else
            {
                Console.WriteLine("invalid Spin speed");
            }
        }
        public void StartWash()
        {
            Console.WriteLine($"Started washing with capacity {Capacity} kg");
        }
        public void Rinse()
        {
            Console.WriteLine("Rinsing clothes");
        }
        public void Spin()
        {
            Console.WriteLine($"Spinning at {SpinSpeed} rpm");
        }
        ~WashingMachine()
        {
            Console.WriteLine("WashingMachine destroyed");
        }
    }
}
