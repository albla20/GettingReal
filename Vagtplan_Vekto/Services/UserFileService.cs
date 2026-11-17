using System;
using System.IO;
using Vagtplan_Vekto.Models;

namespace VektoWorkshop.Services
{
    public class UserFileService
    {
        private readonly string filePath;

        public UserFileService()
        {
            string projectFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..","..",".."));

            // Find mappen, hvor brugerdata skal gemmes
            string dataFolder = Path.Combine(projectFolder, "Data");

            // Opret mappen, hvis den ikke findes
            Directory.CreateDirectory(dataFolder);

            // Filen, hvor brugerne gemmes
            filePath = Path.Combine(dataFolder, "users.txt");

            // Opret en testbruger, hvis filen ikke findes
            if (!File.Exists(filePath))
            {
                CreateUser("Standard Medarbejder", "medarbejder", "Vekto123!", "Employee");
                CreateUser("System Admin", "Admin", "Vekto1234!", "Admin");
            }
        }

        // Gem en ny bruger i tekstfilen
        public void CreateUser(string fullName, string username, string password, string role)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine($"{fullName}|{username}|{password}|{role}");
            }
        }
        public bool TryCreateEmployee(string fullName, string username, string password, out string errorMessage)
        {
            fullName = fullName.Trim();
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Alle felter er påkrævet.";
                return false;
            }
            if (UsernameExists(username))
            {
                errorMessage = "Brugernavn findes allerede.";
                return false;
            }
            CreateUser(fullName, username, password, "Employee");
            errorMessage = string.Empty;
            return true;
        }
        // Kontroller brugernavn og password
        public bool ValidateLogin(string username, string password, out string role)
        {
            role = string.Empty;

            using (StreamReader reader = new StreamReader(filePath))
            {
                string? line;

                // Læs en linje ad gangen
                while ((line = reader.ReadLine()) != null)
                {
                    // Del brugernavn og password op
                    string[] userData = line.Split('|');

                    string savedUsername;
                    string savedPassword;
                    string savedRole;

                    if (userData.Length >= 4)
                    {
                        savedUsername = userData[1];
                        savedPassword = userData[2];
                        savedRole = userData[3];
                    }
                    else if (userData.Length >= 3)
                    {
                        savedUsername = userData[0];
                        savedPassword = userData[1];
                        savedRole = userData[2];
                    }
                    else
                    {
                        continue;
                    }

                        // Kontroller om oplysningerne passer
                        if (username == savedUsername && password == savedPassword)
                        {
                            role = savedRole;
                            return true;
                        }
                    }
                    
                    return false;
                }
            }
        private bool UsernameExists(string username)
        {
            using StreamReader reader = new StreamReader(filePath);
            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] userData = line.Split('|');
                string? existingUsername = userData.Length >= 4 ? userData[1]
                                         : userData.Length >= 3 ? userData[0]
                                         : null;

                if (existingUsername != null &&
                    string.Equals(existingUsername, username, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            // Ingen bruger med de oplysninger blev fundet
            return false;
        }

        public User? GetUser(string username, string password)
        {
            using StreamReader reader = new StreamReader(filePath);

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

                if (username != savedUsername ||
                    password != savedPassword)
                {
                    continue;
                }

                string[] nameParts =
                    fullName.Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries);

                string firstName =
                    nameParts.Length > 0
                        ? nameParts[0]
                        : string.Empty;

                string lastName =
                    nameParts.Length > 1
                        ? string.Join(
                            " ",
                            nameParts, 1, nameParts.Length - 1)
                        : string.Empty;

                if (savedRole == "Admin")
                {
                    return new Admin(
                        firstName,
                        lastName,
                        savedUsername,
                        savedPassword);
                }

                return new User(
                    firstName,
                    lastName,
                    savedUsername,
                    savedPassword,
                    savedRole);
            }

            return null;
        }
    }
}
