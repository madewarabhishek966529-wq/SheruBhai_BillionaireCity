using System;
using UnityEngine;

namespace SheruBhai.Save
{
    [Serializable]
    public class SaveData
    {
        public int schemaVersion = 1;
        public float playerX, playerY, playerZ;
        public long cash;
        public long bank;
        public string[] ownedVehicleIds = Array.Empty<string>();
        public string[] ownedPropertyIds = Array.Empty<string>();
        public string[] completedMissionIds = Array.Empty<string>();
    }
}
