using System.Globalization;

namespace VanocniDilnicka;

public class Jezisek
{
    private List<string> darky = new List<string>();

    public Jezisek()
    {
        NacteniDarku();
        VypisDarku();
    }

    public void NacteniDarku()
    {
        Console.WriteLine("Zapiste darek (pro konec stisknete ENTER)");
        bool empty = false;
        while(empty != true)
        {
            string darek = Console.ReadLine();
            if (darek == "")
            {
                empty = true;
            }
            else
            {
                darky.Add(darek);
            }
        }
    }

    public void VypisDarku()
    {
        Console.WriteLine("Vypis darku:");
        for (int i = 0; i < darky.Count; i++)
        {
            Console.WriteLine("[" + i + "]" + " " + darky[i]);
        }
    }
}