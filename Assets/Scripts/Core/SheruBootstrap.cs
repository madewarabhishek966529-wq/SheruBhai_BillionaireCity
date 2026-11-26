using UnityEngine;
using UnityEngine.SceneManagement;

namespace SheruBhai.Core
{
    /// <summary>
    /// Initializes persistent GameSystems and optionally transitions from Bootstrap to the initial playable scene.
    /// </summary>
    public class SheruBootstrap : MonoBehaviour
    {
        private static SheruBootstrap activeInstance;

        [SerializeField] private bool showStartupMessage = true;
        [SerializeField] private bool persistAcrossScenes = true;
        [SerializeField] private bool loadInitialSceneOnStart = false;
        [SerializeField] private string initialSceneName = "PrototypeCity";

        private void Awake()
        {
            if (activeInstance != null && activeInstance != this)
            {
                Destroy(gameObject);
                return;
            }

            activeInstance = this;
            if (persistAcrossScenes)
                DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (showStartupMessage)
                Debug.Log("Sheru Bhai: Billionaire City systems initialized.");

            if (loadInitialSceneOnStart && !string.IsNullOrEmpty(initialSceneName))
            {
                Scene active = SceneManager.GetActiveScene();
                if (!string.Equals(active.name, initialSceneName))
                    SceneManager.LoadScene(initialSceneName, LoadSceneMode.Single);
            }
        }

        private void OnDestroy()
        {
            if (activeInstance == this)
                activeInstance = null;
        }
    }
}
