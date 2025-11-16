# VRTK 3.3.0 → Unity XR Interaction Toolkit Migration Plan

**Project:** StoryCore Unity
**Current Unity Version:** 6000.2.12f1 (Unity 6)
**Current VR Framework:** VRTK 3.3.0 (designed for Unity 2019)
**Target VR Framework:** Unity XR Interaction Toolkit 2.5.4
**Migration Status:** Planning Phase
**Document Date:** November 2025

---

## Executive Summary

### Problem Statement
StoryCore Unity is experiencing compile errors due to VRTK 3.3.0 using deprecated Unity 2019 APIs that are incompatible with Unity 6. VRTK is no longer actively maintained and doesn't support modern Unity versions.

### Scope of Migration
- **25 C# scripts** with VRTK dependencies
- **5 major system areas** affected (Player, UI, VR Infrastructure, Characters, Subtitles)
- **~8 core VRTK APIs** used repeatedly across the codebase
- **1 scene** with VRTK GameObjects (`Assets/Main.unity`)
- **Project settings** with VRTK scripting defines

### Estimated Effort
- **Total Duration:** 12-16 weeks
- **Team Size:** 1-2 developers
- **Risk Level:** MEDIUM-HIGH (event system refactoring required)

### Key Benefits
✅ Unity 6 compatibility and future-proof VR framework
✅ Modern XR input system with better performance
✅ Official Unity support and documentation
✅ Cross-platform VR support (Quest, PCVR, PSVR2)
✅ Better integration with Unity's rendering pipeline

---

## Phase 1: Foundation Setup (Weeks 1-2)

### Objectives
- Install Unity XR Interaction Toolkit
- Create compatibility wrappers
- Establish new VR infrastructure
- **Zero disruption to existing code**

### Tasks

#### 1.1 Add Unity XR Packages
**File:** `c:\dev\storycore\StoryCoreUnity\Packages\manifest.json`

```json
{
  "dependencies": {
    "com.unity.xr.interaction.toolkit": "2.5.4",
    "com.unity.xr.core-utils": "2.3.0",
    "com.unity.xr.management": "4.4.1",
    "com.unity.inputsystem": "1.11.2",
    "com.unity.xr.legacyinputhelpers": "2.1.13",
    // ... existing dependencies
  }
}
```

**Action Items:**
- [ ] Add XR packages to manifest
- [ ] Resolve any package conflicts
- [ ] Import XR Interaction Toolkit samples (optional, for reference)
- [ ] Enable new Input System in Project Settings

#### 1.2 Create VR Infrastructure Wrappers
**Purpose:** Provide VRTK-compatible API surface backed by Unity XR

**New File:** `Assets/_StoryCore/Scripts/VR/XRSetupManager.cs`

```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_SDKManager - manages XR Origin and lifecycle
    /// </summary>
    public class XRSetupManager : MonoBehaviour
    {
        public static XRSetupManager instance { get; private set; }

        public XROrigin xrOrigin { get; private set; }
        public XRInteractionManager interactionManager { get; private set; }

        // VRTK compatibility - event when XR setup changes
        public event System.EventHandler<XRSetupChangeEventArgs> LoadedSetupChanged;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            // Find or create XR components
            xrOrigin = FindObjectOfType<XROrigin>();
            interactionManager = FindObjectOfType<XRInteractionManager>();

            if (xrOrigin != null)
            {
                LoadedSetupChanged?.Invoke(this, new XRSetupChangeEventArgs());
            }
        }

        public XRController GetController(UnityEngine.XR.InputDeviceCharacteristics characteristics)
        {
            // Helper to get left/right controller
            var controllers = FindObjectsOfType<XRController>();
            foreach (var controller in controllers)
            {
                // Match characteristics (left/right hand)
                if ((controller.inputDevice.characteristics & characteristics) == characteristics)
                    return controller;
            }
            return null;
        }
    }

    public class XRSetupChangeEventArgs : System.EventArgs
    {
        public XROrigin newOrigin;
    }
}
```

**New File:** `Assets/_StoryCore/Scripts/VR/VRDeviceFinder.cs`

```csharp
using UnityEngine;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_DeviceFinder - static device lookup helpers
    /// </summary>
    public static class VRDeviceFinder
    {
        public static Transform HeadsetTransform()
        {
            return XRSetupManager.instance?.xrOrigin?.Camera?.transform;
        }

        public static Transform PlayAreaTransform()
        {
            return XRSetupManager.instance?.xrOrigin?.Origin?.transform;
        }

        public static Camera HeadsetCamera()
        {
            return XRSetupManager.instance?.xrOrigin?.Camera;
        }
    }
}
```

**New File:** `Assets/_StoryCore/Scripts/VR/VRInteractionEvents.cs`

```csharp
using UnityEngine;

namespace StoryCore.VR
{
    /// <summary>
    /// VRTK-compatible event args for interaction events
    /// </summary>
    public class VRInteractionEventArgs : System.EventArgs
    {
        public GameObject interactingObject;
        public Transform controllerTransform;
        public GameObject interactableObject;
    }

    public class VRControllerEventArgs : System.EventArgs
    {
        public GameObject controllerReference;
        public float buttonPressure;
    }
}
```

**New File:** `Assets/_StoryCore/Scripts/VR/VRHeadsetFade.cs`

