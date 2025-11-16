using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 3 migration
public class VRTK_BasePointerRenderer : MonoBehaviour
{
    public enum VisibilityStates
    {
        OnWhenActive,
        AlwaysOn,
        AlwaysOff
    }

    public Material pointerMaterial;
    public Color pointerColor = Color.white;
    public float pointerThickness = 0.002f;
    public VisibilityStates tracerVisibility = VisibilityStates.OnWhenActive;

    private void Awake()
    {
        Debug.LogWarning("VRTK_BasePointerRenderer stub is active. This should be migrated to XR Line Renderer.");
    }

    public bool IsValidCollision()
    {
        return false;
    }
}
