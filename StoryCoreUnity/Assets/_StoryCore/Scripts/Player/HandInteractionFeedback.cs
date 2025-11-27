using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using StoryCore.VR;

namespace StoryCore.PoseTracking {
    public class HandInteractionFeedback : MonoBehaviour {
        [SerializeField] private Renderer m_Render;
        [SerializeField, Range(0, 1)] private float m_BrightenPercent = 0.2f;

        private UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor m_Interactor;
        private VRControllerInput m_ControllerInput;

        private Color m_BaseColor;
        private Color m_BaseGlow;
        private Color m_InteractColor;
        private Color m_InteractGlow;
        private Material m_Material;

        private GameObject m_ObjectTouched;
        private GameObject m_ObjectInUse;

        private bool IsPoking => m_ControllerInput && (m_ControllerInput.gripPressed || m_ControllerInput.triggerPressed);

        private string ColorParam => m_Material.shader.name.Contains("Xray") ? "_OutlineColor" : "_EmissionColor";

        private Color Glow {
            get => m_Material.GetColor(ColorParam);
            set => m_Material.SetColor(ColorParam, value);
        }

        private Color Color {
            get => m_Material.color;
            set => m_Material.color = value;
        }

        private void Start() {
            m_Render = m_Render ? m_Render : GetComponentInChildren<Renderer>();
            m_Material = m_Render.material;

            CalculateColors();

            m_Interactor = GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor>();
            m_ControllerInput = GetComponentInParent<VRControllerInput>();

            if (m_Interactor != null) {
                m_Interactor.hoverEntered.AddListener(OnHoverEntered);
                m_Interactor.hoverExited.AddListener(OnHoverExited);
                m_Interactor.selectEntered.AddListener(OnSelectEntered);
                m_Interactor.selectExited.AddListener(OnSelectExited);
            }

            if (m_ControllerInput != null) {
                m_ControllerInput.GripPressed += OnGripPressed;
                m_ControllerInput.GripReleased += OnGripReleased;
            }
        }

        private void OnDestroy() {
            if (m_Interactor != null) {
                m_Interactor.hoverEntered.RemoveListener(OnHoverEntered);
                m_Interactor.hoverExited.RemoveListener(OnHoverExited);
                m_Interactor.selectEntered.RemoveListener(OnSelectEntered);
                m_Interactor.selectExited.RemoveListener(OnSelectExited);
            }

            if (m_ControllerInput != null) {
                m_ControllerInput.GripPressed -= OnGripPressed;
                m_ControllerInput.GripReleased -= OnGripReleased;
            }
        }

        private void LateUpdate() {
            if (m_Material != m_Render.material) {
                CalculateColors();
            }
        }

        private void CalculateColors() {
            m_Material = m_Render.material;
            m_BaseGlow = Glow;
            m_BaseColor = Color;

            m_InteractGlow = UnityEngine.Color.Lerp(Glow, UnityEngine.Color.white, m_BrightenPercent);
            m_InteractColor = UnityEngine.Color.Lerp(Color, UnityEngine.Color.white, m_BrightenPercent);

            UpdateGlow();
        }

        private void OnSelectEntered(SelectEnterEventArgs args) {
            m_ObjectInUse = args.interactableObject.transform.gameObject;
            UpdateGlow();
        }

        private void OnSelectExited(SelectExitEventArgs args) {
            m_ObjectInUse = null;
            UpdateGlow();
        }

        private void OnGripPressed(object sender, VRControllerEventArgs e) {
            if (m_ObjectInUse) {
                return;
            }
            // In Unity XR, selection is automatic when grip is pressed and hovering
            UpdateGlow();
        }

        private void OnGripReleased(object sender, VRControllerEventArgs e) {
            // In Unity XR, deselection is automatic when grip is released
            UpdateGlow();
        }

        private void OnHoverEntered(HoverEnterEventArgs args) {
            m_ObjectTouched = args.interactableObject.transform.gameObject;
            UpdateGlow();

            // If already poking when we touch, auto-select
            if (!m_ObjectInUse && IsPoking && m_Interactor.allowSelect) {
                // Unity XR handles automatic selection
            }
        }

        private void OnHoverExited(HoverExitEventArgs args) {
            m_ObjectTouched = null;
            UpdateGlow();
        }

        private void UpdateGlow() {
            Glow = m_ObjectTouched ? m_InteractGlow : m_BaseGlow;
            Color = m_ObjectTouched ? m_InteractColor : m_BaseColor;
        }
    }
}
