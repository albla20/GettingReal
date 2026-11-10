
using System;
using System.IO;

namespace VektoWorkshop.Services
{
    public class UserFileService
    {
        private readonly string filePath;

        public UserFileService()
        {
            // Find mappen, hvor brugerdata skal gemmes
            string folder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "VektoWorkshop");

            // Opret mappen, hvis den ikke findes
            Directory.CreateDirectory(folder);

            // Filen, hvor brugerne gemmes
            filePath = Path.Combine(folder, "users.txt");

            // Opret en testbruger, hvis filen ikke findes
            if (!File.Exists(filePath))
            {
                CreateUser("medarbejder", "Vekto123!");
            }
        }

        // Gem en ny bruger i tekstfilen
        public void CreateUser(string username, string password)
        {
            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine(username + "|" + password);
            }
        }

        // Kontroller brugernavn og password
        public bool ValidateLogin(string username, string password)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string? line;

                // Læs en linje ad gangen
                while ((line = reader.ReadLine()) != null)
                {
                    // Del brugernavn og password op
                    string[] userData = line.Split('|');

                    if (userData.Length == 2)
                    {
                        string savedUsername = userData[0];
                        string savedPassword = userData[1];

                        // Kontroller om oplysningerne passer
                        if (username == savedUsername &&
                            password == savedPassword)
                        {
                            return true;
                        }
                    }
                }
            }

            // Ingen bruger med de oplysninger blev fundet
            return false;
        }
    }
}
