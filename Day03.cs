
using System.Security.Cryptography;

class Day03 {
    internal static void doit(){
        var field = Helper.getInputAsCharArray(int.Parse(Helper.dayNoR.Match(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name).Value));
        
//         field = Helper.getAsCharArray("""
// #####
// #####
// #####
// #####
// #####
// """);
        long sumA = 0;
        for (int x = 0; x < field.Length-1; x++) {
            Console.WriteLine($"Bearbeite x = {x}");
            for (int y = 0; y < field[x].Length-1; y++) {
                if (field[x][y] == '#') {
                    Console.WriteLine($"Baum bei x={x}, y={y}");
                    for (int i = 1; i < field.Length-x; i++) {
                        if (field.Length < x+i+1) break;
                        if (field[x].Length < y+i+1) break;
                        try {
                            if ((field[x][y+i] == '#') && (field[x+i][y] == '#') && (field[x+i][y+i] == '#')) {                                
                                Console.WriteLine($"Rechteck bei x={x}, y={y}, i={i}");
                                sumA++;
                            }
                        } catch (System.Exception ex) {
                            //unsauber, wenn zu groß, einfach ignorieren :)
                            Console.WriteLine(ex);
                        }
                    }
                }
            }
        }

        long sumB = 0;

        //Add code here
        
        Console.WriteLine($"result: {sumA}");
        Console.WriteLine($"result B: {sumB}");
    }
}