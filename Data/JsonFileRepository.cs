using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using CongratulationsApp.Domain;

namespace CongratulationsApp.Data
{
    public class JsonFileRepository : IRepository<PasswordChangeRecord>
    {
        private readonly string _filePath;
        private List<PasswordChangeRecord> _inMemoryStore;

        public JsonFileRepository(string filePath = "data.json")
        {
            _filePath = filePath;
            _inMemoryStore = LoadData();
        }

        public IEnumerable<PasswordChangeRecord> GetAll() => _inMemoryStore.ToList();

        public PasswordChangeRecord GetById(Guid id) => _inMemoryStore.FirstOrDefault(r => r.Id == id);

        public void Add(PasswordChangeRecord item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            _inMemoryStore.Add(item);
        }

        public void Update(PasswordChangeRecord item)
        {
            var existing = GetById(item.Id);
            if (existing != null)
            {
                var index = _inMemoryStore.IndexOf(existing);
                _inMemoryStore[index] = item;
            }
        }

        public void Delete(Guid id) => _inMemoryStore.RemoveAll(r => r.Id == id);

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_inMemoryStore, options);
            File.WriteAllText(_filePath, json);
        }

        private List<PasswordChangeRecord> LoadData()
        {
            if (!File.Exists(_filePath)) return new List<PasswordChangeRecord>();
            
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<PasswordChangeRecord>>(json) ?? new List<PasswordChangeRecord>();
        }
    }
}
