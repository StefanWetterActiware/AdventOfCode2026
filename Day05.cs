
class Day05 {
    internal static (string, int?, int?) getOp(string input) {
        if (input.StartsWith('/'))
        {
            return ("/", int.Parse(input[1..]), null);
        }
        
        if (input.StartsWith('*'))
        {
            return ("*", int.Parse(input[1..]), null);
        }

        if (input.StartsWith("oct"))
        {
            return ("oct", null, null);
        }

        if (input.StartsWith("bksp"))
        {
            return ("bksp", null, null);
        }

        if (input.Contains("->"))
        {
            var parts = input.Split("->");
            return ("repl", int.Parse(parts[0]), int.Parse(parts[1]));
        }

        return ("append", int.Parse(input), null);
    }

    internal static string getOct(string input) {
        if (input.Equals("0")) return "0";
        long inp = long.Parse(input);

        if (inp < 9)
            return inp.ToString();

        //Prüfen, WIE groß die Zahl ist
        int i = 1;
        for (;; i++) {
            if (inp < Math.Pow(8,i))
                break;
        }

        string res = "";
        for (i--; i >= 0; i--)
        {
            res += (long)(inp / Math.Pow(8,i));
            inp %= (long)Math.Pow(8,i);
        }

        return res;
    }

    internal static void doit(){
        var line = Helper.getInput(int.Parse(Helper.dayNoR.Match(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name).Value));

        // //test
        // line = "[9] [*9] [/2] [1->9] [oct] [bksp]";

        long sumA = 0;
        long sumB = 0;

        //Add code here
        System.Text.RegularExpressions.Regex commands = new(@"\[([^\[]+)]");

        List<(string, int?, int?)> ops = [];
        
        foreach (System.Text.RegularExpressions.Match match in commands.Matches(line)) {
            var val = match.Groups[1].Value;
            ops.Add(getOp(val));
        }

        static string doOp((string op, int? v1, int? v2) o, string input) {
            switch (o.op)
            {
                case "append":
                    if (input.Equals("0"))
                        return o.v1.ToString()!;
                    else
                        return input + o.v1.ToString()!;
                case "repl":
                    return input.Replace(o.v1.ToString()!, o.v2.ToString()!);
                case "bksp":
                    if (input.Length == 1)
                        return "0";
                    return input[..^1];
                case "oct":
                    return getOct(input);
                case "*":
                    return (long.Parse(input) * o.v1).ToString()!;
                case "/":
                    return ((long)(long.Parse(input) / o.v1!)).ToString();
                default:
                    throw new Exception("");
            }
        }
        SortedDictionary<string, List<(string, int?, int?)>> erreichteNummern = [];

        foreach (var op1 in ops) {
            string l1Value = doOp(op1, "0");
            erreichteNummern.TryAdd(l1Value, [op1]);
            foreach (var op2 in ops) {
                string l2Value = doOp(op2, l1Value);
                erreichteNummern.TryAdd(l2Value, [op1, op2]);
                foreach (var op3 in ops) {
                    string l3Value = doOp(op3, l2Value);
                    erreichteNummern.TryAdd(l3Value, [op1, op2, op3]);                    
                }
            }
        }

        sumA = erreichteNummern.Sum(a => int.Parse(a.Key));

        Console.WriteLine($"result: {sumA}");
        Console.WriteLine($"result B: {sumB}");
    }
}