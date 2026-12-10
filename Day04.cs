
using System.Text.RegularExpressions;

class Day04 {
    internal static char[] colors = ['r', 'o', 'y', 'g', 'b', 'v'];
    internal static Regex firstQ = new("\\?", RegexOptions.Compiled);

    internal static string printBarcode(string muster, int length) {
        var teststr = muster;
        while (teststr.Length < length) {
            teststr += muster;
        }
        return teststr[..length];
    }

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
                var teststr = printBarcode(muster, barcode.Length);
                if (barcode.Equals(teststr))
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
            // Console.WriteLine($"evaluating {teststr}");
            musterlen=Math.Min(musterlen, getMinInstructions(teststr!));
        }

        return musterlen;
    }

    // Source - https://stackoverflow.com/a/1450797
    // Posted by Konstantin Spirin, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-12-10, License - CC BY-SA 3.0
    static IEnumerable<string> Split(string str, int chunkSize)
    {
        return Enumerable.Range(0, str.Length / chunkSize)
            .Select(i => str.Substring(i * chunkSize, chunkSize));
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

        foreach (var line in lines) {
            sumA += getMinInstructions(line);
        }
        
        Console.WriteLine($"result: {sumA}");

        string combinedBarcodePartB = string.Join("", lines);
        string partBForRegex = combinedBarcodePartB.Replace('?','.');
        Regex barcodeReg = new(partBForRegex, RegexOptions.Compiled);

        List<int> possibleLengthes = [];
        var musterlen = 100;
        while (true) {
            //Idee: Wir suchen erstmal die Länge des Musters, indem wir alle Längen ausschließen, wo die vorgegebenen Buchstaben schon nicht auf jedes Stück passen
            string muster = combinedBarcodePartB[..musterlen];
            var bcParts = Split(combinedBarcodePartB, musterlen);
            var killswitch = false;
            for (int i = 0; i < musterlen; i++) {
                if (muster[i] != '?') {
                    if (bcParts.Any(a => a[i] != '?' && a[i] != muster[i])) {
                        killswitch = true;
                        break;
                    }
                }
            }

            if (!killswitch) {
                // Eine Länge die ein vielfaches von den bisherigen Längen ist, können wir ignorieren...
                if (!possibleLengthes.Any(a => musterlen % a == 0)) {
                    possibleLengthes.Add(musterlen);
                    Console.WriteLine(musterlen);
                }
            }

            // WIE das Muster aussieht, ist eigentlich egal... 
            // Aber mit den Längen von oben wiederholen sich die Bedingungen, da das nur 1 ist, ist das Rätsel gelöst

            if (musterlen > 9999) break;

            musterlen++;
        }

        // Console.WriteLine($"result B: {getMinInstructions()}");
    }
}