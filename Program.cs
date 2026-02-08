using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;

public enum SmartphoneBrand
{
    Apple = 1,
    Samsung,
    Xiaomi,
    Google,
    OnePlus
}

public class Smartphone
{
    private string _modelName = string.Empty;
    private SmartphoneBrand _brand;
    private double _cpuFrequency;
    private int _ram;
    private int _storage;
    private DateTime _releaseDate;
    private int _batteryCapacity;

    public Smartphone()
    {
        ModelName = "Default Phone";
        Brand = SmartphoneBrand.Apple;
        CpuFrequency = 2.0;
        RAM = 4;
        Storage = 64;
        BatteryCapacity = 3000;
        ReleaseDate = new DateTime(2020, 1, 1);
        SetLaunchPrice(500); 
    }

    public Smartphone(string model, SmartphoneBrand brand) : this()
    {
        ModelName = model;
        Brand = brand;
    }

    public Smartphone(string model, SmartphoneBrand brand, double cpu, int ram,
        int storage, int battery, DateTime releaseDate, decimal price)
    {
        ModelName = model;
        Brand = brand;
        CpuFrequency = cpu;
        RAM = ram;
        Storage = storage;
        BatteryCapacity = battery;
        ReleaseDate = releaseDate;
        SetLaunchPrice(price);
    }

    public string ModelName
    {
        get => _modelName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назва не може бути порожньою.");
            if (value.Length < 2 || value.Length > 40) 
                throw new ArgumentException("Назва має містити 2–40 символів.");
            if (!Regex.IsMatch(value, @"^[a-zA-Z0-9\s\-\+]+$")) 
                throw new ArgumentException("Лише латинські літери, цифри, пробіли, '-' та '+'.");
            _modelName = value;
        }
    }

    public SmartphoneBrand Brand
    {
        get => _brand;
        set
        {
            if (!Enum.IsDefined(typeof(SmartphoneBrand), value))
                throw new ArgumentException("Некоректний бренд.");
            _brand = value;
        }
    }

    public double CpuFrequency
    {
        get => _cpuFrequency;
        set
        {
            if (value < 1.0 || value > 4.0)
                throw new ArgumentException("CPU має бути 1.0–4.0 ГГц.");
            _cpuFrequency = value;
        }
    }

    public int RAM
    {
        get => _ram;
        set
        {
            if (value < 2 || value > 24)
                throw new ArgumentException("RAM 2–24 ГБ.");
            _ram = value;
        }
    }

    public int Storage
    {
        get => _storage;
        set
        {
            if (value < 32 || value > 1024) 
                throw new ArgumentException("Памʼять 32–1024 ГБ.");
            _storage = value;
        }
    }

    public DateTime ReleaseDate
    {
        get => _releaseDate;
        set
        {
            if (value > DateTime.Now)
                throw new ArgumentException("Дата релізу не може бути у майбутньому.");
            _releaseDate = value;
        }
    }

    public int BatteryCapacity
    {
        get => _batteryCapacity;
        set
        {
            if (value < 2000 || value > 8000)
                throw new ArgumentException("Акумулятор 2000–8000 мА·год.");
            _batteryCapacity = value;
        }
    }

    public decimal LaunchPrice { get; private set; }
    public bool InBasket { get; private set; } = false;
    public int Age => DateTime.Now.Year - ReleaseDate.Year;

    public void SetLaunchPrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentException("Ціна має бути більше 0.");
        LaunchPrice = price;
    }

    public void AddToBasket(string comment)
    {
        InBasket = true;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n[INFO] {ModelName} додано до кошика. Коментар: {comment}");
        Console.ResetColor();
    }

    public void RemoveFromBasket()
    {
        if (!InBasket)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"[INFO] {ModelName} і так відсутній у кошику.");
            Console.ResetColor();
            return;
        }

        InBasket = false;
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[INFO] {ModelName} видалено з кошика.");
        Console.ResetColor();
    }

    public void YearsSinceRelease()
    {
        Console.WriteLine($"{ModelName}: років з релізу — {Age}");
    }

    public void PrintInfo(int index)
    {
        string status = InBasket ? "[У кошику]" : "";
        string shortDate = ReleaseDate.ToString("yyyy-MM");

        Console.WriteLine($"{index,-3} | {ModelName,-20} | {Brand,-10} | {RAM,2}GB | {Storage,4}GB | {LaunchPrice,7:C} | {shortDate} | {status}");
    }
}

