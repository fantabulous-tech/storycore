using UnityEngine;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 2 migration with VRDeviceFinder
public static class VRTK_DeviceFinder
{
    public static Transform HeadsetTransform()
    {
        Debug.LogWarning("VRTK_DeviceFinder stub called. Use VRDeviceFinder instead.");
        return Camera.main?.transform;
    }

    public static Camera HeadsetCamera()
    {
        Debug.LogWarning("VRTK_DeviceFinder stub called. Use VRDeviceFinder instead.");
        return Camera.main;
    }

    public static Transform PlayAreaTransform()
    {
        Debug.LogWarning("VRTK_DeviceFinder stub called. Use VRDeviceFinder instead.");
        return null;
    }

    public static VRTK_ControllerReference GetControllerReferenceForHand(SDK_BaseController.ControllerHand hand)
    {
        Debug.LogWarning("VRTK_DeviceFinder.GetControllerReferenceForHand stub called.");
        return new VRTK_ControllerReference();
    }
}
