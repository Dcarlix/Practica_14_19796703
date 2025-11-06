namespace Individual19796703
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

		private async void calculoBtn_Clicked(object sender, EventArgs e)
		{
			double numA = double.Parse(numeroA.Text);
			double numB = double.Parse(numeroB.Text);
			double result = (Math.Pow((numA + numB), 2)) / 3;
			labelresultado.Text = result.ToString();

			if (_editResultadoId == 0)
			{
				await _dbService.Create(new Resultado
				{
					Numero1 = numeroA.Text,
					Numero2 = numeroB.Text,
					Respuesta = labelresultado.Text
				});
			}
			else
			{
				await _dbService.Udpate(new Resultado
				{
					Id = _editResultadoId,
					Numero1 = numeroA.Text,
					Numero2 = numeroB.Text,
					Respuesta = labelresultado.Text
				});
				_editResultadoId = 0;
			}
			numeroA.Text = string.Empty;
			numeroB.Text = string.Empty;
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
					numeroA.Text = resultado.Numero1;
					numeroB.Text = resultado.Numero2;
					labelresultado.Text = resultado.Respuesta;
					break;
				case "Delete":
					await _dbService.Delete(resultado);
					listView.ItemsSource = await _dbService.GetResultado();
					break;
			}
		}
	}

}
