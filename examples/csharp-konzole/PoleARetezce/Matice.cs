namespace CSharpCviceni;

internal static class Matice
{
    public static void Spust()
    {
        int[,] matice = new int[3, 3];
        int hodnota = 1;
        int soucet = 0;
        int maximum = int.MinValue;
        int diagonala = 0;

        for (int radek = 0; radek < matice.GetLength(0); radek++)
        {
            for (int sloupec = 0; sloupec < matice.GetLength(1); sloupec++)
            {
                int prvek = hodnota++;
                matice[radek, sloupec] = prvek;
                soucet += prvek;
                maximum = Math.Max(maximum, prvek);
                if (radek == sloupec)
                    diagonala += prvek;
            }
        }

        for (int radek = 0; radek < matice.GetLength(0); radek++)
        {
            for (int sloupec = 0; sloupec < matice.GetLength(1); sloupec++)
                Console.Write($"{matice[radek, sloupec],3}");
            Console.WriteLine();
        }

        Console.WriteLine($"Součet: {soucet}, maximum: {maximum}, diagonála: {diagonala}");
    }
}
