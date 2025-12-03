
using Ragnar.Models;

namespace Ragnar.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _statusMessage = string.Empty;
        private bool _isLoggedIn = false;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        // Nota: Password se actualiza desde PasswordBox (code-behind) para evitar binding inseguro
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsLoggedIn
        {
            get => _isLoggedIn;
            set
            {
                if (SetProperty(ref _isLoggedIn, value))
                {
                    // Forzar reevaluación de comandos
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public System.Windows.Input.ICommand LoginCommand { get; }
        public System.Windows.Input.ICommand LogoutCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(_ => Login(), _ => CanLogin());
            LogoutCommand = new RelayCommand(_ => Logout(), _ => IsLoggedIn);
        }

        private bool CanLogin() =>
            !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

        private void Login()
        {
            // Simulación de autenticación (reemplaza por tu servicio real)
            // Usuario: admin / Pass: 1234
            if (Username.Trim() == "admin" && Password == "1234")
            {
                IsLoggedIn = true;
                StatusMessage = $"Bienvenido, {Username}.";
                // Limpia el password en memoria (buena práctica)
                Password = string.Empty;
            }
            else
            {
                StatusMessage = "Credenciales inválidas.";
            }
        }

        private void Logout()
        {
            IsLoggedIn = false;
            Username = string.Empty;
            Password = string.Empty;
            StatusMessage = "Sesión cerrada.";
        }
    }
}




