using System.Reflection;

namespace OnlineStore
{
    /// <summary>
    /// Базовий клас портативного пристрою з акумулятором (ноутбук, смартфон, планшет).
    /// </summary>
    public abstract class PortableDevice : Device
    {
        /// <summary>
        /// Рівень заряду акумулятора, %.
        /// </summary>
        public int Battery { get; set; }

        /// <summary>
        /// Створює портативний пристрій.
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        /// <param name="battery">Початковий заряд, %.</param>
        public PortableDevice(string brand, string model, int battery)
            : base(brand, model)
        {
            Battery = battery;
        }

        /// <summary>
        /// Заряджає пристрій і повідомляє про це через подію.
        /// </summary>
        /// <param name="amount">На скільки відсотків збільшити заряд.</param>
        public void Charge(int amount)
        {
            Battery += amount;
            RaiseStatus($"{Brand} {Model} заряжен до {Battery}%");
        }
    }
}
