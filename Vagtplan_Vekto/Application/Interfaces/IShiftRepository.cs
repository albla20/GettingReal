using System.Collections.Generic;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Application.Interfaces
{
    public interface IShiftRepository
    {
        IReadOnlyList<Shift> GetAll();
        void Add(Shift shift);
        void Delete(Shift shift);
        void SaveAll(IEnumerable<Shift> shifts);
    }
}
