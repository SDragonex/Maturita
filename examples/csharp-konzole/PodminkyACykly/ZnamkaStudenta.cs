namespace CSharpCviceni;

internal static class ZnamkaStudenta
{
    public static void Spust()
    {
        if (!Vstup.CeleCislo("Známka (1 až 5)?", out int znamka))
        {
            Console.WriteLine("Neplatná známka.");
            return;
        }

        switch (znamka)
        {
            case 1:
                Console.WriteLine("výborný");
                break;
            case 2:
                Console.WriteLine("chvalitebný");
                break;
            case 3:
                Console.WriteLine("dobrý");
                break;
            case 4:
                Console.WriteLine("dostatečný");
                break;
            case 5:
                Console.WriteLine("nedostatečný");
                break;
            default:
                Console.WriteLine("Neplatná známka.");
                break;
        }
    }
}
