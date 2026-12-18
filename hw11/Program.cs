using System;
using System.Diagnostics;

namespace DomainClasses
{
    public class BankTransaction
    {
        public DateTime Date { get; }
        public string Description { get; }
        public decimal Amount { get; }

        public BankTransaction(DateTime date, string description, decimal amount)
        {
            Date = date;
            Description = description;
            Amount = amount;
        }
    }

    public class BankAccount
    {
        private readonly int _accountNumber;
        private readonly string _accountType;
        private string _holder;
        private readonly BankTransaction[] _transactions = new BankTransaction[100];
        private int _txCount;

        internal BankAccount(int number, string type, string holder)
        {
            _accountNumber = number;
            _accountType = type;
            _holder = holder;
        }

        // Свойства только для чтения (вместо методов получения)
        public int AccountNumber => _accountNumber;
        public string AccountType => _accountType;

        // Свойство чтения/записи для держателя
        public string Holder
        {
            get => _holder;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _holder = value;
            }
        }
        public BankTransaction this[int index]
        {
            get
            {
                if (index < 0 || index >= _txCount)
                    throw new IndexOutOfRangeException();
                return _transactions[index];
            }
            set
            {
                if (index < 0 || index >= _transactions.Length)
                    throw new IndexOutOfRangeException();
                _transactions[index] = value;
                if (index >= _txCount) _txCount = index + 1;
            }
        }
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine($"[DEBUG_ACCOUNT] Счет №{_accountNumber}, Тип: {_accountType}, Держатель: {_holder}");
            for (int i = 0; i < _txCount; i++)
            {
                var t = _transactions[i];
                if (t != null)
                    Console.WriteLine($"  Транзакция #{i}: {t.Date:dd.MM.yyyy} | {t.Description} | {t.Amount}");
            }
        }
    }
    public class Building
    {
        private string _name;
        private int _floors;
        private double _height;

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public int Floors
        {
            get => _floors;
            set => _floors = value;
        }

        public double Height
        {
            get => _height;
            set => _height = value;
        }

        public Building() { }

        public Building(string name, int floors, double height)
        {
            Name = name;
            Floors = floors;
            Height = height;
        }

        public override string ToString() =>
            $"Здание: {Name}, Этажей: {Floors}, Высота: {Height}м";
    }
    public class BuildingCollection
    {
        private readonly Building[] _buildings = new Building[10];

        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= 10)
                    throw new IndexOutOfRangeException("Индекс должен быть от 0 до 9");
                return _buildings[index];
            }
            set
            {
                if (index < 0 || index >= 10)
                    throw new IndexOutOfRangeException("Индекс должен быть от 0 до 9");
                _buildings[index] = value;
            }
        }
    }
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : Attribute
    {
        public string DeveloperName { get; }
        public DateTime DevelopmentDate { get; set; }

        public DeveloperInfoAttribute(string developerName)
        {
            DeveloperName = developerName;
        }
    }
    [DeveloperInfo("Иванов И.И.", DevelopmentDate = "2026-12-01")]
    [DeveloperInfo("Петров П.П.")]
    public class Rational
    {
        public int Numerator { get; }
        public int Denominator { get; }

        public Rational(int num, int den)
        {
            if (den == 0) throw new DivideByZeroException();
            Numerator = num;
            Denominator = den;
        }

        public override string ToString() => $"{Numerator}/{Denominator}";
    }
    // ДЗ 14.1: Пользовательский атрибут для класса здания
    [AttributeUsage(AttributeTargets.Class)]
    public class BuildingDeveloperAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string Organization { get; }

        public BuildingDeveloperAttribute(string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
        }
    }

    [BuildingDeveloper("Сидоров А.В.", "ООО СтройПроект")]
    public class CustomBuilding : Building
    {
        public CustomBuilding(string name, int floors, double height)
            : base(name, floors, height) { }
    }
}