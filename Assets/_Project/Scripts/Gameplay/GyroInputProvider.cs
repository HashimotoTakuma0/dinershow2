using UnityEngine;

namespace Dinershow.Gameplay
{
    /// <summary>
    /// Handles Gyroscope input and converts it into a usable "Stage Rotation" value.
    /// Includes smoothing and Editor fallback.
    /// </summary>
    public class GyroInputProvider : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("How fast the stage rotates with keyboard input (Editor only).")]
        public float editorRotationSpeed = 100f;
        
        [Tooltip("Smoothing factor for gyro movement. Higher = smoother but more latency.")]
        public float smoothTime = 0.1f;

        [Header("Status")]
        public float CurrentStageAngle; // The current Z-rotation of the stage
        
        private float _targetAngle;
        private float _currentVelocity; // For SmoothDamp

        void Start()
        {
            if (SystemInfo.supportsGyroscope)
            {
                Input.gyro.enabled = true;
            }
        }

        void Update()
        {
            float target = GetTargetAngle();
            
            // Smoothly interpolate current angle to target angle
            // Use Mathf.SmoothDampAngle to handle the 360 wrap-around correctly if needed,
            // though for "StageAngle" we might want continuous rotation or clamped.
            // For a radial game, 0-360 wrap is essential.
            
            CurrentStageAngle = Mathf.SmoothDampAngle(CurrentStageAngle, target, ref _currentVelocity, smoothTime);
        }

        private float GetTargetAngle()
        {
            #if UNITY_EDITOR
            return GetEditorInputAngle();
            #else
            return GetGyroInputAngle();
            #endif
        }

        private float GetEditorInputAngle()
        {
            // In Editor, we accumulate rotation based on key press
            float input = 0;
            if (Input.GetKey(KeyCode.LeftArrow)) input = 1;
            if (Input.GetKey(KeyCode.RightArrow)) input = -1;

            _targetAngle += input * editorRotationSpeed * Time.deltaTime;
            return _targetAngle;
        }

        private float GetGyroInputAngle()
        {
            // Convert device attitude to Z rotation.
            // We want the "Up" vector of the phone to dictate the "Up" vector of the World.
            // Or simpler: We map Gravity X to rotation for a "steering wheel" feel.
            
            Vector3 gravity = Input.gyro.gravity;
            
            // Atan2(y, x) gives angle in radians.
            // Gravity (0, -1) [Upright] -> Atan2(-1, 0) = -90 degrees.
            // We want Upright to be 0 degrees (or whatever baseline).
            
            float angleRad = Mathf.Atan2(gravity.y, gravity.x);
            float angleDeg = angleRad * Mathf.Rad2Deg;
            
            // Offset so that specific phone orientation corresponds to 0.
            // Usually -90 (Upright) should be 0.
            return angleDeg + 90; 
        }
    }
}
