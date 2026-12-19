namespace OnlineStore
{
    /// <summary>
    /// Базовий абстрактний клас будь-якого пристрою магазину.
    /// </summary>
    public abstract class Device
    {
        /// <summary>
        /// Виробник пристрою.
        /// </summary>
        public string Brand { get; set; }
        /// <summary>
        /// Назва моделі.
        /// </summary>
        public string Model { get; set; }

        /// <summary>
        /// Подія зміни стану пристрою (увімкнення, вимкнення, підключення тощо).
        /// </summary>
        public event StatusChangedHandler? StatusChanged;

        /// <summary>
        /// Викликає подію <see cref="StatusChanged"/>.
        /// </summary>
        /// <param name="msg">Текст повідомлення про зміну стану.</param>
        protected void RaiseStatus(string msg)
        {
            StatusChanged?.Invoke(msg);
        }

        /// <summary>
        /// Створює пристрій.
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        public Device(string brand, string model)
        {
            Brand = brand;
            Model = model;
        }

        /// <summary>
        /// Вмикає пристрій.
        /// </summary>
        public abstract void TurnOn();
        /// <summary>
        /// Вимикає пристрій.
        /// </summary>
        public abstract void TurnOff();
    }
}
