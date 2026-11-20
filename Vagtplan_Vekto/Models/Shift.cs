using System;
using System.Collections.Generic;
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
        public static List<Shift> AllShifts { get; } = new List<Shift>();
        //Tilføjet:valgfri parameter "note" (default = tom streng), så gamle kald stadig virker
        public Shift(
            DateTime date,
            TimeSpan plannedStart,
            TimeSpan plannedEnd,
            string note = "")
        {
            this.date = date;
            this.plannedStart = plannedStart;
            this.plannedEnd = plannedEnd;
            this.note = note; //Tilføjet:Gemmer noten på vagten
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
        public string GetNote() => note; //Tilføjet: Getter så vi kan hente noten ud igen i vagtplanen
    }
}
