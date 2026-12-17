using System.Globalization;

namespace VanocniDilnicka;

public class Jezisek
{
    private List<string> darky = new List<string>();
    
    public void NacteniDarku()
    {
        string darek = "nic";
        while (darek != null)
        {
            Console.WriteLine("Zapiste darek (pro konec stisknete ENTER)");
            darek = Console.ReadLine();
            darky.Add(darek);
        }
    }
}