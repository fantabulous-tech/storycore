using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using Unity.XR.CoreUtils;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_SDKManager - manages XR Origin and lifecycle
    /// Provides backward compatibility with VRTK patterns
    /// </summary>
    public class XRSetupManager : MonoBehaviour
    {
        public static XRSetupManager instance { get; private set; }

        public XROrigin xrOrigin { get; private set; }
        public XRInteractionManager interactionManager { get; private set; }

        // VRTK compatibility - event when XR setup changes
        public event System.EventHandler<XRSetupChangeEventArgs> LoadedSetupChanged;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Multiple XRSetupManager instances detected. Destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeXRComponents();
        }

        private void InitializeXRComponents()
        {
            // Find or create XR components
            xrOrigin = FindObjectOfType<XROrigin>();
            interactionManager = FindObjectOfType<XRInteractionManager>();

            if (xrOrigin == null)
            {
                Debug.LogWarning("XRSetupManager: No XROrigin found in scene. XR functionality will be limited.");
            }

            if (interactionManager == null)
            {
                Debug.LogWarning("XRSetupManager: No XRInteractionManager found in scene. Creating one.");
                var managerObj = new GameObject("XR Interaction Manager");
                interactionManager = managerObj.AddComponent<XRInteractionManager>();
                managerObj.transform.SetParent(transform);
            }

            // Fire the setup changed event (VRTK compatibility)
            if (xrOrigin != null)
            {
                LoadedSetupChanged?.Invoke(this, new XRSetupChangeEventArgs { newOrigin = xrOrigin });
            }
        }

        /// <summary>
        /// Get controller by input device characteristics (left/right hand)
        /// </summary>
        public XRController GetController(UnityEngine.XR.InputDeviceCharacteristics characteristics)
        {
            if (xrOrigin == null)
                return null;

            var controllers = FindObjectsOfType<XRController>();
            foreach (var controller in controllers)
            {
                if (controller.inputDevice.isValid &&
                    (controller.inputDevice.characteristics & characteristics) == characteristics)
                {
                    return controller;
                }
            }

            return null;
        }

        /// <summary>
        /// Subscribe to setup changed events (VRTK compatibility method)
        /// </summary>
        public void SubscribeLoadedSetupChanged(System.EventHandler<XRSetupChangeEventArgs> handler)
        {
            LoadedSetupChanged += handler;
        }

        /// <summary>
        /// Unsubscribe from setup changed events (VRTK compatibility method)
        /// </summary>
        public void UnsubscribeLoadedSetupChanged(System.EventHandler<XRSetupChangeEventArgs> handler)
        {
            LoadedSetupChanged -= handler;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }

    /// <summary>
    /// Event args for XR setup changes (VRTK compatibility)
    /// </summary>
    public class XRSetupChangeEventArgs : System.EventArgs
    {
        public XROrigin newOrigin;
        public XROrigin previousOrigin;
    }
}
