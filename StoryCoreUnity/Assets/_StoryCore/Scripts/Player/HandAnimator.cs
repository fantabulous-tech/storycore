using UnityEngine;
using StoryCore.VR;

namespace StoryCore.Animation {
    public class HandAnimator : MonoBehaviour {
        [SerializeField] private Animator m_Animator;

        private VRControllerInput m_Input;
        private static readonly int s_Poke = Animator.StringToHash("Poke");
        private static readonly int s_Down = Animator.StringToHash("Down");

        private void Start() {
            m_Animator = m_Animator ? m_Animator : GetComponent<Animator>();

            m_Input = GetComponentInParent<VRControllerInput>();
            if (m_Input != null) {
                m_Input.GripPressed += UpdatePoke;
                m_Input.GripReleased += UpdatePoke;
                m_Input.TriggerHairlineStart += UpdatePoke;
                m_Input.TriggerHairlineEnd += UpdatePoke;
                m_Input.TriggerPressed += OnTriggerPressed;
                m_Input.TriggerReleased += OnTriggerReleased;
            }
        }

        private void UpdatePoke(object sender, VRControllerEventArgs e) {
            if (m_Input != null) {
                m_Animator.SetBool(s_Poke, m_Input.gripPressed || m_Input.triggerHairlinePressed);
            }
        }

        private void OnTriggerPressed(object sender, VRControllerEventArgs e) {
            m_Animator.SetBool(s_Down, true);
        }

        private void OnTriggerReleased(object sender, VRControllerEventArgs e) {
            m_Animator.SetBool(s_Down, false);
        }
    }
}
