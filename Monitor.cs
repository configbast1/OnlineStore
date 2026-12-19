using System.Collections.Generic;

namespace OnlineStore
{
    /// <summary>
    /// Монітор.
    /// </summary>
    public class Monitor : Device
    {
        /// <summary>
        /// Діагональ екрана, дюйми.
        /// </summary>
        public int Size { get; set; }
        /// <summary>
        /// Частота оновлення, Гц.
        /// </summary>
        public int RefreshRate { get; set; }

        private List<string> actions = new List<string>();

        /// <summary>
        /// Створює монітор.
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        /// <param name="size">Діагональ, дюйми.</param>
        /// <param name="hz">Частота оновлення, Гц.</param>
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

        /// <summary>
        /// Вмикає монітор.
        /// </summary>
        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} монитор включен");
        }

        /// <summary>
        /// Вимикає монітор.
        /// </summary>
        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} монитор выключен");
        }

        /// <summary>
        /// Підключає монітор через HDMI.
        /// </summary>
        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключен к HDMI");
        }

        /// <summary>
        /// Відключає монітор.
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
        public static List<string> operator +(Monitor a, Monitor b)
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
        public static bool operator ==(Monitor a, Monitor b)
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
        public static bool operator !=(Monitor a, Monitor b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Перевіряє рівність з іншим об'єктом.
        /// </summary>
        /// <param name="obj">Об'єкт для порівняння.</param>
        /// <returns>true, якщо це такий самий пристрій.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Monitor other)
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
    }
}
