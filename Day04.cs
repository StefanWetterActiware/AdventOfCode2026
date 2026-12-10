
using System.Text.RegularExpressions;

class Day04 {
    internal static char[] colors = ['r', 'o', 'y', 'g', 'b', 'v'];
    internal static Regex firstQ = new("\\?", RegexOptions.Compiled);

    internal static long getMinInstructions(string barcode)
    {
        if (barcode.ToCharArray().Distinct().Count() == 1)
            return 1;
        
        if (barcode.Replace("?", "").ToCharArray().Distinct().Count() == 1)
            return 1;
        
        if (!barcode.Contains('?'))
        {
            for (int i = 2; i < barcode.Length; i++)
            {
                var muster = barcode[..i];
                var teststr = muster;
                while (teststr.Length < barcode.Length)
                {
                    teststr += muster;
                    if (teststr.Length < barcode.Length)
                        if (!teststr.Equals(barcode[..teststr.Length]))
                            break;
                }
                if (teststr.Length >= barcode.Length)
                    if (barcode.Equals(teststr[..barcode.Length]))
                        return i;
            }

            //Kein Muster
            return barcode.Length;
        }

        //Barcodes MIT mehr als einem Buchstaben UND Fragezeichen
        long musterlen=long.MaxValue;
        foreach (var col in colors)
        {
            var teststr = firstQ.Replace(barcode, col+"", 1);
            Console.WriteLine($"evaluating {teststr}");
            musterlen=Math.Min(musterlen, getMinInstructions(teststr!));
        }

        return musterlen;
    }

    internal static void doit(){
        var lines = Helper.getInputAsLines(int.Parse(Helper.dayNoR.Match(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name).Value));

//         lines = """
// rgbrgbrgbr
// ?rv
// o??v???y
// ??bg?v??
// ??b?????
// ???
// """.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        long sumA = 0;
        long sumB = 0;

        foreach (var line in lines)
        {
            sumA += getMinInstructions(line);
        }
        
        Console.WriteLine($"result: {sumA}");
        Console.WriteLine($"result B: {getMinInstructions(string.Join("", lines))}");
    }
}