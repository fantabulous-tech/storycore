using System;
using System.Linq;
using CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace StoryCore
{
    /// <summary>
    /// A teleport destination that integrates with the StoryCore choice system.
    /// Extends XRI's TeleportationAnchor for native XR support.
    /// </summary>
    public class MovePoint : TeleportationAnchor
    {
        [Header("Story Integration")]
        [SerializeField] private bool m_IsChoice = true;
        [SerializeField] private bool m_AlwaysHover;
        [SerializeField] private bool m_RecenterOnHeadset = true;
        [SerializeField] private bool m_MatchRotation = true;

        [Header("Visuals")]
        [SerializeField] private GameObject m_Inactive;
        [SerializeField] private GameObject m_Normal;
        [SerializeField] private GameObject m_Hover;
        [SerializeField] private GameObject m_Label;
        
        [Header("Legacy (auto-migrated)")]
        [SerializeField] private Collider m_Collision;

        private StoryTeller m_StoryTeller;
        private string m_MoveName;
        private StoryChoice m_MoveChoice;
        private MoveStates m_MoveState;
        private bool m_IsHovered;

        public enum MoveStates { Inactive, Normal, Hover }

        public event Action Activate;
        public event Action Deactivate;
        public event Action<MoveStates> StateChange;

        protected override void Awake()
        {
            // Migrate legacy m_Collision to XRI's colliders list
            if (m_Collision != null && (colliders == null || colliders.Count == 0))
            {
                colliders.Add(m_Collision);
            }
            
            // Set up XRI match orientation based on legacy settings
            if (m_MatchRotation)
            {
                matchOrientation = MatchOrientation.TargetUpAndForward;
            }
            else
            {
                matchOrientation = MatchOrientation.None;
            }
            
            base.Awake();
            
            // Parse move name from GameObject name (e.g., "MovePoint:kitchen" -> "kitchen")
            m_MoveName = name.Split(':').ElementAtOrDefault(1);
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (m_IsChoice && Globals.Exists)
            {
                m_StoryTeller = Globals.StoryTeller;
                m_StoryTeller.OnChoicesReady += UpdateState;
                m_StoryTeller.OnChoosing += OnChoosing;
                m_StoryTeller.OnChosen += UpdateState;
            }

            if (Globals.Exists && Globals.CommandRecenter != null)
            {
                Globals.CommandRecenter.GenericEvent += OnRecenter;
            }

            UpdateState();
        }

        protected override void OnDisable()
        {
            base.OnDisable();

            if (m_IsChoice && m_StoryTeller != null)
            {
                m_StoryTeller.OnChoicesReady -= UpdateState;
                m_StoryTeller.OnChoosing -= OnChoosing;
                m_StoryTeller.OnChosen -= UpdateState;
            }

            if (Globals.Exists && Globals.CommandRecenter != null)
            {
                Globals.CommandRecenter.GenericEvent -= OnRecenter;
            }
        }

        protected override void OnHoverEntered(HoverEnterEventArgs args)
        {
            base.OnHoverEntered(args);
            m_IsHovered = true;
            UpdateState();
        }

        protected override void OnHoverExited(HoverExitEventArgs args)
        {
            base.OnHoverExited(args);
            m_IsHovered = false;
            UpdateState();
        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            // For story choices, trigger the choice instead of teleporting directly
            if (m_IsChoice && m_MoveChoice != null)
            {
                m_MoveChoice.Choose();
                // Don't call base - the story system will handle the teleport via OnChoosing
            }
            else if (!m_IsChoice)
            {
                // Non-story teleport - let XRI handle it
                base.OnSelectEntered(args);
                if (Globals.Exists && Globals.RecenterTarget != null)
                {
                    Globals.RecenterTarget.Value = gameObject;
                }
            }
        }

        private void OnChoosing(StoryChoice choice)
        {
            if (MyChoice(choice))
            {
                // Story chose this move point - teleport now
                TeleportToThis();
            }
            UpdateState();
        }

        private void OnRecenter()
        {
            if (Globals.RecenterTarget != null && Globals.RecenterTarget.Value == gameObject)
            {
                TeleportToThis();
            }
        }

        private void TeleportToThis()
        {
            if (Globals.Exists && Globals.RecenterTarget != null)
            {
                Globals.RecenterTarget.Value = gameObject;
            }
            
            // Use XRI's teleportation system
            var request = new TeleportRequest
            {
                destinationPosition = transform.position,
                destinationRotation = transform.rotation,
                matchOrientation = matchOrientation
            };
            
            teleportationProvider?.QueueTeleportRequest(request);
        }

        private bool MyChoice(StoryChoice choice)
        {
            return choice.IsValidChoice("move") && 
                   (m_MoveName.IsNullOrEmpty() || choice.Key.Contains(m_MoveName, StringComparison.OrdinalIgnoreCase));
        }

        private void UpdateState()
        {
            MoveStates previousState = m_MoveState;

            if (m_IsChoice)
            {
                if (m_StoryTeller == null)
                {
                    m_MoveState = MoveStates.Inactive;
                }
                else
                {
                    m_MoveChoice = m_StoryTeller.CurrentChoices.FirstOrDefault(MyChoice);

                    if (m_MoveChoice == null)
                        m_MoveState = MoveStates.Inactive;
                    else if (!m_IsHovered && !m_AlwaysHover)
                        m_MoveState = MoveStates.Normal;
                    else
                        m_MoveState = MoveStates.Hover;
                }
            }
            else
            {
                bool isCurrentTarget = Globals.Exists && Globals.RecenterTarget?.Value == gameObject;
                
                if (isCurrentTarget)
                    m_MoveState = MoveStates.Inactive;
                else if (!m_IsHovered)
                    m_MoveState = MoveStates.Normal;
                else
                    m_MoveState = MoveStates.Hover;
            }

            // Fire events on state change
            if (previousState == MoveStates.Inactive && m_MoveState != MoveStates.Inactive)
                Activate?.Invoke();
            else if (previousState != MoveStates.Inactive && m_MoveState == MoveStates.Inactive)
                Deactivate?.Invoke();

            // Update colliders (XRI uses these for interaction)
            bool shouldBeActive = m_MoveState != MoveStates.Inactive;
            if (colliders != null && colliders.Count > 0)
            {
                foreach (var col in colliders)
                    if (col != null) col.enabled = shouldBeActive;
            }
            // Also handle legacy m_Collision if not in colliders list
            if (m_Collision != null && (colliders == null || !colliders.Contains(m_Collision)))
            {
                m_Collision.enabled = shouldBeActive;
            }

            // Update visuals
            SetActive(m_Inactive, m_MoveState == MoveStates.Inactive);
            SetActive(m_Normal, m_MoveState == MoveStates.Normal);
            SetActive(m_Hover, m_MoveState == MoveStates.Hover);
            SetActive(m_Label, m_MoveState == MoveStates.Hover);

            StateChange?.Invoke(m_MoveState);
        }

        private void SetActive(GameObject obj, bool state)
        {
            if (obj != null) obj.SetActive(state);
        }
    }
}
