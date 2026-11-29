using UnityEngine;
using UnityEngine.Serialization;

namespace PUCS.Scripts
{
    public enum PucsCameraType
    {
        Sidescroll,
        TopDown,
        ThirdPerson,
        Cinematic
    }
    [CreateAssetMenu(fileName = "PucsCameraSettings", menuName = "PUCS Camera Settings", order = 0)]
    public class PucsCameraSettings : ScriptableObject
    {
        public PucsCameraType cameraType;
        
        [Header("Shake Settings")]
        // Camera shake intensity
        public float sh_intensity = 10f;
        public float sh_decay = .75f;
        
        [Header("Zoom Settings")]
        // Scroll zoom
        public Vector2 z_Range;
        public bool z_focusOnTarget;
        public float z_focusOnTargetSpeed = .75f;
        
        [Header("Orthographic Settings")]
        // Ortho settings
        public bool orthographic;
        public float o_size;
        
        [Header("Third Person Settings")]
        // Third person follow settings
        public float tp_followSpeed;
        public Vector3 tp_offset = new (0f, 2f, -5f);
        public bool tp_lookAt;
        public bool tp_rotateBasedOnObject;
        
        [Header("PucsFollower Settings")]
        // PucsFollower settings
        public float f_pathSpeed = 1f;

        [Header("Top Down Settings")]
        // TopDown settings
        public float td_height = 10f;
        public float td_smoothSpeed = 5f;
        public bool td_snapToGround;
        
        [Header("Sidescroll Settings")]
        // Sidescroll settings
        public float s_offset = 10f;
            // bounds X = min, Y = max 
        public Vector2 s_boundsX = Vector2.one;
        public Vector2 s_boundsY = Vector2.one;
        public float s_smoothSpeed = 5f;
    }
}