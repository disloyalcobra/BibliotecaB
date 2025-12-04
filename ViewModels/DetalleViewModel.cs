using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaB.Helpers;
using BibliotecaB.Models;
using BibliotecaB.Repositorios;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BibliotecaB.ViewModels
{
    [QueryProperty(nameof(LibroId), "LibroId")]
    public partial class DetalleViewModel : ObservableObject
    {
        private readonly LibroRespository _repository;

        [ObservableProperty]
        private string libroId;

        [ObservableProperty]
        private Libro libro;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TextoBotonEditar))]
        private bool estaEditando = false;

        public string TextoBotonEditar => EstaEditando ? "Guardar Cambios" : "Editar";

        public DetalleViewModel(LibroRespository repository)
        {
            _repository = repository;
        }

        partial void OnLibroIdChanged(string oldValue,string newValue)
        {
            if (int.TryParse(newValue, out int id))
                CargarLibro(id);
        }

        private async Task CargarLibro(int id)
        {
            Libro = await _repository.GetByIdAsync(id);
        }

        // ====== EDITAR DATOS ======
        [RelayCommand]
        public async Task ToggleEdicionAsync()
        {
            if (EstaEditando) // Si el modo de edición está activo, intentamos GUARDAR
            {
                if (Libro == null || string.IsNullOrWhiteSpace(Libro.Titulo) || string.IsNullOrWhiteSpace(Libro.Autor))
                {
                    await Shell.Current.DisplayAlert("Error", "Título y Autor son obligatorios.", "Ok");
                    return;
                }

                try
                {
                    await _repository.UpdateAsync(Libro);
                    await Shell.Current.DisplayAlert("Éxito", "Libro actualizado", "Ok");
                    EstaEditando = false; // Desactiva el modo de edición (vuelve a modo de vista)
                }
                catch (Exception ex)
                {
                    // Manejo de errores en caso de fallo de actualización
                    await Shell.Current.DisplayAlert("Error al Guardar", $"No se pudo actualizar el libro: {ex.Message}", "Ok");
                }
            }
            else // Si el modo de edición está inactivo, lo ACTIVAMOS
            {
                EstaEditando = true;
            }
        }

        // ====== MEDIA PICKER (Solo accesible en modo de edición) ======
        [RelayCommand]
        public async Task CambiarImagenAsync()
        {
            var result = await MediaPicker.PickPhotoAsync();
            if (result == null) return;

            string? localPath = await ImageHelper.SaveImageLocalAsync(result);
            if (localPath == null) return;

            Libro.Imagen = localPath;
            // Notificar que la propiedad Libro ha cambiado (para actualizar la imagen)
            OnPropertyChanged(nameof(Libro));
        }

        // ====== ELIMINAR ======
        [RelayCommand]
        public async Task EliminarLibroAsync()
        {
            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar",
                $"¿Eliminar '{Libro.Titulo}'?",
                "Sí", "No");

            if (!confirmar) return;

            await _repository.DeleteAsync(Libro);
            await Shell.Current.GoToAsync("..");
        }
    }
}
