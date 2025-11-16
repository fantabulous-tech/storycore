using UnityEngine;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_DeviceFinder - static device lookup helpers
    /// Provides backward compatibility with VRTK device finding patterns
    /// </summary>
    public static class VRDeviceFinder
    {
        /// <summary>
        /// Get the headset transform (camera transform)
        /// Replaces: VRTK_DeviceFinder.HeadsetTransform()
        /// </summary>
        public static Transform HeadsetTransform()
        {
            if (XRSetupManager.instance == null || XRSetupManager.instance.xrOrigin == null)
                return null;

            return XRSetupManager.instance.xrOrigin.Camera?.transform;
        }

        /// <summary>
        /// Get the play area transform (XR Origin transform)
        /// Replaces: VRTK_DeviceFinder.PlayAreaTransform()
        /// </summary>
        public static Transform PlayAreaTransform()
        {
            if (XRSetupManager.instance == null || XRSetupManager.instance.xrOrigin == null)
                return null;

            return XRSetupManager.instance.xrOrigin.Origin?.transform;
        }

        /// <summary>
        /// Get the headset camera
        /// Replaces: VRTK_DeviceFinder.HeadsetCamera()
        /// </summary>
        public static Camera HeadsetCamera()
        {
            if (XRSetupManager.instance == null || XRSetupManager.instance.xrOrigin == null)
                return null;

            return XRSetupManager.instance.xrOrigin.Camera;
        }

        /// <summary>
        /// Check if VR is active and headset is present
        /// </summary>
        public static bool IsVRActive()
        {
            return HeadsetCamera() != null;
        }
    }
}
