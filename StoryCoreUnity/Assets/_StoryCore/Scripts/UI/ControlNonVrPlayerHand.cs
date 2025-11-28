using System;
using UnityEngine;

namespace StoryCore
{
    /// <summary>
    /// OBSOLETE: This component has been replaced by DesktopPlayerController + DesktopRayInteractor.
    /// Kept for scene compatibility - can be safely removed from GameObjects.
    /// </summary>
    [Obsolete("Use StoryCore.VR.DesktopPlayerController with DesktopRayInteractor instead")]
    public class ControlNonVrPlayerHand : MonoBehaviour
    {
        [SerializeField] private bool m_EnablePointing = true;
        [SerializeField] private Vector3 m_CloseOffset = Vector3.down * 0.1f;
        [SerializeField] private float m_ShiftSpeed = 0.3f;
        [SerializeField] private Vector3 m_RotationOffset;

        public bool DisableHandUpdate { get; set; }

        private void Start()
        {
            Debug.LogWarning($"ControlNonVrPlayerHand on '{name}' is obsolete. Replace with DesktopPlayerController + DesktopRayInteractor.", this);
        }
    }
}
