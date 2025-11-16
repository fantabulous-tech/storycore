using CoreUtils;
using CoreUtils.GameVariables;
using StoryCore.Utils;
using StoryCore.VR;
using UnityEngine;
using UnityEngine.XR;

namespace StoryCore {
    public class FollowHand : MonoBehaviour {
        [SerializeField] private float m_Offset = 0.1f;
        [SerializeField] private GameVariableBool m_DisableGameVarBool;

        private GameObject m_Target;
        private Transform m_TargetTransform;
        private bool m_FollowEnabled;
        private VRControllerInput m_Right;
        private VRControllerInput m_Left;

        private Transform TargetTransform => UnityUtils.GetOrSet(ref m_TargetTransform, UpdateHandTarget);

        private void Start() {
            UpdateHandTarget();
            if (XRSetupManager.instance != null) {
                XRSetupManager.instance.LoadedSetupChanged += OnSetupChanged;
            }
        }

        private void Update() {
            if (m_DisableGameVarBool != null && m_DisableGameVarBool.Value) {
                return;
            }
            if (TargetTransform && m_FollowEnabled) {
                transform.position = TargetTransform.position + Vector3.up*m_Offset;
            }
        }

        private void OnSetupChanged(object sender, XRSetupChangeEventArgs e) {
            if (e.newOrigin != null) {
                UpdateHandTarget();
            }
        }

        private Transform UpdateHandTarget() {
            if (XRSetupManager.instance == null || XRSetupManager.instance.xrOrigin == null) {
                return null;
            }

            if (m_Right != null) {
                m_Right.TriggerPressed -= OnTriggerPressed;
                m_Right.TriggerReleased -= OnTriggerReleased;
            }
            if (m_Left != null) {
                m_Left.TriggerPressed -= OnTriggerPressed;
                m_Left.TriggerReleased -= OnTriggerReleased;
            }

            var rightController = XRSetupManager.instance.GetController(InputDeviceCharacteristics.Right);
            var leftController = XRSetupManager.instance.GetController(InputDeviceCharacteristics.Left);

            m_Right = rightController ? rightController.GetComponent<VRControllerInput>() : null;
            m_Left = leftController ? leftController.GetComponent<VRControllerInput>() : null;

            if (m_Right != null) {
                m_Right.TriggerPressed += OnTriggerPressed;
                m_Right.TriggerReleased += OnTriggerReleased;
            }
            if (m_Left != null) {
                m_Left.TriggerPressed += OnTriggerPressed;
                m_Left.TriggerReleased += OnTriggerReleased;
            }

            return m_TargetTransform;
        }

        private void OnTriggerReleased(object sender, VRControllerEventArgs e) {
            if (e.controllerReference == m_Target) {
                m_FollowEnabled = false;
            }
        }

        private void OnTriggerPressed(object sender, VRControllerEventArgs e) {
            m_Target = e.controllerReference;
            m_TargetTransform = m_Target ? m_Target.transform : null;
            m_FollowEnabled = true;
        }
    }
}
