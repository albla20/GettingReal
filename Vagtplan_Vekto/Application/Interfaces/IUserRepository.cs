using System;
using System.Collections.Generic;
using System.Text;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Application.Interfaces
{
    public interface IUserRepository
    {
        User? GetUser(string username, string password);

        bool UsernameExists(string username);

        void CreateUser(string fullName, string username, string password, string role);
    }
}