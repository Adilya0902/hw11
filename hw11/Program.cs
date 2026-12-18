using System;
using System.Reflection;
using DomainClasses;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Упражнение 13.1, 13.2, 14.1: Банковский счет ===");
        Console.WriteLine("Описание: демонстрация свойств, индексатора и условного метода DumpToScreen.");

        var acc = new BankAccount(12345, "Депозитный", "Иван Иванов");
        Console.WriteLine($"Счет: {acc.AccountNumber}, Тип: {acc.AccountType}, Держатель: {acc.Holder}");

        acc.Holder = "Петр Петров";
        Console.WriteLine($"Новый держатель: {acc.Holder}");
        acc[0] = new BankTransaction(DateTime.Now, "Пополнение", 1000);
        acc[1] = new BankTransaction(DateTime.Now, "Снятие", -200);
        Console.WriteLine($"Транзакция 0: {acc[0].Description} на {acc[0].Amount}");
        Console.WriteLine($"Транзакция 1: {acc[1].Description} на {acc[1].Amount}");
        acc.DumpToScreen();
        Console.WriteLine("(Если вывод DumpToScreen не появился — символ DEBUG_ACCOUNT не задан)");
        Console.WriteLine("\n=== ДЗ 13.1, 13.2: Здания и коллекция ===");
        Console.WriteLine("Описание: демонстрация свойств класса Building и индексатора коллекции.");

        var b = new Building("Дом", 5, 15.5);
        Console.WriteLine(b);

        var collection = new BuildingCollection();
        collection[0] = new Building("Небоскреб", 50, 200);
        collection[9] = new Building("Коттедж", 2, 7);
        Console.WriteLine($"Здание [0]: {collection[0]}");
        Console.WriteLine($"Здание [9]: {collection[9]}");
        Console.WriteLine("\n=== Упражнение 14.2: Атрибут DeveloperInfo ===");
        Console.WriteLine("Описание: чтение пользовательского атрибута из метаданных класса Rational.");

        var rationalType = typeof(Rational);
        var devAttrs = rationalType.GetCustomAttributes<DeveloperInfoAttribute>(false);
        foreach (var attr in devAttrs)
        {
            Console.WriteLine(
                $"Разработчик: {attr.DeveloperName}, " +
                $"Дата: {(attr.DevelopmentDate == default ? "не указана" : attr.DevelopmentDate.ToShortDateString())}");
        }
        Console.WriteLine("\n=== ДЗ 14.1: Атрибут BuildingDeveloper ===");
        Console.WriteLine("Описание: чтение атрибута с именем разработчика и организацией.");

        var customBuildingType = typeof(CustomBuilding);
        var bAttr = customBuildingType.GetCustomAttribute<BuildingDeveloperAttribute>();
        if (bAttr != null)
        {
            Console.WriteLine($"Разработчик: {bAttr.DeveloperName}, Организация: {bAttr.Organization}");
        }
    }
}