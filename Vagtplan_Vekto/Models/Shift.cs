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
        private ShiftStatus status;

        public string EmployeeName
        {
            get => employeeName;
            set => employeeName = value;
        }
        public ShiftStatus Status => status;

        public string DisplayName => status == ShiftStatus.Available ? "Ledig" : employeeName;

        public string EmployeeNote
        {
            get => note;
            set => note = value;
        }

        public TimeSpan PlannedStart => plannedStart;
        public TimeSpan PlannedEnd => plannedEnd;

        public Shift(DateTime date,TimeSpan plannedStart,TimeSpan plannedEnd,string note = "",
        string employeeName = "", ShiftStatus? savedStatus = null)
        {
            this.date = date;
            this.plannedStart = plannedStart;
            this.plannedEnd = plannedEnd;
            this.note = note; //Tilføjet:Gemmer noten på vagten
            this.employeeName = employeeName;

            status = savedStatus ??
            (string.IsNullOrWhiteSpace(employeeName) ||
            string.Equals(employeeName, "Ikke tildelt", StringComparison.OrdinalIgnoreCase)
            ? ShiftStatus.Available
            : ShiftStatus.Assigned);
            assignedUser = null;
        }

        public bool IsAvailable()
        {
            return status == ShiftStatus.Available;
        }

        public void AssignUser(User user)
        {
            assignedUser = user;
            employeeName = user.FullName;
            status = ShiftStatus.Assigned;
        }

        public void RemoveUser()
        {
            assignedUser = null;
            employeeName = string.Empty;
            status = ShiftStatus.Available;
        }

        public void MarkAvailable()
        {
            RemoveUser();
        }

        public ShiftRelease Release(string reason)
        {
            MarkAvailable();
            return new ShiftRelease(this, reason);
        }

        public DateTime GetDate() => date;
        public TimeSpan GetPlannedStart() => plannedStart;
        public TimeSpan GetPlannedEnd() => plannedEnd;
        public User? GetAssignedUser() => assignedUser;
        public string GetNote() => note;
    }
}
