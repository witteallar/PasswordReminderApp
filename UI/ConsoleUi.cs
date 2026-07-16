using System;
using System.Linq;
using CongratulationsApp.Domain;
using CongratulationsApp.Services;

namespace CongratulationsApp.UI
{
    public class ConsoleUi
    {
        private readonly IReminderService _service;
        private readonly IPasswordGenerator _passwordGenerator;
        private bool _isRunning = true;

        // Обновленный конструктор: теперь принимает и сервис напоминаний, и генератор
        public ConsoleUi(IReminderService service, IPasswordGenerator passwordGenerator)
        {
            _service = service;
            _passwordGenerator = passwordGenerator;
        }

        public void Run()
        {
            while (_isRunning)
            {
                ShowUpcoming();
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
            Console.WriteLine("5. Сгенерировать новый пароль");
            Console.WriteLine("0. Выход");
            Console.Write("Ваш выбор: ");
            Console.ResetColor();
        }

        private void ProcessChoice(string choice)
        {
            switch (choice)
            {
                case "1": ShowAll(); break;
                case "2": AddRecord(); break;
                case "3": EditRecord(); break;
                case "4": DeleteRecord(); break;
                case "5": GeneratePasswordMenu(); break;
                case "0": 
                    _service.SaveChanges();
                    _isRunning = false; 
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Нажмите любую клавишу.");
                    Console.ReadKey();
                    break;
            }
        }

        private void ShowAll()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== ВСЕ ЗАПИСИ ===\n");
            Console.ResetColor();

            var records = _service.GetAllSorted().ToList();
            if (!records.Any())
            {
                Console.WriteLine("Список пуст.");
            }
            else
            {
                foreach (var record in records)
                {
                    Console.WriteLine($"ID: {record.Id} | {record}");
                }
            }
            
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        private void AddRecord()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== ДОБАВЛЕНИЕ ЗАПИСИ ===");
            Console.ResetColor();

            Console.Write("Имя (кому принадлежит): ");
            string name = Console.ReadLine();

            Console.Write("Система (почта, VPN и т.д.): ");
            string system = Console.ReadLine();

            Console.Write("Дата смены (ДД.ММ.ГГГГ): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                try
                {
                    _service.AddRecord(name, system, date);
                    _service.SaveChanges();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Запись успешно добавлена!");
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Неверный формат даты.");
            }

            Console.ResetColor();
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        private void EditRecord()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== РЕДАКТИРОВАНИЕ ЗАПИСИ ===");
            Console.ResetColor();

            Console.Write("Введите ID записи для редактирования: ");
            if (Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                var record = _service.GetAllSorted().FirstOrDefault(r => r.Id == id);
                if (record == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Запись не найдена.");
                }
                else
                {
                    Console.WriteLine($"Текущие данные: {record}");
                    Console.WriteLine("(Нажмите Enter, чтобы оставить поле без изменений)\n");

                    Console.Write($"Новое имя [{record.Name}]: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name)) name = record.Name;

                    Console.Write($"Новая система [{record.System}]: ");
                    string system = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(system)) system = record.System;

                    Console.Write($"Новая дата [{record.ChangeDate:dd.MM.yyyy}]: ");
                    string dateStr = Console.ReadLine();
                    DateTime date = DateTime.TryParse(dateStr, out DateTime parsedDate) ? parsedDate : record.ChangeDate;

                    try
                    {
                        _service.UpdateRecord(id, name, system, date);
                        _service.SaveChanges();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Запись успешно обновлена!");
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Неверный формат ID.");
            }

            Console.ResetColor();
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        private void DeleteRecord()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== УДАЛЕНИЕ ЗАПИСИ ===");
            Console.ResetColor();

            Console.Write("Введите ID записи для удаления: ");
            if (Guid.TryParse(Console.ReadLine(), out Guid id))
            {
                _service.DeleteRecord(id);
                _service.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Запись удалена (если она существовала).");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Неверный формат ID.");
            }

            Console.ResetColor();
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        private void GeneratePasswordMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== ГЕНЕРАТОР ПАРОЛЕЙ ===");
            Console.ResetColor();

            Console.Write("Введите длину пароля (по умолчанию 16): ");
            string lengthInput = Console.ReadLine();
            int length = int.TryParse(lengthInput, out int parsedLength) ? parsedLength : 16;

            Console.Write("Использовать спецсимволы? (y/n, по умолчанию y): ");
            string specialInput = Console.ReadLine()?.ToLower();
            bool useSpecial = specialInput != "n";

            // Вызываем сервис генерации
            string newPassword = _passwordGenerator.Generate(length, useSpecial);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n========================================");
            Console.WriteLine($"Сгенерированный пароль: {newPassword}");
            Console.WriteLine("========================================\n");
            Console.ResetColor();
            
            Console.WriteLine("Скопируйте пароль. Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
    }
}
