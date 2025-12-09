namespace OnlineStore
{
    public delegate void StatusChangedHandler(string message);

    public class Notifier
    {
        public event StatusChangedHandler StatusChanged;

        public void Notify(string message)
        {
            StatusChanged?.Invoke(message);
        }
    }
}
