using System.Security.Cryptography.X509Certificates;

namespace OOP_3_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        { //3
          //Employee[] EmpArr = new Employee[3];
          //EmpArr[0] = new Employee(1, "Ahmed", "DBA",10,10,2020,'m',1000m);
          //EmpArr[1] = new Employee(2, "Omar", "guest",11,11,2021 ,'m',2000m);
          //EmpArr[2] = new Employee(3, "Sara", "security officer",12,12,2022,'f',3000m);
          //foreach (Employee emp in EmpArr) 
          //{
          //    Console.WriteLine(emp.ToString());
          //}

            //4
            //Console.WriteLine("-0-0-0-0_WashingMachine_0-0-0-0-");
            //WashingMachine wash = new WashingMachine(40, 100, true, "LG", "x70", 50);
            //wash.TurnOn();
            //wash.TurnOff();
            //wash.ShowInfo();
            //wash.Spin();
            //wash.StartWash();
            //wash.Rinse();
            //Console.WriteLine();
            //Console.WriteLine();

            //Console.WriteLine("-0-0-0-0_Refrigerator_0-0-0-0-");
            //Console.WriteLine();
            //Refrigerator refri = new Refrigerator(230,true,5,"Sharp","r10",40);
            //refri.TurnOn();
            //refri.TurnOff();
            //refri.ShowInfo();
            //refri.Cool();
            //refri.Defrost();
            //refri.SetTemperature(0);
            //Console.WriteLine();
            //Console.WriteLine();

            //Console.WriteLine("-0-0-0-0_Microwave_0-0-0-0-");
            //Console.WriteLine();
            //Microwave micr = new Microwave(60,5,false,"Samsung","m8",70);
            //micr.TurnOn();
            //micr.TurnOff();
            //micr.ShowInfo();
            //micr.Heat();
            //micr.Grill();
            //micr.Stop();
            //Console.WriteLine();
            //Console.WriteLine();

            //Console.WriteLine("-0-0-0-0_AirConditioner_0-0-0-0-");
            //Console.WriteLine();
            //AirConditioner air = new AirConditioner(60, 5, "Fan", "Amricool", "a1", 90);
            //air.TurnOn();
            //air.TurnOff();
            //air.ShowInfo();
            //air.CoolRoom();
            //air.HeatRoom();
            //air.ChangeFanSpeed(6);

            //wash = null;
            //refri = null;
            //micr = null;
            //air = null;
            //GC.Collect();
            //GC.WaitForPendingFinalizers();
            //5
            GraduateStudent gs = new GraduateStudent("Deep Learning for Natural Language Processing","Dr. Ali Hassan","10","Computer Science","Ahmed Samir",25);
            gs.ShowDetails();
            gs.Study();
            gs.DefendThesis();

            gs = null;

            GC.Collect();                  
            GC.WaitForPendingFinalizers();
            

        }
    }
}
