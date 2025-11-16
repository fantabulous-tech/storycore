using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 2 migration
public class VRTK_PlayerObject : MonoBehaviour
{
    public enum ObjectTypes
    {
        Null,
        Headset,
        Controller_Left,
        Controller_Right,
        Pointer,
        Highlighter,
        Collider
    }

    public ObjectTypes objectType = ObjectTypes.Headset;

    private void Awake()
    {
        Debug.LogWarning("VRTK_PlayerObject stub is active. This should be migrated to XR Origin components.");
    }
}
