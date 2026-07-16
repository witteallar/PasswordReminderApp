using System;

namespace CongratulationsApp.Domain
{
    public class PasswordChangeRecord
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string System { get; private set; } 
        public DateTime ChangeDate { get; private set; }

        public PasswordChangeRecord(string name, string system, DateTime changeDate)
        {
            Id = Guid.NewGuid();
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Имя не может быть пустым", nameof(name)) : name;
            System = system ?? string.Empty;
            ChangeDate = changeDate;
        }

        public void Update(string name, string system, DateTime changeDate)
        {
            if (!string.IsNullOrWhiteSpace(name)) Name = name;
            if (system != null) System = system;
            ChangeDate = changeDate;
        }

        public override string ToString() => $"{Name} ({System}) - {ChangeDate:dd.MM.yyyy}";
    }
}
