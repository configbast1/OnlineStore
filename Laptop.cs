using System;
using System.Collections.Generic;

namespace OnlineStore
{
    public class Laptop : PortableDevice, ISe llable
    {
        public int Ram { get; set; }
        public int Storage { get; set; }

        private List<string> actions = new List<string>();

        public Laptop(string brand, string model, int ram, int storage, int battery)
            : base(brand, model, battery)
        {
            Ram = ram;
            Storage = storage;

            actions.Add("TurnOn");
            actions.Add("TurnOff");
            actions.Add("Connect");
            actions.Add("Disconnect");
            actions.Add("Charge");
        }

        public Laptop(string brand, string model)
            : this(brand, model, 8, 256, 50) { }

        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} включен");
        }

        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} выключен");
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

        public static List<string> operator +(Laptop a, Laptop b)
        {
            List<string> combined = new List<string>();
            combined.AddRange(a.Actions);
            combined.AddRange(b.Actions);
            return combined;
        }

        public static bool operator ==(Laptop? a, Laptop? b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Brand == b.Brand && a.Model == b.Model;
        }

        public static bool operator !=(Laptop? a, Laptop? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Laptop other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return (Brand + Model).GetHashCode();
        }

        public void Sell(int quantity)
        {
            Console.WriteLine($"Продано {quantity} единиц {Brand} {Model}");
        }
    }
}
