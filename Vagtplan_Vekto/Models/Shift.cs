using System;

namespace Vagtplan_Vekto.Models
{
    public class Shift
    {
        private DateTime date;
        private TimeSpan plannedStart;
        private TimeSpan plannedEnd;
        private User? assignedUser;
        private string note;
        private string employeeName = "";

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

        // gøre datoen tilgængelige
        public DateTime Date => date;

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
        public string GetNote() => note;
    }
}
