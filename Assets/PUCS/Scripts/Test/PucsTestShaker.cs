using System;
using UnityEngine;

namespace PUCS.Scripts.Test
{
    public class PucsTestShaker : MonoBehaviour
    {
        public PucsCamera Camera;
        private void OnEnable()
        {
            Camera.Shake(.25f);
            enabled = false;
        }
    }
}