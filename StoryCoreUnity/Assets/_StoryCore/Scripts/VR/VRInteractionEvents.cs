using UnityEngine;

namespace StoryCore.VR
{
    /// <summary>
    /// VRTK-compatible event args for interaction events
    /// Provides backward compatibility with VRTK event patterns
    /// </summary>
    public class VRInteractionEventArgs : System.EventArgs
    {
        public GameObject interactingObject;
        public Transform controllerTransform;
        public GameObject interactableObject;
    }

    /// <summary>
    /// VRTK-compatible event args for controller events
    /// </summary>
    public class VRControllerEventArgs : System.EventArgs
    {
        public GameObject controllerReference;
        public float buttonPressure;
    }
}
