
using System.Security.Cryptography;

class Day02 {
    internal static void doit(){
        var line = Helper.getInput(int.Parse(Helper.dayNoR.Match(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name).Value));

        long sumA = 0;

        Dictionary<char, int> werte = [];
        werte.Add('r', 0);
        werte.Add('o', 1);
        werte.Add('y', 2);
        werte.Add('g', 3);
        werte.Add('b', 4);
        werte.Add('v', 5);

        int pos=0;

        foreach (var posChar in line)
        {
            var diff = werte[posChar]-pos;
            if (diff <= 0) {diff+=6;}
            sumA += diff;
            pos=werte[posChar];
        }

        long sumB = line.Length*6-5;

        Console.WriteLine($"result: {sumA}");
        Console.WriteLine($"result B: {sumB}");
    }
}