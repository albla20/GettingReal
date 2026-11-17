using System;
using System.IO;

namespace Vagtplan_Vekto.Models
{
    public class User
    {
        private string firstName;
        private string lastName;
        private string username;
        private string password;
        private string role;

        public User(
            string firstName,
            string lastName,
            string username,
            string password,
            string role)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.username = username;
            this.password = password;
            this.role = role;
        }

        public string GetFirstName()
        {
            return firstName;
        }

        public string GetLastName()
        {
            return lastName;
        }

        public string GetUsername()
        {
            return username;
        }

        public string GetRole()
        {
            return role;
        }

        public void LogIn()
        {
            // Login bliver kontrolleret af UserFileService.
        }

        public void LogOut()
        {
            // Logout håndteres af UI'et.
        }

        public bool IsAdmin()
        {
            return role == "Admin";
        }
    }
}