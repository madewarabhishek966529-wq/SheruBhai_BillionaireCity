using System;

namespace SheruBhai.Core
{
    public static class GameEvents
    {
        public static event Action<long, long> MoneyChanged;
        public static event Action<string> NotificationRequested;
        public static event Action<bool> PauseStateChanged;
        public static event Action<int> QualityLevelChanged;
        public static event Action LowMemoryWarningReceived;

        public static void RaiseMoneyChanged(long cash, long bank)
            => MoneyChanged?.Invoke(cash, bank);

        public static void Notify(string message)
            => NotificationRequested?.Invoke(message);

        public static void RaisePauseStateChanged(bool isPaused)
            => PauseStateChanged?.Invoke(isPaused);

        public static void RaiseQualityLevelChanged(int levelIndex)
            => QualityLevelChanged?.Invoke(levelIndex);

        public static void RaiseLowMemoryWarning()
            => LowMemoryWarningReceived?.Invoke();
    }
}
