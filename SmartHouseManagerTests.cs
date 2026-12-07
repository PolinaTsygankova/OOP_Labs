using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using OOP_Lab6;

namespace OOP_Lab6.Tests
{
    [TestClass]
    public class SmartHouseManagerTests
    {
        private SmartHouseManager _manager;

        [TestInitialize]
        public void Setup()
        {
            _manager = new SmartHouseManager();
        }

        [TestMethod]
        public void AddHouse_ValidHouse_IncreasesCount()
        {
            SmartHouse house = new SmartHouse();
            _manager.AddHouse(house);
            Assert.AreEqual(1, _manager.Count);
        }

        [TestMethod]
        public void RemoveHouseAt_ValidIndex_RemovesHouseAndReturnsTrue()
        {
            _manager.AddHouse(new SmartHouse());
            bool result = _manager.RemoveHouseAt(0);
            Assert.IsTrue(result);
            Assert.AreEqual(0, _manager.Count);
        }

        [TestMethod]
        public void RemoveHouseAt_InvalidIndex_ReturnsFalse()
        {
            _manager.AddHouse(new SmartHouse());
            bool result = _manager.RemoveHouseAt(5);
            Assert.IsFalse(result);
            Assert.AreEqual(1, _manager.Count);
        }

        [TestMethod]
        public void RemoveHousesByOwner_ExistingOwner_RemovesAndReturnsCount()
        {
            _manager.AddHouse(new SmartHouse("вул. Тест, 1", "Іван"));
            _manager.AddHouse(new SmartHouse("вул. Тест, 2", "Марія"));
            _manager.AddHouse(new SmartHouse("вул. Тест, 3", "Іван"));

            int removedCount = _manager.RemoveHousesByOwner("Іван");

            Assert.AreEqual(2, removedCount);
            Assert.AreEqual(1, _manager.Count);
            Assert.AreEqual("Марія", _manager.GetHouseAt(0).OwnersName);
        }

        [TestMethod]
        public void SearchHouses_ValidCriteria_ReturnsMatchingHouses()
        {
            _manager.AddHouse(new SmartHouse("вул. Київська, 1", "Петро"));
            _manager.AddHouse(new SmartHouse("вул. Львівська, 2", "Ольга"));

            List<SmartHouse> results = _manager.SearchHouses(h => h.OwnersName == "Ольга");

            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("Ольга", results[0].OwnersName);
        }

        [TestMethod]
        public void GetAllHouses_ReturnsCopyOfList()
        {
            _manager.AddHouse(new SmartHouse());
            var houses = _manager.GetAllHouses();
            Assert.AreEqual(1, houses.Count);
        }

        [TestMethod]
        public void ClearCollection_ResetsCount()
        {
            _manager.AddHouse(new SmartHouse());
            _manager.AddHouse(new SmartHouse());
            _manager.Clear();
            Assert.AreEqual(0, _manager.Count);
        }

        [TestMethod]
        public void JsonSerialization_SaveAndLoad_WorksCorrectly()
        {
            string testPath = "test_houses.json";
            var house = new SmartHouse("вул. Тестова, 10", 3, "Олена", HouseMode.Home, 22.0, 220.0, false, System.DateTime.Today);
            _manager.AddHouse(house);

            SmartHouseManager.SaveToFileJson(_manager.GetAllHouses(), testPath);
            var loadedList = SmartHouseManager.ReadFromFileJson(testPath);

            Assert.AreEqual(1, loadedList.Count);
            Assert.AreEqual("вул. Тестова, 10", loadedList[0].Adress);
            Assert.AreEqual("Олена", loadedList[0].OwnersName);

            if (File.Exists(testPath)) File.Delete(testPath);
        }

        [TestMethod]
        public void CsvDeserialization_SkipsInvalidRows()
        {
            string testPath = "test_houses.csv";
            List<string> lines = new List<string>
            {
                "Adress;Rooms;OwnersName;CurrentMode;AverageTemperature;AverageVoltage;IsSecured;DateOfLastServiceCheck",
                "вул. Валідна, 5;2;Петро;Home;20.0;220;False;2026-10-20",
                "БИТИЙ РЯДОК З ПОМИЛКОЮ",
                "вул. Друга, 1;1;Анна;Away;21.0;215;True;2026-10-21"
            };
            File.WriteAllLines(testPath, lines);

            var loadedList = SmartHouseManager.ReadFromFileCSV(testPath);

            Assert.AreEqual(2, loadedList.Count);
            Assert.AreEqual("вул. Валідна, 5", loadedList[0].Adress);
            Assert.AreEqual("вул. Друга, 1", loadedList[1].Adress);

            if (File.Exists(testPath)) File.Delete(testPath);
        }
    }
}