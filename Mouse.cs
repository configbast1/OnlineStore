using System.Collections.Generic;

namespace OnlineStore
{
    public class Mouse : Device
    {
        public int Dpi { get; set; }
        public int Buttons { get; set; }

        private List<string> actions = new List<string>();

        public Mouse(string brand, string model, int dpi, int buttons)
            : base(brand, model)
        {
            Dpi = dpi;
            Buttons = buttons;

            actions.Add("TurnOn");
            actions.Add("TurnOff");
            actions.Add("Connect");
            actions.Add("Disconnect");
        }

        public Mouse(string brand, string model)
            : this(brand, model, 1600, 3) { }

        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} мышь включена");
        }

        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} мышь выключена");
        }

        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключена к ПК");
        }

        public void Disconnect()
        {
            RaiseStatus($"{Brand} {Model} отключена");
        }

        public string this[int index]
        {
            get { return actions[index]; }
            set { actions[index] = value; }
        }

        public List<string> Actions => actions;

        public static List<string> operator +(Mouse a, Mouse b)
        {
            List<string> combined = new List<string>();
            combined.AddRange(a.Actions);
            combined.AddRange(b.Actions);
            return combined;
        }

        public static bool operator ==(Mouse a, Mouse b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Brand == b.Brand && a.Model == b.Model;
        }

        public static bool operator !=(Mouse a, Mouse b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Mouse other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return (Brand + Model).GetHashCode();
        }
    }
}
