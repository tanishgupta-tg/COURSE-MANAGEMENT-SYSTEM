using System.Collections.Generic;
using System.Linq;
using EduInstituteApp.UI.Models;

namespace EduInstituteApp.UI.Services
{
    public class AuthService
    {
        private readonly ExcelDataService _excelService;
        private List<User> _users = new List<User>();

        public AuthService(ExcelDataService excelService)
        {
            _excelService = excelService;
            LoadUsers();
        }

        private void LoadUsers()
        {
            _users = _excelService.LoadUsers();
        }

        public User? Login(string username, string password)
        {
            // Reload users from Excel in case they were updated
            LoadUsers();
            return _users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public IEnumerable<User> GetAllUsers()
        {
            LoadUsers();
            return _users;
        }
    }
}

