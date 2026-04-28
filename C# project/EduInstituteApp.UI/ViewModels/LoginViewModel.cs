using System.Windows.Input;
using EduInstituteApp.UI.Models;
using EduInstituteApp.UI.Services;

namespace EduInstituteApp.UI.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _error = string.Empty;

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public string Error
        {
            get => _error;
            set { _error = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }

        public User? LoggedInUser { get; private set; }

        public LoginViewModel(AuthService authService)
        {
            _authService = authService;
            LoginCommand = new RelayCommand(_ => Login());
        }

        private void Login()
        {
            Error = string.Empty;
            var user = _authService.Login(Username, Password);
            if (user == null)
            {
                Error = "Invalid credentials";
                return;
            }
            LoggedInUser = user;
        }
    }
}

