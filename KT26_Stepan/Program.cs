using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задание 1. Обёртки");

        var textBox = new ReferenceBox<string>();
        Console.WriteLine($"новый ReferenceBox<string>: IsEmpty = {textBox.IsEmpty}");

        textBox.Set("Алина");
        Console.WriteLine($"после Set(\"Алина\"): IsEmpty = {textBox.IsEmpty}, Get() = {textBox.Get() ?? "null"}");
        Console.WriteLine();

        var numberBox = new ValueBox<int>();
        Console.WriteLine($"новый ValueBox<int>: IsEmpty = {numberBox.IsEmpty}");

        numberBox.Set(25);
        Console.WriteLine($"после Set(25): IsEmpty = {numberBox.IsEmpty}, Get() = {numberBox.Get()?.ToString() ?? "null"}");
        Console.WriteLine();

        Console.WriteLine("Задание 2. Кэш");

        var textCache = new ReferenceCache<string>();
        bool found = textCache.TryGet(out string? textValue);
        Console.WriteLine($"TryGet на пустом ReferenceCache<string>: {found}, значение = {textValue ?? "null"}");

        textCache.Set("значение из кэша");
        found = textCache.TryGet(out textValue);
        Console.WriteLine($"TryGet на заполненном ReferenceCache<string>: {found}, значение = {textValue ?? "null"}");
        Console.WriteLine();

        var numberCache = new ValueCache<double>();
        bool hasValue = numberCache.TryGet(out double? cachedValue);
        Console.WriteLine($"TryGet на пустом ValueCache<double>: {hasValue}, значение = {cachedValue?.ToString() ?? "null"}");

        numberCache.Set(3.14);
        hasValue = numberCache.TryGet(out cachedValue);
        Console.WriteLine($"TryGet на заполненном ValueCache<double>: {hasValue}, значение = {cachedValue?.ToString() ?? "null"}");

        // Не компилируется: ReferenceBox требует T : class, а int - значимый тип.
        // var wrongBox = new ReferenceBox<int>();
        // error CS0452: Тип "int" должен быть ссылочным типом для его использования в качестве параметра "T" в универсальном типе или методе "ReferenceBox<T>".

        // Не компилируется: ValueBox требует T : struct, а string - ссылочный тип.
        // var wrongBox2 = new ValueBox<string>();
        // error CS0453: Для использования в качестве параметра "T" в универсальном типе или методе "ValueBox<T>" тип "string" должен быть типом значения, не допускающим значения Null.

        // Не компилируется: ReferenceCache требует T : class, а double - значимый тип.
        // var wrongCache = new ReferenceCache<double>();
        // error CS0452: Тип "double" должен быть ссылочным типом для его использования в качестве параметра "T" в универсальном типе или методе "ReferenceCache<T>".

        // Не компилируется: ValueCache требует T : struct, а string - ссылочный тип.
        // var wrongCache2 = new ValueCache<string>();
    }
}
