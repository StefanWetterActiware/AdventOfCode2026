
using System.Text.RegularExpressions;

class Day07 {
    static Regex wordReg = new(@"\b[A-Z]+\b");

    static IEnumerable<string> getLocationLine (IEnumerable<string> lines, string what) {
        return lines.Where(a => a.StartsWith(what + " is"));
    }

    static IEnumerable<string> getAllLocationLines (IEnumerable<string> lines, string what) {
        Regex f = new(@$"\b{what}\b");
        return lines.Where(a => f.IsMatch(a));
    }

    static SortedDictionary<string, string> locations = new();

    static (long, long) getXY (string text) {
        var parts = text.Split(',');
        return (long.Parse(parts[0]), long.Parse(parts[1]));
    }


    static string getComplexLocationOf (IEnumerable<string> lines, string what, IEnumerable<string> candidates) {
        if (!candidates.Any())
            candidates = getAllLocationLines(lines, what);

        candidates = candidates.Shuffle();

        //alles auch rückwärts, oder formen wir nur um?
        foreach (var aLine in candidates) {
            var allTokens = wordReg.Matches(aLine);
            if (aLine.Split(' ')[2].Equals("between")) {
                if (allTokens.Count(a => locations.ContainsKey(a.Value)) == 2) {
                    //Dann können wir das dritte errechnen
                    if (what.Equals(allTokens[1].Value)) {
                        var l1 = locations[allTokens[0].Value];
                        var l3 = locations[allTokens[2].Value];
                        var (lx1, ly1) = getXY(l1);
                        var (lx3, ly3) = getXY(l3);
                        var lx2=lx3-(2*(lx3-lx1));
                        var ly2=ly3-(2*(ly3-ly1));
                        locations.Add(what, $"{lx2},{ly2}");
                        return locations[what];
                    }
                } else if (allTokens.Count(a => locations.ContainsKey(a.Value)) == 3) {
                    //Dann können wir das dritte errechnen
                    if (what.Equals(allTokens[1].Value)) {
                        var l1 = locations[allTokens[0].Value];
                        var l2 = locations[allTokens[1].Value];
                        var (lx1, ly1) = getXY(l1);
                        var (lx2, ly2) = getXY(l2);
                        var lx3=lx2+(2*(lx2-lx1));
                        var ly3=ly2+(2*(ly2-ly1));
                        locations.Add(what, $"{lx3},{ly3}");
                        return locations[what];
                    }
                }
            } else if (aLine.Split(' ')[3].Equals("from") && allTokens[1].Value.Equals(what)) {
                //Einfach umdrehen
                //xx is -1,+1 from yy
                var rel = getLocationOf(lines, allTokens[0].Value);
                (var relX, var relY) = getXY(rel);
                (var diffX, var diffY) = getXY(aLine.Split(' ')[3]);
                diffX *= -1;
                diffY *= -1;
                locations.TryAdd(what, $"{(relX+diffX)},{(relY+diffY)}");
                return locations[what];
            }
        }
        return null;
    }
    
    static string getLocationOf (IEnumerable<string> lines, string what) {
        if (locations.ContainsKey(what))
            return locations[what];

        Console.WriteLine("Checking " + what);

        var myLineCandidates = getLocationLine(lines, what);
        if (myLineCandidates.Count() != 1) return getComplexLocationOf(lines, what, myLineCandidates);

        var myLine = myLineCandidates.First().Split(" is ")[1];
        var parts = myLine.Split(' ', 2);
        var myInstruction = parts[0];
        switch (myInstruction) {
            case "at":
                locations.TryAdd(what, parts[1].Trim());
                return parts[1].Trim();
            case "between":
                var points = parts[1].Trim().Split(" and ");
                (long aX, long aY) = getXY(getLocationOf(lines, points[0]));
                (long bX, long bY) = getXY(getLocationOf(lines, points[1]));
                locations.TryAdd(what, $"{(aX+bX)/2},{(aY+bY)/2}");
                return locations[what];
            default:
                //ist dann wohl +x,-y
                var parts2 = myLine.Split(" from ");
                var rel = getLocationOf(lines, parts2[1]);
                (var relX, var relY) = getXY(rel);
                (var diffX, var diffY) = getXY(parts2[0]);
                locations.TryAdd(what, $"{(relX+diffX)},{(relY+diffY)}");
                return locations[what];
        }
    }

    internal static void doit(){
        var lines = Helper.getInputAsLines(int.Parse(Helper.dayNoR.Match(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name).Value));

        var linesAt = lines.Where(a => a.Contains("is at"));

        foreach (var item in linesAt) {
            var w = item.Split("is at", StringSplitOptions.TrimEntries)[0];
            getLocationOf(linesAt, w);
        }
        Console.WriteLine("Gelöste Orte: " + locations.Count);

        string locOfShovel = getLocationOf(lines, "SHOVEL");
        long sumB = 0;

        //Add code here
        Console.WriteLine($"result: {locOfShovel}");

        Console.WriteLine("Gelöste Orte: " + locations.Count);
        foreach (var aLine in lines.Where(a => a.Contains("from"))) {
            var ort = aLine.Split(' ')[0];
            try {
                getLocationOf(lines, ort);
            }
            catch (System.Exception ex) {
                Console.WriteLine("not found: " + ort, ex);
            }
        }
        Console.WriteLine("Gelöste Orte: " + locations.Count);

        foreach (var aLine in lines) {
            var orte = wordReg.Matches(aLine);
            foreach (Match mOrt in orte)
            {
                var ort = mOrt.Value;
                try {
                    getLocationOf(lines, ort);
                }
                catch (System.Exception ex) {
                    Console.WriteLine("not found: " + ort, ex);
                }
            }
        }
        Console.WriteLine("Gelöste Orte: " + locations.Count);

        Console.WriteLine("Gelöste Orte: " + locations.Count);
        foreach (var aLine in lines) {
            var ort = aLine.Split(' ')[0];
            try {
                getLocationOf(lines, ort);
            }
            catch (System.Exception ex) {
                Console.WriteLine("not found: " + ort, ex);
            }
        }
        Console.WriteLine("Gelöste Orte: " + locations.Count);

        Console.WriteLine($"result B: {getLocationOf(lines, "QTVQCJ")}");
        Console.WriteLine($"result B: {getLocationOf(lines, "X")}");
    }
}