using System;
using System.IO;
using System.Windows;
using EduInstituteApp.UI.Services;
using EduInstituteApp.UI.ViewModels;

namespace EduInstituteApp.UI.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _vm;

        public LoginWindow()
        {
            InitializeComponent();
            // Use project folder for Excel file
            var excelService = new ExcelDataService();
            _vm = new LoginViewModel(new AuthService(excelService));
            DataContext = _vm;
        }

        private void OnLoginClick(object sender, RoutedEventArgs e)
        {
            _vm.Password = Pwd.Password;
            _vm.LoginCommand.Execute(null);
            if (_vm.LoggedInUser != null)
            {
                var main = new MainWindow(_vm.LoggedInUser);
                main.Show();
                Close();
            }
        }
    }
}

