using System.Collections.Concurrent;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public record DeadLetter(string Key, DateTime FailedOnUtc, int Attempts, string Reason);

public static class DeadLetters
{
    public static readonly ConcurrentQueue<DeadLetter> Items = new();
}