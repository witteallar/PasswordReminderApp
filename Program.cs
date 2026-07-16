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
            IRepository<PasswordChangeRecord> repository = new JsonFileRepository();
            
            IReminderService service = new ReminderService(repository);
            
            ConsoleUi ui = new ConsoleUi(service);

            ui.Run();
        }
    }
}
