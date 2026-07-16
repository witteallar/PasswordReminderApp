using System;
using System.Collections.Generic;
using CongratulationsApp.Domain;

namespace CongratulationsApp.Services
{
    public interface IReminderService
    {
        IEnumerable<CategorizedRecord> GetUpcoming(int daysAhead = 7);
        IEnumerable<PasswordChangeRecord> GetAllSorted();
        void AddRecord(string name, string system, DateTime date);
        void UpdateRecord(Guid id, string name, string system, DateTime date);
        void DeleteRecord(Guid id);
        void SaveChanges();
    }
}
