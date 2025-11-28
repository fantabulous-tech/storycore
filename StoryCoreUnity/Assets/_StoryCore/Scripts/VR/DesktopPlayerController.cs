using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace StoryCore.VR
{
    /// <summary>
    /// FPS-style desktop controller for non-VR play.
    /// Handles mouse look and WASD movement.
    /// Disables TrackedPoseDriver to take over camera control.
    /// </summary>
    public class DesktopPlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float m_MoveSpeed = 5f;
        [SerializeField] private float m_SprintMultiplier = 1.5f;
        
        [Header("Look")]
        [SerializeField] private float m_LookSensitivity = 0.1f;
        [SerializeField] private float m_MinPitch = -89f;
        [SerializeField] private float m_MaxPitch = 89f;
        [Tooltip("Optional: Use this transform's forward direction for initial facing. If not set, uses camera forward.")]
        [SerializeField] private Transform m_InitialFacingReference;
        [Tooltip("Additional yaw offset in degrees (use 180 if facing backwards)")]
        [SerializeField] private float m_InitialYawOffset = 0f;
        
        [Header("References")]
        [SerializeField] private Transform m_CameraTransform;
        [Tooltip("Optional: Hand/pointer that should follow camera direction")]
        [SerializeField] private Transform m_HandTransform;
        
        [Header("Cursor")]
        [SerializeField] private bool m_LockCursor = true;
        [SerializeField] private KeyCode m_UnlockCursorKey = KeyCode.Escape;
        
        private float m_Pitch;
        private float m_Yaw;
        private bool m_CursorLocked;
        private bool m_Initialized;
        private int m_InitDelayFrames = 2; // Wait for spawn teleport to complete
        
        private Vector2 m_MoveInput;
        private Vector2 m_LookInput;
        private bool m_IsSprinting;
        
        private TrackedPoseDriver m_DisabledPoseDriver;
        
        // Teleport detection
        private Vector3 m_LastPosition;
        private float m_LastYaw;
        private const float TeleportThreshold = 1f; // Distance that counts as teleport

        private void Start()
        {
            // Auto-find camera if not assigned
            if (m_CameraTransform == null)
            {
                m_CameraTransform = Camera.main?.transform;
            }
            
            if (m_CameraTransform == null)
            {
                Debug.LogError("DesktopPlayerController: No camera found!", this);
                enabled = false;
                return;
            }
            
            // Disable TrackedPoseDriver on camera - it overrides our rotation
            m_DisabledPoseDriver = m_CameraTransform.GetComponent<TrackedPoseDriver>();
            if (m_DisabledPoseDriver != null)
            {
                m_DisabledPoseDriver.enabled = false;
                Debug.Log("DesktopPlayerController: Disabled TrackedPoseDriver for desktop mode.", this);
            }
            
            // Yaw/pitch initialization is delayed to wait for spawn teleport
            // See InitializeRotation() called from LateUpdate
            
            if (m_LockCursor)
            {
                LockCursor();
            }
        }

        /// <summary>
        /// Initialize rotation after spawn teleport has completed.
        /// Called from LateUpdate after a delay to ensure SpawnPoint has run.
        /// </summary>
        private void InitializeRotation()
        {
            m_Initialized = true;
            
            // Now get yaw from the XR Origin's rotation (set by spawn teleport)
            // or from the reference transform if specified
            if (m_InitialFacingReference != null)
            {
                Vector3 facingForward = m_InitialFacingReference.forward;
                facingForward.y = 0;
                if (facingForward.sqrMagnitude > 0.001f)
                {
                    m_Yaw = Quaternion.LookRotation(facingForward).eulerAngles.y;
                }
                else
                {
                    m_Yaw = transform.eulerAngles.y;
                }
            }
            else
            {
                // Use the XR Origin's current rotation (set by spawn teleport)
                m_Yaw = transform.eulerAngles.y;
            }
            
            // Apply yaw offset
            m_Yaw += m_InitialYawOffset;
            
            // Get pitch from camera's current local rotation
            Vector3 euler = m_CameraTransform.localEulerAngles;
            m_Pitch = euler.x > 180 ? euler.x - 360 : euler.x;
            
            Debug.Log($"DesktopPlayerController: Initialized rotation - Yaw: {m_Yaw}, Pitch: {m_Pitch}", this);
        }

        private void Update()
        {
            ReadInput();
            HandleCursorLock();
            
            if (m_CursorLocked)
            {
                HandleLook();
                HandleMovement();
            }
        }

        private void LateUpdate()
        {
            // Wait for spawn teleport to complete before initializing rotation
            if (!m_Initialized)
            {
                if (m_InitDelayFrames > 0)
                {
                    m_InitDelayFrames--;
                    return; // Don't apply any rotation yet
                }
                InitializeRotation();
                m_LastPosition = transform.position;
                m_LastYaw = m_Yaw;
            }
            
            // Detect teleportation (position jumped significantly)
            float distanceMoved = Vector3.Distance(transform.position, m_LastPosition);
            if (distanceMoved > TeleportThreshold)
            {
                // We were teleported! Update yaw from new XR Origin rotation
                OnTeleported();
            }
            
            // Apply rotation (TrackedPoseDriver is disabled, so we have full control)
            ApplyRotation();
            UpdateHandPosition();
            
            // Track for next frame
            m_LastPosition = transform.position;
            m_LastYaw = m_Yaw;
        }

        /// <summary>
        /// Called when teleportation is detected. Updates yaw to match new spawn point.
        /// </summary>
        private void OnTeleported()
        {
            // Read the new yaw from XR Origin (set by VRUtils.Teleport)
            float newYaw = transform.eulerAngles.y;
            
            // Only update if significantly different (the teleport changed our rotation)
            float yawDiff = Mathf.Abs(Mathf.DeltaAngle(m_LastYaw, newYaw));
            if (yawDiff > 5f)
            {
                m_Yaw = newYaw + m_InitialYawOffset;
                m_Pitch = 0; // Reset pitch on teleport
                Debug.Log($"DesktopPlayerController: Teleported - New Yaw: {m_Yaw}", this);
            }
        }

        private void ApplyRotation()
        {
            transform.rotation = Quaternion.Euler(0, m_Yaw, 0);
            m_CameraTransform.localRotation = Quaternion.Euler(m_Pitch, 0, 0);
        }

        private void ReadInput()
        {
            // Movement input (WASD)
            m_MoveInput = Vector2.zero;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed) m_MoveInput.y += 1;
                if (Keyboard.current.sKey.isPressed) m_MoveInput.y -= 1;
                if (Keyboard.current.aKey.isPressed) m_MoveInput.x -= 1;
                if (Keyboard.current.dKey.isPressed) m_MoveInput.x += 1;
                m_IsSprinting = Keyboard.current.leftShiftKey.isPressed;
            }
            
            // Look input (mouse delta)
            if (Mouse.current != null)
            {
                m_LookInput = Mouse.current.delta.ReadValue();
            }
        }

        private void HandleCursorLock()
        {
            // Unlock with escape
            if (Keyboard.current != null && Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                UnlockCursor();
            }
            
            // Re-lock with click
            if (!m_CursorLocked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                LockCursor();
            }
        }

        private void HandleLook()
        {
            // Apply mouse look - rotation is applied in LateUpdate
            m_Yaw += m_LookInput.x * m_LookSensitivity;
            m_Pitch -= m_LookInput.y * m_LookSensitivity;
            m_Pitch = Mathf.Clamp(m_Pitch, m_MinPitch, m_MaxPitch);
        }

        private void HandleMovement()
        {
            if (m_MoveInput.sqrMagnitude < 0.01f) return;
            
            // Calculate movement direction relative to player facing
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            
            Vector3 moveDir = (forward * m_MoveInput.y + right * m_MoveInput.x).normalized;
            float speed = m_IsSprinting ? m_MoveSpeed * m_SprintMultiplier : m_MoveSpeed;
            
            transform.position += moveDir * speed * Time.deltaTime;
        }

        private void UpdateHandPosition()
        {
            // Make hand point in same direction as camera
            if (m_HandTransform != null)
            {
                m_HandTransform.rotation = m_CameraTransform.rotation;
            }
        }

        private void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            m_CursorLocked = true;
        }

        private void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            m_CursorLocked = false;
        }

        private void OnDisable()
        {
            UnlockCursor();
            
            // Re-enable TrackedPoseDriver if we disabled it
            if (m_DisabledPoseDriver != null)
            {
                m_DisabledPoseDriver.enabled = true;
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && m_LockCursor && enabled)
            {
                LockCursor();
            }
        }
    }
}

