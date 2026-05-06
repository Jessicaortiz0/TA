namespace CalculoIESS;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private async void OnCalcularClicked(object? sender, EventArgs e)
	{
		// Validar que todos los campos estén completos
		if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
			string.IsNullOrWhiteSpace(ApellidoEntry.Text) ||
			string.IsNullOrWhiteSpace(EdadEntry.Text) ||
			string.IsNullOrWhiteSpace(SalarioEntry.Text))
		{
			await DisplayAlert("Error", "Todos los campos deben estar completos.", "OK");
			return;
		}

		// Validar que edad sea un número
		if (!int.TryParse(EdadEntry.Text, out int edad))
		{
			await DisplayAlert("Error", "La edad debe ser un número válido.", "OK");
			return;
		}

		// Validar que salario sea un número
		if (!double.TryParse(SalarioEntry.Text, out double salario))
		{
			await DisplayAlert("Error", "El salario debe ser un número válido.", "OK");
			return;
		}

		// Calcular aporte (9.45%)
		double aporte = salario * 0.0945;

		// Mostrar alerta
		string mensaje = $"Bienvenido {NombreEntry.Text} {ApellidoEntry.Text}\n" +
						 $"Tienes {edad} años\n" +
						 $"Tu aporte mensual es {aporte}";

		await DisplayAlert("Resultado", mensaje, "OK");
	}
}
