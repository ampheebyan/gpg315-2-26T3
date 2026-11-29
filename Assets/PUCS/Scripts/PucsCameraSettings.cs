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

        // Camera shake intensity
        public float sh_intensity;
        
        // Scroll zoom
        public bool z_Toggle;
        public Vector2 z_Range;
        
        // Ortho settings
        public bool orthographic;
        public float o_size;
        
        // Third person follow settings
        public float tp_followSpeed;
        public float tp_followDistance;
        
        // PucsFollower settings
        public float f_pathSpeed;
        
        // TopDown settings
        public float td_height = 10f;
        
        // Sidescroll settings
        public float s_offset = 10f;
            // bounds X = min, Y = max 
        public float s_boundsCenter;
        public Vector3 s_boundsSize = new (1f, 1f, 1f);
    }
}