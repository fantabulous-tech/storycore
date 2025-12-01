using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace StoryCore.VR
{
    /// <summary>
    /// FPS-style desktop controller for non-VR play.
    /// Handles mouse look and WASD movement.
    /// Disables TrackedPoseDriver to take over camera control.
    /// Automatically detects spawn point teleports and updates facing direction.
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
        
        [Header("References")]
        [SerializeField] private Transform m_CameraTransform;
        [Tooltip("Optional: Hand/pointer (with DesktopRayInteractor) that should follow camera direction")]
        [SerializeField] private Transform m_HandTransform;
        [Tooltip("Offset from camera for hand position")]
        [SerializeField] private Vector3 m_HandOffset = new Vector3(0.3f, -0.2f, 0.5f);
        
        [Header("Cursor")]
        [SerializeField] private bool m_LockCursor = true;
        
        private float m_Pitch;
        private float m_Yaw;
        private bool m_CursorLocked;
        private bool m_Initialized;
        
        private Vector2 m_MoveInput;
        private Vector2 m_LookInput;
        private bool m_IsSprinting;
        
        private TrackedPoseDriver m_DisabledPoseDriver;
        
        // Teleport detection
        private Vector3 m_LastPosition;
        private float m_LastYaw;
        private const float TeleportThreshold = 1f;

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
            }
            
            // Auto-find hand transform if not assigned (look for DesktopRayInteractor)
            if (m_HandTransform == null)
            {
                var rayInteractor = GetComponentInChildren<DesktopRayInteractor>();
                if (rayInteractor != null)
                {
                    m_HandTransform = rayInteractor.transform;
                    Debug.Log($"DesktopPlayerController: Auto-found hand transform: {m_HandTransform.name}", this);
                }
            }
            
            if (m_LockCursor)
            {
                LockCursor();
            }
        }

        /// <summary>
        /// Initialize rotation after spawn teleport has completed.
        /// </summary>
        private void InitializeRotation()
        {
            m_Initialized = true;
            
            // Use the XR Origin's current rotation (set by spawn teleport)
            m_Yaw = transform.eulerAngles.y;
            
            // Get pitch from camera's current local rotation
            Vector3 euler = m_CameraTransform.localEulerAngles;
            m_Pitch = euler.x > 180 ? euler.x - 360 : euler.x;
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
            if (!m_Initialized)
            {
                InitializeRotation();
                m_LastPosition = transform.position;
                m_LastYaw = m_Yaw;
            }
            
            // Detect teleportation (position jumped significantly)
            float distanceMoved = Vector3.Distance(transform.position, m_LastPosition);
            if (distanceMoved > TeleportThreshold)
            {
                OnTeleported();
            }
            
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
            float newYaw = transform.eulerAngles.y;
            
            // Only update if rotation changed significantly
            float yawDiff = Mathf.Abs(Mathf.DeltaAngle(m_LastYaw, newYaw));
            if (yawDiff > 5f)
            {
                m_Yaw = newYaw;
                m_Pitch = 0;
            }
        }

        private void ApplyRotation()
        {
            transform.rotation = Quaternion.Euler(0, m_Yaw, 0);
            m_CameraTransform.localRotation = Quaternion.Euler(m_Pitch, 0, 0);
        }

        private void ReadInput()
        {
            m_MoveInput = Vector2.zero;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed) m_MoveInput.y += 1;
                if (Keyboard.current.sKey.isPressed) m_MoveInput.y -= 1;
                if (Keyboard.current.aKey.isPressed) m_MoveInput.x -= 1;
                if (Keyboard.current.dKey.isPressed) m_MoveInput.x += 1;
                m_IsSprinting = Keyboard.current.leftShiftKey.isPressed;
            }
            
            if (Mouse.current != null)
            {
                m_LookInput = Mouse.current.delta.ReadValue();
            }
        }

        private void HandleCursorLock()
        {
            if (Keyboard.current != null && Keyboard.current[Key.Escape].wasPressedThisFrame)
            {
                UnlockCursor();
            }
            
            if (!m_CursorLocked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                LockCursor();
            }
        }

        private void HandleLook()
        {
            m_Yaw += m_LookInput.x * m_LookSensitivity;
            m_Pitch -= m_LookInput.y * m_LookSensitivity;
            m_Pitch = Mathf.Clamp(m_Pitch, m_MinPitch, m_MaxPitch);
        }

        private void HandleMovement()
        {
            if (m_MoveInput.sqrMagnitude < 0.01f) return;
            
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            
            Vector3 moveDir = (forward * m_MoveInput.y + right * m_MoveInput.x).normalized;
            float speed = m_IsSprinting ? m_MoveSpeed * m_SprintMultiplier : m_MoveSpeed;
            
            transform.position += moveDir * speed * Time.deltaTime;
        }

        private void UpdateHandPosition()
        {
            if (m_HandTransform != null && m_CameraTransform != null)
            {
                // Position hand relative to camera
                m_HandTransform.position = m_CameraTransform.TransformPoint(m_HandOffset);
                // Match camera rotation for aiming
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
