using System.Reflection;

namespace OnlineStore
{
    public abstract class PortableDevice : Device
    {
        public int Battery { get; set; }

        public PortableDevice(string brand, string model, int battery)
            : base(brand, model)
        {
            Battery = battery;
        }

        public void Charge(int amount)
        {
            Battery += amount;
            RaiseStatus($"{Brand} {Model} заряжен до {Battery}%");
        }
    }
}
