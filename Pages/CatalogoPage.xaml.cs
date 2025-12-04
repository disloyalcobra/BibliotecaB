using BibliotecaB.ViewModels;

namespace BibliotecaB.Pages;

public partial class CatalogoPage : ContentPage
{
    private readonly CatalogoViewModel _viewModel;
	public CatalogoPage(CatalogoViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.CargarLibrosCommand.CanExecute(null))
            await _viewModel.CargarLibrosAsync();
    }
}