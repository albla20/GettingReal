using System;
using System.IO;

namespace Vagtplan_Vekto.Models
{
    public class User
    {
        private string firstName;
        private string lastName;
        private string initials;
        private string password;
        private string role;
        private int phonenumber;
        private string email;

        public User(
            string firstName,
            string lastName,
            string initials,
            string password,
            string role,
            int phonenumber,
            string email)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.initials = initials;
            this.password = password;
            this.role = role;
            this.phonenumber = phonenumber;
            this.email = email;
        }

        public string GetFirstName()
        {
            return firstName;
        }

        public string GetLastName()
        {
            return lastName;
        }

        public string GetInitials()
        {
            return initials;
        }

        public string GetRole()
        {
            return role;
        }

        public int GetPhonenumber()
        {
            return phonenumber;
        }

        public string GetEmail()
        {
            return email;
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