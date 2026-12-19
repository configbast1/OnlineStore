using System;
using System.Collections.Generic;

namespace OnlineStore
{
    /// <summary>
    /// Ноутбук: портативний пристрій, який можна продати.
    /// </summary>
    public class Laptop : PortableDevice, ISellable
    {
        /// <summary>
        /// Обсяг оперативної пам'яті, ГБ.
        /// </summary>
        public int Ram { get; set; }
        /// <summary>
        /// Обсяг накопичувача, ГБ.
        /// </summary>
        public int Storage { get; set; }

        private List<string> actions = new List<string>();

        /// <summary>
        /// Створює ноутбук із заданими характеристиками.
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        /// <param name="ram">Оперативна пам'ять, ГБ.</param>
        /// <param name="storage">Накопичувач, ГБ.</param>
        /// <param name="battery">Початковий заряд, %.</param>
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

        /// <summary>
        /// Створює ноутбук зі значеннями за замовчуванням (8 ГБ, 256 ГБ, заряд 50%).
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        public Laptop(string brand, string model)
            : this(brand, model, 8, 256, 50) { }

        /// <summary>
        /// Вмикає ноутбук.
        /// </summary>
        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} включен");
        }

        /// <summary>
        /// Вимикає ноутбук.
        /// </summary>
        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} выключен");
        }

        /// <summary>
        /// Підключає ноутбук до Wi-Fi.
        /// </summary>
        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключен к Wi-Fi");
        }

        /// <summary>
        /// Відключає ноутбук.
        /// </summary>
        public void Disconnect()
        {
            RaiseStatus($"{Brand} {Model} отключен");
        }

        /// <summary>
        /// Індексатор списку доступних дій.
        /// </summary>
        /// <param name="index">Номер дії у списку.</param>
        /// <returns>Назва дії.</returns>
        public string this[int index]
        {
            get { return actions[index]; }
            set { actions[index] = value; }
        }

        /// <summary>
        /// Список доступних дій пристрою.
        /// </summary>
        public List<string> Actions => actions;

        /// <summary>
        /// Об'єднує списки дій двох пристроїв.
        /// </summary>
        /// <param name="a">Перший пристрій.</param>
        /// <param name="b">Другий пристрій.</param>
        /// <returns>Об'єднаний список дій.</returns>
        public static List<string> operator +(Laptop a, Laptop b)
        {
            List<string> combined = new List<string>();
            combined.AddRange(a.Actions);
            combined.AddRange(b.Actions);
            return combined;
        }

        /// <summary>
        /// Порівнює два пристрої за виробником і моделлю.
        /// </summary>
        /// <param name="a">Перший пристрій.</param>
        /// <param name="b">Другий пристрій.</param>
        /// <returns>true, якщо виробник і модель збігаються.</returns>
        public static bool operator ==(Laptop? a, Laptop? b)
        {
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.Brand == b.Brand && a.Model == b.Model;
        }

        /// <summary>
        /// Перевіряє, що пристрої різні.
        /// </summary>
        /// <param name="a">Перший пристрій.</param>
        /// <param name="b">Другий пристрій.</param>
        /// <returns>true, якщо пристрої не однакові.</returns>
        public static bool operator !=(Laptop? a, Laptop? b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Перевіряє рівність з іншим об'єктом.
        /// </summary>
        /// <param name="obj">Об'єкт для порівняння.</param>
        /// <returns>true, якщо це такий самий пристрій.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is Laptop other)
                return this == other;
            return false;
        }

        /// <summary>
        /// Обчислює хеш-код за виробником і моделлю.
        /// </summary>
        /// <returns>Хеш-код.</returns>
        public override int GetHashCode()
        {
            return (Brand + Model).GetHashCode();
        }

        /// <summary>
        /// Продає ноутбуки та виводить повідомлення в консоль.
        /// </summary>
        /// <param name="quantity">Кількість проданих одиниць.</param>
        public void Sell(int quantity)
        {
            Console.WriteLine($"Продано {quantity} единиц {Brand} {Model}");
        }
    }
}
