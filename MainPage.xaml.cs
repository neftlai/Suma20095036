namespace Suma20095036
{
    public partial class MainPage : ContentPage
    {


        private readonly LocalDbService _dbService;
        private int _editResultadoId;

        public MainPage(LocalDbService dbService)
        {
            InitializeComponent();
            _dbService = dbService;
            // Carga inicial de datos de forma segura
            Task.Run(async () => ListView.ItemsSource = await _dbService.GetResultado());
        }

        private async void ListView_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            // Deselecciona el ítem para evitar que siga resaltado
            ((ListView)sender).SelectedItem = null;

            var resultado = ((Resultado)e.Item);
            var action = await DisplayActionSheet("Action", "Cancel", null, "Edit", "Delete");

            switch (action)
            {
                case "Edit":
                    _editResultadoId = resultado.Id;
                    Entryprimernumero.Text = resultado.Numero1;
                    Entrysegundonumero.Text = resultado.Numero2;
                    Labelresultado.Text = resultado.Suma;
                    break;

                case "Delete":
                    await _dbService.Delete(resultado);
                    ListView.ItemsSource = await _dbService.GetResultado();
                    break;
            }
        }

        private async void sumarBtn_Clicked(object sender, EventArgs e)
        {
            // 1. Obtener los valores de los Entry
            if (!double.TryParse(Entryprimernumero.Text, out double num1) || !double.TryParse(Entrysegundonumero.Text, out double num2))
            {
                // Manejar error si la entrada no es un número.
                await DisplayAlert("Error de Entrada", "Por favor, ingrese números válidos en ambos campos.", "OK");
                return;
            }

            // 2. Calcular la suma
            double resultadoSuma = num1 + num2;
            string resultadoSumaTexto = resultadoSuma.ToString(); // Convierte el resultado a texto

            // 3. Mostrar el resultado de la suma en el Label
            Labelresultado.Text = resultadoSumaTexto;

            // 4. Lógica de CRUD (Crear/Actualizar)
            if (_editResultadoId == 0)
            {
                // Agrega cliente
                await _dbService.Create(new Resultado
                {
                    Numero1 = Entryprimernumero.Text,
                    Numero2 = Entrysegundonumero.Text,
                    Suma = resultadoSumaTexto // Usa el resultado calculado
                });
            }
            else
            {
                // Edita cliente
                await _dbService.Update(new Resultado
                {
                    Id = _editResultadoId,
                    Numero1 = Entryprimernumero.Text,
                    Numero2 = Entrysegundonumero.Text,
                    Suma = resultadoSumaTexto // Usa el resultado calculado
                });
                _editResultadoId = 0;
            }

            // 5. Limpiar los campos de entrada
            Entryprimernumero.Text = string.Empty;
            Entrysegundonumero.Text = string.Empty;
            // El Labelresultado ya tiene la suma, pero lo limpiaremos para que el usuario pueda ingresar nuevos números.
            Labelresultado.Text = string.Empty;

            // 6. Recargar la lista
            ListView.ItemsSource = await _dbService.GetResultado();
        }
    }
}


