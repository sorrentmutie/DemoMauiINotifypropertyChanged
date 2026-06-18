namespace DemoMaui.Services;

public class ServizioTraduzioniGoogle : IServizioTraduzioni
{
    public string RestituisciTraduzione(string Testo, string Da, string A)
    {
        if (Da == "Italiano" && A == "Inglese")
        {
            if (Testo == "Ciao")
            {
                return "Hello";
            }
            else if (Testo == "Come stai?")
            {
                return "How are you?";
            }
        }
        else if (Da == "Inglese" && A == "Italiano")
        {
            if (Testo == "Hello")
            {
                return "Ciao";
            }
            else if (Testo == "How are you?")
            {
                return "Come stai?";
            }
        }
        return Testo;
    }
}