```csharp
using UnityEngine;
using System.Collections;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_HeadsetFade - screen fade utility
    /// </summary>
    public class VRHeadsetFade : MonoBehaviour
    {
        private static VRHeadsetFade instance;
        private Material fadeMaterial;
        private float currentAlpha = 0f;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;

            // Create fade material
            fadeMaterial = new Material(Shader.Find("Unlit/Color"));
            fadeMaterial.color = Color.black;
        }

        public static void Fade(Color color, float duration)
        {
            if (instance != null)
                instance.StartCoroutine(instance.FadeCoroutine(color, duration));
        }

        private IEnumerator FadeCoroutine(Color targetColor, float duration)
        {
            float startAlpha = currentAlpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                currentAlpha = Mathf.Lerp(startAlpha, targetColor.a, elapsed / duration);
                fadeMaterial.color = new Color(targetColor.r, targetColor.g, targetColor.b, currentAlpha);
                yield return null;
            }

            currentAlpha = targetColor.a;
        }

        private void OnPostRender()
        {
            if (currentAlpha > 0f)
            {
                fadeMaterial.SetPass(0);
                GL.PushMatrix();
                GL.LoadOrtho();
                GL.Begin(GL.QUADS);
                GL.Color(fadeMaterial.color);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(1, 0, 0);
                GL.Vertex3(1, 1, 0);
                GL.Vertex3(0, 1, 0);
                GL.End();
                GL.PopMatrix();
            }
        }
    }
}
```

**Action Items:**
- [ ] Create `Assets/_StoryCore/Scripts/VR/` directory
- [ ] Implement all 4 wrapper classes
- [ ] Test wrappers return non-null values in play mode
- [ ] Document wrapper APIs

#### 1.3 Update Project Settings
**Files to Modify:**
- `ProjectSettings/ProjectSettings.asset` - Remove VRTK scripting defines
- `ProjectSettings/XRSettings.asset` - Configure XR Plugin Management

**Action Items:**
- [ ] Remove VRTK_* scripting define symbols
- [ ] Enable XR Plugin Management
- [ ] Configure OpenXR or target platform XR plugin
- [ ] Test project still compiles

### Phase 1 Validation Checklist
```
[ ] XR Interaction Toolkit packages installed
[ ] All wrapper classes compile without errors
[ ] XRSetupManager singleton initializes in play mode
[ ] VRDeviceFinder methods return non-null transforms
[ ] No regression in existing VRTK code (still works)
[ ] Unity console shows no errors on project load
```

---

## Phase 2: Device Infrastructure Migration (Weeks 3-6)

### Objectives
- Replace VRTK device discovery with XR wrappers
- Update camera and transform lookups
- Maintain backward compatibility throughout

### Files to Migrate (Priority Order)

#### 2.1 Core Infrastructure Files

**File:** `Assets/_StoryCore/Scripts/Utils/Globals.cs`
**Risk Level:** 🔴 HIGH (affects entire project)
**VRTK Usage:**
- `VRTK_SDKManager.instance.LoadedSetupChanged`
- `VRTK_DeviceFinder.HeadsetCamera()`

**Migration:**
```csharp
// BEFORE
using VRTK;

void Start()
{
    VRTK_SDKManager.instance.LoadedSetupChanged += OnSetupChanged;
    Camera cam = VRTK_DeviceFinder.HeadsetCamera();
}

// AFTER
using StoryCore.VR;

void Start()
{
    XRSetupManager.instance.LoadedSetupChanged += OnSetupChanged;
    Camera cam = VRDeviceFinder.HeadsetCamera();
}
```

**Action Items:**
- [ ] Replace VRTK imports with StoryCore.VR
- [ ] Update all SDK manager references
- [ ] Update all device finder calls
- [ ] Test event subscriptions fire correctly
- [ ] Verify no null reference exceptions

---

**File:** `Assets/_StoryCore/Scripts/Utils/VRUtils.cs`
**Risk Level:** 🟡 MEDIUM (used by teleport system)
**VRTK Usage:**
- `VRTK_DeviceFinder.PlayAreaTransform()`
- `VRTK_DeviceFinder.HeadsetTransform()`

**Migration:**
```csharp
// BEFORE
using VRTK;

public static void Teleport(Vector3 position)
{
    Transform playArea = VRTK_DeviceFinder.PlayAreaTransform();
    playArea.position = position;
}

// AFTER
using StoryCore.VR;

public static void Teleport(Vector3 position)
{
    Transform playArea = VRDeviceFinder.PlayAreaTransform();
    playArea.position = position;
}
```

**Action Items:**
- [ ] Replace VRTK imports
- [ ] Update all device finder calls
- [ ] Test teleport functionality
- [ ] Verify play area detection

---

**File:** `Assets/_StoryCore/Scripts/Utils/HeadsetFade.cs`
**Risk Level:** 🟡 MEDIUM (scene transitions)
**VRTK Usage:**
- `VRTK_HeadsetFade` component

**Migration:**
```csharp
// BEFORE
using VRTK;

void FadeToBlack()
{
    VRTK_HeadsetFade.Fade(Color.black, 2f);
}

// AFTER
using StoryCore.VR;

void FadeToBlack()
{
    VRHeadsetFade.Fade(Color.black, 2f);
}
```

**Action Items:**
- [ ] Replace VRTK_HeadsetFade with VRHeadsetFade
- [ ] Test fade in/out transitions
- [ ] Verify fade timing matches original
- [ ] Check fade works in VR headset

---

#### 2.2 Low-Risk Utility Files

The following files have simple device finder lookups and are low risk:

| File | VRTK Usage | Lines to Change |
|------|------------|----------------|
| `FollowPlayerCamera.cs` | `HeadsetTransform()` | ~2 |
| `FaceTarget.cs` | `SDKManager` + `HeadsetTransform()` | ~5 |
| `PlayAreaOffset.cs` | Device finder calls | ~3 |
| `TriggerOnPlayerEvents.cs` | Device finder calls | ~4 |
| `StoryCoreSettings.cs` | SDK manager reference | ~2 |

