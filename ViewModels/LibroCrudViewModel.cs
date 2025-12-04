using System;
using System.Threading.Tasks;
using BibliotecaB.Helpers;
using BibliotecaB.Models;
using BibliotecaB.Repositorios;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BibliotecaB.ViewModels
{
    public partial class LibroCrudViewModel : ObservableObject
    {
        private readonly LibroRespository _repository;

    [ObservableProperty]
        private Libro nuevoLibro = new Libro();

        [ObservableProperty]
        private string tituloPagina = "Crear Nuevo Libro";

        public LibroCrudViewModel(LibroRespository repository)
        {
            _repository = repository;
        }

        // ===== Selección de imagen con MediaPicker =====
        [RelayCommand]
        public async Task SeleccionarImagenAsync()
        {
            var result = await MediaPicker.PickPhotoAsync();
            if (result == null) return;

            string? localPath = await ImageHelper.SaveImageLocalAsync(result);
            if (localPath == null) return;

            NuevoLibro.Imagen = localPath;
            OnPropertyChanged(nameof(NuevoLibro));
        }

        // ===== Crear libro =====
        [RelayCommand]
        public async Task CrearLibroAsync()
        {
            if (string.IsNullOrWhiteSpace(NuevoLibro.Titulo) ||
                string.IsNullOrWhiteSpace(NuevoLibro.Autor))
            {
                await Shell.Current.DisplayAlert("Error", "Título y Autor son necesarios.", "OK");
                return;
            }

            // Forzar Id=0 para que EF genere uno nuevo y no choque con la PK existente
            NuevoLibro.Id = 0;

            try
            {
                await _repository.AddAsync(NuevoLibro);
                await Shell.Current.DisplayAlert("Éxito", "Libro creado correctamente.", "OK");

                // Limpiar el formulario para un nuevo registro
                NuevoLibro = new Libro();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"No se pudo crear el libro: {ex.Message}", "OK");
            }
        }
    }

}
