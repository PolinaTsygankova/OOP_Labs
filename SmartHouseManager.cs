using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace OOP_Lab6
{
    public class SmartHouseManager
    {
        private List<SmartHouse> _houses;

        public SmartHouseManager()
        {
            _houses = new List<SmartHouse>();
        }

        public int Count => _houses.Count;

        public void AddHouse(SmartHouse house)
        {
            if (house == null) throw new ArgumentNullException(nameof(house));
            _houses.Add(house);
        }

        public bool RemoveHouseAt(int index)
        {
            if (index < 0 || index >= _houses.Count) return false;

            SmartHouse.DecrementCounter();
            _houses.RemoveAt(index);
            return true;
        }

        public int RemoveHousesByOwner(string ownerName)
        {
            if (string.IsNullOrWhiteSpace(ownerName)) return 0;

            List<SmartHouse> toRemove = _houses.FindAll(h =>
                h.OwnersName != null &&
                h.OwnersName.Equals(ownerName, StringComparison.OrdinalIgnoreCase));

            foreach (var house in toRemove)
            {
                SmartHouse.DecrementCounter();
                _houses.Remove(house);
            }

            return toRemove.Count;
        }

        public void Clear()
        {
            foreach (var house in _houses)
            {
                SmartHouse.DecrementCounter();
            }
            _houses.Clear();
        }

        public List<SmartHouse> GetAllHouses()
        {
            return new List<SmartHouse>(_houses);
        }

        public SmartHouse GetHouseAt(int index)
        {
            if (index < 0 || index >= _houses.Count) return null;
            return _houses[index];
        }

        public List<SmartHouse> SearchHouses(Predicate<SmartHouse> criteria)
        {
            return _houses.FindAll(criteria);
        }

        // --- МЕТОДИ РОБОТИ З ФАЙЛАМИ ---
        public static void SaveToFileCSV(List<SmartHouse> houses, string path)
        {
            try
            {
                List<string> lines = new List<string>
                {
                    "Adress;Rooms;OwnersName;CurrentMode;AverageTemperature;AverageVoltage;IsSecured;DateOfLastServiceCheck"
                };

                foreach (SmartHouse item in houses)
                {
                    lines.Add(item.ToString());
                }
                File.WriteAllLines(path, lines);
                Console.WriteLine($"Успішно збережено у CSV файл: {Path.GetFullPath(path)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка збереження CSV: {ex.Message}");
            }
        }

        public static List<SmartHouse> ReadFromFileCSV(string path)
        {
            List<SmartHouse> houses = new List<SmartHouse>();
            try
            {
                if (File.Exists(path))
                {
                    string[] lines = File.ReadAllLines(path);
                    foreach (string item in lines)
                    {
                        if (item.Contains("Adress") || string.IsNullOrWhiteSpace(item)) continue;

                        bool result = SmartHouse.TryParse(item, out SmartHouse house);
                        if (result && house != null)
                        {
                            houses.Add(house);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка читання CSV файлу: {ex.Message}");
            }
            return houses;
        }

        public static void SaveToFileJson(List<SmartHouse> houses, string path)
        {
            try
            {
                string jsonString = JsonConvert.SerializeObject(houses, Formatting.Indented);
                File.WriteAllText(path, jsonString);
                Console.WriteLine($"Успішно збережено у JSON файл: {Path.GetFullPath(path)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка збереження JSON: {ex.Message}");
            }
        }

        public static List<SmartHouse> ReadFromFileJson(string path)
        {
            List<SmartHouse> houses = null;
            try
            {
                if (File.Exists(path))
                {
                    string text = File.ReadAllText(path);
                    houses = JsonConvert.DeserializeObject<List<SmartHouse>>(text);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка десеріалізації JSON: {ex.Message}");
            }
            return houses ?? new List<SmartHouse>();
        }
    }
}