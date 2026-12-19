namespace OnlineStore
{
    /// <summary>
    /// Делегат обробника зміни стану пристрою.
    /// </summary>
    /// <param name="message">Текст повідомлення про подію.</param>
    public delegate void StatusChangedHandler(string message);

    /// <summary>
    /// Простий відправник сповіщень: передає повідомлення підписникам події <see cref="StatusChanged"/>.
    /// </summary>
    public class Notifier
    {
        /// <summary>
        /// Подія, що виникає при виклику <see cref="Notify"/>.
        /// </summary>
        public event StatusChangedHandler StatusChanged;

        /// <summary>
        /// Сповіщає всіх підписників.
        /// </summary>
        /// <param name="message">Текст повідомлення.</param>
        public void Notify(string message)
        {
            StatusChanged?.Invoke(message);
        }
    }
}
