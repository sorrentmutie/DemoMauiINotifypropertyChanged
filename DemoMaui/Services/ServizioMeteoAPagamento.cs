
using System.Reflection.Metadata.Ecma335;

namespace DemoMaui.Services;

public class ServizioMeteoAPagamento: IServizioMeteo
{
    private readonly IServizioTraduzioni servizioTraduzioni;

    public ServizioMeteoAPagamento(IServizioTraduzioni servizioTraduzioni)
    {
        this.servizioTraduzioni = servizioTraduzioni;
    }

    public string RestituisciMeteo(string Località)
    { 
        if (Località == "Roma")
        {
            return servizioTraduzioni.RestituisciTraduzione("Piovoso", "Italiano", "Inglese");
        }
        else if(Località == "Milano")
        {
            return servizioTraduzioni.RestituisciTraduzione("Nuvoloso", "Italiano", "Inglese"); ;
        }
        return servizioTraduzioni.RestituisciTraduzione("Soleggiato", "Italiano", "Inglese"); ;
    }
}