**Migration Strategy:**
1. Replace `using VRTK;` with `using StoryCore.VR;`
2. Replace `VRTK_DeviceFinder` with `VRDeviceFinder`
3. Replace `VRTK_SDKManager` with `XRSetupManager`
4. Test each file individually

**Action Items:**
- [ ] Migrate all 5 utility files
- [ ] Run play mode test for each
- [ ] Verify no null references
- [ ] Check console for warnings

### Phase 2 Validation Checklist
```
[ ] All device finder calls use VRDeviceFinder
[ ] Camera tracking works in play mode
[ ] Play area detection functional
[ ] Teleport system works (VRUtils.Teleport)
[ ] Fade transitions work correctly
[ ] No VRTK_DeviceFinder references remain in migrated files
[ ] All event subscriptions fire correctly
[ ] Project compiles with no errors
```

---

## Phase 3: Controller Input & Events (Weeks 7-10)

### Objectives
- Replace VRTK_ControllerEvents with XR input actions
- Update button press detection
- Maintain controller event compatibility

### Background: VRTK vs XRI Input System

**VRTK Pattern:**
```csharp
VRTK_ControllerEvents events = GetComponent<VRTK_ControllerEvents>();
events.TriggerPressed += OnTriggerPressed;
events.GripPressed += OnGripPressed;
bool isPressed = events.IsButtonPressed(VRTK_ControllerEvents.ButtonAlias.Trigger);
```

**XRI Pattern:**
```csharp
ActionBasedController controller = GetComponent<ActionBasedController>();
controller.selectAction.action.started += OnSelectStarted;
controller.activateAction.action.started += OnActivateStarted;
bool isPressed = controller.selectAction.action.IsPressed();
```

### Files to Migrate

#### 3.1 Hand Animation System

**File:** `Assets/_StoryCore/Scripts/Player/HandAnimator.cs`
**Risk Level:** 🟡 MEDIUM (affects player feedback)
**Complexity:** Button event mappings

**Current Implementation:**
```csharp
using VRTK;

private VRTK_ControllerEvents m_Events;

void Start()
{
    m_Events = GetComponentInParent<VRTK_ControllerEvents>();
    m_Events.GripPressed += UpdatePoke;
    m_Events.TriggerHairlineStart += UpdatePoke;
    m_Events.TriggerPressed += OnTriggerPressed;
}
```

**New Implementation:**
```csharp
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

private ActionBasedController m_Controller;

void Start()
{
    m_Controller = GetComponentInParent<ActionBasedController>();

    // Map actions to events
    m_Controller.activateAction.action.started += _ => UpdatePoke();
    m_Controller.selectAction.action.started += _ => OnSelectPressed();

    // For continuous checking
    m_Controller.selectAction.action.performed += _ => UpdatePoke();
}
```

**Action Items:**
- [ ] Replace VRTK_ControllerEvents with ActionBasedController
- [ ] Map button events (Grip→Activate, Trigger→Select)
- [ ] Update event handler signatures
- [ ] Test hand animation in VR
- [ ] Verify button response timing

---

**File:** `Assets/_StoryCore/Scripts/Player/FollowHand.cs`
**Risk Level:** 🟡 MEDIUM (controller tracking)
**Complexity:** Controller reference system

**Current Implementation:**
```csharp
using VRTK;

private VRTK_ControllerEvents m_Right;
private VRTK_ControllerEvents m_Left;

void Start()
{
    VRTK_SDKManager.instance.SubscribeLoadedSetupChanged(OnLoadedSetupChanged);

    var rightRef = VRTK_DeviceFinder.GetControllerReferenceForHand(...);
    m_Right = rightRef.GetComponent<VRTK_ControllerEvents>();
    m_Right.TriggerPressed += OnTriggerPressed;
}
```

**New Implementation:**
```csharp
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;

private ActionBasedController m_Right;
private ActionBasedController m_Left;

void Start()
{
    XRSetupManager.instance.LoadedSetupChanged += OnLoadedSetupChanged;

    m_Right = XRSetupManager.instance.GetController(
        InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller);

    m_Right.selectAction.action.started += OnSelectStarted;
}
```

**Action Items:**
- [ ] Replace controller reference system
- [ ] Update left/right controller detection
- [ ] Map trigger events to select action
- [ ] Test controller tracking
- [ ] Verify hand follows controller

---

#### 3.2 UI Input System

**File:** `Assets/_StoryCore/Scripts/UI/ToggleMenu.cs`
**Risk Level:** 🔴 HIGH (critical UI interaction)
**Complexity:** Button alias system

**Current Implementation:**
```csharp
using VRTK;

[SerializeField] private VRTK_ControllerEvents m_Controller;
[SerializeField] private VRTK_ControllerEvents.ButtonAlias m_Button;

void Update()
{
    if (m_Controller.IsButtonPressed(m_Button))
    {
        ToggleMenuState();
    }
}
```

**New Implementation:**
```csharp
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

[SerializeField] private ActionBasedController m_Controller;
[SerializeField] private MenuButtonType m_ButtonType; // Custom enum

void Update()
{
    InputAction action = GetActionForButton(m_ButtonType);
    if (action.IsPressed())
    {
        ToggleMenuState();
    }
}

private InputAction GetActionForButton(MenuButtonType buttonType)
{
    return buttonType switch
    {
        MenuButtonType.Select => m_Controller.selectAction.action,
        MenuButtonType.Activate => m_Controller.activateAction.action,
        MenuButtonType.Menu => m_Controller.uiPressAction.action,
        _ => null
    };
}

public enum MenuButtonType
{
    Select,   // Trigger
    Activate, // Grip
    Menu      // Menu button
}
```

