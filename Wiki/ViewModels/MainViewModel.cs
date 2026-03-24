using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Wiki.Models;
using Wiki.Views;
using System.Linq;
using System.Windows;
using Wiki.Services;

namespace Wiki.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public string UsuarioConectado => $"SUJETO: {UserSession.Username.ToUpper()} [NIVEL {UserSession.Nivel}]";
        private readonly ApiService _apiService = new ApiService();

        private string _descripcionJuego;
        public string DescripcionJuego
        {
            get => _descripcionJuego;
            set => SetProperty(ref _descripcionJuego, value);
        }

        public IRelayCommand<HabilidadEnemigo> AbrirDetalleHabilidadCommand { get; }
        public ObservableCollection<Enemy> ListaEnemigos { get; set; }

        public MainViewModel()
        {
            DescripcionJuego = "CONEXIÓN ESTABLECIDA...";
            AbrirDetalleHabilidadCommand = new RelayCommand<HabilidadEnemigo>(AbrirDetalleHabilidad);

            ListaEnemigos = new ObservableCollection<Enemy>();
            CargarEnemigos();
        }

        private async void CargarEnemigos()
        {
            var enemigosApi = await _apiService.GetBestiarioAsync();
            if (enemigosApi != null)
            {
                ListaEnemigos.Clear();
                foreach (var e in enemigosApi)
                {
                    ListaEnemigos.Add(e);
                }
                System.Diagnostics.Debug.WriteLine($"CARGADOS: {ListaEnemigos.Count} ENEMIGOS");
            }
        }

        private void AbrirDetalleHabilidad(HabilidadEnemigo habilidadSeleccionada)
        {
            if (habilidadSeleccionada == null) return;

            var enemigoPropietario = ListaEnemigos.FirstOrDefault(e =>
                e.Abilities != null &&
                e.Abilities.Any(a => a.Nombre == habilidadSeleccionada.Nombre));

            string imagenAUsar = "siri.png";

            if (enemigoPropietario != null && !string.IsNullOrEmpty(enemigoPropietario.ImagePath))
            {
                imagenAUsar = System.IO.Path.GetFileName(enemigoPropietario.ImagePath);
            }

            System.Diagnostics.Debug.WriteLine($"VIEWMODEL_ENVIO: Enviando a ventana -> {imagenAUsar}");

            var ventanaDetalle = new DetalleHabilidadWindow(
                habilidadSeleccionada.Nombre,
                habilidadSeleccionada.DescripcionDetallada ?? "Sin datos.",
                imagenAUsar);

            if (Application.Current.MainWindow != null && Application.Current.MainWindow.IsVisible)
            {
                ventanaDetalle.Owner = Application.Current.MainWindow;
            }

            ventanaDetalle.ShowDialog();
        }
    }
}