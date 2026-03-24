using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Wiki.Views
{
    public partial class DetalleHabilidadWindow : Window
    {
        private string _textoCompleto = "";
        private int _indiceCaracter = 0;
        private DispatcherTimer _timer;

        public DetalleHabilidadWindow(string nombre, string descripcion, string rutaImagen)
        {
            // Envolvemos el inicio en un try-catch para que no muera la app
            try
            {
                InitializeComponent();

                TxtNombre.Text = (nombre ?? "SISTEMA").ToUpper();
                _textoCompleto = descripcion ?? "Sin datos adicionales.";
                TxtDescripcion.Text = "";

                _timer = new DispatcherTimer(DispatcherPriority.Render);
                _timer.Interval = TimeSpan.FromMilliseconds(15);
                _timer.Tick += Timer_Tick;

                this.Loaded += (s, e) =>
                {
                    _timer.Start();
                    // Cargamos la imagen con un pelín de retraso para no bloquear
                    Dispatcher.BeginInvoke(new Action(() => CargarImagen(rutaImagen)), DispatcherPriority.ContextIdle);
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error crítico en ventana: {ex.Message}");
            }
        }

        private void CargarImagen(string nombreImagen)
        {
            try
            {
                // 1. Limpiamos el nombre
                string archivo = System.IO.Path.GetFileName(nombreImagen ?? "siri.png").Trim();

                string rutaFinal = $"pack://application:,,,/Wiki;component/Images/{archivo}";

                System.Diagnostics.Debug.WriteLine($"DEBUG_RUTAS_NUEVO: {rutaFinal}");

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(rutaFinal, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                ImgEnemigo.Source = bitmap;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"FALLO TOTAL: {ex.Message}");
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_indiceCaracter < _textoCompleto.Length)
            {
                TxtDescripcion.Text += _textoCompleto[_indiceCaracter];
                _indiceCaracter++;
            }
            else { _timer.Stop(); }
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e) => this.Close();

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }
    }
}