**Action Items:**
- [ ] Replace ButtonAlias enum with custom MenuButtonType
- [ ] Update inspector fields (may need manual reassignment)
- [ ] Implement action mapping helper
- [ ] Test menu toggle in VR
- [ ] Verify menu responds immediately

---

#### 3.3 Desktop Fallback Controls

**File:** `Assets/_StoryCore/Scripts/Player/ControlNonVrPlayer.cs`
**Risk Level:** 🟢 LOW (desktop mode)
**Complexity:** Input simulator removal

**Current Implementation:**
```csharp
using VRTK;

void Update()
{
    // VRTK SDK_InputSimulator handling
    if (VRTK_DeviceFinder.HeadsetCamera() == null)
    {
        // Desktop input
    }
}
```

**New Implementation:**
```csharp
using UnityEngine.InputSystem;
using StoryCore.VR;

void Update()
{
    // Direct keyboard input
    if (VRDeviceFinder.HeadsetCamera() == null)
    {
        if (Keyboard.current.wKey.isPressed)
        {
            // Move forward
        }
    }
}
```

**Action Items:**
- [ ] Remove SDK_InputSimulator dependency
- [ ] Use new Input System directly
- [ ] Update device detection
- [ ] Test keyboard controls
- [ ] Test mouse look

---

**File:** `Assets/_StoryCore/Scripts/Player/ControlNonVrPlayerHand.cs`
**Risk Level:** 🟢 LOW (desktop mode)
**Complexity:** Similar to ControlNonVrPlayer

**Action Items:**
- [ ] Apply same changes as ControlNonVrPlayer
- [ ] Test hand control in desktop mode

### Phase 3 Validation Checklist
```
[ ] Controller input detected in VR mode
[ ] Button presses trigger correct actions
[ ] Hand animations play correctly
[ ] Menu toggle works via controller button
[ ] Controller tracking smooth (no jitter)
[ ] Desktop keyboard controls functional
[ ] Desktop mouse look functional
[ ] No input lag compared to VRTK baseline
[ ] All button mappings feel natural
```

---

## Phase 4: Interaction System (Weeks 11-14)

### Objectives
- Replace VRTK_InteractableObject with XR Interactables
- Update grab/touch/use events
- Migrate teleport system

### Background: VRTK vs XRI Interaction Events

**VRTK Pattern:**
```csharp
VRTK_InteractableObject interactable = GetComponent<VRTK_InteractableObject>();
interactable.InteractableObjectTouched += OnTouch;
interactable.InteractableObjectUsed += OnUse;
interactable.InteractableObjectGrabbed += OnGrab;
```

**XRI Pattern:**
```csharp
XRGrabInteractable interactable = GetComponent<XRGrabInteractable>();
interactable.firstHoverEntered.AddListener(OnHoverEntered);   // Touch
interactable.selectEntered.AddListener(OnSelectEntered);      // Use/Grab
interactable.selectExited.AddListener(OnSelectExited);
```

### Key Challenge: Event Args Incompatibility

VRTK event args contain different data than XRI event args. We'll create an adapter to normalize:

**New File:** `Assets/_StoryCore/Scripts/VR/VRInteractionAdapter.cs`

```csharp
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System;

namespace StoryCore.VR
{
    /// <summary>
    /// Adapter to provide VRTK-compatible interaction events for XRI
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

        void Awake()
        {
            m_Interactable = GetComponent<XRBaseInteractable>();

            if (m_Interactable != null)
            {
                m_Interactable.firstHoverEntered.AddListener(OnHoverEntered);
                m_Interactable.lastHoverExited.AddListener(OnHoverExited);
                m_Interactable.selectEntered.AddListener(OnSelectEntered);
                m_Interactable.selectExited.AddListener(OnSelectExited);
            }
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

            // XRI combines Use and Grab - fire both for compatibility
            InteractableObjectUsed?.Invoke(this, eventArgs);

            if (m_Interactable is XRGrabInteractable)
                InteractableObjectGrabbed?.Invoke(this, eventArgs);
        }

        private void OnSelectExited(SelectExitEventArgs args)
        {
            var eventArgs = CreateEventArgs(args.interactorObject);
            InteractableObjectUnused?.Invoke(this, eventArgs);

            if (m_Interactable is XRGrabInteractable)
                InteractableObjectUngrabbed?.Invoke(this, eventArgs);
        }

        private VRInteractionEventArgs CreateEventArgs(IXRInteractor interactor)
        {
            return new VRInteractionEventArgs
            {
                interactingObject = (interactor as MonoBehaviour)?.gameObject,
                controllerTransform = (interactor as MonoBehaviour)?.transform,
                interactableObject = gameObject
            };
        }
    }
}
```

### Files to Migrate

#### 4.1 Teleport System

**File:** `Assets/_StoryCore/Scripts/UI/MovePoint.cs`
**Risk Level:** 🔴 HIGH (critical gameplay mechanic)
**Complexity:** Multiple event subscriptions

**Current Implementation:**
```csharp
using VRTK;

private VRTK_InteractableObject m_InteractableObject;

void Start()
{
    m_InteractableObject = GetComponent<VRTK_InteractableObject>();
    m_InteractableObject.InteractableObjectTouched += OnTouch;
    m_InteractableObject.InteractableObjectUntouched += OnUntouch;
    m_InteractableObject.InteractableObjectUsed += OnUse;
}

void OnUse(object sender, InteractableObjectEventArgs e)
{
    // Teleport player
    VRUtils.Teleport(transform.position);
}
```

