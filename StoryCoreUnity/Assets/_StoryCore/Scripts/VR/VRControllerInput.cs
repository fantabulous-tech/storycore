using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;
using System;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_ControllerEvents with Unity XR Input System
    /// Provides VRTK-compatible events for backward compatibility
    /// Attach to the same GameObject as ActionBasedController
    /// </summary>
    [RequireComponent(typeof(ActionBasedController))]
    public class VRControllerInput : MonoBehaviour
    {
        public enum ButtonType
        {
            Trigger,
            Grip,
            Primary,        // A/X button
            Secondary,      // B/Y button
            Touchpad,
            Joystick
        }

        // VRTK-compatible button events
        public event EventHandler<VRControllerEventArgs> TriggerPressed;
        public event EventHandler<VRControllerEventArgs> TriggerReleased;
        public event EventHandler<VRControllerEventArgs> TriggerHairlineStart;
        public event EventHandler<VRControllerEventArgs> TriggerHairlineEnd;

        public event EventHandler<VRControllerEventArgs> GripPressed;
        public event EventHandler<VRControllerEventArgs> GripReleased;

        public event EventHandler<VRControllerEventArgs> TouchpadPressed;
        public event EventHandler<VRControllerEventArgs> TouchpadReleased;
        public event EventHandler<VRControllerEventArgs> TouchpadTouchStart;
        public event EventHandler<VRControllerEventArgs> TouchpadTouchEnd;

        public event EventHandler<VRControllerEventArgs> ButtonOnePressed;
        public event EventHandler<VRControllerEventArgs> ButtonOneReleased;

        public event EventHandler<VRControllerEventArgs> ButtonTwoPressed;
        public event EventHandler<VRControllerEventArgs> ButtonTwoReleased;

        // State tracking (VRTK-compatible properties)
        public bool gripPressed { get; private set; }
        public bool triggerPressed { get; private set; }
        public bool triggerHairlinePressed { get; private set; }
        public bool touchpadPressed { get; private set; }
        public bool touchpadTouched { get; private set; }
        public bool buttonOnePressed { get; private set; }
        public bool buttonTwoPressed { get; private set; }

        public float triggerAxisValue { get; private set; }
        public float gripAxisValue { get; private set; }
        public Vector2 touchpadAxis { get; private set; }

        [Header("Input Thresholds")]
        [SerializeField, Range(0f, 1f)] private float m_TriggerPressThreshold = 0.75f;
        [SerializeField, Range(0f, 1f)] private float m_TriggerHairlineThreshold = 0.1f;
        [SerializeField, Range(0f, 1f)] private float m_GripPressThreshold = 0.75f;

        private ActionBasedController m_Controller;
        private bool m_Initialized;

        // Previous frame state for edge detection
        private bool m_PrevGripPressed;
        private bool m_PrevTriggerPressed;
        private bool m_PrevTriggerHairlinePressed;
        private bool m_PrevTouchpadPressed;
        private bool m_PrevTouchpadTouched;
        private bool m_PrevButtonOnePressed;
        private bool m_PrevButtonTwoPressed;

        private void Awake()
        {
            m_Controller = GetComponent<ActionBasedController>();

            if (m_Controller == null)
            {
                Debug.LogError("VRControllerInput: No ActionBasedController found. This component requires ActionBasedController.", this);
                enabled = false;
                return;
            }

            m_Initialized = true;
        }

        private void Update()
        {
            if (!m_Initialized || m_Controller == null)
                return;

            UpdateInputStates();
            DetectAndFireEvents();
        }

        private void UpdateInputStates()
        {
            // Store previous states
            m_PrevGripPressed = gripPressed;
            m_PrevTriggerPressed = triggerPressed;
            m_PrevTriggerHairlinePressed = triggerHairlinePressed;
            m_PrevTouchpadPressed = touchpadPressed;
            m_PrevTouchpadTouched = touchpadTouched;
            m_PrevButtonOnePressed = buttonOnePressed;
            m_PrevButtonTwoPressed = buttonTwoPressed;

            // Read trigger axis
            triggerAxisValue = ReadAxisValue(m_Controller.activateAction);
            triggerPressed = triggerAxisValue >= m_TriggerPressThreshold;
            triggerHairlinePressed = triggerAxisValue >= m_TriggerHairlineThreshold;

            // Read grip axis
            gripAxisValue = ReadAxisValue(m_Controller.selectAction);
            gripPressed = gripAxisValue >= m_GripPressThreshold;

            // Read touchpad/joystick
            touchpadAxis = ReadVector2Value(m_Controller.translateAnchorAction);
            touchpadPressed = ReadButtonValue(m_Controller.translateAnchorAction);
            touchpadTouched = touchpadAxis.sqrMagnitude > 0.01f;

            // Read face buttons (primary/secondary)
            buttonOnePressed = ReadButtonValue(m_Controller.uiPressAction); // Primary
            buttonTwoPressed = false; // Secondary - may need different action reference
        }

        private void DetectAndFireEvents()
        {
            var eventArgs = new VRControllerEventArgs
            {
                controllerReference = gameObject,
                buttonPressure = 0f
            };

            // Trigger events
            if (triggerPressed && !m_PrevTriggerPressed)
            {
                eventArgs.buttonPressure = triggerAxisValue;
                TriggerPressed?.Invoke(this, eventArgs);
            }
            else if (!triggerPressed && m_PrevTriggerPressed)
            {
                TriggerReleased?.Invoke(this, eventArgs);
            }

            // Trigger hairline events
            if (triggerHairlinePressed && !m_PrevTriggerHairlinePressed)
            {
                eventArgs.buttonPressure = triggerAxisValue;
                TriggerHairlineStart?.Invoke(this, eventArgs);
            }
            else if (!triggerHairlinePressed && m_PrevTriggerHairlinePressed)
            {
                TriggerHairlineEnd?.Invoke(this, eventArgs);
            }

            // Grip events
            if (gripPressed && !m_PrevGripPressed)
            {
                eventArgs.buttonPressure = gripAxisValue;
                GripPressed?.Invoke(this, eventArgs);
            }
            else if (!gripPressed && m_PrevGripPressed)
            {
                GripReleased?.Invoke(this, eventArgs);
            }

            // Touchpad press events
            if (touchpadPressed && !m_PrevTouchpadPressed)
            {
                TouchpadPressed?.Invoke(this, eventArgs);
            }
            else if (!touchpadPressed && m_PrevTouchpadPressed)
            {
                TouchpadReleased?.Invoke(this, eventArgs);
            }

            // Touchpad touch events
            if (touchpadTouched && !m_PrevTouchpadTouched)
            {
                TouchpadTouchStart?.Invoke(this, eventArgs);
            }
            else if (!touchpadTouched && m_PrevTouchpadTouched)
            {
                TouchpadTouchEnd?.Invoke(this, eventArgs);
            }

            // Button One events
            if (buttonOnePressed && !m_PrevButtonOnePressed)
            {
                ButtonOnePressed?.Invoke(this, eventArgs);
            }
            else if (!buttonOnePressed && m_PrevButtonOnePressed)
            {
                ButtonOneReleased?.Invoke(this, eventArgs);
            }

            // Button Two events
            if (buttonTwoPressed && !m_PrevButtonTwoPressed)
            {
                ButtonTwoPressed?.Invoke(this, eventArgs);
            }
            else if (!buttonTwoPressed && m_PrevButtonTwoPressed)
            {
                ButtonTwoReleased?.Invoke(this, eventArgs);
            }
        }

        private float ReadAxisValue(InputActionProperty actionProperty)
        {
            if (actionProperty.action == null)
                return 0f;

            return actionProperty.action.ReadValue<float>();
        }

        private bool ReadButtonValue(InputActionProperty actionProperty)
        {
            if (actionProperty.action == null)
                return false;

            return actionProperty.action.ReadValue<float>() > 0.5f;
        }

        private Vector2 ReadVector2Value(InputActionProperty actionProperty)
        {
            if (actionProperty.action == null)
                return Vector2.zero;

            return actionProperty.action.ReadValue<Vector2>();
        }

        /// <summary>
        /// Check if a specific button type is currently pressed
        /// </summary>
        public bool IsButtonPressed(ButtonType buttonType)
        {
            switch (buttonType)
            {
                case ButtonType.Trigger:
                    return triggerPressed;
                case ButtonType.Grip:
                    return gripPressed;
                case ButtonType.Primary:
                    return buttonOnePressed;
                case ButtonType.Secondary:
                    return buttonTwoPressed;
                case ButtonType.Touchpad:
                case ButtonType.Joystick:
                    return touchpadPressed;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Send haptic feedback to the controller
        /// VRTK-compatible method signature
        /// </summary>
        public void TriggerHapticPulse(float strength, float duration = 0.5f)
        {
            if (m_Controller != null)
            {
                m_Controller.SendHapticImpulse(strength, duration);
            }
        }

        /// <summary>
        /// Get the controller transform (for compatibility)
        /// </summary>
        public Transform GetControllerTransform()
        {
            return transform;
        }
    }
}
