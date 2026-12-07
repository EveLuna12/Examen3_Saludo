namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnSaludarClicked(object sender, EventArgs e)
    {
        string nombre = txtNombre.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(nombre))
        {
            lblResultado.Text = "Escribe tu nombre";
        }
        else
        {
			
            lblResultado.Text = $"Hola, {nombre}";
        }
    }
}