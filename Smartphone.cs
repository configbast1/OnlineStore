using System.Collections.Generic;

namespace OnlineStore
{
    /// <summary>
    /// Смартфон: портативний пристрій із камерою.
    /// </summary>
    public class Smartphone : PortableDevice
    {
        /// <summary>
        /// Діагональ екрана, дюйми.
        /// </summary>
        public double ScreenSize { get; set; }
        /// <summary>
        /// Основна камера смартфона.
        /// </summary>
        public Camera Camera { get; set; }

        private List<string> actions = new List<string>();

        /// <summary>
        /// Створює смартфон.
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        /// <param name="screen">Діагональ екрана, дюйми.</param>
        /// <param name="battery">Початковий заряд, %.</param>
        /// <param name="cameraMp">Мегапікселі камери.</param>
        public Smartphone(string brand, string model, double screen, int battery, int cameraMp)
            : base(brand, model, battery)
        {
            ScreenSize = screen;
            Camera = new Camera(cameraMp);

            actions.Add("TurnOn");
            actions.Add("TurnOff");
            actions.Add("Connect");
            actions.Add("Disconnect");
            actions.Add("Charge");
        }

        /// <summary>
        /// Створює смартфон зі значеннями за замовчуванням (6.1", заряд 60%, 12 МП).
        /// </summary>
        /// <param name="brand">Виробник.</param>
        /// <param name="model">Модель.</param>
        public Smartphone(string brand, string model)
            : this(brand, model, 6.1, 60, 12) { }

        /// <summary>
        /// Вмикає смартфон.
        /// </summary>
        public override void TurnOn()
        {
            RaiseStatus($"{Brand} {Model} смартфон включен");
        }

        /// <summary>
        /// Вимикає смартфон.
        /// </summary>
        public override void TurnOff()
        {
            RaiseStatus($"{Brand} {Model} смартфон выключен");
        }

        /// <summary>
        /// Підключає смартфон до мережі 5G.
        /// </summary>
        public void Connect()
        {
            RaiseStatus($"{Brand} {Model} подключен к 5G");
        }

        /// <summary>
        /// Відключає смартфон.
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
        public static List<string> operator +(Smartphone a, Smartphone b)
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
        public static bool operator ==(Smartphone? a, Smartphone? b)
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
        public static bool operator !=(Smartphone? a, Smartphone? b)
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
            if (obj is Smartphone other)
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
