namespace OnlineStore
{
    public abstract class Device
    {
        public string Brand { get; set; }
        public string Model { get; set; }

        public event StatusChangedHandler? StatusChanged;

        protected void RaiseStatus(string msg)
        {
            StatusChanged?.Invoke(msg);
        }

        public Device(string brand, string model)
        {
            Brand = brand;
            Model = model;
        }

        public abstract void TurnOn();
        public abstract void TurnOff();
    }
}
