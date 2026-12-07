using System;
using System.Collections.Generic;
using System.IO;

namespace OOP_Lab6
{
    internal class Program
    {
        private static SmartHouseManager _manager = new SmartHouseManager();
        private static int maxCapacity = 0;

        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.Unicode;
            Console.OutputEncoding = System.Text.Encoding.Unicode;

            Console.Clear();
            Console.WriteLine("=== ІНІЦІАЛІЗАЦІЯ СИСТЕМИ ===");

            while (true)
            {
                Console.Write("Введіть максимальну кількість об'єктів N (N > 0): ");
                if (int.TryParse(Console.ReadLine(), out maxCapacity) && maxCapacity > 0)
                {
                    break;
                }

                Console.WriteLine("ПОМИЛКА! Значення N має бути цілим додатним числом!");
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("============================================");
                Console.WriteLine("        СИСТЕМА УПРАВЛІННЯ «SMART HOUSE»      ");
                Console.WriteLine($"        (Заповнено: {_manager.Count}/{maxCapacity})");
                Console.WriteLine("============================================");
                Console.WriteLine("1 – Додати об'єкт");
                Console.WriteLine("2 – Переглянути всі об'єкти");
                Console.WriteLine("3 – Знайти об'єкт");
                Console.WriteLine("4 – Продемонструвати поведінку");
                Console.WriteLine("5 – Видалити об'єкт");
                Console.WriteLine("6 – Продемонструвати static-методи");
                Console.WriteLine("7 – Зберегти колекцію об'єктів у файлі");
                Console.WriteLine("8 – Зчитати колекцію об'єктів з файлу");
                Console.WriteLine("9 – Очистити колекцію об'єктів");
                Console.WriteLine("0 – Вийти з програми");
                Console.WriteLine("============================================");
                Console.Write("Оберіть пункт меню: ");

                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": ChooseAddMode(); break;
                    case "2": ViewAllHouses(); Pause(); break;
                    case "3": SearchHouse(); Pause(); break;
                    case "4": DemonstrateBehavior(); break;
                    case "5": DeleteHouse(); Pause(); break;
                    case "6": DemonstrateStaticMethods(); Pause(); break;
                    case "7": SaveCollectionMenu(); break;
                    case "8": LoadCollectionMenu(); break;
                    case "9": ClearCollectionMenu(); break;
                    case "0":
                        Console.WriteLine("\nЗавершення роботи програми. До побачення!");
                        return;
                    default:
                        Console.WriteLine("\nПОМИЛКА! Некоректний вибір меню.");
                        Pause();
                        break;
                }
            }
        }

        static void ChooseAddMode()
        {
            Console.Clear();

            if (_manager.Count >= maxCapacity)
            {
                Console.WriteLine($"ПОМИЛКА! Досягнуто ліміту N ({maxCapacity}). Неможливо додати більше об'єктів!");
                Pause();
                return;
            }

            Console.WriteLine("=== РЕЖИМ ДОДАВАННЯ ОБ'ЄКТА ===");
            Console.WriteLine("1 – Ручне введення даних (конструктор за замовчуванням)");
            Console.WriteLine("2 – Автоматичне введення (демонстрація генерації конструкторів)");
            Console.WriteLine("3 – Введення через рядок (демонстрація методу TryParse)");
            Console.Write("Ваш вибір: ");

            string mode = Console.ReadLine()?.Trim();

            if (mode == "1") AddHouseManual();
            else if (mode == "2") AddHouseAuto();
            else if (mode == "3") AddHouseFromString();
            else
            {
                Console.WriteLine("ПОМИЛКА! Некоректний вибір!");
                Pause();
            }
        }

        static void AddHouseFromString()
        {
            Console.Clear();
            Console.WriteLine($"=== ДОДАВАННЯ ЧЕРЕЗ РЯДОК ({_manager.Count + 1}/{maxCapacity}) ===\n");

            Console.WriteLine("Формат введення (розділювач - крапка з комою):");
            Console.WriteLine("Адреса;Кімнати;Власник;Режим(Home/Away/Econom/Night/Vacation);Температура;Напруга;Охорона(True/False);Дата(yyyy-MM-dd)");
            Console.WriteLine("Приклад: вул. Перемоги, 10;3;Іван;Econom;22.5;220;True;2026-10-20\n");

            Console.Write("Введіть рядок даних: ");
            string input = Console.ReadLine();

            if (SmartHouse.TryParse(input, out SmartHouse house))
            {
                _manager.AddHouse(house);
                Console.WriteLine("\nУСПІХ! Об'єкт успішно розпізнано та додано!");
                Console.WriteLine($"Зчитані дані: {house.GetInfo()}");
            }
            else
            {
                Console.WriteLine("\nПОМИЛКА! Не вдалося створити об'єкт з введеного рядка.");
            }
            Pause();
        }

        static void AddHouseManual()
        {
            Console.Clear();
            Console.WriteLine($"=== ДОДАВАННЯ ОБ'ЄКТА (РУЧНЕ) ({_manager.Count + 1}/{maxCapacity}) ===\n");

            SmartHouse house = new SmartHouse();

            while (true)
            {
                Console.Write("Введіть адресу (5-60 символів): ");
                string input = Console.ReadLine()?.Trim() ?? "";
                try { house.Adress = input; break; }
                catch (ArgumentException ex) { Console.WriteLine($"ПОМИЛКА! {ex.Message}"); }
            }

            while (true)
            {
                Console.Write("Введіть кількість кімнат (1-30): ");
                if (int.TryParse(Console.ReadLine(), out int r))
                {
                    try { house.Rooms = r; break; }
                    catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"ПОМИЛКА! {ex.Message}"); }
                }
                else Console.WriteLine("ПОМИЛКА! Введіть ціле число!");
            }

            while (true)
            {
                Console.Write("Введіть ім'я власника (2-20 літер): ");
                string input = Console.ReadLine()?.Trim() ?? "";
                try { house.OwnersName = input; break; }
                catch (ArgumentException ex) { Console.WriteLine($"ПОМИЛКА! {ex.Message}"); }
            }

            while (true)
            {
                Console.WriteLine("Оберіть режим: 0 - Home, 1 - Away, 2 - Econom, 3 - Night, 4 - Vacation");
                Console.Write("Ваш вибір: ");
                if (int.TryParse(Console.ReadLine(), out int modeVal) && modeVal >= 0 && modeVal <= 4)
                {
                    house.SwitchMode((HouseMode)modeVal);
                    break;
                }
                Console.WriteLine("ПОМИЛКА! Некоректний номер режиму!");
            }

            while (true)
            {
                Console.Write($"Введіть бажану середню температуру (15.0 - {SmartHouse.MaxAllowedTemperature} °C): ");
                if (double.TryParse(Console.ReadLine(), out double temp))
                {
                    try { house.AverageTemperature = temp; break; }
                    catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"ПОМИЛКА! {ex.Message}"); }
                }
                else Console.WriteLine("ПОМИЛКА! Введіть числове значення!");
            }

            while (true)
            {
                Console.Write($"Введіть середню напругу (198.0 - {SmartHouse.MaxAllowedVoltage} В): ");
                if (double.TryParse(Console.ReadLine(), out double volt))
                {
                    try { house.AverageVoltage = volt; break; }
                    catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"ПОМИЛКА! {ex.Message}"); }
                }
                else Console.WriteLine("ПОМИЛКА! Введіть числове значення!");
            }

            while (true)
            {
                Console.Write("Увімкнути охорону? (1 - Так, 0 - Ні): ");
                string input = Console.ReadLine()?.Trim();
                if (input == "1") { house.ToggleSecurity(true); break; }
                if (input == "0") { house.ToggleSecurity(false); break; }
                Console.WriteLine("ПОМИЛКА! Введіть 1 або 0!");
            }

            while (true)
            {
                Console.Write("Введіть дату останнього ТО (рррр-мм-дд): ");
                if (DateTime.TryParse(Console.ReadLine(), out DateTime dt) &&
                    dt >= new DateTime(2000, 1, 1) && dt <= DateTime.Now)
                {
                    house.DateOfLastServiceCheck = dt;
                    break;
                }
                Console.WriteLine("ПОМИЛКА! Некоректна дата (від 01.01.2000 до сьогодні)!");
            }

            _manager.AddHouse(house);
            Console.WriteLine("\nУСПІХ! Об'єкт успішно додано ручним способом!");
            Pause();
        }

        static void AddHouseAuto()
        {
            Console.Clear();
            Console.WriteLine("=== АВТОМАТИЧНЕ СТВОРЕННЯ (ДЕМОНСТРАЦІЯ КОНСТРУКТОРІВ) ===\n");

            Random rnd = new Random();
            string[] streetNames = { "вул. Соборна, ", "вул. Хрещатик, ", "просп. Перемоги, ", "вул. Шевченка, " };
            string[] ownerNames = { "Олександр", "Марія", "Володимир", "Олена", "Дмитро" };

            string genAdress = streetNames[rnd.Next(streetNames.Length)] + rnd.Next(1, 100);
            string genOwner = ownerNames[rnd.Next(ownerNames.Length)];
            int genRooms = rnd.Next(1, 6);
            HouseMode genMode = (HouseMode)rnd.Next(0, 5);
            double genTemp = Math.Round(18.0 + rnd.NextDouble() * 8.0, 1);
            double genVolt = Math.Round(200.0 + rnd.NextDouble() * 40.0, 1);
            bool genSecured = rnd.Next(0, 2) == 1;
            DateTime genDate = DateTime.Now.AddDays(-rnd.Next(10, 500));

            int constructorType = rnd.Next(1, 4);
            SmartHouse house;

            switch (constructorType)
            {
                case 1:
                    Console.WriteLine("[АВТО-ГЕНЕРАЦІЯ]: Викликано конструктор ЗА ЗАМОВЧУВАННЯМ");
                    house = new SmartHouse();
                    break;
                case 2:
                    Console.WriteLine("[АВТО-ГЕНЕРАЦІЯ]: Викликано ЧАСТКОВИЙ конструктор");
                    house = new SmartHouse(genAdress, genOwner);
                    break;
                default:
                    Console.WriteLine("[АВТО-ГЕНЕРАЦІЯ]: Викликано ПОВНИЙ конструктор");
                    house = new SmartHouse(genAdress, genRooms, genOwner, genMode, genTemp, genVolt, genSecured, genDate);
                    break;
            }

            _manager.AddHouse(house);
            Console.WriteLine("\nУСПІХ! Об'єкт згенеровано та додано!");
            Console.WriteLine($"Інформація: {house.GetInfo()}");
            Pause();
        }

        static void ViewAllHouses()
        {
            Console.Clear();
            Console.WriteLine("=== СПИСОК ВСІХ ОБ'ЄКТІВ ===\n");
            Console.WriteLine($"[СТАТИКА] Значення лічильника коректно створених об'єктів: {SmartHouse.ObjectCounter}\n");

            var houses = _manager.GetAllHouses();
            if (houses.Count == 0)
            {
                Console.WriteLine("ІНФО! Жодного об'єкта ще не додано.");
                return;
            }

            PrintTableHeaders();
            for (int i = 0; i < houses.Count; i++)
            {
                PrintTableRow(i + 1, houses[i]);
            }
        }

        static void SearchHouse()
        {
            Console.Clear();
            Console.WriteLine("=== ПОШУК ОБ'ЄКТІВ ===\n");

            if (_manager.Count == 0)
            {
                Console.WriteLine("ІНФО! Список об'єктів порожній.");
                return;
            }

            Console.WriteLine("Оберіть ПЕРШУ характеристику для пошуку (1-Власник, 2-Адреса, 3-Кімнати, 4-Режим, 5-Темп, 6-Напруга, 7-Охорона):");
            if (!int.TryParse(Console.ReadLine(), out int criteria1) || criteria1 < 1 || criteria1 > 7) return;

            Console.WriteLine("\nОберіть ДРУГУ характеристику для пошуку (1-7):");
            if (!int.TryParse(Console.ReadLine(), out int criteria2) || criteria2 < 1 || criteria2 > 7 || criteria1 == criteria2)
            {
                Console.WriteLine("\nПОМИЛКА! Некоректний вибір або критерії однакові!");
                return;
            }

            Console.WriteLine("\n=== ВВЕДЕННЯ ЗНАЧЕНЬ ДЛЯ ПОШУКУ ===\n");
            string value1 = ReadSearchValue(criteria1);
            string value2 = ReadSearchValue(criteria2);

            var allHouses = _manager.GetAllHouses();
            var results = new List<SmartHouse>();

            foreach (var house in allHouses)
            {
                bool matchesFirst = CheckHouseCriterion(house, criteria1, value1);
                bool matchesSecond = CheckHouseCriterion(house, criteria2, value2);

                if (matchesFirst && matchesSecond)
                {
                    results.Add(house);
                }
            }

            Console.WriteLine("\n=== РЕЗУЛЬТАТИ ПОШУКУ ===\n");
            if (results.Count > 0)
            {
                PrintTableHeaders();
                for (int i = 0; i < results.Count; i++)
                {
                    PrintTableRow(i + 1, results[i]);
                }
            }
            else
            {
                Console.WriteLine("[ІНФО] Об'єктів, що відповідають заданим характеристикам, не знайдено.");
            }
        }

        static string ReadSearchValue(int criteria)
        {
            Console.Write($"Введіть значення для критерію {criteria}: ");
            return Console.ReadLine()?.Trim() ?? "";
        }

        static bool CheckHouseCriterion(SmartHouse house, int criteria, string value)
        {
            switch (criteria)
            {
                case 1:
                    return string.Equals(house.OwnersName?.Trim(), value, StringComparison.OrdinalIgnoreCase);
                case 2:
                    return string.Equals(house.Adress?.Trim(), value, StringComparison.OrdinalIgnoreCase);
                case 3:
                    return int.TryParse(value, out int rooms) && house.Rooms == rooms;
                case 4:
                    return int.TryParse(value, out int modeVal) && (int)house.CurrentMode == modeVal;
                case 5:
                    if (double.TryParse(value.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double t))
                        return Math.Abs(house.AverageTemperature - t) < 0.01;
                    return false;
                case 6:
                    if (double.TryParse(value.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double v))
                        return Math.Abs(house.AverageVoltage - v) < 0.01;
                    return false;
                case 7:
                    bool wantSecured = value == "1" || value.Equals("Так", StringComparison.OrdinalIgnoreCase);
                    return house.IsSecured == wantSecured;
                default:
                    return false;
            }
        }

        // --- МЕНЮ ДЛЯ РОБОТИ З ФАЙЛАМИ ТА ОЧИЩЕННЯМ ---

        static void SaveCollectionMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ЗБЕРЕЖЕННЯ КОЛЕКЦІЇ ===");
            Console.WriteLine("1 – Зберегти у файл *.csv");
            Console.WriteLine("2 – Зберегти у файл *.json");
            Console.Write("Ваш вибір: ");
            string subOpt = Console.ReadLine()?.Trim();

            Console.Write("Введіть назву файлу (наприклад, test.csv або test.json): ");
            string path = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(path))
            {
                var allHouses = _manager.GetAllHouses();
                if (subOpt == "1")
                {
                    SmartHouseManager.SaveToFileCSV(allHouses, path);
                }
                else if (subOpt == "2")
                {
                    SmartHouseManager.SaveToFileJson(allHouses, path);
                }
                else
                {
                    Console.WriteLine("Некоректний вибір формату!");
                }
            }
            Pause();
        }

        static void LoadCollectionMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ЗЧИТУВАННЯ КОЛЕКЦІЇ ===");
            Console.WriteLine("1 – Зчитати з файлу *.csv");
            Console.WriteLine("2 – Зчитати з файлу *.json");
            Console.Write("Ваш вибір: ");
            string subOpt = Console.ReadLine()?.Trim();

            Console.Write("Введіть назву файлу: ");
            string path = Console.ReadLine()?.Trim();

            if (!string.IsNullOrEmpty(path) && File.Exists(path))
            {
                int addedCount = 0;
                if (subOpt == "1")
                {
                    List<SmartHouse> loaded = SmartHouseManager.ReadFromFileCSV(path);
                    foreach (var h in loaded)
                    {
                        if (_manager.Count < maxCapacity)
                        {
                            _manager.AddHouse(h);
                            addedCount++;
                        }
                    }
                    Console.WriteLine($"\nУспішно десеріалізовано та додано об'єктів з CSV: {addedCount}");
                }
                else if (subOpt == "2")
                {
                    List<SmartHouse> loaded = SmartHouseManager.ReadFromFileJson(path);
                    foreach (var h in loaded)
                    {
                        if (_manager.Count < maxCapacity)
                        {
                            _manager.AddHouse(h);
                            addedCount++;
                        }
                    }
                    Console.WriteLine($"\nУспішно десеріалізовано та додано об'єктів з JSON: {addedCount}");
                }
                else
                {
                    Console.WriteLine("Некоректний вибір формату!");
                }
            }
            else
            {
                Console.WriteLine("Файл не знайдено або шлях порожній!");
            }
            Pause();
        }

        static void ClearCollectionMenu()
        {
            Console.Clear();
            _manager.Clear();
            Console.WriteLine("Колекцію успішно очищено! Лічильник об'єктів сброшено.");
            Pause();
        }

        static void DemonstrateBehavior()
        {
            Console.Clear();
            if (_manager.Count == 0)
            {
                Console.WriteLine("ПОМИЛКА! Спочатку додайте хоча б один об'єкт!");
                Pause();
                return;
            }

            ViewAllHouses();
            Console.Write("\nВведіть номер об'єкта для демонстрації поведінки: ");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > _manager.Count)
            {
                Console.WriteLine("ПОМИЛКА! Некоректний порядковий номер!");
                Pause();
                return;
            }

            SmartHouse target = _manager.GetHouseAt(index - 1);

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== ДЕМОНСТРАЦІЯ ПОВЕДІНКИ (Об'єкт №{index}: {target.Adress}) ===");
                Console.WriteLine($"Зведення: {target.GetInfo()}");
                Console.WriteLine("-------------------------------------------------------------------");
                Console.WriteLine("1 – Змінити режим (SwitchMode)");
                Console.WriteLine("2 – Коригувати температуру (AdjustTemperature(double))");
                Console.WriteLine("3 – Встановити температуру та режим [ПЕРЕВАНТАЖЕННЯ]");
                Console.WriteLine("4 – Керування охороною (ToggleSecurity)");
                Console.WriteLine("5 – Перевірити/налаштувати напругу (CheckAndStabilizeVoltage)");
                Console.WriteLine("0 – Повернутися до головного меню");
                Console.Write("Оберіть дію: ");

                string subChoice = Console.ReadLine()?.Trim();
                switch (subChoice)
                {
                    case "1":
                        Console.WriteLine("\nНовий режим: 0 - Home, 1 - Away, 2 - Econom, 3 - Night, 4 - Vacation");
                        if (int.TryParse(Console.ReadLine(), out int m) && m >= 0 && m <= 4)
                            target.SwitchMode((HouseMode)m);
                        Pause();
                        break;
                    case "2":
                        Console.Write("\nВведіть зміну температури: ");
                        if (double.TryParse(Console.ReadLine(), out double tChange))
                        {
                            try { target.AdjustTemperature(tChange); } catch (Exception ex) { Console.WriteLine(ex.Message); }
                        }
                        Pause();
                        break;
                    case "3":
                        Console.Write("\nВведіть точну цільову температуру: ");
                        if (double.TryParse(Console.ReadLine(), out double tTarget))
                        {
                            Console.Write("Режим (0-4): ");
                            if (int.TryParse(Console.ReadLine(), out int modeVal))
                            {
                                try { target.AdjustTemperature(tTarget, (HouseMode)modeVal); } catch (Exception ex) { Console.WriteLine(ex.Message); }
                            }
                        }
                        Pause();
                        break;
                    case "4":
                        Console.Write("\nУвімкнути охорону? (1 - Так, 0 - Ні): ");
                        string s = Console.ReadLine()?.Trim();
                        target.ToggleSecurity(s == "1");
                        Pause();
                        break;
                    case "5":
                        Console.Write("\nВведіть значення напруги: ");
                        if (double.TryParse(Console.ReadLine(), out double newVoltage))
                        {
                            try { target.CheckAndStabilizeVoltage(newVoltage); } catch (Exception ex) { Console.WriteLine(ex.Message); }
                        }
                        Pause();
                        break;
                    case "0": return;
                }
            }
        }

        static void DeleteHouse()
        {
            Console.Clear();
            Console.WriteLine("=== ВИДАЛЕННЯ ОБ'ЄКТА ===\n");

            if (_manager.Count == 0)
            {
                Console.WriteLine("ІНФО! Список порожній, нічого видаляти.");
                return;
            }

            Console.WriteLine("1 – Видалити за порядковим номером");
            Console.WriteLine("2 – Видалити за ім'ям власника");
            Console.Write("Ваш вибір: ");

            string opt = Console.ReadLine()?.Trim();

            if (opt == "1")
            {
                ViewAllHouses();
                Console.Write("\nВведіть номер для видалення: ");
                if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= _manager.Count)
                {
                    bool success = _manager.RemoveHouseAt(idx - 1);
                    if (success) Console.WriteLine("УСПІХ! Об'єкт видалено!");
                }
                else Console.WriteLine("ПОМИЛКА! Об'єкта з таким номером не існує!");
            }
            else if (opt == "2")
            {
                Console.Write("Введіть ім'я власника для видалення об'єктів: ");
                string name = Console.ReadLine()?.Trim() ?? "";

                int removed = _manager.RemoveHousesByOwner(name);
                if (removed > 0) Console.WriteLine($"УСПІХ! Видалено об'єктів: {removed}");
                else Console.WriteLine("ІНФО! Об'єктів з таким власником не знайдено.");
            }
            else Console.WriteLine("ПОМИЛКА! Некоректний вибір!");
        }

        static void DemonstrateStaticMethods()
        {
            Console.Clear();
            Console.WriteLine("=== ДЕМОНСТРАЦІЯ РОБОТИ STATIC-МЕТОДІВ ТА ВЛАСТИВОСТЕЙ ===\n");
            Console.WriteLine($"1. Лічильник об'єктів (SmartHouse.ObjectCounter) = {SmartHouse.ObjectCounter}");
            Console.WriteLine($"2. Максимальна напруга = {SmartHouse.MaxAllowedVoltage} В");
            Console.WriteLine($"3. Максимальна температура = {SmartHouse.MaxAllowedTemperature} °C\n");

            Console.Write("Введіть температуру в Цельсіях: ");
            if (double.TryParse(Console.ReadLine(), out double c))
                Console.WriteLine($"[РЕЗУЛЬТАТ]: {c}°C дорівнює {SmartHouse.ConvertCelsiusToFahrenheit(c):F2}°F");
        }

        static void PrintTableHeaders()
        {
            Console.WriteLine(new string('-', 140));
            Console.WriteLine($"| {"№",-2} | {"Власник",-12} | {"Адреса",-22} | {"Кімн",-4} | {"Режим",-8} | {"Темп",-6} | {"Напруга",-7} | {"Статус напруги",-28} | {"Охорона",-7} | {"ТО",-10} |");
            Console.WriteLine(new string('-', 140));
        }

        static void PrintTableRow(int index, SmartHouse h)
        {
            string owner = (h.OwnersName ?? "").Length > 12 ? h.OwnersName.Substring(0, 9) + "..." : (h.OwnersName ?? "");
            string addr = (h.Adress ?? "").Length > 22 ? h.Adress.Substring(0, 19) + "..." : (h.Adress ?? "");

            Console.WriteLine($"| {index,-2} | {owner,-12} | {addr,-22} | {h.Rooms,-4} | " +
                              $"{h.CurrentMode,-8} | {h.AverageTemperature,6:F1} | " +
                              $"{h.AverageVoltage,7:F1} | {h.VoltageStatus,-28} | " +
                              $"{(h.IsSecured ? "Так" : "Ні"),-7} | " +
                              $"{h.DateOfLastServiceCheck:yyyy-MM-dd} |");
            Console.WriteLine(new string('-', 140));
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter для продовження...");
            Console.ReadLine();
        }
    }
}