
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
        long sumB = 0;

        for (int y = 0; y < field.Length-1; y++) {
            Console.WriteLine($"Bearbeite y = {y}");
            for (int x = 0; x < field[y].Length-1; x++) {
                if (field[y][x] == '#') {
                    Console.WriteLine($"Baum bei x={x}, y={y}");
                    for (int yi = 0; yi < field.Length-x; yi++) {
                        for (int xi = 1; xi < field.Length; xi++) {
                            if (Helper.isOnGrid(field, x+xi, y+yi) && field[y+yi][x+xi] == '#'
                            && Helper.isOnGrid(field, x+xi-yi,y+yi+xi) && field[y+yi+xi][x+xi-yi] == '#'
                            && Helper.isOnGrid(field, x-yi,y+xi) && field[y+xi][x-yi] == '#') {
                                Console.WriteLine($"Quadrat bei x={x}, y={y}, xi={xi}, yi={yi}");
                                if (yi == 0) sumA++;
                                sumB++;
                            }
                        }
                    }
                }
            }
        }
        
        Console.WriteLine($"result: {sumA}");
        Console.WriteLine($"result B: {sumB}"); //1554 ist too high
    }
}