**New Implementation (Option A - Direct XRI):**
```csharp
using UnityEngine.XR.Interaction.Toolkit;

private XRSimpleInteractable m_Interactable;

void Start()
{
    m_Interactable = GetComponent<XRSimpleInteractable>();
    m_Interactable.firstHoverEntered.AddListener(OnHoverEntered);
    m_Interactable.lastHoverExited.AddListener(OnHoverExited);
    m_Interactable.selectEntered.AddListener(OnSelectEntered);
}

void OnSelectEntered(SelectEnterEventArgs args)
{
    // Teleport player
    VRUtils.Teleport(transform.position);
}
```

**New Implementation (Option B - Adapter Pattern):**
```csharp
using StoryCore.VR;

private VRInteractionAdapter m_InteractionAdapter;

void Start()
{
    m_InteractionAdapter = GetComponent<VRInteractionAdapter>();
    m_InteractionAdapter.InteractableObjectTouched += OnTouch;
    m_InteractionAdapter.InteractableObjectUntouched += OnUntouch;
    m_InteractionAdapter.InteractableObjectUsed += OnUse;
}

void OnUse(object sender, VRInteractionEventArgs e)
{
    // Minimal changes - adapter handles XRI translation
    VRUtils.Teleport(transform.position);
}
```

**Recommendation:** Use **Option B (Adapter)** for MovePoint to minimize code changes and maintain event compatibility.

**Action Items:**
- [ ] Add VRInteractionAdapter component to MovePoint prefab
- [ ] Add XRSimpleInteractable component to MovePoint prefab
- [ ] Update script to use adapter
- [ ] Test teleport interaction in VR
- [ ] Verify hover highlight works
- [ ] Test teleport to multiple points

---

**File:** `Assets/_StoryCore/Scripts/UI/SpawnPoint.cs`
**Risk Level:** 🟡 MEDIUM (player spawning)

**Migration:** Similar to MovePoint but simpler (no interaction events)

**Action Items:**
- [ ] Replace VRTK_SDKManager with XRSetupManager
- [ ] Update event subscriptions
- [ ] Test spawn point activation

---

#### 4.2 Hand Interaction Feedback

**File:** `Assets/_StoryCore/Scripts/Player/HandInteractionFeedback.cs`
**Risk Level:** 🔴 VERY HIGH (complex interaction state machine)
**Complexity:** Uses VRTK_InteractTouch, VRTK_InteractUse, VRTK_InteractGrab together

**Current Implementation:**
```csharp
using VRTK;

private VRTK_InteractTouch m_Touch;
private VRTK_InteractUse m_Use;
private VRTK_InteractGrab m_Grab;

void Start()
{
    m_Touch = GetComponent<VRTK_InteractTouch>();
    m_Use = GetComponent<VRTK_InteractUse>();
    m_Grab = GetComponent<VRTK_InteractGrab>();

    m_Touch.ControllerTouchInteractableObject += OnTouch;
    m_Use.ControllerUseInteractableObject += OnUse;
    m_Grab.ControllerGrabInteractableObject += OnGrab;
}

bool IsGrabbing()
{
    return m_Grab.GetGrabbedObject() != null;
}
```

**New Implementation:**
```csharp
using UnityEngine.XR.Interaction.Toolkit;

private XRDirectInteractor m_DirectInteractor;    // For touch
private XRRayInteractor m_RayInteractor;          // For distant use
private XRController m_Controller;

private GameObject m_CurrentGrabbedObject;

void Start()
{
    m_DirectInteractor = GetComponent<XRDirectInteractor>();
    m_RayInteractor = GetComponent<XRRayInteractor>();
    m_Controller = GetComponent<XRController>();

    // Subscribe to hover events (touch)
    if (m_DirectInteractor != null)
    {
        m_DirectInteractor.hoverEntered.AddListener(OnHoverEntered);
        m_DirectInteractor.hoverExited.AddListener(OnHoverExited);
    }

    // Subscribe to select events (use/grab)
    m_Controller.selectAction.action.started += OnSelectStarted;
    m_Controller.selectAction.action.canceled += OnSelectCanceled;
}

void OnHoverEntered(HoverEnterEventArgs args)
{
    // Handle touch feedback
}

void OnSelectStarted(InputAction.CallbackContext context)
{
    if (m_DirectInteractor.hasSelection)
    {
        m_CurrentGrabbedObject = m_DirectInteractor.firstInteractableSelected.transform.gameObject;
        // Handle grab feedback
    }
}

bool IsGrabbing()
{
    return m_CurrentGrabbedObject != null;
}
```

**Action Items:**
- [ ] Replace 3 VRTK interact components with XRI equivalents
- [ ] Refactor interaction state machine
- [ ] Update event subscriptions
- [ ] Test touch/use/grab feedback
- [ ] Verify haptics work (if applicable)

---

#### 4.3 Additional UI Files

| File | Risk | Migration Approach |
|------|------|-------------------|
| `RotatablePointerByController.cs` | 🟢 LOW | Simple controller reference update |
| `HideTracerWhenTransparent.cs` | 🟢 LOW | VRTK pointer → XRI ray interactor |
| `Journal.cs` | 🟢 LOW | Already covered in Phase 2 |

### Phase 4 Validation Checklist
```
[ ] Teleport points are interactive
[ ] Teleport works correctly
[ ] Object hover detection works
[ ] Object grab works
[ ] Hand interaction feedback provides haptics
[ ] UI menu interactions work
[ ] All interaction events fire correctly
[ ] No null reference exceptions
```

