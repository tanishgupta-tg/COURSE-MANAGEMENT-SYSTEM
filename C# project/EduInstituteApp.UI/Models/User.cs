using System;
using EduInstituteApp.UI.Enums;

namespace EduInstituteApp.UI.Models
{
    public abstract class User
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; protected set; }

        protected User()
        {
            Id = Guid.NewGuid().ToString();
            FullName = string.Empty;
            Username = string.Empty;
            Password = string.Empty;
        }

        public virtual string GetDisplayName()
        {
            return $"{FullName} ({Role})";
        }
    }
}

