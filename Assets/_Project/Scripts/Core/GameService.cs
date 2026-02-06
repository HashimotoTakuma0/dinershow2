using UnityEngine;

namespace Dinershow.Core
{
    /// <summary>
    /// Central access point for game systems. 
    /// Replaces the monolithic "GameManager" with a Service Locator pattern specific to our needs.
    /// </summary>
    public class GameService : MonoBehaviour
    {
        public static GameService Instance { get; private set; }

        // We will add references to sub-systems here as we build them.
        // public AudioDirector Audio { get; private set; }
        // public ScoreManager Score { get; private set; }
        // public InputDirector Input { get; private set; }

        [Header("Debug")]
        public bool isDebugMode = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeServices();
        }

        private void InitializeServices()
        {
            Debug.Log("[GameService] Initializing services...");
            // Initialize sub-systems
        }
    }
}
