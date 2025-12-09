using System.Collections.Generic;

namespace OnlineStore
{
    public class Smartphone : PortableDevice
    {
        public double ScreenSize { get; set; }
        public Camera Camera { get; set; }

        private List<string> actions = new List<string>();

        public Smartphone(string brand, string model, double screen, int battery, int cameraMp)
            : base(brand, model, battery)
        {
            ScreenSize = screen;
            Camera = new Camera(cameraMp);

            actions.Add("TurnOn");
            actions.Add("TurnOff");
            actions.Add("Connect");
            actions.Add("Disconnect");
            actions.Add("Charge");
        }

        public Smartphone(string brand, string model)
            : this(brand, model, 6.1, 60, 12) { }

        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} смартфон включен");
        }

        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} смартфон выключен");
        }

        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключен к 5G");
        }

        public void Disconnect()
        {
            RaiseStatus($"{Brand} {Model} отключен");
        }

        public string this[int index]
        {
            get { return actions[index]; }
            set { actions[index] = value; }
        }

        public List<string> Actions => actions;

        public static List<string> operator +(Smartphone a, Smartphone b)
        {
            List<string> combined = new List<string>();
            combined.AddRange(a.Actions);
            combined.AddRange(b.Actions);
            return combined;
        }

        public static bool operator ==(Smartphone? a, Smartphone? b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Brand == b.Brand && a.Model == b.Model;
        }

        public static bool operator !=(Smartphone? a, Smartphone? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Smartphone other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return (Brand + Model).GetHashCode();
        }
    }
}