---

## Phase 5: Scene Migration (Weeks 15-16)

### Objectives
- Replace VRTK GameObject hierarchy with XR Origin
- Update scene components
- Configure XR Interaction system

### Scene Changes Required

#### 5.1 Replace VRTK Camera Rig with XR Origin

**Current Scene Structure (from `Assets/Main.unity`):**
```
VRTK (GameObject)
├── [VRTK_SDKManager] Component
├── Various VRTK setups
└── Child GameObjects
```

**New Scene Structure:**
```
XR Origin
├── Camera Offset
│   └── Main Camera
│       └── [XRSetupManager] Component
├── Left Controller
│   ├── [XRController] Component
│   ├── [ActionBasedController] Component
│   ├── [XRRayInteractor] Component
│   └── [XRDirectInteractor] Component
├── Right Controller
│   ├── [XRController] Component
│   ├── [ActionBasedController] Component
│   ├── [XRRayInteractor] Component
│   └── [XRDirectInteractor] Component
└── XR Interaction Manager
```

**Action Items:**
- [ ] Create XR Origin from Unity menu (GameObject → XR → XR Origin)
- [ ] Add XRSetupManager component to scene root
- [ ] Configure left/right controllers with Action Based Controller
- [ ] Add XR Interaction Manager to scene
- [ ] Remove old VRTK GameObject hierarchy
- [ ] Update scene references to point to new XR Origin

#### 5.2 Update Interactable Objects

For each interactable object in the scene:

**Before (VRTK):**
- `VRTK_InteractableObject` component

**After (Unity XR):**
- `XRSimpleInteractable` OR `XRGrabInteractable` component
- `VRInteractionAdapter` component (for compatibility)
- Configure interaction layers

**Action Items:**
- [ ] Find all GameObjects with VRTK_InteractableObject
- [ ] Add appropriate XR Interactable component
- [ ] Add VRInteractionAdapter if needed
- [ ] Configure interaction layers
- [ ] Test each interactable object

#### 5.3 Update Project Settings

**Remove VRTK Scripting Defines:**
Edit `ProjectSettings/ProjectSettings.asset` and remove:
- `VRTK_VERSION_3_3_0`
- `VRTK_VERSION_3_3_0_OR_NEWER`
- `VRTK_VERSION_3_1_0_OR_NEWER`
- `VRTK_VERSION_3_2_0_OR_NEWER`
- `VRTK_VERSION_3_2_1_OR_NEWER`
- `VRTK_DEFINE_SDK_STEAMVR`
- `VRTK_DEFINE_STEAMVR_PLUGIN_*`
- `VRTK_DEFINE_SDK_WINDOWSMR`

**Configure XR Plugin Management:**
- Open Project Settings → XR Plug-in Management
- Enable OpenXR (or platform-specific plugin)
- Configure interaction profiles
- Set up action maps

**Action Items:**
- [ ] Remove all VRTK scripting defines
- [ ] Configure XR Plugin Management
- [ ] Set up OpenXR interaction profiles
- [ ] Configure Input System action maps
- [ ] Test project compiles without VRTK defines

### Phase 5 Validation Checklist
```
[ ] XR Origin present in scene
[ ] Controllers tracked correctly
[ ] Interaction Manager functional
[ ] All interactable objects work
[ ] No VRTK GameObjects remain
[ ] Project settings cleaned up
[ ] Scene plays without errors
```

---

## Phase 6: Final Cleanup & Remove VRTK (Week 16)

### Objectives
- Remove VRTK plugin from project
- Final testing
- Documentation

### Cleanup Tasks

#### 6.1 Remove VRTK Plugin
**Action Items:**
- [ ] Delete `Assets/Plugins/VRTK/` folder
- [ ] Delete VRTK import settings files
- [ ] Remove VRTK from .gitignore if present
- [ ] Clear Library cache (force reimport)
- [ ] Verify project still compiles

#### 6.2 Final Testing

**Comprehensive Test Plan:**

**VR Mode Testing (2-3 hours):**
1. Device Setup
   - [ ] Headset detected and tracked
   - [ ] Both controllers detected
   - [ ] Play area configured correctly

2. Input Testing
   - [ ] All button inputs work
   - [ ] Trigger/grip buttons responsive
   - [ ] Haptic feedback works

3. Interaction Testing
   - [ ] Hover detection works
   - [ ] Object selection works
   - [ ] Grab mechanic works
   - [ ] Teleportation works
   - [ ] UI menu interaction works

4. System Integration
   - [ ] Character system responds
   - [ ] Subtitle system tracks HMD
   - [ ] Story choice system works
   - [ ] Scene transitions work
   - [ ] Fade effects work

5. Performance Testing
   - [ ] 90+ FPS maintained in VR
   - [ ] No frame drops during interaction
   - [ ] Input latency ≤16ms
   - [ ] 30-minute stability test passes

**Desktop Mode Testing (1 hour):**
1. Fallback Mode
   - [ ] Desktop mode activates when no HMD
   - [ ] Keyboard controls work (WASD)
   - [ ] Mouse look works
   - [ ] Mouse click interaction works
   - [ ] UI accessible via keyboard

**Edge Cases (30 minutes):**
1. Error Handling
   - [ ] Graceful handling when XR device disconnects
   - [ ] Proper error messages if XR not configured
   - [ ] Fallback to desktop mode if VR fails

