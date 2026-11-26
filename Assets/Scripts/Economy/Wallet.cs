using System;
using UnityEngine;
using SheruBhai.Core;

namespace SheruBhai.Economy
{
    public class Wallet : MonoBehaviour
    {
        [SerializeField, Min(0)] private long startingCash = 100000;
        [SerializeField, Min(0)] private long startingBank = 10000000;

        public long Cash { get; private set; }
        public long Bank { get; private set; }

        public event Action<long, long> Changed;

        private void Awake()
        {
            Cash = startingCash;
            Bank = startingBank;
            Publish();
        }

        public bool TryGiveCash(long amount)
        {
            if (amount <= 0 || amount > Cash) return false;
            Cash -= amount;
            Publish();
            return true;
        }

        public bool TryAddCash(long amount)
        {
            if (amount <= 0 || Cash > long.MaxValue - amount) return false;
            Cash += amount;
            Publish();
            return true;
        }

        public bool TryDeposit(long amount)
        {
            if (amount <= 0 || amount > Cash || Bank > long.MaxValue - amount) return false;
            Cash -= amount;
            Bank += amount;
            Publish();
            return true;
        }

        public bool TryWithdraw(long amount)
        {
            if (amount <= 0 || amount > Bank || Cash > long.MaxValue - amount) return false;
            Bank -= amount;
            Cash += amount;
            Publish();
            return true;
        }

        private void Publish()
        {
            Changed?.Invoke(Cash, Bank);
            GameEvents.RaiseMoneyChanged(Cash, Bank);
        }
    }
}
