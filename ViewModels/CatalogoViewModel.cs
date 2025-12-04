using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaB.Models;
using BibliotecaB.Repositorios;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace BibliotecaB.ViewModels
{
    public partial class CatalogoViewModel : ObservableObject
    {

        [ObservableProperty]
        private ObservableCollection<Libro> libros = new();

        [ObservableProperty]
        private string criterioOrdenamiento = "Titulo";

        [ObservableProperty]
        private Libro libroSeleccionado;

        private readonly LibroRespository _repository;

        public CatalogoViewModel(LibroRespository repository)
        {
            _repository = repository;
            CargarLibrosAsync();
        }

        [RelayCommand]
        public async Task CargarLibrosAsync()
        {
            var librosCargados = await _repository.GetAllAsync();
            Libros.Clear();
            foreach (var libro in librosCargados)
            {
                Libros.Add(libro);
            }
            OrdenarLibros();
        }


        public void OrdenarLibros()
        {
            if (libros == null || libros.Count == 0)
                return;

            IEnumerable<Libro> librosOrdenados;
            switch (CriterioOrdenamiento)
            {
                case "Genero":
                    librosOrdenados = Libros.OrderBy(l => l.Genero).ToList();
                    break;
                case "Editorial":
                    librosOrdenados = Libros.OrderBy(l => l.Editorial).ToList();
                    break;
                case "Autor":
                    librosOrdenados = Libros.OrderBy(l => l.Autor).ToList();
                    break;
                case "Titulo":
                default:
                    librosOrdenados = Libros.OrderBy(l => l.Titulo).ToList();
                    break;
            }

            Libros = new ObservableCollection<Libro>(librosOrdenados);
        }
        [RelayCommand]
        public void CambiarOrdenamiento(string nuevoCriterio)
        {
            // Asigna el nuevo criterio y llama al método de ordenamiento.
            // Esto se ejecutará cuando el usuario seleccione una opción diferente en la UI.
            CriterioOrdenamiento = nuevoCriterio;
            OrdenarLibros();
        }

        // Comentario: Comando que se dispara cuando un libro es seleccionado en la lista.
        // Su objetivo es navegar a la página de detalle del libro.
        [RelayCommand]
        public async Task VerDetalle(Libro libro)
        {
            // Verifica si se recibió un libro.
            if (libro == null)
                return;

            // Lógica de navegación: Navega a la página de DetallePage, pasando el ID del libro
            // El formato de QueryProperty en MAUI es: "DetallePage?id=123"
            await Shell.Current.GoToAsync($"DetallePage?LibroId={libro.Id}");

            // Opcional: Deseleccionar el libro en la lista después de navegar
            LibroSeleccionado = null;
        }
        [RelayCommand]
        public async Task NavegarACrud()
        {
            // Usamos la ruta "LibroCrudPage" para ir a la página de creación (sin pasar ID)
            await Shell.Current.GoToAsync("//CrudPage");
        }

    }
   
}
