Dictionary<char, int> waypointOrder = new Dictionary<char, int>()
{
    {'r', 0},
    {'o', 1},
    {'y', 2},
    {'g', 3},
    {'b', 4},
    {'v', 5},
};

int ComputeDistance(bool rearrange = false)
{
    var program = File.ReadAllText("./input02.txt").ToCharArray();
    Console.WriteLine($"Program             : {string.Join("", program)}");
    if (rearrange)
    {
        var currentColor = 'r';
        var grouped = program.GroupBy(color => color)
            .ToDictionary(grouping => grouping.Key, grouping => grouping.Count());
        var tempProgram = Enumerable.Repeat(currentColor, grouped[currentColor]).ToList();
        grouped.Remove(currentColor);
        
        // then find the next occuring color in the dataset that is the furthest away from the current color
        while (tempProgram.Count < program.Length)
        {
            var currentIndex = waypointOrder[currentColor];
            var iterations = 0;
            do
            {
                currentIndex = (currentIndex - 1) % waypointOrder.Count;
                if (currentIndex < 0)
                    currentIndex += waypointOrder.Count;
                currentColor = waypointOrder
                    .Where(entry => entry.Value == currentIndex)
                    .Select(x => x.Key)
                    .First();
                iterations++;
            } while (grouped.ContainsKey(currentColor) == false && iterations <= waypointOrder.Count);

            if (iterations > waypointOrder.Count)
            {
                Console.WriteLine("ERROR COMPUTING DISTANCE. OUT OF RANGE.");
                return 0;
            }

            tempProgram.AddRange(Enumerable.Repeat(currentColor, grouped[currentColor]));
            grouped.Remove(currentColor);
        }

        program = tempProgram.ToArray();
        Console.WriteLine($"Program (rearranged): {string.Join("", program)}");
    }
    
    
    var valueTuple = program.Aggregate((total: 0, previousOffset: 0), (result, step) =>
    {
        var currentOffset = waypointOrder[step];
        if (currentOffset <= result.previousOffset)
        {
            result.total += waypointOrder.Count - result.previousOffset + currentOffset;
        }
        else
        {
            result.total += currentOffset - result.previousOffset;
        }
        result.previousOffset = currentOffset;
        return result;
    });
    return valueTuple.total;
}

// Console.WriteLine($"Part 1: Total distance: {ComputeDistance()}");
Console.WriteLine($"Part 2: Total distance (rearranged: {ComputeDistance(rearrange: true)})");