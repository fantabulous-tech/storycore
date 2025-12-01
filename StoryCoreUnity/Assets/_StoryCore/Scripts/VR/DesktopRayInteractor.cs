using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace StoryCore.VR
{
    /// <summary>
    /// Desktop ray interactor that uses mouse click instead of VR controller input.
    /// Automatically follows the main camera's rotation for aiming.
    /// Works with existing XR Interactables and TeleportationAnchors.
    /// </summary>
    public class DesktopRayInteractor : XRRayInteractor
    {
        [Header("Desktop Input")]
        [SerializeField] private MouseButton m_SelectButton = MouseButton.Left;
        
        [Header("Camera Following")]
        [Tooltip("If true, this interactor's rotation will follow the main camera. Disable if DesktopPlayerController is managing the hand transform.")]
        [SerializeField] private bool m_FollowCamera = false;
        [Tooltip("Offset from camera position (e.g., to simulate hand position)")]
        [SerializeField] private Vector3 m_PositionOffset = new Vector3(0.3f, -0.2f, 0.3f);
        
        public enum MouseButton
        {
            Left,
            Right,
            Middle
        }

        private bool m_WasSelectPressed;
        private bool m_IsSelectPressed;
        private Transform m_CameraTransform;
        private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor m_DisabledController;

        protected override void Awake()
        {
            base.Awake();
            
            // Disable XR input - we'll handle input ourselves
            selectInput.inputSourceMode = XRInputButtonReader.InputSourceMode.Unused;
            
            // Find the main camera
            m_CameraTransform = Camera.main?.transform;
            
            // Disable any XR controller component that might override our rotation
            var controller = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor>();
            if (controller != null && controller != this)
            {
                controller.enabled = false;
                m_DisabledController = controller;
            }
        }

        private void LateUpdate()
        {
            if (m_FollowCamera && m_CameraTransform != null)
            {
                // Match camera rotation for aiming
                transform.rotation = m_CameraTransform.rotation;
                
                // Position relative to camera (simulates hand position)
                transform.position = m_CameraTransform.TransformPoint(m_PositionOffset);
            }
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

        private void OnDisable()
        {
            // Re-enable any controller we disabled
            if (m_DisabledController != null)
            {
                m_DisabledController.enabled = true;
            }
        }
    }
}

