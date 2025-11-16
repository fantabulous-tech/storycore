using UnityEngine;
using System;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 4 migration
public class VRTK_InteractTouch : MonoBehaviour
{
    public event ObjectInteractEventHandler ControllerTouchInteractableObject;
    public event ObjectInteractEventHandler ControllerUntouchInteractableObject;

    public GameObject touchedObject { get; private set; }

    private void Awake()
    {
        Debug.LogWarning("VRTK_InteractTouch stub is active. This should be migrated to XR Direct Interactor.");
    }
}

public class VRTK_InteractUse : MonoBehaviour
{
    public event ObjectInteractEventHandler ControllerUseInteractableObject;
    public event ObjectInteractEventHandler ControllerUnuseInteractableObject;

    public GameObject usingObject { get; private set; }

    public bool IsUseButtonPressed()
    {
        return false;
    }

    public void AttemptUse()
    {
        Debug.LogWarning("VRTK_InteractUse.AttemptUse() stub called.");
    }

    public void ForceStopUsing()
    {
        Debug.LogWarning("VRTK_InteractUse.ForceStopUsing() stub called.");
    }

    private void Awake()
    {
        Debug.LogWarning("VRTK_InteractUse stub is active. This should be migrated to XR Activate events.");
    }
}

public class VRTK_InteractGrab : MonoBehaviour
{
    public event ControllerInteractionEventHandler GrabButtonPressed;
    public event ControllerInteractionEventHandler GrabButtonReleased;

    public GameObject grabbedObject { get; private set; }

    public bool IsGrabButtonPressed()
    {
        return false;
    }

    private void Awake()
    {
        Debug.LogWarning("VRTK_InteractGrab stub is active. This should be migrated to XR Direct Interactor select events.");
    }
}

public delegate void ObjectInteractEventHandler(object sender, ObjectInteractEventArgs e);

public class ObjectInteractEventArgs : EventArgs
{
    public GameObject target;
}
