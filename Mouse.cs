using System.Collections.Generic;

namespace OnlineStore
{
    /// <summary>
    /// Комп'ютерна миша.
    /// </summary>
    public class Mouse : Device
    {
        /// <summary>
        /// Чутливість миші, DPI.
        /// </summary>
        public int Dpi { get; set; }
        /// <summary>
        /// Кількість кнопок.
        /// </summary>
        public int Buttons { get; set; }

        private List<string> actions = new List<string>();

        /// <summary>
        /// Створює мишу.
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        /// <param name="dpi">Чутливість, DPI.</param>
        /// <param name="buttons">Кількість кнопок.</param>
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

        /// <summary>
        /// Створює мишу зі значеннями за замовчуванням (1600 DPI, 3 кнопки).
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        public Mouse(string brand, string model)
            : this(brand, model, 1600, 3) { }

        /// <summary>
        /// Вмикає мишу.
        /// </summary>
        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} мышь включена");
        }

        /// <summary>
        /// Вимикає мишу.
        /// </summary>
        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} мышь выключена");
        }

        /// <summary>
        /// Підключає мишу до ПК.
        /// </summary>
        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключена к ПК");
        }

        /// <summary>
        /// Відключає мишу.
        /// </summary>
        public void Disconnect()
        {
            RaiseStatus($"{Brand} {Model} отключена");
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
        public static List<string> operator +(Mouse a, Mouse b)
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
        public static bool operator ==(Mouse a, Mouse b)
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
        public static bool operator !=(Mouse a, Mouse b)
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
            if (obj is Mouse other)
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