class Program
{
    static List<Smartphone> phones = new List<Smartphone>();

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1 - Додати смартфон");
            Console.WriteLine("2 - Переглянути список");
            Console.WriteLine("3 - Знайти за брендом");
            Console.WriteLine("4 - Продемонструвати поведінку");
            Console.WriteLine("5 - Видалити смартфон");
            Console.WriteLine("0 - Вийти");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": AddPhone(); break;
                case "2": ShowAll(); break;
                case "3": FindPhoneByBrand(); break; 
                case "4": DemonstrateBehavior(); break;
                case "5": DeletePhone(); break;
                case "0": return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірний пункт меню. Спробуйте ще раз.");
                    Console.ResetColor();
                    break;
            }
        }
    }


    static void AddPhone()
    {
        Console.WriteLine("Виберіть спосіб додавання:");
        Console.WriteLine("1 - Автоматично (Random)");
        Console.WriteLine("2 - Вручну");
        Console.Write("Ваш вибір: ");

        string choice = Console.ReadLine();

        if (choice == "1") AddPhoneRandom();
        else if (choice == "2") AddPhoneManual();
        else Console.WriteLine("Невірний вибір, повернення в меню.");
    }

    static void AddPhoneRandom()
    {
        Random rnd = new Random();
        SmartphoneBrand[] brands = (SmartphoneBrand[])Enum.GetValues(typeof(SmartphoneBrand));
        SmartphoneBrand brand = brands[rnd.Next(brands.Length)];

        string model;
        double cpu;
        int ram;
        int storage;
        int battery;
        decimal price;
        DateTime releaseDate;

        switch (brand)
        {
            case SmartphoneBrand.Apple:
                model = "iPhone 1" + rnd.Next(1, 6); cpu = 3.2; ram = 6; storage = 128; battery = 3200; price = 999; releaseDate = new DateTime(2022, 9, 1); break;
            case SmartphoneBrand.Samsung:
                model = "Galaxy S" + rnd.Next(20, 25); cpu = 2.9; ram = 8; storage = 256; battery = 4500; price = 800; releaseDate = new DateTime(2023, 2, 1); break;
            case SmartphoneBrand.Xiaomi:
                model = "Redmi Note " + rnd.Next(10, 14); cpu = 2.4; ram = 4; storage = 64; battery = 5000; price = 300; releaseDate = new DateTime(2022, 5, 1); break;
            case SmartphoneBrand.Google:
                model = "Pixel " + rnd.Next(6, 9); cpu = 2.8; ram = 8; storage = 128; battery = 4300; price = 700; releaseDate = new DateTime(2022, 10, 1); break;
            case SmartphoneBrand.OnePlus:
                model = "OnePlus " + rnd.Next(9, 12); cpu = 3.0; ram = 12; storage = 256; battery = 4800; price = 650; releaseDate = new DateTime(2023, 1, 1); break;
            default: return;
        }

        try
        {
            Smartphone p = new Smartphone(model, brand, cpu, ram, storage, battery, releaseDate, price);
            phones.Add(p);
            Console.WriteLine($"[AUTO] Додано: {model} ({brand})");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка генерації: {ex.Message}");
        }
    }

   static void AddPhoneManual()
{
    try
    {
        Console.WriteLine("--- Введення даних ---");
        string model = InputHelper.GetValidModelName(); 
        Console.WriteLine("Доступні бренди:");
        foreach (var b in Enum.GetValues(typeof(SmartphoneBrand)))
            Console.WriteLine($"  {(int)b} - {b}");
        
        int brandId = InputHelper.GetValidInt("Введіть ID бренду: ", 1, 5);
        SmartphoneBrand brand = (SmartphoneBrand)brandId;

        double cpu = InputHelper.GetValidDouble("CPU (ГГц, 1.0-4.0): ", 1.0, 4.0);
        int ram = InputHelper.GetValidInt("RAM (ГБ, 2-24): ", 2, 24);
        int storage = InputHelper.GetValidInt("Пам'ять (ГБ, 32-2048): ", 32, 2048);
        int battery = InputHelper.GetValidInt("Акумулятор (мА·год, 2000-8000): ", 2000, 8000);
        
        Console.Write("Рік випуску (напр. 2023): ");
        int year = InputHelper.GetValidInt("", 2000, DateTime.Now.Year);
        DateTime releaseDate = new DateTime(year, 1, 1);

        decimal price = InputHelper.GetValidDecimal("Ціна ($): ", 1, 10000);

        Smartphone p = new Smartphone(model, brand, cpu, ram, storage, battery, releaseDate, price);
        phones.Add(p);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Смартфон успішно додано!");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[КРИТИЧНА ПОМИЛКА]: {ex.Message}");
    }
}

    static void ShowAll()
    {
        if (phones.Count == 0)
        {
            Console.WriteLine("Список порожній.");
            return;
        }

        Console.WriteLine($"{"№",-3} | {"Модель",-20} | {"Бренд",-10} | {"RAM",-4} | {"SSD",-6} | {"Ціна",-7} | {"Дата",-7} | {"Статус"}");
        Console.WriteLine(new string('-', 90));

        for (int i = 0; i < phones.Count; i++)
        {
            phones[i].PrintInfo(i + 1);
        }
    }

    static void FindPhoneByBrand()
    {
        if (phones.Count == 0) { Console.WriteLine("Список порожній."); return; }

        Console.WriteLine("Доступні бренди для пошуку:");
        foreach (var b in Enum.GetValues(typeof(SmartphoneBrand)))
            Console.Write($"{b} ");
        Console.WriteLine();

        Console.Write("Введіть назву бренду (можна частину): ");
        string input = Console.ReadLine();

        bool found = false;
        Console.WriteLine("\nРезультати пошуку:");

        for (int i = 0; i < phones.Count; i++)
        {
            if (phones[i].Brand.ToString().Contains(input, StringComparison.OrdinalIgnoreCase))
            {
                phones[i].PrintInfo(i + 1);
                found = true;
            }
        }

        if (!found) Console.WriteLine("Нічого не знайдено.");
    }

    static void DemonstrateBehavior()
    {
        if (phones.Count == 0)
        {
            Console.WriteLine("Спочатку додайте смартфони.");
            return;
        }

        ShowAll();

        int index = InputHelper.GetValidInt("\nВведіть номер телефону для взаємодії: ", 1, phones.Count);
        Smartphone p = phones[index - 1];

        Console.WriteLine($"\n--- Дії з {p.ModelName} ---");
        Console.WriteLine("1 - Додати до кошика");
        Console.WriteLine("2 - Видалити з кошика");
        Console.WriteLine("3 - Перевірити вік моделі");
        Console.WriteLine("0 - Скасувати");

        int action = InputHelper.GetValidInt("Ваш вибір: ", 0, 3);

        switch (action)
        {
            case 1:
                if (p.InBasket)
                {
                    Console.WriteLine("Цей телефон вже у кошику!");
                }
                else
                {
                    Console.Write("Введіть коментар до замовлення: ");
                    string comment = Console.ReadLine();
                    p.AddToBasket(comment);
                }
                break;

            case 2:
                p.RemoveFromBasket();
                break;

            case 3:
                p.YearsSinceRelease();
                break;

            case 0:
                Console.WriteLine("Дію скасовано.");
                break;
        }
    }

    static void DeletePhone()
    {
        if (phones.Count == 0) { Console.WriteLine("Список порожній."); return; }

        ShowAll();
        int index = InputHelper.GetValidInt("Введіть номер для видалення: ", 1, phones.Count);

        string deletedName = phones[index - 1].ModelName;
        phones.RemoveAt(index - 1);

        Console.WriteLine($"Обʼєкт '{deletedName}' видалено.");
    }
}

