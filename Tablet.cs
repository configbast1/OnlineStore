using System.Collections.Generic;

namespace OnlineStore
{
    public class Tablet : PortableDevice
    {
        public double ScreenSize { get; set; }
        public bool StylusSupport { get; set; }

        private List<string> actions = new List<string>();

        public Tablet(string brand, string model, double screen, int battery, bool stylus)
            : base(brand, model, battery)
        {
            ScreenSize = screen;
            StylusSupport = stylus;

            actions.Add("TurnOn");
            actions.Add("TurnOff");
            actions.Add("Connect");
            actions.Add("Disconnect");
            actions.Add("Charge");
        }

        public Tablet(string brand, string model)
            : this(brand, model, 10.5, 70, true) { }

        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} планшет включен");
        }

        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} планшет выключен");
        }

        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключен к Wi-Fi");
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

        public static List<string> operator +(Tablet a, Tablet b)
        {
            List<string> combined = new List<string>();
            combined.AddRange(a.Actions);
            combined.AddRange(b.Actions);
            return combined;
        }

        public static bool operator ==(Tablet? a, Tablet? b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Brand == b.Brand && a.Model == b.Model;
        }

        public static bool operator !=(Tablet? a, Tablet? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Tablet other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return (Brand + Model).GetHashCode();
        }
    }
}
