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
        public new PucsCamera camera;

        public List<Pose> poses = new();

        public bool loop;
        public bool onAwake;
        
        private int _index;
        private bool running;
        
        public void StartPath()
        {
            _index = 0;
            running = true;
        }

        public void StopPath() => running = false;

        private void Awake()
        {
            if(onAwake) running = true;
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
        private void Update()
        {
            if(camera == null) return;
            camera.SetPauseState(running);
            if (!running) return;
            if (poses.Count == 0) return;
            Pose current = poses[_index];

            transform.position = Vector3.MoveTowards(transform.position, current.Position, camera.cameraSettings.f_pathSpeed * Time.deltaTime);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(current.Rotation), camera.cameraSettings.f_pathSpeed * Time.deltaTime);

            if (transform.position == current.Position)
            {
                if (_index == poses.Count - 1)
                {
                    if(loop) _index = 0; else running = false;
                } else _index++;
            }
        }
    }
}
    
