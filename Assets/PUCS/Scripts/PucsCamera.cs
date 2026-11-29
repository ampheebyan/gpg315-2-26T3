using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace PUCS.Scripts
{
    // base camera that all other camera scripts require
    public class PucsCamera : MonoBehaviour
    {
        private Camera _cam;
        public Camera Camera => _cam;
        [Header("Phoebe's Ultimate Camera System")]
        public PucsCameraSettings cameraSettings;

        // This can be null, and is primarily for non-Cinematic types.
        public Transform target;

        private bool _pause;
        private float _tp_cYaw;
        public void SetPauseState(bool pause) => _pause = pause;
        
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
            if (target == null || _pause || cameraSettings.cameraType == PucsCameraType.Cinematic) return;
            switch (cameraSettings.cameraType)
            {
                case PucsCameraType.Sidescroll:
                    float x = Mathf.Clamp(target.position.x, cameraSettings.s_boundsX.x, cameraSettings.s_boundsX.y);
                    float y = Mathf.Clamp(target.position.y, cameraSettings.s_boundsY.x, cameraSettings.s_boundsY.y);
                    
                    Vector3 s_pos = new Vector3(x, y, transform.position.z);
                    transform.position = Vector3.Lerp(transform.position, s_pos,
                        cameraSettings.s_smoothSpeed * Time.deltaTime);
                    break;
                case PucsCameraType.ThirdPerson:
                    Vector3 offset = cameraSettings.tp_offset;
                    if (cameraSettings.tp_rotateBasedOnObject) offset = target.rotation * cameraSettings.tp_offset;
                    Vector3 tp_pos = target.position + offset;
                    transform.position = Vector3.Lerp(transform.position, tp_pos, cameraSettings.tp_followSpeed * Time.deltaTime);
                    if (cameraSettings.tp_rotateBasedOnObject)
                    {
                        transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, cameraSettings.tp_followSpeed * Time.deltaTime);
                    } else if(cameraSettings.tp_lookAt) transform.LookAt(target);
                    break;
                case PucsCameraType.TopDown:
                    Vector3 td_pos = new Vector3(target.position.x, target.position.y + cameraSettings.td_height, target.position.z);
                    transform.position = Vector3.Lerp(transform.position, td_pos, cameraSettings.td_smoothSpeed * Time.deltaTime);
                    if (cameraSettings.td_snapToGround) transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                    else transform.LookAt(target);
                    break;
                default:
                    enabled = false;
                    break;
            }   
            
        }
    }
}