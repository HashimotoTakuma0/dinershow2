using UnityEngine;
using Dinershow.Core;

namespace Dinershow.Gameplay
{
    /// <summary>
    /// Controls the rotation of the Stage (Lanes) based on input.
    /// </summary>
    public class LaneDirector : MonoBehaviour
    {
        [Header("References")]
        public GyroInputProvider inputProvider;
        public Transform stageContainer; // The parent object of all lanes

        [Header("Configuration")]
        public float visualBounceStrength = 1.0f; // Multiplier for "Juicy" bounce effect later
        
        [Header("Spawning")]
        public GameObject notePrefab;
        public Transform centerPoint;
        public float spawnRadius = 8f;
        public int laneCount = 5;

        private Transform[] _lanes;

        void Start()
        {
            if (inputProvider == null)
            {
                inputProvider = FindObjectOfType<GyroInputProvider>();
            }
            if (stageContainer == null)
            {
                stageContainer = transform; // Auto-assign self if not set
            }
            CreateLanes();
        }

        private void CreateLanes()
        {
            // Dynamically create lane markers for visual debug
            _lanes = new Transform[laneCount];
            float angleStep = 45f; // Fan out by 45 degrees (Legacy style)
            // Center is 0. 
            // 5 lanes: -90, -45, 0, +45, +90
            
            for (int i = 0; i < laneCount; i++)
            {
                float angle = (i - (laneCount / 2)) * angleStep;
                GameObject laneObj = new GameObject($"Lane_{i}_{angle}");
                laneObj.transform.SetParent(stageContainer, false);
                // Rotate around Z
                laneObj.transform.localRotation = Quaternion.Euler(0, 0, -angle);
                _lanes[i] = laneObj.transform;
            }
        }

        /// <summary>
        /// Called by BeatConductor's UnityEvent
        /// </summary>
        public void OnBeat()
        {
            SpawnNote(2.0f); // Default fallback
        }

        // Called by dynamic UnityEvent<float>
        public void SpawnNoteWithDuration(float duration)
        {
            SpawnNote(duration);
        }

        private void SpawnNote(float duration)
        {
            if (notePrefab == null) 
            {
                Debug.LogError("[LaneDirector] Note Prefab is NULL!"); 
                return;
            }
            if (_lanes == null || _lanes.Length == 0)
            {
                 Debug.LogError("[LaneDirector] Lanes not created!");
                 return;
            }

            // Pick random lane
            int idx = Random.Range(0, laneCount);
            Transform targetLane = _lanes[idx];

            // Spawn
            GameObject note = Instantiate(notePrefab, targetLane);
            note.transform.localPosition = new Vector3(0, spawnRadius, 0); // Y is up along lane
            
            // Setup Logic
            FoodNote logic = note.GetComponent<FoodNote>();
            if (logic != null)
            {
                logic.Initialize(targetLane, centerPoint);
                logic.SetSpeedByTime(duration, spawnRadius);
            }
        }


        void Update()
        {
            if (inputProvider == null || stageContainer == null) return;

            float angle = inputProvider.CurrentStageAngle;
            
            // Apply rotation to the container
            // We rotate around Z axis.
            stageContainer.rotation = Quaternion.Euler(0, 0, angle);
        }

        /// <summary>
        /// Converts a world angle to the nearest Lane index.
        /// Useful for determining which lane is currently "Active" (closest to 12 o'clock).
        /// </summary>
        public int GetActiveLaneIndex(int totalLanes, float laneSpacingAngle)
        {
            // TODO: Implement logic to highlight the active lane
            return 0;
        }
    }
}
