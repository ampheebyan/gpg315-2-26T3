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
        public Quaternion Rotation;
    }
    public class PucsFollower : MonoBehaviour
    {
        public PucsCamera camera;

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
            running = true;
        }

        private void Update()
        {
            if (!running) return;
            if (poses.Count == 0) return;
            
            Pose current = poses[_index];

            transform.position = Vector3.MoveTowards(transform.position, current.Position, camera.cameraSettings.f_pathSpeed * Time.deltaTime);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, current.Rotation, camera.cameraSettings.f_pathSpeed * Time.deltaTime);

            if (transform.position == current.Position && transform.rotation == current.Rotation)
            {
                if (_index == poses.Count - 1)
                {
                    if(loop) _index = 0; else running = false;
                } else _index++;
            }
        }
    }
}
    
