
using System;
using System.IO;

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
