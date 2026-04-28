using EduInstituteApp.UI.Enums;

namespace EduInstituteApp.UI.Models
{
    public class Admin : User
    {
        public Admin()
        {
            Role = UserRole.Admin;
        }
    }
}