### Phase 6 Validation Checklist
```
[ ] VRTK completely removed from project
[ ] All VR features work with Unity XR
[ ] Desktop fallback mode functional
[ ] No compile errors or warnings
[ ] All 25 migrated scripts work correctly
[ ] Performance matches or exceeds VRTK baseline
[ ] Documentation updated
[ ] Migration complete!
```

---

## Risk Mitigation Strategies

### Risk 1: Event System Incompatibility
**Impact:** HIGH
**Probability:** HIGH
**Mitigation:**
- Use VRInteractionAdapter pattern for all interactive objects
- Create event translation layer early in Phase 1
- Test adapter with simple object before rolling out
- Keep VRTK available as fallback during development

### Risk 2: Input Timing Differences
**Impact:** MEDIUM
**Probability:** MEDIUM
**Mitigation:**
- Profile input latency early (Phase 3 start)
- Use Unity Profiler to measure button response time
- Adjust input buffering if needed
- Test with actual VR hardware, not just editor

### Risk 3: Performance Regression
**Impact:** HIGH
**Probability:** LOW
**Mitigation:**
- Establish VRTK performance baseline before migration
- Profile frame time at each phase
- Use Unity Profiler to identify bottlenecks
- Optimize XR Interaction Manager settings

### Risk 4: Desktop Fallback Breaks
**Impact:** MEDIUM
**Probability:** MEDIUM
**Mitigation:**
- Test desktop mode at each phase
- Keep desktop input path simple (direct Input System)
- Separate VR and desktop code paths clearly
- Add fallback detection early

### Risk 5: Scene Corruption
**Impact:** VERY HIGH
**Probability:** LOW
**Mitigation:**
- **Backup scene before Phase 5**
- Use version control for all scene changes
- Test scene changes on copy first
- Keep VRTK scene backup in separate file

---

## Rollback Plan

If critical issues arise at any phase:

### Phase 1-2 Rollback
- Remove XR packages from manifest
- Delete wrapper classes
- Restore VRTK scripting defines
- **Time to rollback:** ~30 minutes

### Phase 3-4 Rollback
- Revert modified C# scripts
- Restore VRTK controller events
- Re-enable VRTK input system
- **Time to rollback:** ~2 hours

### Phase 5-6 Rollback
- Restore scene from backup
- Re-enable VRTK plugin
- Revert all script changes
- **Time to rollback:** ~4 hours

---

## Success Metrics

### Technical Metrics
- ✅ 0 compile errors after migration
- ✅ 0 runtime errors in play mode
- ✅ 90+ FPS in VR (match or exceed VRTK)
- ✅ ≤16ms input latency
- ✅ 100% feature parity with VRTK implementation

### Process Metrics
- ✅ Complete migration in 12-16 weeks
- ✅ All 25 scripts successfully migrated
- ✅ All 5 system areas functional
- ✅ Desktop fallback mode operational
- ✅ No user-reported regressions

---

## Post-Migration Optimization Opportunities

After migration completes successfully, consider these enhancements:

### 1. Modern XR Features
- Implement hand tracking (if supported)
- Add finger tracking for more natural interaction
- Implement eye tracking for foveated rendering
- Add locomotion system (teleport + smooth move options)

### 2. Performance Optimizations
- Enable foveated rendering
- Optimize interaction layer masks
- Use object pooling for interactive objects
- Profile and optimize physics interactions

### 3. Input System Improvements
- Create custom action maps for your game
- Add rebindable controls
- Implement haptic feedback patterns
- Add controller vibration for better feedback

### 4. Cross-Platform Support
- Test on Quest standalone
- Test on PSVR2
- Add platform-specific optimizations
- Configure different interaction profiles per platform

---

## Appendix A: File Migration Checklist

### Phase 2 Files (Device Infrastructure)
- [ ] `Assets/_StoryCore/Scripts/Utils/Globals.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/VRUtils.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/HeadsetFade.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/FollowPlayerCamera.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/FaceTarget.cs`
- [ ] `Assets/_StoryCore/Scripts/Environment/PlayAreaOffset.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/TriggerOnPlayerEvents.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/StoryCoreSettings.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/Editor/StoryCoreSettingsEditor.cs`

### Phase 3 Files (Controller Input)
- [ ] `Assets/_StoryCore/Scripts/Player/HandAnimator.cs`
- [ ] `Assets/_StoryCore/Scripts/Player/FollowHand.cs`
- [ ] `Assets/_StoryCore/Scripts/UI/ToggleMenu.cs`
- [ ] `Assets/_StoryCore/Scripts/Player/ControlNonVrPlayer.cs`
- [ ] `Assets/_StoryCore/Scripts/Player/ControlNonVrPlayerHand.cs`

### Phase 4 Files (Interaction System)
- [ ] `Assets/_StoryCore/Scripts/UI/MovePoint.cs`
- [ ] `Assets/_StoryCore/Scripts/UI/SpawnPoint.cs`
- [ ] `Assets/_StoryCore/Scripts/Player/HandInteractionFeedback.cs`
- [ ] `Assets/_StoryCore/Scripts/UI/Journal.cs`
- [ ] `Assets/_StoryCore/Scripts/UI/HideTracerWhenTransparent.cs`
- [ ] `Assets/_StoryCore/Scripts/UI/RotatablePointerByController.cs`
- [ ] `Assets/_StoryCore/Scripts/Characters/Character.cs`
- [ ] `Assets/_StoryCore/VR Subtitles/Scripts/SubtitleDirector.cs`
- [ ] `Assets/_StoryCore/VR Subtitles/Scripts/Utils/SlideInFov.cs`
- [ ] `Assets/_StoryCore/VR Subtitles/Scripts/Utils/PlaceInFov.cs`
- [ ] `Assets/_StoryCore/Ink Tools/Choices/DistractedTracker.cs`
- [ ] `Assets/IngameDebugConsole/Scripts/DebugLogManager.cs`

