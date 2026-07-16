using System;
using System.Collections.Generic;
using System.Linq;
using CongratulationsApp.Data;
using CongratulationsApp.Domain;

namespace CongratulationsApp.Services
{
    public class ReminderService : IReminderService
    {
        private readonly IRepository<PasswordChangeRecord> _repository;

        public ReminderService(IRepository<PasswordChangeRecord> repository)
        {
            _repository = repository;
        }

        public IEnumerable<CategorizedRecord> GetUpcoming(int daysAhead = 7)
        {
            var today = DateTime.Today;
            var futureDate = today.AddDays(daysAhead);

            return _repository.GetAll()
                .Where(r => r.ChangeDate.Date <= futureDate)
                .Select(r => new CategorizedRecord(
                    r,
                    r.ChangeDate.Date < today ? RecordStatus.Overdue :
                    r.ChangeDate.Date == today ? RecordStatus.Today : RecordStatus.Upcoming
                ))
                .OrderBy(r => r.Record.ChangeDate);
        }

        public IEnumerable<PasswordChangeRecord> GetAllSorted()
        {
            return _repository.GetAll().OrderBy(r => r.ChangeDate);
        }

        public void AddRecord(string name, string system, DateTime date)
        {
            var record = new PasswordChangeRecord(name, system, date);
            _repository.Add(record);
        }

        public void UpdateRecord(Guid id, string name, string system, DateTime date)
        {
            var record = _repository.GetById(id);
            if (record != null)
            {
                record.Update(name, system, date);
                _repository.Update(record);
            }
            else throw new KeyNotFoundException("Запись не найдена.");
        }

        public void DeleteRecord(Guid id) => _repository.Delete(id);

        public void SaveChanges() => _repository.Save();
    }
}
