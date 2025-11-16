using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 2 migration with VRHeadsetFade
public class VRTK_HeadsetFade : MonoBehaviour
{
    // Instance methods (primary)
    public void Fade(Color targetColor, float duration)
    {
        Debug.LogWarning("VRTK_HeadsetFade instance Fade stub called.");
    }

    public void Unfade(float duration)
    {
        Debug.LogWarning("VRTK_HeadsetFade instance Unfade stub called.");
    }

    public bool IsFaded()
    {
        return false;
    }

    public bool IsTransitioning()
    {
        return false;
    }

    // Static methods for backward compatibility
    public static void Fade(Color targetColor, float duration, bool useFadeOverlay)
    {
        Debug.LogWarning("VRTK_HeadsetFade static Fade stub called. This should be migrated to VRHeadsetFade.");
    }

    public static void Unfade(float duration, bool useFadeOverlay)
    {
        Debug.LogWarning("VRTK_HeadsetFade static Unfade stub called.");
    }

    public static bool IsFaded(GameObject obj)
    {
        return false;
    }
}
