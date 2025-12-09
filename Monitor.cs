using System.Collections.Generic;

namespace OnlineStore
{
    public class Monitor : Device
    {
        public int Size { get; set; }
        public int RefreshRate { get; set; }

        private List<string> actions = new List<string>();

        public Monitor(string brand, string model, int size, int hz)
            : base(brand, model)
        {
            Size = size;
            RefreshRate = hz;

            actions.Add("TurnOn");
            actions.Add("TurnOff");
            actions.Add("Connect");
            actions.Add("Disconnect");
        }

        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} монитор включен");
        }

        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} монитор выключен");
        }

        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключен к HDMI");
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

        public static List<string> operator +(Monitor a, Monitor b)
        {
            List<string> combined = new List<string>();
            combined.AddRange(a.Actions);
            combined.AddRange(b.Actions);
            return combined;
        }

        public static bool operator ==(Monitor a, Monitor b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Brand == b.Brand && a.Model == b.Model;
        }

        public static bool operator !=(Monitor a, Monitor b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Monitor other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return (Brand + Model).GetHashCode();
        }
    }
}
