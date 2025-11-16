using UnityEngine;
using System;

// TEMPORARY STUB - This is a placeholder to allow compilation
// Will be replaced during Phase 2 migration with XRSetupManager
public class VRTK_SDKManager : MonoBehaviour
{
    [Obsolete("VRTK_SDKManager is deprecated. Use StoryCore.VR.XRSetupManager instead.")]
    public static VRTK_SDKManager instance { get; private set; }

    public event LoadedSetupChangeEventHandler LoadedSetupChanged;

    public bool forceSimulatorInEditor = false;

    private void Awake()
    {
        instance = this;
        Debug.LogWarning("VRTK_SDKManager stub is active. This should be migrated to XRSetupManager.");
    }

    // Instance methods
    public static void SubscribeLoadedSetupChanged(LoadedSetupChangeEventHandler handler)
    {
        if (instance != null)
        {
            instance.LoadedSetupChanged += handler;
        }
    }

    public static void UnsubscribeLoadedSetupChanged(LoadedSetupChangeEventHandler handler)
    {
        if (instance != null)
        {
            instance.LoadedSetupChanged -= handler;
        }
    }

    public static VRTK_SDKSetup GetLoadedSDKSetup()
    {
        Debug.LogWarning("VRTK_SDKManager.GetLoadedSDKSetup() stub called.");
        return new VRTK_SDKSetup();
    }

    public class LoadedSetupChangeEventArgs : EventArgs
    {
        public VRTK_SDKSetup previousSetup;
        public VRTK_SDKSetup currentSetup;
        public Transform actualHeadset;
    }
}

public delegate void LoadedSetupChangeEventHandler(VRTK_SDKManager sender, VRTK_SDKManager.LoadedSetupChangeEventArgs e);

public class VRTK_SDKManagerEventArgs : EventArgs
{
    public object previousSetup;
    public object currentSetup;
}
