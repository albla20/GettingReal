using System;
using System.Collections.Generic;
using System.Text;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Application.Interfaces
{
    public interface IUserRepository
    {
        User? GetUser(string initials, string password);

        bool UsernameExists(string initials);

        void CreateUser(string fullName, string initials, string password, string role, string email, int phonenumber);

        void DeleteUser(string initials);

        IReadOnlyList<User> GetAllUsers();
        void UpdateUser(string originalInitials,string fullName,string initials, string password, string role, string email, int phonenumber);
    }
}