using UnityEngine;
using System;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 4 migration
public class VRTK_InteractableObject : MonoBehaviour
{
    public event InteractableObjectEventHandler InteractableObjectTouched;
    public event InteractableObjectEventHandler InteractableObjectUntouched;
    public event InteractableObjectEventHandler InteractableObjectGrabbed;
    public event InteractableObjectEventHandler InteractableObjectUngrabbed;
    public event InteractableObjectEventHandler InteractableObjectUsed;
    public event InteractableObjectEventHandler InteractableObjectUnused;

    public bool isGrabbed { get; private set; }
    public bool isTouched { get; private set; }
    public GameObject touchingObject { get; private set; }

    private void Awake()
    {
        Debug.LogWarning("VRTK_InteractableObject stub is active. This should be migrated to XRGrabInteractable + VRInteractionAdapter.");
    }
}

public delegate void InteractableObjectEventHandler(object sender, InteractableObjectEventArgs e);

public class InteractableObjectEventArgs : EventArgs
{
    public GameObject interactingObject;
}
