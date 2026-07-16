using System;
using System.Linq;
using CongratulationsApp.Services;

namespace CongratulationsApp.UI
{
    public class ConsoleUi
    {
        private readonly IReminderService _service;
        private bool _isRunning = true;

        public ConsoleUi(IReminderService service)
        {
            _service = service;
        }

        public void Run()
        {
            ShowUpcoming(); 

            while (_isRunning)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                ProcessChoice(choice);
            }
        }

        private void ShowUpcoming()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== БЛИЖАЙШИЕ ЗАМЕНЫ ПАРОЛЕЙ (Сегодня и 7 дней вперед) ===\n");
            Console.ResetColor();

            var upcoming = _service.GetUpcoming(7).ToList();

            if (!upcoming.Any())
            {
                Console.WriteLine("Ближайших замен паролей нет. Можно расслабиться!\n");
                return;
            }

            foreach (var item in upcoming)
            {
                SetColorByStatus(item.Status);
                string statusText = item.Status switch
                {
                    RecordStatus.Overdue => "[ПРОСРОЧЕНО] ",
                    RecordStatus.Today => "[СЕГОДНЯ]    ",
                    RecordStatus.Upcoming => "             "
                };
                Console.WriteLine($"{statusText}{item.Record}");
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        private void SetColorByStatus(RecordStatus status)
        {
            Console.ForegroundColor = status switch
            {
                RecordStatus.Overdue => ConsoleColor.Red,
                RecordStatus.Today => ConsoleColor.Yellow,
                _ => ConsoleColor.Green
            };
        }

        private void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1. Показать все записи");
            Console.WriteLine("2. Добавить запись");
            Console.WriteLine("3. Редактировать запись");
            Console.WriteLine("4. Удалить запись");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");
            Console.ResetColor();
        }

        private void ProcessChoice(string choice)
        {
            Console.WriteLine();
            switch (choice)
            {
                case "1": ShowAll(); break;
                case "2": AddRecord(); break;
                case "3": EditRecord(); break;
                case "4": DeleteRecord(); break;
                case "0":
                    _service.SaveChanges();
                    _isRunning = false;
                    break;
                default:
                    Console.WriteLine("Неверный ввод. Попробуйте снова.");
                    break;
            }
            if (_isRunning && choice != "1") 
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
                ShowUpcoming();
            }
        }

        private void ShowAll()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== ПОЛНЫЙ СПИСОК ЗАМЕН ПАРОЛЕЙ ===\n");
            Console.ResetColor();

            var all = _service.GetAllSorted().ToList();
            if (!all.Any()) { Console.WriteLine("Список пуст.\n"); return; }

            foreach (var r in all) Console.WriteLine(r);
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
            Console.Clear();
            ShowUpcoming();
        }

        private void AddRecord()
        {
            Console.WriteLine("--- Добавление новой записи ---");
            Console.Write("Имя человека/сотрудника: ");
            string name = Console.ReadLine();

            Console.Write("Система/Сервис (например: Corporate VPN): ");
            string system = Console.ReadLine();

            Console.Write("Дата замены пароля (гггг-мм-дд): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                _service.AddRecord(name, system, date);
                _service.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Запись успешно добавлена!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: Неверный формат даты.");
                Console.ResetColor();
            }
        }

        private void EditRecord()
        {
            Console.WriteLine("--- Редактирование записи ---");
            var all = _service.GetAllSorted().ToList();
            if (!all.Any()) { Console.WriteLine("Список пуст, нечего редактировать."); return; }

            foreach (var r in all) Console.WriteLine($"ID: {r.Id} | {r}");
            
            Console.Write("\nВведите ID записи для редактирования: ");
            if (Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                var existing = all.FirstOrDefault(r => r.Id == id);
                if (existing == null) { Console.WriteLine("Запись не найдена."); return; }

                Console.WriteLine($"Текущие значения: {existing}");
                Console.Write("Новое имя (Enter, чтобы оставить текущее): ");
                string newName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(newName)) newName = existing.Name;

                Console.Write("Новая система (Enter, чтобы оставить текущую): ");
                string newSystem = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(newSystem)) newSystem = existing.System;

                Console.Write("Новая дата (гггг-мм-дд, Enter, чтобы оставить текущую): ");
                string dateInput = Console.ReadLine();
                DateTime newDate = existing.ChangeDate;
                if (!string.IsNullOrWhiteSpace(dateInput) && !DateTime.TryParse(dateInput, out newDate))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка формата даты. Дата останется прежней.");
                    Console.ResetColor();
                }

                _service.UpdateRecord(id, newName, newSystem, newDate);
                _service.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Запись успешно обновлена!");
                Console.ResetColor();
            }
            else Console.WriteLine("Неверный формат ID.");
        }

        private void DeleteRecord()
        {
            Console.WriteLine("--- Удаление записи ---");
            var all = _service.GetAllSorted().ToList();
            if (!all.Any()) { Console.WriteLine("Список пуст, нечего удалять."); return; }

            foreach (var r in all) Console.WriteLine($"ID: {r.Id} | {r}");

            Console.Write("\nВведите ID записи для удаления: ");
            if (Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                _service.DeleteRecord(id);
                _service.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Запись удалена (если существовала).");
                Console.ResetColor();
            }
            else Console.WriteLine("Неверный формат ID.");
        }
    }
}
