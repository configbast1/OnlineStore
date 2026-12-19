using System;
using System.Text;
using System.Collections.Generic;

namespace OnlineStore
{
    /// <summary>
    /// Головний клас консольного додатка «Інтернет-магазин пристроїв».
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Точка входу: показує список пристроїв і дає обрати пристрій для керування.
        /// </summary>
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Laptop laptop = new Laptop("Dell", "XPS");
            Smartphone phone = new Smartphone("Samsung", "S22");
            Tablet tablet = new Tablet("Apple", "iPad");

            // Подписка на события
            laptop.StatusChanged += msg => Console.WriteLine("EVENT: " + msg);
            phone.StatusChanged += msg => Console.WriteLine("EVENT: " + msg);
            tablet.StatusChanged += msg => Console.WriteLine("EVENT: " + msg);

            List<PortableDevice> devices = new List<PortableDevice> { laptop, phone, tablet };

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Online Store Devices ===");
                for (int i = 0; i < devices.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {devices[i].Brand} {devices[i].Model}");
                }
                Console.WriteLine("0. Выход");

                Console.Write("Выберите устройство: ");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > devices.Count)
                {
                    Console.WriteLine("Некорректный ввод!");
                    continue;
                }

                if (choice == 0)
                {
                    exit = true;
                    continue;
                }

                PortableDevice device = devices[choice - 1];
                ShowDeviceMenu(device);
            }

            Console.WriteLine("Программа завершена.");
        }

        /// <summary>
        /// Показує меню дій для вибраного пристрою (увімкнути, вимкнути, підключити, зарядити).
        /// </summary>
        /// <param name="device">Пристрій, яким керує користувач.</param>
        static void ShowDeviceMenu(PortableDevice device)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine($"\n--- {device.Brand} {device.Model} ---");
                Console.WriteLine("1. Включить");
                Console.WriteLine("2. Выключить");

                if (device is Laptop || device is Tablet)
                {
                    Console.WriteLine("3. Подключить");
                    Console.WriteLine("4. Отключить");
                    Console.WriteLine("5. Зарядить");
                }

                if (device is Smartphone)
                {
                    Console.WriteLine("3. Подключить к 5G");
                    Console.WriteLine("4. Отключить");
                }

                Console.WriteLine("0. Назад");
                Console.Write("Выберите действие: ");

                if (!int.TryParse(Console.ReadLine(), out int action))
                {
                    Console.WriteLine("Некорректный ввод!");
                    continue;
                }

                switch (action)
                {
                    case 0: back = true; break;
                    case 1: device.TurnOn(); break;
                    case 2: device.TurnOff(); break;
                    case 3:
                        if (device is Laptop l) l.Connect();
                        else if (device is Tablet t) t.Connect();
                        else if (device is Smartphone s) s.Connect();
                        break;
                    case 4:
                        if (device is Laptop l2) l2.Disconnect();
                        else if (device is Tablet t2) t2.Disconnect();
                        else if (device is Smartphone s2) s2.Disconnect();
                        break;
                    case 5:
                        if (device is Laptop l3)
                        {
                            Console.Write("Сколько зарядить? ");
                            if (int.TryParse(Console.ReadLine(), out int amount)) l3.Charge(amount);
                        }
                        else if (device is Tablet t3)
                        {
                            Console.Write("Сколько зарядить? ");
                            if (int.TryParse(Console.ReadLine(), out int amount)) t3.Charge(amount);
                        }
                        else
                        {
                            Console.WriteLine("Недоступно для этого устройства.");
                        }
                        break;
                    default: Console.WriteLine("Некорректный выбор!"); break;
                }
            }
        }
    }
}


