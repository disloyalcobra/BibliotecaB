using BibliotecaB.Pages;

namespace BibliotecaB
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CatalogoPage), typeof(CatalogoPage));
            Routing.RegisterRoute(nameof(CrudPage), typeof(CrudPage));
            Routing.RegisterRoute(nameof(DetallePage), typeof(DetallePage));


            //Routing.RegisterRoute("CrudPage", typeof(CrudPage));
            //Routing.RegisterRoute("CatalogoPage", typeof(CatalogoPage));
            //Routing.RegisterRoute("DetallePage", typeof(DetallePage));
        }
    }
}
