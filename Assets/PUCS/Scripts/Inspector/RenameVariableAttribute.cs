using UnityEngine;

// had to dig around online to figure this one out because I often just don't rename variables for my own stuff

namespace PUCS.Scripts.Inspector
{
    public class RenameVariableAttribute : PropertyAttribute
    {
        public string visualName {get; private set;}
        public RenameVariableAttribute(string value) => visualName = value;
    }

}