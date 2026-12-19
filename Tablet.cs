using System.Collections.Generic;

namespace OnlineStore
{
    /// <summary>
    /// Планшет: портативний пристрій зі стилусом.
    /// </summary>
    public class Tablet : PortableDevice
    {
        /// <summary>
        /// Діагональ екрана, дюйми.
        /// </summary>
        public double ScreenSize { get; set; }
        /// <summary>
        /// Чи підтримується стилус.
        /// </summary>
        public bool StylusSupport { get; set; }

        private List<string> actions = new List<string>();

        /// <summary>
        /// Створює планшет.
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        /// <param name="screen">Діагональ екрана, дюйми.</param>
        /// <param name="battery">Початковий заряд, %.</param>
        /// <param name="stylus">Чи підтримується стилус.</param>
        public Tablet(string brand, string model, double screen, int battery, bool stylus)
            : base(brand, model, battery)
        {
            ScreenSize = screen;
            StylusSupport = stylus;

            actions.Add("TurnOn");
            actions.Add("TurnOff");
            actions.Add("Connect");
            actions.Add("Disconnect");
            actions.Add("Charge");
        }

        /// <summary>
        /// Створює планшет зі значеннями за замовчуванням (10.5", заряд 70%, зі стилусом).
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        public Tablet(string brand, string model)
            : this(brand, model, 10.5, 70, true) { }

        /// <summary>
        /// Вмикає планшет.
        /// </summary>
        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} планшет включен");
        }

        /// <summary>
        /// Вимикає планшет.
        /// </summary>
        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} планшет выключен");
        }

        /// <summary>
        /// Підключає планшет до Wi-Fi.
        /// </summary>
        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключен к Wi-Fi");
        }

        /// <summary>
        /// Відключає планшет.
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
        public static List<string> operator +(Tablet a, Tablet b)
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
        public static bool operator ==(Tablet? a, Tablet? b)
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
        public static bool operator !=(Tablet? a, Tablet? b)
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
            if (obj is Tablet other)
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
