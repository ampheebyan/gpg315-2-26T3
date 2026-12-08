using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PUCS.Scripts
{

    public class PucsFollower : MonoBehaviour
    {
        public new Transform camera;
        private PucsCamera _pucsCamera;
        public List<PucsFollowerPose> poses = new();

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

        public void AddPose()
        {
            GameObject go = new GameObject();
            go.name = $"[PucsFollower] Pose {poses.Count + 1}";
            PucsFollowerPose pose = (PucsFollowerPose)go.AddComponent(typeof(PucsFollowerPose));
            go.transform.SetParent(transform);
            if (poses.Count > 0)
            {
                go.transform.position = poses[^1].transform.position;
                go.transform.rotation = poses[^1].transform.rotation;
            } 
            poses.Add(pose);
        }
        public void ClearPoses()
        {
            List<PucsFollowerPose> poseListClone = poses.ToList(); // clone list
            foreach (PucsFollowerPose pose in poseListClone)
            {
                DestroyImmediate(pose.gameObject);
                poses.Remove(pose);
            }
        }
        public void StopPath()
        {
            _pucsCamera.SetPauseState(false);
            running = false;
        }

        private void Awake()
        {
            camera.TryGetComponent(out PucsCamera pCam);
            _pucsCamera = pCam;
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
                PucsFollowerPose p = poses[i];
                if (!p) return; 
                Gizmos.color = Color.mediumPurple;
                Gizmos.DrawWireSphere(p.transform.position, .125f);
                
                Gizmos.color = Color.purple;
                Gizmos.DrawRay(p.transform.position, Quaternion.Euler(p.transform.eulerAngles) * Vector3.forward * .25f);
            }
        }
#endif
        private void LateUpdate()
        {
            if(!camera) return;
            if (!running) return;
            if (poses.Count == 0) return;
            PucsFollowerPose current = poses[_index];

            camera.transform.position = Vector3.MoveTowards(camera.transform.position, current.transform.position, _pucsCamera.cameraSettings.f_pathSpeed * Time.deltaTime);
            camera.transform.rotation = Quaternion.RotateTowards(camera.transform.rotation, Quaternion.Euler(current.transform.eulerAngles), _pucsCamera.cameraSettings.f_pathSpeed * Time.deltaTime);

            if (Vector3.Distance(camera.transform.position, current.transform.position) < .1f)
            {
                if (_index == poses.Count - 1)
                {
                    if(loop) _index = 0; else StopPath();
                } else _index++;
            }
        }
    }
}
    
