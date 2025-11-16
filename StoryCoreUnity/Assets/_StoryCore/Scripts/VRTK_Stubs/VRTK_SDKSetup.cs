using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 2 migration
public class VRTK_SDKSetup
{
    public Transform actualHeadset;
    public GameObject actualLeftController;
    public GameObject actualRightController;

    public bool isValid => actualHeadset != null;

    public VRTK_SDKSetup()
    {
        Debug.LogWarning("VRTK_SDKSetup stub created.");
    }

    // Implicit bool operator for null checks
    public static implicit operator bool(VRTK_SDKSetup setup)
    {
        return setup != null && setup.isValid;
    }
}
