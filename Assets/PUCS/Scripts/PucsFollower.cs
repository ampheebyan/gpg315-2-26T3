using System;
using System.Collections.Generic;
using PUCS.Scripts;
using UnityEngine;

namespace PUCS.Scripts
{
    [Serializable]
    public struct Pose
    {
        public Vector3 Position;
        public Vector3 Rotation;
    }
    public class PucsFollower : MonoBehaviour
    {
        public new Transform camera;
        private PucsCamera _pucsCamera;
        public List<Pose> poses = new();

        public bool loop;
        public bool onAwake;
        
        private int _index;
        private bool running;
        
        public void StartPath()
        {
            _pucsCamera.SetPauseState(true);
            _index = 0;
            running = true;
        }

        public void StopPath()
        {
            _pucsCamera.SetPauseState(false);
            running = false;
        }

        private void Awake()
        {
            camera.TryGetComponent(out PucsCamera _pucsCamera);
            if (_pucsCamera == null)
            {
                enabled = false;
                return;
            }
            if(onAwake) StartPath();
        }
#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (poses == null) return;
            if (poses.Count == 0) return;

            for (int i = 0; i < poses.Count; i++)
            {
                Pose p = poses[i];
                
                Gizmos.color = Color.mediumPurple;
                Gizmos.DrawWireSphere(p.Position, .125f);
                
                Gizmos.color = Color.purple;
                Gizmos.DrawRay(p.Position, Quaternion.Euler(p.Rotation) * Vector3.forward * .25f);
            }
        }
#endif
        private void LateUpdate()
        {
            if(!camera) return;
            if (!running) return;
            if (poses.Count == 0) return;
            Pose current = poses[_index];

            camera.transform.position = Vector3.MoveTowards(camera.transform.position, current.Position, _pucsCamera.cameraSettings.f_pathSpeed * Time.deltaTime);
            camera.transform.rotation = Quaternion.RotateTowards(camera.transform.rotation, Quaternion.Euler(current.Rotation), _pucsCamera.cameraSettings.f_pathSpeed * Time.deltaTime);

            if (Vector3.Distance(camera.transform.position, current.Position) < .1f)
            {
                if (_index == poses.Count - 1)
                {
                    if(loop) _index = 0; else StopPath();
                } else _index++;
            }
        }
    }
}
    
