using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using UnityEngine;

namespace PUCS.Scripts.Editor
{
    [CustomEditor(typeof(PucsFollower))]
    public class PucsFollowerEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            var addPoseButton = new Button(() => ((PucsFollower)target).AddPose())
            {
                text = "Add Pose"
            };
            root.Add(addPoseButton);
            
            var clearPosesButton = new Button(() => ((PucsFollower)target).ClearPoses())
            {
                text = "Clear Poses"
            };
            root.Add(clearPosesButton);
            return root;
        }
    }
}