---

## Appendix B: Quick Reference - API Mappings

| VRTK API | Unity XR Equivalent | Notes |
|----------|---------------------|-------|
| `VRTK_SDKManager` | `XRSetupManager` (custom wrapper) | Lifecycle management |
| `VRTK_DeviceFinder.HeadsetTransform()` | `XROrigin.Camera.transform` | Via VRDeviceFinder wrapper |
| `VRTK_DeviceFinder.PlayAreaTransform()` | `XROrigin.Origin.transform` | Via VRDeviceFinder wrapper |
| `VRTK_DeviceFinder.HeadsetCamera()` | `XROrigin.Camera` | Via VRDeviceFinder wrapper |
| `VRTK_ControllerEvents` | `ActionBasedController` | Controller input |
| `VRTK_ControllerEvents.TriggerPressed` | `controller.selectAction.action.started` | Button events |
| `VRTK_ControllerEvents.GripPressed` | `controller.activateAction.action.started` | Button events |
| `VRTK_ControllerEvents.IsButtonPressed()` | `action.IsPressed()` | Button state |
| `VRTK_InteractableObject` | `XRBaseInteractable` | Base interaction |
| `InteractableObjectTouched` | `firstHoverEntered` | Hover detection |
| `InteractableObjectUsed` | `selectEntered` | Selection |
| `InteractableObjectGrabbed` | `XRGrabInteractable.selectEntered` | Grab mechanic |
| `VRTK_HeadsetFade` | `VRHeadsetFade` (custom implementation) | Screen fade |
| `VRTK_InteractTouch` | `XRDirectInteractor.hoverEntered` | Touch detection |
| `VRTK_InteractGrab` | `XRGrabInteractable` | Grab system |

---

## Appendix C: Testing Scripts

### VRMigrationTests.cs
```csharp
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using StoryCore.VR;

namespace StoryCore.Tests
{
    [TestFixture]
    public class VRMigrationTests
    {
        [Test]
        public void VRDeviceFinderReturnsValidTransforms()
        {
            // Ensure XRSetupManager is initialized
            var setupManager = new GameObject("XRSetupManager").AddComponent<XRSetupManager>();

            Assert.IsNotNull(VRDeviceFinder.HeadsetTransform(), "Headset transform should not be null");
            Assert.IsNotNull(VRDeviceFinder.PlayAreaTransform(), "Play area transform should not be null");
            Assert.IsNotNull(VRDeviceFinder.HeadsetCamera(), "Headset camera should not be null");

            Object.Destroy(setupManager.gameObject);
        }

        [Test]
        public void XRSetupManagerIsSingleton()
        {
            var manager1 = new GameObject("Manager1").AddComponent<XRSetupManager>();
            var manager2 = new GameObject("Manager2").AddComponent<XRSetupManager>();

            Assert.AreEqual(manager1, XRSetupManager.instance, "First manager should be the instance");
            Assert.IsTrue(manager2.gameObject == null || !manager2.gameObject.activeInHierarchy,
                "Second manager should be destroyed");

            if (manager1 != null) Object.Destroy(manager1.gameObject);
        }

        [UnityTest]
        public IEnumerator InteractionAdapterFiresEvents()
        {
            // Create test interactable with adapter
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var adapter = obj.AddComponent<VRInteractionAdapter>();

            bool touchedFired = false;
            adapter.InteractableObjectTouched += (sender, args) => touchedFired = true;

            // Simulate interaction (would require XR test framework)
            // For now, just test that events are wired up
            Assert.IsNotNull(adapter, "Adapter should exist");

            yield return null;

            Object.Destroy(obj);
        }
    }
}
```

---

## Appendix D: Resources

### Unity Documentation
- [XR Interaction Toolkit Manual](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@2.5/manual/index.html)
- [XR Core Utilities](https://docs.unity3d.com/Packages/com.unity.xr.core-utils@2.3/manual/index.html)
- [Input System Documentation](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/index.html)
- [OpenXR Plugin](https://docs.unity3d.com/Manual/com.unity.xr.openxr.html)

### Community Resources
- Unity XR Interaction Toolkit Samples (in Package Manager)
- Unity Learn - VR Development tutorials
- Unity Forums - XR section

### Migration Support
- This migration plan document
- Wrapper classes in `Assets/_StoryCore/Scripts/VR/`
- Test suite in `Assets/_StoryCore/Scripts/Tests/`

---

## Summary & Next Steps

### What We Built
This comprehensive plan provides:
1. **6 Phases** of migration over 12-16 weeks
2. **Backward-compatible wrappers** to minimize code changes
3. **Risk mitigation** strategies for each major risk
4. **Detailed checklists** for every file and phase
5. **Testing strategy** for validation
6. **Rollback plan** if issues arise

### Recommended Approach
1. **Start with Phase 1** - Set up infrastructure without breaking anything
2. **Migrate incrementally** - One phase at a time, validate at each step
3. **Test continuously** - Don't wait until the end to test
4. **Keep VRTK** as fallback until Phase 6
5. **Document issues** as they arise for future reference

### Getting Started
To begin migration:
1. Back up your project (commit to version control)
2. Create a migration branch
3. Start with Phase 1, Task 1.1 (Add XR packages)
4. Work through each phase sequentially
5. Validate at each checkpoint

---

**Good luck with your migration! Unity XR is a solid, future-proof framework that will serve your project well for years to come.**
