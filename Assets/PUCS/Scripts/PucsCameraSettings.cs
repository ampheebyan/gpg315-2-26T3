using PUCS.Scripts.Inspector;
using UnityEngine;

namespace PUCS.Scripts
{
    public enum PucsCameraType
    {
        [InspectorName("Sidescrolling")]
        Sidescroll,
        [InspectorName("Top Down")]
        TopDown,
        [InspectorName("Third Person")]
        ThirdPerson,
        [InspectorName("Cinematic")]
        Cinematic
    }
    [CreateAssetMenu(fileName = "PucsCameraSettings", menuName = "PUCS Camera Settings", order = 0)]
    public class PucsCameraSettings : ScriptableObject
    {
        public PucsCameraType cameraType;
        
        [Header("Shake Settings")]
        // Camera shake intensity
        [RenameVariable("Shake Intensity")]
        public float sh_intensity = 10f;
        [RenameVariable("Shake Decay")]
        public float sh_decay = .75f;
        
        [Header("Zoom Settings")]
        // Scroll zoom
        [RenameVariable("Zoom Range (X=min, Y=max)")]
        public Vector2 z_Range;
        [RenameVariable("Focus on Target")]
        public bool z_focusOnTarget;
        [RenameVariable("Focus on Target Speed")]
        public float z_focusOnTargetSpeed = .75f;
        
        [Header("Orthographic Settings")]
        // Ortho settings
        public bool orthographic;
        [RenameVariable("Orthographic Size")]
        public float o_size;
        
        [Header("Third Person Settings")]
        // Third person follow settings
        [RenameVariable("Follow Speed")]
        public float tp_followSpeed;
        [RenameVariable("Camera Offset")]
        public Vector3 tp_offset = new (0f, 2f, -5f);
        [RenameVariable("Look At")]
        public bool tp_lookAt;
        [RenameVariable("Rotate based on Target Rotation")]
        public bool tp_rotateBasedOnObject;
        
        [Header("PucsFollower Settings")]
        // PucsFollower settings
        [RenameVariable("Speed")]
        public float f_pathSpeed = 1f;

        [Header("Top Down Settings")]
        // TopDown settings
        [RenameVariable("Height Offset")]
        public float td_height = 10f;
        [RenameVariable("Smoothing Speed")]
        public float td_smoothSpeed = 5f;
        [RenameVariable("Snap to Ground")]
        public bool td_snapToGround;
        
        [Header("Sidescroll Settings")]
        // Sidescroll settings
        [RenameVariable("Offset")]
        public float s_offset = 10f;
            // bounds X = min, Y = max
        [RenameVariable("Bounds (X, min/max)")]
        public Vector2 s_boundsX = Vector2.one;
        [RenameVariable("Bounds (Y, min/max)")]
        public Vector2 s_boundsY = Vector2.one;
        [RenameVariable("Smoothing Speed")]
        public float s_smoothSpeed = 5f;
    }
}