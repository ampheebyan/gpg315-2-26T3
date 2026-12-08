using UnityEngine;
using UnityEngine.InputSystem;

namespace PUCS.Scripts
{
    public class PucsScrollZoom : MonoBehaviour
    {
        public new PucsCamera camera;
        public float scrollStep = 0.1f;
        private void Awake()
        {
            if (camera == null)
            {
                PucsLogger.Log("No camera set!", LogType.Error);
                enabled = false;
            }
        }

        private void OnDisable()
        {
            if (camera) camera.z_value = 0f;
        }

        private void Update()
        {
            float y = 0f;
            if (Mouse.current != null && Mouse.current.scroll != null) y = Mouse.current.scroll.y.ReadValue();
            if (y != 0)
            {
                float d = Mathf.Sign(y);
                camera.z_value = Mathf.Clamp01(camera.z_value + d * scrollStep);
            }
        }
    }
}
