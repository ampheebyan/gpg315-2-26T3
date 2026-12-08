using PUCS.Scripts.Inspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace PUCS.Scripts
{
    // base camera that all other camera scripts require
    public class PucsCamera : MonoBehaviour
    {
        private Camera _cam;
        public Camera Camera => _cam;
        [Header("Phoebe's Ultimate Camera System")]
        public PucsCameraSettings cameraSettings;
        [Space]
        // This can be null, and is primarily for non-Cinematic types.
        public Transform target;
        [RenameVariable("Zoom")] [Range(0, 1)]
        public float z_value;

        private bool _pause;
        private float _tp_cYaw;
        private float _sh_value;
        private float _sh_seed;
        private Quaternion _sh_rotationOffset;
        private Vector3 _sh_positionOffset;
        
        private Quaternion _z_rotationOffset;
        private float _z_baseFOV;
        private float _z_baseOSize;

        private Vector3 _basePosition;
        private Quaternion _baseRotation;
        public void SetPauseState(bool pause) => _pause = pause;
        public void Shake(float value) => _sh_value =+ value;
        public virtual void Awake()
        {

            _sh_seed = Random.value * 1337;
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
                    _z_baseOSize = _cam.orthographicSize;
                    _z_baseFOV = _cam.fieldOfView;
                    _basePosition = _cam.transform.position;
                    _baseRotation = _cam.transform.rotation;
                    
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
                _z_baseOSize = _cam.orthographicSize;
                _z_baseFOV = _cam.fieldOfView;
                _basePosition = _cam.transform.position;
                _baseRotation = _cam.transform.rotation;
            }
        }

        private void SetCameraSettings()
        {
            _cam.orthographic = cameraSettings.orthographic;
            _cam.orthographicSize = cameraSettings.o_size == 0 ? 5 : cameraSettings.o_size;
            _cam.transform.position = _basePosition;
            _cam.transform.rotation = _baseRotation;
            PucsLogger.Log("Values set.");

        }

        private void OnValidate()
        {
            if (_cam && cameraSettings)
            {
                PucsLogger.Log("Camera settings object changed, setting new values.");
                _cam.transform.position = _basePosition;
                _cam.transform.rotation = _baseRotation;
                SetCameraSettings();
            }
        }

        private void Update()
        {
            if (_sh_value > 0f)
            {
                float s = _sh_value * _sh_value;
                float t = Time.time * cameraSettings.sh_intensity;
                _sh_positionOffset = new Vector3(.75f * s * (Mathf.PerlinNoise(_sh_seed, t) * 2f - 1f), .75f * s * (Mathf.PerlinNoise(_sh_seed + 1f, t) * 2f - 1f), .75f * s * (Mathf.PerlinNoise(_sh_seed + 2f, t) * 2f - 1f));
                _sh_rotationOffset = Quaternion.Euler(.75f * s * (Mathf.PerlinNoise(_sh_seed, t) * 2f - 1f), .75f * s * (Mathf.PerlinNoise(_sh_seed + 1f, t) * 2f - 1f), .75f * s * (Mathf.PerlinNoise(_sh_seed + 2f, t) * 2f - 1f));
                _sh_value = Mathf.Clamp(_sh_value - cameraSettings.sh_decay * Time.deltaTime, 0, 1f);
            }
        }

        private void LateUpdate()
        {
            // Don't do anything if Target is null or the PucsCamera is Cinematic!
            if (!target) return;
            if (_pause || cameraSettings.cameraType == PucsCameraType.Cinematic) return;
            if (z_value > 0f && cameraSettings.z_focusOnTarget)
            {
                Quaternion t = Quaternion.LookRotation(target.position - transform.position);
                transform.rotation = Quaternion.Slerp(transform.rotation, t, z_value);
            }
            else
            {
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
                        } else if(cameraSettings.tp_lookAt && z_value <= 0f) transform.LookAt(target);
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

            if (z_value > 0f)
            {
                if (cameraSettings.orthographic)
                {
                    float val = Mathf.Lerp(cameraSettings.z_Range.x, cameraSettings.z_Range.y, z_value);
                    _cam.orthographicSize = val;
                }
                else
                {
                    float val = Mathf.Lerp(cameraSettings.z_Range.x, cameraSettings.z_Range.y, z_value);
                    _cam.fieldOfView = val;
                }
            }
            else if (z_value <= 0)
            {
                _cam.orthographicSize = cameraSettings.o_size;
                _cam.fieldOfView = _z_baseFOV;
            }
            
            transform.position += _sh_positionOffset;
            transform.eulerAngles += _sh_rotationOffset.eulerAngles;
        }
    }
}