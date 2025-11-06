using Microsoft.UI.Xaml.Controls;

namespace suma19796703
{
    public partial class MainPage : ContentPage
    {
        private readonly LocalDbService _dbService;
        private int _editResultadoId;
       
        public MainPage(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
            Task.Run(async () => listView.ItemsSource = await _dbService.GetResultado());
        }


		private async void suamrBtn_Clicked(object sender, EventArgs e)
		{
            double num1 = double.Parse(Entryprimernumero.Text);
            double num2 = double.Parse(Entrysegundonumero.Text);
            double result = num1 + num2;
            labelresultado.Text = result.ToString();

			if (_editResultadoId == 0)
            {
                await _dbService.Create(new Resultado
                {
                    Numero1 = Entryprimernumero.Text,
                    Numero2 = Entrysegundonumero.Text,
                    Suma = labelresultado.Text
                });
            }
            else
            {
                await _dbService.Udpate(new Resultado
                {
                    Id = _editResultadoId,
                    Numero1 = Entryprimernumero.Text,
                    Numero2 = Entrysegundonumero.Text,
                    Suma = labelresultado.Text
                });
                _editResultadoId = 0;
            }
            Entryprimernumero.Text = string.Empty;
            Entrysegundonumero.Text = string.Empty;
            labelresultado.Text = string.Empty;

            listView.ItemsSource = await _dbService.GetResultado();
		}

		private async void listView_ItemTapped(object sender, ItemTappedEventArgs e)
		{
            var resultado = (Resultado)e.Item;
            var action = await DisplayActionSheet("Action", "Cancel", null, "Edit", "Delete");
            switch (action)
            {
                case "Edit":
                    _editResultadoId = resultado.Id;
                    Entryprimernumero.Text = resultado.Numero1;
                    Entrysegundonumero.Text = resultado.Numero2;
                    labelresultado.Text = resultado.Suma;
					break;
                case "Delete":
                    await _dbService.Delete(resultado);
                    listView.ItemsSource = await _dbService.GetResultado();
                    break;
            }
        }
    }

}
