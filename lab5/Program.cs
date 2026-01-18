using PrototypeHomework;

var original = new FireMage(
    Guid.NewGuid(),
    "Игнис",
    level: 12,
    health: 150,
    mana: 300,
    school: "Стихии",
    firePower: 900,
    hasPhoenix: true
);

var cloneByMy = original.CloneTyped();
var cloneByStd = (FireMage)((ICloneable)original).Clone();

Console.WriteLine("Демонстрация паттерна \"Прототип\"");
Console.WriteLine();

PrintMage("Оригинальный объект", original);
PrintMage("Клон через IMyCloneable<FireMage>", cloneByMy);
PrintMage("Клон через ICloneable", cloneByStd);

Console.WriteLine("Проверка корректности клонирования");
Console.WriteLine($"Оригинал и клон (IMyCloneable) — это один и тот же объект? {BoolToRu(ReferenceEquals(original, cloneByMy))}");
Console.WriteLine($"Оригинал и клон (ICloneable) — это один и тот же объект? {BoolToRu(ReferenceEquals(original, cloneByStd))}");
Console.WriteLine($"Тип объекта (оригинал): {original.GetType().Name}");
Console.WriteLine($"Тип объекта (клон IMyCloneable): {cloneByMy.GetType().Name}");
Console.WriteLine($"Тип объекта (клон ICloneable): {cloneByStd.GetType().Name}");
Console.WriteLine();
Console.WriteLine("Если везде выводится \"нет\", значит клон — это новый экземпляр, а не ссылка на оригинал.");

static void PrintMage(string заголовок, FireMage mage)
{
    Console.WriteLine(заголовок);
    Console.WriteLine($"Идентификатор (Id): {mage.Id}");
    Console.WriteLine($"Имя: {mage.Name}");
    Console.WriteLine($"Уровень: {mage.Level}");
    Console.WriteLine($"Здоровье: {mage.Health}");
    Console.WriteLine($"Мана: {mage.Mana}");
    Console.WriteLine($"Школа магии: {mage.School}");
    Console.WriteLine($"Сила огня: {mage.FirePower}");
    Console.WriteLine($"Есть феникс: {BoolToRu(mage.HasPhoenix)}");
    Console.WriteLine();
}

static string BoolToRu(bool value) => value ? "да" : "нет";