public static class InputHelper
{
    public static string GetValidModelName()
    {
        while (true)
        {
            Console.Write("Введіть модель: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка! Назва не може бути порожньою.");
                Console.ResetColor();
                continue;
            }

            if (input.Length < 2 || input.Length > 40)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка! Назва має містити 2–40 символів.");
                Console.ResetColor();
                continue;
            }

            if (!Regex.IsMatch(input, @"^[a-zA-Z0-9\s\-\+]+$"))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Помилка! Лише латинські літери, цифри, пробіли, '-' та '+'.");
                Console.ResetColor();
                continue;
            }
            return input;
        }
    }

    public static int GetValidInt(string prompt, int min, int max)
    {
        int value;
        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Помилка! Введіть ціле число від {min} до {max}.");
        } while (true);
    }

    public static double GetValidDouble(string prompt, double min, double max)
    {
        double value;
        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine().Replace('.', ',');
            if (double.TryParse(input, out value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Помилка! Введіть число від {min} до {max}.");
        } while (true);
    }

    public static decimal GetValidDecimal(string prompt, decimal min, decimal max)
    {
        decimal value;
        do
        {
            Console.Write(prompt);
            string input = Console.ReadLine().Replace('.', ',');
            if (decimal.TryParse(input, out value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Помилка! Введіть ціну від {min} до {max}.");
        } while (true);
    }
}