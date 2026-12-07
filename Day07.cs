
using System.Runtime.Intrinsics.X86;

class Day07 {
    static string getLocationLine (IEnumerable<string> lines, string what) {
        return lines.Single(a => a.StartsWith(what + " is"));
    }

    static SortedDictionary<string, string> locations = new();

    static (long, long) getXY (string text) {
        var parts = text.Split(',');
        return (long.Parse(parts[0]), long.Parse(parts[1]));
    }

    static string getLocationOf (IEnumerable<string> lines, string what) {
        if (locations.ContainsKey(what))
            return locations[what];

        var myLine = getLocationLine(lines, what).Split(" is ")[1];
        var parts = myLine.Split(' ', 2);
        var myInstruction = parts[0];
        switch (myInstruction) {
            case "at":
                return parts[1].Trim();
            case "between":
                var points = parts[1].Trim().Split(" and ");
                (long aX, long aY) = getXY(getLocationOf(lines, points[0]));
                (long bX, long bY) = getXY(getLocationOf(lines, points[1]));
                return $"{(aX+bX)/2},{(aY+bY)/2}";
            default:
                //ist dann wohl +x,-y
                var parts2 = myLine.Split(" from ");
                var rel = getLocationOf(lines, parts2[1]);
                (var relX, var relY) = getXY(rel);
                (var diffX, var diffY) = getXY(parts2[0]);
                return $"{(relX+diffX)},{(relY+diffY)}";
        }
    }

    internal static void doit(){
        var lines = Helper.getInputAsLines(int.Parse(Helper.dayNoR.Match(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name).Value));

        string locOfShovel = getLocationOf(lines, "SHOVEL");
        long sumB = 0;

        //Add code here
        
        Console.WriteLine($"result: {locOfShovel}");
        Console.WriteLine($"result B: {sumB}");
    }
}