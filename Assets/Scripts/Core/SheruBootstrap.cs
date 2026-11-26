using UnityEngine;

namespace SheruBhai.Core
{
    public class SheruBootstrap : MonoBehaviour
    {
        [SerializeField] private bool showStartupMessage = true;

        private void Start()
        {
            if (showStartupMessage)
                Debug.Log("Sheru Bhai: Billionaire City systems initialized. Build the prototype one milestone at a time.");
        }
    }
}
