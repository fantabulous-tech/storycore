using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace StoryCore.VR
{
    /// <summary>
    /// Desktop ray interactor that uses mouse click instead of VR controller input.
    /// Attach to a hand/pointer object that follows the camera.
    /// Works with existing XR Interactables and VRInteractionAdapter.
    /// </summary>
    public class DesktopRayInteractor : XRRayInteractor
    {
        [Header("Desktop Input")]
        [SerializeField] private MouseButton m_SelectButton = MouseButton.Left;
        
        public enum MouseButton
        {
            Left,
            Right,
            Middle
        }

        private bool m_WasSelectPressed;
        private bool m_IsSelectPressed;

        protected override void Awake()
        {
            base.Awake();
            
            // Disable XR input - we'll handle input ourselves
            selectInput.inputSourceMode = XRInputButtonReader.InputSourceMode.Unused;
        }

        public override void PreprocessInteractor(XRInteractionUpdateOrder.UpdatePhase updatePhase)
        {
            base.PreprocessInteractor(updatePhase);
            
            if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic)
            {
                UpdateDesktopInput();
            }
        }

        private void UpdateDesktopInput()
        {
            m_WasSelectPressed = m_IsSelectPressed;
            
            if (Mouse.current != null)
            {
                m_IsSelectPressed = m_SelectButton switch
                {
                    MouseButton.Left => Mouse.current.leftButton.isPressed,
                    MouseButton.Right => Mouse.current.rightButton.isPressed,
                    MouseButton.Middle => Mouse.current.middleButton.isPressed,
                    _ => false
                };
            }
            else
            {
                m_IsSelectPressed = false;
            }
        }

        /// <summary>
        /// Override to use mouse input instead of XR controller input.
        /// </summary>
        public override bool isSelectActive
        {
            get
            {
                // Check if cursor is locked (player is in control mode)
                if (Cursor.lockState != CursorLockMode.Locked)
                    return false;
                    
                return m_IsSelectPressed;
            }
        }

        /// <summary>
        /// Detect when select was just pressed this frame.
        /// </summary>
        protected bool selectPressedThisFrame => m_IsSelectPressed && !m_WasSelectPressed;

        /// <summary>
        /// Detect when select was just released this frame.
        /// </summary>
        protected bool selectReleasedThisFrame => !m_IsSelectPressed && m_WasSelectPressed;
    }
}

