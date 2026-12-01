using UnityEditor;
using UnityEngine;

namespace PUCS.Scripts.Inspector.Editor
{
    [CustomPropertyDrawer(typeof(RenameVariableAttribute))]
    public class RenameVariableAttributeDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (attribute == null) return; // to avoid possible pre-init issues
            RenameVariableAttribute renameVariableAttribute = (RenameVariableAttribute)attribute;
            string name = renameVariableAttribute.visualName;
            EditorGUI.PropertyField(position, property,
                new GUIContent(name)); 
        }
    }
}