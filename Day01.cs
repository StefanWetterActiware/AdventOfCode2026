
class Day01 {
    internal static void doit(){
        var lines = Helper.getInputAsLines(int.Parse(Helper.dayNoR.Match(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name).Value));

        long sumA = 0;
        long sumB = 0;

        Dictionary<string, int> ids = new();
        foreach (var item in lines)
        {
            if (!ids.ContainsKey(item))
                ids.Add(item, 0);

            ids[item]++;
        }

        var best = ids.OrderByDescending(k => k.Value).Select(k => int.Parse(k.Key)).ToList().Take(3).ToArray();

        sumA = (int)best[0] * (int)best[1] * (int)best[2];
        Console.WriteLine($"result: {sumA}");


        var least = ids.OrderBy(k => k.Value).Select(k => int.Parse(k.Key)).ToList().Take(3).ToArray();

        sumB = (int)least[0] * (int)least[1] * (int)least[2];
        Console.WriteLine($"result B: {sumB}");
    }
}