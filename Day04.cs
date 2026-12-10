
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

        for (int i = 25; i < 1000; i+=25) {
            var muster = combinedBarcodePartB[..i];

            List<int> alleIndex = new();
            while (muster.Contains('?')) {
                var nextInd = muster.IndexOf('?');
                alleIndex.Add(nextInd);
                var m = muster.Split('?', 2);
                muster = m[0] + '.' + m[1];
            }

            char[] musterChars = muster.ToCharArray();

            foreach (int index in alleIndex) {
                foreach (var col in colors) {
                    musterChars[index] = col;
                    var s = new string(musterChars);

                    // Console.WriteLine($"evaluating {s}");
                    if (barcodeReg.IsMatch(printBarcode(s, combinedBarcodePartB.Length))) {
                        Console.WriteLine("Hallo");
                    }
                    //musterlen=Math.Min(musterlen, getMinInstructions(s));
                }
            }
        }

        // Console.WriteLine($"result B: {getMinInstructions()}");
    }
}