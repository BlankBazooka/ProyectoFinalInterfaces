using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Wiki.Models;
using Wiki.Views;
using System.Linq;
using System.Windows;

namespace Wiki.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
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

            ListaEnemigos = new ObservableCollection<Enemy>
            {
                new Enemy {
                    Name = "RATA_GORDA",
                    ImagePath = "fatrat.png",
                    Abilities = new List<HabilidadEnemigo> {
                        new HabilidadEnemigo { Nombre = "Pulso EMP", DescripcionDetallada = "Descarga eléctrica masiva." }
                    }
                },
                new Enemy {
                    Name = "SIRI FAÇENDO BARRA",
                    ImagePath = "siri.png",
                    Abilities = new List<HabilidadEnemigo> {
                        new HabilidadEnemigo { Nombre = "Inmunidad viscosa", DescripcionDetallada = "Ignora ataques físicos." }
                    }
                },
                new Enemy {
                    Name = "JUJER",
                    ImagePath = "jujer.png",
                    Abilities = new List<HabilidadEnemigo> {
                        new HabilidadEnemigo { Nombre = "Sobrecarga", DescripcionDetallada = "Inyecta código malicioso en el rival." }
                    }
                }
            };
        }

        private void AbrirDetalleHabilidad(HabilidadEnemigo habilidadSeleccionada)
        {
            if (habilidadSeleccionada == null) return;

            var enemigoPropietario = ListaEnemigos.FirstOrDefault(e => e.Abilities.Contains(habilidadSeleccionada));
            string imagenAUsar = enemigoPropietario?.ImagePath ?? "siri.png";

            var ventanaDetalle = new DetalleHabilidadWindow(
                habilidadSeleccionada.Nombre,
                habilidadSeleccionada.DescripcionDetallada,
                imagenAUsar);

            ventanaDetalle.Owner = Application.Current.MainWindow;
            ventanaDetalle.ShowDialog();
        }
    }
}