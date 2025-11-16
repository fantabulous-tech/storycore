using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 3 migration
public class VRTK_BezierPointerRenderer : MonoBehaviour
{
    public Material pointerMaterial;
    public Color pointerColor = Color.white;
    public float pointerThickness = 0.002f;

    private void Awake()
    {
        Debug.LogWarning("VRTK_BezierPointerRenderer stub is active. This should be migrated to XR Line Renderer.");
    }
}
