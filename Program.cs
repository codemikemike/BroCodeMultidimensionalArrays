namespace BroCodeMultidimensionalArrays
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Multidimensional Arrays - difficult to work with but nice to learn
            // 2D array - like a table with rows and columns, have two [] brackets.
            /*
             String[][] cars = {
                { "Mustang", "F-150", "Explorer" },
                { "Corvette", "Silverado", "Camaro" },
                { "Corolla", "Camry", "Rav4" }
            };
            */
            // 3D array - like a cube with rows, columns, and depth
            // 4D array - like a cube with rows, columns, depth, and time (not commonly used)
            // 5D array - like a cube with rows, columns, depth, time, and another dimension (not commonly used)

            // 1D array - have only one [] bracket
            String[] ford = { "Mustang", "F-150", "Explorer" };
            String[] chevy = { "Corvette", "Silverado", "Camaro" };
            String[] Toyota = { "Corolla", "Camry", "Rax4" };

            String[,] parkingLot = {
                { "Mustang", "F-150", "Explorer" },
                { "Corvette", "Silverado", "Camaro" },
                { "Corolla", "Camry", "Rav4" }
            };

            parkingLot[0, 2] = "Fusion"; // Change the value at row 0, column 2
            parkingLot[2, 0] = "Malibu"; // Change the value at row 1, column 0

            /*
            foreach (String car in parkingLot)
            {
                Console.WriteLine(car);
            }
            */
            // Use nested for loops to iterate through the 2D array
            //i is the row index, j is the column index
            for (int i = 0; i < parkingLot.GetLength(0); i++)
            {
                for (int j = 0; j < parkingLot.GetLength(1); j++)
                {
                    //Console.Write(parkingLot[i, j].PadRight(12)); // 12 = column width
                    Console.Write($"{parkingLot[i, j],-12}"); // -12 = cleaner left-aligned column width than above


                }
                Console.WriteLine();
            }


            Console.ReadKey();
        }
    }
}
