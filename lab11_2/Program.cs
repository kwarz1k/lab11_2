Random rand = new Random();
var dates = Enumerable.Range(0, 20).Select(x => new DateTime(rand.Next(1945, 2026),rand.Next(1, 13),rand.Next(1, 29))).ToList();
Console.WriteLine("Сгенерированные даты:");
foreach (var d in dates)
    Console.WriteLine(d.ToShortDateString());
var randomTwo = dates.OrderBy(x => rand.Next()).Take(2).ToList();
Console.WriteLine("Сравниваем две даты:");
Console.WriteLine(randomTwo[0].ToShortDateString());
Console.WriteLine(randomTwo[1].ToShortDateString());
var later = randomTwo.Max();
Console.WriteLine($"Позже дата: {later.ToShortDateString()}");