using System;

namespace SheruBhai.Core
{
    public static class GameEvents
    {
        public static event Action<long, long> MoneyChanged;
        public static event Action<string> NotificationRequested;

        public static void RaiseMoneyChanged(long cash, long bank)
            => MoneyChanged?.Invoke(cash, bank);

        public static void Notify(string message)
            => NotificationRequested?.Invoke(message);
    }
}
