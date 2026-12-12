# Smart House Management System — Практична робота №5

Продовження консольного C# застосунку «Smart House» із фокусом на **модульне тестування (Unit Testing)** із використанням фреймворку **MSTest**, шаблону **AAA (Arrange, Act, Assert)** та аналізу покриття коду (**Code Coverage**).

## ⚡ Що реалізовано в цій роботі

- **Тестовий проєкт (`TestProject1`):**
  - додано до рішення `OOP_Lab1.slnx` та прив'язано через залежності до основного проєкту `OOP_Lab1`;
  - у `MSTestSettings.cs` налаштовано паралельне виконання тестів на рівні методів (`[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]`).
- **Тест-клас `SmartHouseTest` (22 тест-методи / 26 тестових випадків):**
  - тестування `set`-аксесорів властивостей `Adress`, `Rooms`, `OwnersName`, `AverageTemperature`, `AverageVoltage` (коректні значення та генерація винятків `ArgumentException` і `ArgumentOutOfRangeException`);
  - тестування нестатичних методів `SwitchMode`, обох перевантажень `AdjustTemperature`, `ToggleSecurity`, `CheckAndStabilizeVoltage`, `GetInfo` і `ToString`;
  - тестування статичних методів `Parse`, `TryParse`, `ConvertCelsiusToFahrenheit` і `DecrementCounter`;
  - використання атрибутів `[TestInitialize]`, `[TestCleanup]`, `[DataRow]` та перевірок `Assert.AreEqual`, `Assert.IsTrue`, `Assert.IsFalse`, `Assert.IsNull`, `Assert.IsNotNull`, `Assert.Throws<T>`.
- **Результати тестування та покриття коду:**
  - усі тести пройдено успішно (0 помилок, 0 попереджень);
  - покриття коду для `SmartHouseTest` становить **94,5%** блоків та **94,8%** рядків.

## 🛠 Технологічний стек

- **Мова програмування:** C# (.NET)
- **Фреймворк тестування:** MSTest
- **Архітектура:** ООП, модульне тестування (AAA, атрибути життєвого циклу, параметризовані тести `[DataRow]`)
- **Тип додатка:** Console Application + Unit Test Project

## 🚀 Швидкий запуск

1. Клонуйте репозиторій та перейдіть на гілку роботи:
   ```bash
   git clone [https://github.com/PolinaTsygankova/OOP_Labs.git](https://github.com/PolinaTsygankova/OOP_Labs.git)
   cd OOP_Labs
   git checkout Lab5
