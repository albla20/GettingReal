using System;
using System.IO;
using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Models;
using System.Collections.Generic;

namespace Vagtplan_Vekto.Infrastructure.Repositories
{
    public class UserFileRepository : IUserRepository
    {
        private readonly string filePath;

        public UserFileRepository()
        {
            string projectFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","..",".."));
            string dataFolder = Path.Combine(projectFolder, "Data");
            Directory.CreateDirectory(dataFolder);

            filePath = Path.Combine(dataFolder, "users.txt");

            if (!File.Exists(filePath))
            {
                CreateUser("Standard Medarbejder", "medarbejder", "Vekto123!", "Employee", "medarbejder@email.dk", 12345678);
                CreateUser("System Admin","Admin","Vekto1234!","Admin", "Admin@email.dk", 12345678);
                CreateUser("Peter Pedal", "Peter", "vekto", "Admin", "Peterpedal@email.dk", 12345678);
            }
        }
        public void CreateUser(string fullName, string initials, string password,string role, string email, int phonenumber)
        {
            using StreamWriter writer = new StreamWriter(filePath, true);
            writer.WriteLine($"{fullName}|{initials}|{password}|{role}|{email}|{phonenumber}");
        }

        public void DeleteUser(string initials)
        {
            string[] lines = File.ReadAllLines(filePath);
            List<string> updatedLines = new List<string>();

            foreach (string line in lines)
            {
                string[] userData = line.Split('|');
                if (userData.Length >= 2 && string.Equals(userData[1], initials, StringComparison.OrdinalIgnoreCase));
                {
                    continue;
                }
                updatedLines.Add(line);
            }

            File.WriteAllLines(filePath, updatedLines);
        }

        public IReadOnlyList<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            foreach (string line in File.ReadAllLines(filePath))
            {
                User? user = ParseUser(line);

                if (user != null)
                {
                    users.Add(user);
                }
            }
            return users;
        }
        public void UpdateUser(string originalInitials,string fullName,string initials,string password,string role,string email,int phonenumber)
        {
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 0; i < lines.Length; i++)
            {
                string[] userData = lines[i].Split('|');

                if (userData.Length >= 2 &&
                    string.Equals(
                        userData[1],
                        originalInitials,
                        StringComparison.OrdinalIgnoreCase))
                {
                    lines[i] =
                        $"{fullName}|{initials}|{password}|{role}|{email}|{phonenumber}";
                    break;
                }
            }
            File.WriteAllLines(filePath, lines);
        }


        public bool UsernameExists(string initials)
        {
            using StreamReader reader = new StreamReader(filePath);

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] userData = line.Split('|');

                string? existingInitials = userData.Length >= 4
                        ? userData[1]
                        : userData.Length >= 3
                            ? userData[0]
                            : null;

                if (existingInitials != null && string.Equals(existingInitials, initials, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
        public User? GetUser(string initials, string password)
        {
            foreach (string line in File.ReadAllLines(filePath))
            {
                User? user = ParseUser(line);

                if (user != null &&
                    user.GetInitials() == initials &&
                    user.GetPassword() == password)
                {
                    return user;
                }
            }
            return null;
        }

        private User? ParseUser(string line)
        {
            string[] userData = line.Split('|');

            if (userData.Length < 4)
            {
                return null;
            }
            string fullName = userData[0];
            string savedInitials = userData[1];
            string savedPassword = userData[2];
            string savedRole = userData[3];

            string savedEmail =
                userData.Length > 4
                    ? userData[4]
                    : string.Empty;

            int savedPhonenumber =
                userData.Length > 5 &&
                int.TryParse(userData[5], out int phone)
                    ? phone
                    : 0;

            string[] nameParts = fullName.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            string firstName = nameParts.Length > 0
                ? nameParts[0]
                : string.Empty;

            string lastName = nameParts.Length > 1
                ? string.Join(" ", nameParts, 1, nameParts.Length - 1)
                : string.Empty;

            if (savedRole == "Admin")
            {
                return new Admin(firstName,lastName,savedInitials,savedPassword,savedEmail,savedPhonenumber);
            }
            return new User(firstName,lastName,savedInitials,savedPassword,savedRole,savedEmail,savedPhonenumber);
        }
    }
}