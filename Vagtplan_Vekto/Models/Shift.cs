using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

namespace Vagtplan_Vekto.Models
{
    public class Shift
    {
        private DateTime date;
        private TimeSpan plannedStart;
        private TimeSpan plannedEnd;
        private User? assignedUser;
<<<<<<< HEAD
        private string note; // tilføjet felt til at gemme evt. noter til vagten
        private string employeeName = "";

        private static readonly string FilSti = Path.Combine("Data", "vagter.txt");
        public static List<Shift> AllShifts { get; } = new List<Shift>();

        public string EmployeeName
        {
            get => employeeName;
            set => employeeName = value;
        }

        public string EmployeeNote
        {
            get => note;
            set => note = value;
        }

        public TimeSpan PlannedStart => plannedStart;
        public TimeSpan PlannedEnd => plannedEnd;

=======
        private string note; //tilføjet felt til at gemme evt. noter til vagten
        public static List<Shift> AllShifts { get; private set; } = new List<Shift>();

        //finder den samme Data mappe i projektroden som UserFileRepository bruger
        private static string GetFilSti()
        {
            string projectFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string dataFolder = Path.Combine(projectFolder, "Data");
            Directory.CreateDirectory(dataFolder);
            return Path.Combine(dataFolder, "vagter.json");
        }

        // Properties så XAML og JSON kan læse og gemme felterne i vagtplanen
        public DateTime Date { get => date; set => date = value; }
        public TimeSpan PlannedStart { get => plannedStart; set => plannedStart = value; }
        public TimeSpan PlannedEnd { get => plannedEnd; set => plannedEnd = value; }
        public User? AssignedUser { get => assignedUser; set => assignedUser = value; }
        public string EmployeeName { get; set; } //tilføjet property så medarbejderens navn kan vises på vagtkassen
        public string Note { get => note; set => note = value; }
        public string EmployeeNote { get; set; } = ""; //tilføjet gør det muligt for medarbejderen at skrive en note direkte på vagten i vagtplanen

        //Parameterløs constructor kræves for at JSON kan indlæse vagterne igen ved opstart
        public Shift()
        {
            EmployeeName = "Ikke tildelt";
            note = "";
        }

>>>>>>> 7443abd5a85678e52c0ae8bc0956a5f36f3e5637
        //Tilføjet:valgfri parameter "note" (default = tom streng), så gamle kald stadig virker
        public Shift(
            DateTime date,
            TimeSpan plannedStart,
            TimeSpan plannedEnd,
            string note = "",
<<<<<<< HEAD
            string employeeName = "")
=======
            string employeeName = "Ikke tildelt") //valgfri parameter til medarbejderens navn
>>>>>>> 7443abd5a85678e52c0ae8bc0956a5f36f3e5637
        {
            this.date = date;
            this.plannedStart = plannedStart;
            this.plannedEnd = plannedEnd;
<<<<<<< HEAD
            this.note = note; //Tilføjet:Gemmer noten på vagten
            this.employeeName = employeeName;
            assignedUser = null;
        }

        public static void GemVagter()
        {
            Directory.CreateDirectory("Data");

            var linjer = AllShifts.Select(v =>
                $"{v.employeeName.Replace("|", "/")}|{v.date:yyyy-MM-dd}|{v.plannedStart}|{v.plannedEnd}|{v.note?.Replace("\r", " ").Replace("\n", " ").Replace("|", "/")}"
            );

            File.WriteAllLines(FilSti, linjer);
        }

        public static void IndlæsVagter()
        {
            AllShifts.Clear();
            if (!File.Exists(FilSti)) return;

            foreach (string linje in File.ReadAllLines(FilSti))
            {
                string[] dele = linje.Split('|');
                if (dele.Length < 4) continue;

                AllShifts.Add(new Shift(
                    date: DateTime.Parse(dele[1]),
                    plannedStart: TimeSpan.Parse(dele[2]),
                    plannedEnd: TimeSpan.Parse(dele[3]),
                    note: dele.Length > 4 ? dele[4] : "",
                    employeeName: dele[0]
                ));
            }
=======
            this.note = note; //Gemmer noten på vagten
            EmployeeName = employeeName; //tilføjet gemmer medarbejderens navn på vagten
            assignedUser = null;
        }

        // Gemmer alle vagter til Data\vagter.json
        public static void GemVagter()
        {
            var indstillinger = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(AllShifts, indstillinger);
            File.WriteAllText(GetFilSti(), json);
>>>>>>> 7443abd5a85678e52c0ae8bc0956a5f36f3e5637
        }

        public bool IsAvailable()
        {
            return assignedUser == null;
        }

        public void AssignUser(User user)
        {
            assignedUser = user;
        }

        public void RemoveUser()
        {
            assignedUser = null;
        }

        public ShiftRelease Release(string reason)
        {
            assignedUser = null;
            return new ShiftRelease(this, reason);
        }
        //Indlæser gemte vagter fra Data\vagter.json (hvis filen findes)
        public static void IndlaesVagter()
        {
            string filSti = GetFilSti();
            if (File.Exists(filSti))
            {
                string json = File.ReadAllText(filSti);
                var indlaesteVagter = JsonSerializer.Deserialize<List<Shift>>(json);
                if (indlaesteVagter != null)
                {
                    AllShifts = indlaesteVagter;
                }
            }
        }
        public static void SletVagt(Shift vagt)
        {
            if (AllShifts.Contains(vagt))
            {
                AllShifts.Remove(vagt);
                GemVagter();
            }
        }

        public DateTime GetDate() => date;
        public TimeSpan GetPlannedStart() => plannedStart;
        public TimeSpan GetPlannedEnd() => plannedEnd;
        public User? GetAssignedUser() => assignedUser;
        public string GetEmployeeName() => EmployeeName; //tilføjet getter så vi kan hente medarbejderens navn ud igen
        public string GetNote() => note; //tilføjet Getter så vi kan hente noten ud igen i vagtplanen
    }
}


