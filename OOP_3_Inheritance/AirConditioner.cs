namespace OOP_3_Inheritance
{
    internal class AirConditioner : Appliance
    {
        //BTU (> 0), FanSpeed (1–5), Mode .
        public int BTU { get; private set; }
        public int FanSpeed { get; private set; }
        public Mode Mode { get; private set; }

        public AirConditioner(int bTU, int fanSpeed, string mode, string brand, string model, int powerUsage) : base(brand, model, powerUsage)
        {
            SetBTU(bTU);
            SetSpeed(fanSpeed);

            SetMode(mode);
        }
        public void SetBTU(int btu)
        {
            if (btu > 0)
            {
                BTU = btu;
            }
            else
            {
                Console.WriteLine("invalid BTU");
            }
        }
        public void SetSpeed(int speed)
        {
            if(speed is >=1 and <= 5)
            {
                FanSpeed= speed;
            }
            else
            {
                Console.WriteLine("invalid speed");
            }
        }
        public void SetMode(string mode)
        {   if(Enum.TryParse(typeof(Mode),mode,true,out var m))
            {
                Mode = (Mode)m;
            }
            else
            {
                Console.WriteLine("invalid Mode");
            }
        }
        public void CoolRoom()
        {
            if(Mode == Mode.Cool)
            Console.WriteLine("Cool");
        }
        public void HeatRoom()
        {
            if (Mode == Mode.Heat)
                Console.WriteLine("Heat");
        }
        public void ChangeFanSpeed(int speed) => SetSpeed(speed);
        
        ~AirConditioner()
        {
            Console.WriteLine("AirConditioner destroyed");
        }
    }
    public enum Mode
    {
        Cool,
        Heat,
        Fan
    }
}
