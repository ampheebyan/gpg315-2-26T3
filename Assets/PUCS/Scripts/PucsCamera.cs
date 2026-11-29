using System;
using UnityEngine;

namespace PUCS.Scripts
{
    // base camera that all other camera scripts require
    public class PucsCamera : MonoBehaviour
    {
        private Camera _cam;
        public Camera Camera => _cam;
        public PucsCameraSettings cameraSettings;

        // This can be null, and is primarily for non-Cinematic types.
        public Transform Target;
        public virtual void Awake()
        {
            if (cameraSettings == null)
            {
                PucsLogger.Log("No camera settings, assuming defaults.");
                cameraSettings = ScriptableObject.CreateInstance<PucsCameraSettings>();
            }
            
            if (_cam == null)
            {
                PucsLogger.Log("No camera assigned, attempting to find camera on current GameObject.", LogType.Warning);
                if (TryGetComponent(out _cam))
                {
                    PucsLogger.Log("Camera found on current GameObject.");
                    SetCameraSettings();
                }
                else
                {
                    PucsLogger.Log("Camera not found on current GameObject, disabling.", LogType.Error);
                    enabled = false;
                }
            }
            else
            {
                SetCameraSettings();
            }
        }

        private void SetCameraSettings()
        {
            _cam.orthographic = cameraSettings.orthographic;
            _cam.orthographicSize = cameraSettings.o_size;
        }

        private void OnValidate()
        {
            if (_cam && cameraSettings) SetCameraSettings();
        }

        private void LateUpdate()
        {
            // Don't do anything if Target is null or the PucsCamera is Cinematic!
            if (Target == null || cameraSettings.cameraType == PucsCameraType.Cinematic) return;
            
            
        }
    }
}