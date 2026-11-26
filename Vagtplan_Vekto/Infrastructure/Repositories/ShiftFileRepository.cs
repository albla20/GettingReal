using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Infrastructure.Repositories
{
    public class ShiftFileRepository : IShiftRepository
    {
        private readonly string filePath;

        public ShiftFileRepository()
        {
            string projectFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","..",".."));
            string dataFolder = Path.Combine(projectFolder, "Data");

            Directory.CreateDirectory(dataFolder);
            filePath = Path.Combine(dataFolder, "vagter.txt");
        }

        public IReadOnlyList<Shift> GetAll()
        {
            if (!File.Exists(filePath))
            {
                return new List<Shift>();
            }

            List<Shift> shifts = new List<Shift>();

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split('|');

                if (parts.Length < 4 ||!DateTime.TryParseExact(parts[1],"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out DateTime date) ||
                    !TimeSpan.TryParse(parts[2], out TimeSpan start) ||
                    !TimeSpan.TryParse(parts[3], out TimeSpan end))
                {
                    continue;
                }

                string note = parts.Length > 4 ? parts[4] : string.Empty;
                ShiftStatus? savedStatus = null;

                if (parts.Length > 5)
                {
                    if (!Enum.TryParse<ShiftStatus>(parts[5], true, out ShiftStatus parsedStatus))
                    {
                        continue;
                    }

                    savedStatus = parsedStatus;
                }
                shifts.Add(new Shift(date, start, end, note, parts[0], savedStatus));
            }

            return shifts;
        }

        public void Add(Shift shift)
        {
            List<Shift> shifts = GetAll().ToList();
            shifts.Add(shift);
            SaveAll(shifts);
        }

        public void Delete(Shift shift)
        {
            List<Shift> shifts = GetAll()
                .Where(existing => !IsSameShift(existing, shift))
                .ToList();

            SaveAll(shifts);
        }

        public void SaveAll(IEnumerable<Shift> shifts)
        {
            IEnumerable<string> lines = shifts.Select(shift =>
                $"{Escape(shift.EmployeeName)}|" +
                $"{shift.GetDate():yyyy-MM-dd}|" +
                $"{shift.GetPlannedStart()}|" +
                $"{shift.GetPlannedEnd()}|" +
                $"{Escape(shift.EmployeeNote)}|" +
                $"{shift.Status}");

            File.WriteAllLines(filePath, lines);
        }

        private static bool IsSameShift(Shift first, Shift second)
        {
            return first.GetDate() == second.GetDate() &&
                   first.GetPlannedStart() == second.GetPlannedStart() &&
                   first.GetPlannedEnd() == second.GetPlannedEnd() &&
                   string.Equals(
                       first.EmployeeName,
                       second.EmployeeName,
                       StringComparison.Ordinal) &&
                   string.Equals(
                       first.EmployeeNote,
                       second.EmployeeNote,
                       StringComparison.Ordinal);
        }

        private static string Escape(string value)
        {
            return value
                .Replace("|", "/")
                .Replace("\r", " ")
                .Replace("\n", " ");
        }
    }
}
