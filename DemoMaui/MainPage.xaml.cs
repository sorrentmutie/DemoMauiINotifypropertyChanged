using DemoMaui.Services;

namespace DemoMaui
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel viewModel;

        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            this.viewModel = viewModel;
            // this.servizioMeteo = servizioMeteo;
        }

        //private void OnCounterClicked(object? sender, EventArgs e)
        //{
        //   // IServizioMeteo servizioMeteo = new ServizioMeteoAPagamento();
        //   // var viewModel = new MainPageViewModel(servizioMeteo);
        //   // LabelMeteo.Text = viewModel.SituazioneMeteo;
        //}
    }
}
