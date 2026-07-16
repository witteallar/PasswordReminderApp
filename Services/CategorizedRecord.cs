using CongratulationsApp.Domain;

namespace CongratulationsApp.Services
{
    public record CategorizedRecord(PasswordChangeRecord Record, RecordStatus Status);
}
