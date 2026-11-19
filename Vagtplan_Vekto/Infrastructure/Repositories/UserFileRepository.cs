using System;
using System.IO;
using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Infrastructure.Repositories
{
    public class UserFileRepository : IUserRepository
    {
        private readonly string filePath;

        public UserFileRepository()
        {
            string projectFolder = Path.GetFullPath(
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "..",
                    "..",
                    ".."));

            string dataFolder = Path.Combine(projectFolder, "Data");
            Directory.CreateDirectory(dataFolder);

            filePath = Path.Combine(dataFolder, "users.txt");

            if (!File.Exists(filePath))
            {
                CreateUser(
                    "Standard Medarbejder",
                    "medarbejder",
                    "Vekto123!",
                    "Employee");

                CreateUser(
                    "System Admin",
                    "Admin",
                    "Vekto1234!",
                    "Admin");
            }
        }
        public void CreateUser(string fullName, string username, string password,string role)
        {
            using StreamWriter writer = new StreamWriter(filePath, true);
            writer.WriteLine($"{fullName}|{username}|{password}|{role}");
        }

        public bool UsernameExists(string username)
        {
            using StreamReader reader = new StreamReader(filePath);

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] userData = line.Split('|');

                string? existingUsername = userData.Length >= 4
                        ? userData[1]
                        : userData.Length >= 3
                            ? userData[0]
                            : null;

                if (existingUsername != null && string.Equals(existingUsername, username, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
        public User? GetUser(string username, string password)
        {
            using StreamReader reader =
                new StreamReader(filePath);

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] userData = line.Split('|');

                if (userData.Length < 4)
                {
                    continue;
                }
                string fullName = userData[0];
                string savedUsername = userData[1];
                string savedPassword = userData[2];
                string savedRole = userData[3];

                if (username != savedUsername || password != savedPassword)
                {
                    continue;
                }

                string[] nameParts = fullName.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

                string firstName = nameParts.Length > 0
                    ? nameParts[0]
                    : string.Empty;

                string lastName = nameParts.Length > 1
                    ? string.Join(
                        " ",
                        nameParts,
                        1,
                        nameParts.Length - 1)
                    : string.Empty;

                if (savedRole == "Admin")
                {
                    return new Admin(firstName,lastName,savedUsername,savedPassword);
                }
                return new User(firstName, lastName, savedUsername, savedPassword, savedRole);
            }
            return null;
        }
    }
}