var groupedResults = File.ReadAllLines("./input01.txt")
    .Select(x => int.Parse(x))
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count()).ToArray();
var mostCommonItems = groupedResults
    .Take(3)
    .Aggregate(1, (result, element) => result * element.Key);
var leastCommonItems = groupedResults
    .TakeLast(3)
    .Aggregate(1, (result, element) => result * element.Key);

Console.WriteLine($"PART 1: solution: {mostCommonItems}");
Console.WriteLine($"PART 2: solution: {leastCommonItems}");
