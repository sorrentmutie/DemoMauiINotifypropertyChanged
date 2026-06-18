using DemoMaui.Services;
using System.ComponentModel;
using System.Windows.Input;

namespace DemoMaui;

public class MainPageViewModel: INotifyPropertyChanged
{
    private readonly IServizioMeteo servizioMeteo;
    public event PropertyChangedEventHandler? PropertyChanged;

    public ICommand MeteoCommand { get; set; }

    private string? _situazioneMeteo;
    public string? SituazioneMeteo { get { 
        return _situazioneMeteo;
        }
        set { 
            _situazioneMeteo = value;
            PropertyChanged?.Invoke(
                this, new PropertyChangedEventArgs(nameof(SituazioneMeteo)));
        } 
    }

    public MainPageViewModel(IServizioMeteo servizioMeteo)
    {
        this.servizioMeteo = servizioMeteo;
        MeteoCommand = new Command<string>(EstraiMeteo);
    }

    public void EstraiMeteo(string Località)
    {
       // var servizioMeteo = new ServizioMeteo();
        SituazioneMeteo = servizioMeteo.RestituisciMeteo(Località);
    }

}
