using System;
using System.Windows;
using Wiki.Models;
using Wiki.Services;

namespace Wiki.Views
{
    public partial class LoginWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            btnLogin.IsEnabled = false;
            lblError.Visibility = Visibility.Collapsed;

            try
            {
                var userApi = await _apiService.LoginAsync(txtUsername.Text, txtPassword.Password);

                if (userApi != null)
                {
                    UserSession.UsuarioId = userApi.Id;
                    UserSession.Username = userApi.Username;
                    UserSession.Nivel = userApi.Nivel;

                    MainWindow wiki = new MainWindow();
                    wiki.Show();
                    this.Close();
                }
                else
                {
                    lblError.Visibility = Visibility.Visible;
                    btnLogin.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de red: " + ex.Message);
                btnLogin.IsEnabled = true;
            }
        }

        private void btnGoToRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow regWindow = new RegisterWindow();
            regWindow.Owner = this;
            regWindow.ShowDialog();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}