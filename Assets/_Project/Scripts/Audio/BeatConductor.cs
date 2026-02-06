using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace Dinershow.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class BeatConductor : MonoBehaviour
    {
        [Header("Timing Settings")]
        [Tooltip("How many seconds in advance to spawn the note.")]
        public float noteFallTime = 2.0f; 
        
        [Header("Analysis Settings")]
        public float sensitivity = 1.2f;
        public float minBeatInterval = 0.25f;

        [System.Serializable]
        public class BeatEvent : UnityEvent<float> { }
        
        [Header("Events")]
        [Tooltip("Invoked with the duration value when a note should spawn.")]
        public BeatEvent OnSpawnNote;

        private AudioSource _audioSource;
        private List<float> _beatTimestamps = new List<float>();
        private int _nextBeatIndex = 0;
        private bool _isAnalyzed = false;

        void Start()
        {
            _audioSource = GetComponent<AudioSource>();
            
            // Wait for clip to be ready/loaded
            if (_audioSource.clip != null)
            {
                AnalyzeClip(_audioSource.clip);
            }
            
            _audioSource.Play();
        }

        void Update()
        {
            if (!_isAnalyzed || !_audioSource.isPlaying) return;

            // Current Time + Lookahead
            // If current time is 0.0s and fallTime is 2.0s, we check if there is a beat at 2.0s.
            float productionTime = _audioSource.time + noteFallTime;

            // Check if any beat is due
            while (_nextBeatIndex < _beatTimestamps.Count && _beatTimestamps[_nextBeatIndex] <= productionTime)
            {
                // Trigger spawn!
                // We pass 'noteFallTime' so the note knows how fast to move.
                OnSpawnNote?.Invoke(noteFallTime);
                _nextBeatIndex++;
            }
        }

        private void AnalyzeClip(AudioClip clip)
        {
            // Detect beats from the *entire* clip using energy analysis on PCM samples.
            // This runs once at startup.
            
            int channels = clip.channels;
            int frequency = clip.frequency;
            // Limit analysis for very long songs to avoid memory spikes if needed, but modern devices assume OK.
            float[] samples = new float[clip.samples * channels];
            clip.GetData(samples, 0);

            int windowSize = 1024; // Analysis window
            int step = windowSize / 2; // Overlap

            // History for dynamic threshold
            List<float> energyHistory = new List<float>();
            int historySize = 43; 
            
            float lastBeatTime = -minBeatInterval;

            for (int i = 0; i < samples.Length - windowSize; i += step)
            {
                // 1. Calculate Energy of this window (Root Mean Square - ish)
                float sum = 0;
                for (int j = 0; j < windowSize; j++)
                {
                    float val = samples[i + j];
                    sum += val * val; // Square
                }
                float instantEnergy = sum / windowSize;

                // 2. Calculate Local Average Energy
                float localAvg = 0;
                if (energyHistory.Count > 0)
                {
                    foreach (float e in energyHistory) localAvg += e;
                    localAvg /= energyHistory.Count;
                }

                // 3. Beat Check
                // Threshold: Energy > Average * C
                float currentTime = (float)i / (frequency * channels);

                // Simple constraints to avoid noise
                if (instantEnergy > localAvg * sensitivity && 
                    instantEnergy > 0.001f && 
                    (currentTime - lastBeatTime > minBeatInterval))
                {
                    _beatTimestamps.Add(currentTime);
                    lastBeatTime = currentTime;
                }

                // 4. Update History
                energyHistory.Add(instantEnergy);
                if (energyHistory.Count > historySize) energyHistory.RemoveAt(0);
            }

            _isAnalyzed = true;
            Debug.Log($"[BeatConductor] Analysis Complete. Found {_beatTimestamps.Count} beats. First beat at {_beatTimestamps[0]}s");
        }
    }
}
