using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading; // Necesario para el efecto de texto

namespace Wiki.Views
{
    public partial class DetalleHabilidadWindow : Window
    {
        private string _textoCompleto;
        private int _indiceCaracter = 0;
        private DispatcherTimer _timer;

        public DetalleHabilidadWindow(string nombre, string descripcion, string rutaImagen)
        {
            InitializeComponent();

            // 1. Configurar Título
            TxtNombre.Text = nombre.ToUpper();

            // 2. Preparar el efecto de escritura (Typewriter)
            _textoCompleto = descripcion;
            TxtDescripcion.Text = ""; // Empezamos con el cuadro vacío

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(20); // Velocidad de escritura
            _timer.Tick += Timer_Tick;
            _timer.Start();

            // 3. Cargar Imagen Dinámica con Protección
            CargarImagen(rutaImagen);
        }

        private void CargarImagen(string nombreImagen)
        {
            if (string.IsNullOrWhiteSpace(nombreImagen)) return;

            try
            {
                // Limpiamos el nombre por si trae espacios
                string archivo = nombreImagen.Trim().TrimStart('/');

                // Construimos la ruta manual: carpeta + nombre
                // El formato pack:// es el más robusto para recursos internos
                string rutaCompleta = $"pack://application:,,,/Images/{archivo}";

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(rutaCompleta, UriKind.Absolute);
                bitmap.EndInit();

                ImgEnemigo.Source = bitmap;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error cargando imagen: {ex.Message}");

                try
                {
                    ImgEnemigo.Source = new BitmapImage(new Uri("pack://application:,,,/images/siri.png", UriKind.Absolute));
                }
                catch
                {
                }
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_indiceCaracter < _textoCompleto.Length)
            {
                TxtDescripcion.Text += _textoCompleto[_indiceCaracter];
                _indiceCaracter++;
            }
            else
            {
                _timer.Stop();
            }
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
    }
}