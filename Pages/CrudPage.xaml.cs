using BibliotecaB.ViewModels;

namespace BibliotecaB.Pages;

public partial class CrudPage : ContentPage
{
    public CrudPage(LibroCrudViewModel viewModel)
    {
        InitializeComponent();
        // Asignamos el ViewModel inyectado como el BindingContext
        this.BindingContext = viewModel;
    }
}