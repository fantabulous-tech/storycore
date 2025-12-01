using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System;

namespace StoryCore.VR
{
    /// <summary>
    /// Adapter to provide VRTK-compatible interaction events for Unity XR Interaction Toolkit.
    /// Replaces VRTK_InteractableObject - automatically adds XRSimpleInteractable if needed.
    /// </summary>
    public class VRInteractionAdapter : MonoBehaviour
    {
        // VRTK-compatible events
        public event EventHandler<VRInteractionEventArgs> InteractableObjectTouched;
        public event EventHandler<VRInteractionEventArgs> InteractableObjectUntouched;
        public event EventHandler<VRInteractionEventArgs> InteractableObjectUsed;
        public event EventHandler<VRInteractionEventArgs> InteractableObjectUnused;
        public event EventHandler<VRInteractionEventArgs> InteractableObjectGrabbed;
        public event EventHandler<VRInteractionEventArgs> InteractableObjectUngrabbed;

        private XRBaseInteractable m_Interactable;

        private void Awake()
        {
            m_Interactable = GetComponent<XRBaseInteractable>();

            // Auto-add XRSimpleInteractable if no interactable exists
            if (m_Interactable == null)
            {
                m_Interactable = gameObject.AddComponent<XRSimpleInteractable>();
            }

            // Subscribe to XR Interaction Toolkit events
            m_Interactable.firstHoverEntered.AddListener(OnHoverEntered);
            m_Interactable.lastHoverExited.AddListener(OnHoverExited);
            m_Interactable.selectEntered.AddListener(OnSelectEntered);
            m_Interactable.selectExited.AddListener(OnSelectExited);
        }

        private void OnHoverEntered(HoverEnterEventArgs args)
        {
            var eventArgs = CreateEventArgs(args.interactorObject);
            InteractableObjectTouched?.Invoke(this, eventArgs);
        }

        private void OnHoverExited(HoverExitEventArgs args)
        {
            var eventArgs = CreateEventArgs(args.interactorObject);
            InteractableObjectUntouched?.Invoke(this, eventArgs);
        }

        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            var eventArgs = CreateEventArgs(args.interactorObject);

            // XRI combines Use and Grab into a single "select" action
            InteractableObjectUsed?.Invoke(this, eventArgs);

            if (m_Interactable is XRGrabInteractable)
            {
                InteractableObjectGrabbed?.Invoke(this, eventArgs);
            }
        }

        private void OnSelectExited(SelectExitEventArgs args)
        {
            var eventArgs = CreateEventArgs(args.interactorObject);
            InteractableObjectUnused?.Invoke(this, eventArgs);

            if (m_Interactable is XRGrabInteractable)
            {
                InteractableObjectUngrabbed?.Invoke(this, eventArgs);
            }
        }

        private VRInteractionEventArgs CreateEventArgs(UnityEngine.XR.Interaction.Toolkit.Interactors.IXRInteractor interactor)
        {
            MonoBehaviour interactorMono = interactor as MonoBehaviour;

            return new VRInteractionEventArgs
            {
                interactingObject = interactorMono?.gameObject,
                controllerTransform = interactorMono?.transform,
                interactableObject = gameObject
            };
        }

        private void OnDestroy()
        {
            if (m_Interactable != null)
            {
                m_Interactable.firstHoverEntered.RemoveListener(OnHoverEntered);
                m_Interactable.lastHoverExited.RemoveListener(OnHoverExited);
                m_Interactable.selectEntered.RemoveListener(OnSelectEntered);
                m_Interactable.selectExited.RemoveListener(OnSelectExited);
            }
        }
    }
}
