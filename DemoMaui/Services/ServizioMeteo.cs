namespace DemoMaui.Services;

public class ServizioMeteo : IServizioMeteo
{
    public string RestituisciMeteo(string Località)
    {
        if (Località == "Roma")
        {
            return "Piovoso";
        }
        else if (Località == "Milano")
        {
            return "Nuvoloso";
        }
        return "Soleggiato";
    }
}
