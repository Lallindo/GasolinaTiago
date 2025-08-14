namespace GasolinaApp;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	private void Button_Clicked(object sender, EventArgs e)
	{
		try
		{
			// Etanol rende 70% comparado à gasolina

			double etanol = Convert.ToDouble(txtEtanol.Text);
			double gasolina = Convert.ToDouble(txtGasolina.Text);

			string msg = "";

			if (etanol <= gasolina * 0.7)
			{
				msg = "O etanol está compensando";
			}
			else
			{
				msg = "A gasolina está compensando";
			}

			DisplayAlert("Calculado", msg, "Fechar");
		}
		catch (Exception ex)
		{
			DisplayAlert("Ops", ex.Message, "Fechar");
		}
    }
}
