using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3_Inheritance
{
    internal class Refrigerator : Appliance
    {
        public int Volume { get;private set; }
        public bool HasFreezer { get; set; }
        public int Temperature { get;private set; }

        public Refrigerator(int volume,bool freezer,int temperature, string brand, string model, int powerUsage) : base(brand, model, powerUsage)
        {
            SetVolume(volume); 
            HasFreezer = freezer;
            SetTemperature(temperature);
        }
        public void SetVolume(int v)
        {
            if (v > 0)
            {
                Volume = v;
            }
            else
            {
                Console.WriteLine("invalid volume");
            }
        }
        public void SetTemperature(int t)
        {
            if (t <= 10 && t>=-5)
            {
                Temperature = t;
            }
            else
            {
                Console.WriteLine("invalid temperature");
            }
        }
        public void Cool()
        {
            Console.WriteLine($"Cooling to {Temperature}°C");
        }
        public void Defrost()
        {
            Console.WriteLine("Defrosting...");
        }

        ~Refrigerator()
        {
            Console.WriteLine("Refrigerator destroyed");
        } 
    }
}
