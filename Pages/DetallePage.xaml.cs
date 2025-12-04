using BibliotecaB.ViewModels;

namespace BibliotecaB.Pages;

public partial class DetallePage : ContentPage
{
	public DetallePage(DetalleViewModel viewModel)
	{
		InitializeComponent();
		this.BindingContext = viewModel;
	}
}