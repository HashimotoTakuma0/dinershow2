using UnityEngine;
using Dinershow.Gameplay;

namespace Dinershow.Gameplay
{
    public class FoodNote : MonoBehaviour
    {
        [Header("Settings")]
        public float approachSpeed = 5.0f;
        public float hitRadius = 0.5f;
        public float perfectAngleTolerance = 15f;

        private Transform _targetCenter;
        private Transform _myLane;
        public bool IsActive { get; private set; } = true;

        public void Initialize(Transform lane, Transform center)
        {
            _myLane = lane;
            _targetCenter = center;
        }

        public void SetSpeedByTime(float duration, float startDistance)
        {
            if (duration > 0)
            {
                approachSpeed = startDistance / duration;
            }
        }

        void Update()
        {
            if (!IsActive || _targetCenter == null) return;

            // Move towards center (Simplest: Local Y down if child of lane)
            // But if we want to be fancy and decoupled: World Space movement
            transform.position = Vector3.MoveTowards(transform.position, _targetCenter.position, approachSpeed * Time.deltaTime);

            CheckHit();
        }

        private void CheckHit()
        {
            float distance = Vector3.Distance(transform.position, _targetCenter.position);
            
            if (distance < hitRadius)
            {
                EvaluateScoring();
                IsActive = false;
                Destroy(gameObject, 0.1f); // VFX time later
            }
        }

        private void EvaluateScoring()
        {
            // Calculate angle difference between Note's lane and World Up
            // Assumption: Lane rotation is the key.
            // Wait, Gyro rotates the STAGE (Lane Container).
            // So we check the World Rotation of the Lane object.
            
            float laneAngle = _myLane.rotation.eulerAngles.z;
            // Normalize to -180...180
            if (laneAngle > 180) laneAngle -= 360;
            
            // We want the lane to be vertical (0 degrees world)
            float diff = Mathf.Abs(laneAngle);

            if (diff <= perfectAngleTolerance)
            {
                Debug.Log($"<color=cyan>YUM! Delicious! ({diff:F1}°)</color>");
                // TODO: Dinershow.Core.GameService.Instance.Score.Add(100);
            }
            else
            {
                Debug.Log($"<color=orange>MESSY! ({diff:F1}°)</color>");
            }
        }
    }
}
