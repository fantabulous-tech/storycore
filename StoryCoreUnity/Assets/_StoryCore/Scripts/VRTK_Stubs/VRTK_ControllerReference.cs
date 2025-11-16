using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 3 migration
public class VRTK_ControllerReference
{
    public GameObject gameObject;
    public Transform transform;
    public uint index;
    public GameObject scriptAlias;
    public GameObject actual;

    public static VRTK_ControllerReference GetControllerReference(GameObject controller)
    {
        Debug.LogWarning("VRTK_ControllerReference stub called.");
        return new VRTK_ControllerReference
        {
            gameObject = controller,
            transform = controller?.transform,
            index = 0,
            scriptAlias = controller,
            actual = controller
        };
    }

    // Implicit conversion from GameObject
    public static implicit operator VRTK_ControllerReference(GameObject obj)
    {
        return GetControllerReference(obj);
    }
}
