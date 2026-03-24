using System.Windows;
using System.Windows.Media;
using Wiki.Services;

namespace Wiki.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private async void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                ShowMessage("ERROR: CAMPOS VACÍOS", true);
                return;
            }

            if (txtPassword.Password != txtConfirmPassword.Password)
            {
                ShowMessage("ERROR: LAS CONTRASEÑAS NO COINCIDEN", true);
                return;
            }

            btnRegister.IsEnabled = false;
            ShowMessage("PROCESANDO REGISTRO...", false);

            bool success = await _apiService.RegisterAsync(txtUsername.Text, txtPassword.Password);

            if (success)
            {
                MessageBox.Show("Sujeto registrado con éxito en la base de datos.", "SISTEMA");
                this.Close(); // Cerramos y volvemos al Login que está detrás
            }
            else
            {
                ShowMessage("ERROR: EL USUARIO YA EXISTE O FALLO DE RED", true);
                btnRegister.IsEnabled = true;
            }
        }

        private void ShowMessage(string msg, bool isError)
        {
            lblMessage.Text = msg;
            lblMessage.Foreground = isError ? Brushes.Red : Brushes.LimeGreen;
            lblMessage.Visibility = Visibility.Visible;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}