using System;
using UnityEngine;

namespace StoryCore
{
    /// <summary>
    /// OBSOLETE: This component has been replaced by DesktopPlayerController.
    /// Kept for scene compatibility - can be safely removed from GameObjects.
    /// </summary>
    [Obsolete("Use StoryCore.VR.DesktopPlayerController instead")]
    public class ControlNonVrPlayer : MonoBehaviour
    {
        [SerializeField] private float m_SpawnPointLeftRightBound = 1;
        [SerializeField] private float m_SpawnPointForwardBackBound = 1;
        [SerializeField] private float m_SpawnPointUpperBound = 0.5f;
        [SerializeField] private float m_SpawnPointLowerBound = -1;

        private void Start()
        {
            Debug.LogWarning($"ControlNonVrPlayer on '{name}' is obsolete. Replace with DesktopPlayerController.", this);
        }
    }
}
