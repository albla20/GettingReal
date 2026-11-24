using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Vagtplan_Vekto.Models
{
    public class Shift
    {
        private DateTime date;
        private TimeSpan plannedStart;
        private TimeSpan plannedEnd;
        private User? assignedUser;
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

        //Tilføjet:valgfri parameter "note" (default = tom streng), så gamle kald stadig virker
        public Shift(
            DateTime date,
            TimeSpan plannedStart,
            TimeSpan plannedEnd,
            string note = "",
            string employeeName = "")
        {
            this.date = date;
            this.plannedStart = plannedStart;
            this.plannedEnd = plannedEnd;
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

        public DateTime GetDate() => date;
        public TimeSpan GetPlannedStart() => plannedStart;
        public TimeSpan GetPlannedEnd() => plannedEnd;
        public User? GetAssignedUser() => assignedUser;
        public string GetNote() => note; //Tilføjet: Getter så vi kan hente noten ud igen i vagtplanen
    }
}
