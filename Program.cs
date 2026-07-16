using System;
using CongratulationsApp.Data;
using CongratulationsApp.Domain;
using CongratulationsApp.Services;
using CongratulationsApp.UI;

namespace CongratulationsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Создаем реализацию доступа к данным
            IRepository<PasswordChangeRecord> repository = new JsonFileRepository();
            
            // 2. Передаем её в бизнес-логику
            IReminderService service = new ReminderService(repository);
            
            // 3. Создаем генератор паролей
            IPasswordGenerator passwordGenerator = new SecurePasswordGenerator();

            // 4. Передаем сервисы в UI
            ConsoleUi ui = new ConsoleUi(service, passwordGenerator);

            // 5. Запускаем приложение
            ui.Run();
        }
    }
}
