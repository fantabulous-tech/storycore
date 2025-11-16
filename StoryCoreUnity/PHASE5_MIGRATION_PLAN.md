# Phase 5: Interaction System Migration

**Status:** 🚧 IN PROGRESS
**Goal:** Replace VRTK interaction system with Unity XR Interaction Toolkit
**Start Date:** November 16, 2025

---

## 🎯 Phase 5 Objectives

Replace VRTK interaction components with Unity XR equivalents:

1. **VRTK_InteractableObject** → **VRInteractionAdapter** (already exists!) + **XRGrabInteractable**
2. **VRTK_InteractTouch/Use/Grab** → **VRInteractionAdapter** events
3. **VRTK_PlayerObject** → Unity XR player tracking
4. Migrate **HandInteractionFeedback.cs** (deferred from Phase 3)
5. Migrate **MovePoint.cs** (teleport/move system)

---

## 📋 Files to Migrate

### Group 1: Interaction Feedback (Deferred from Phase 3)
- [ ] `Assets/_StoryCore/Scripts/Player/HandInteractionFeedback.cs` - Hand visual feedback on interaction

### Group 2: Teleport/Movement System
- [ ] `Assets/_StoryCore/Scripts/UI/MovePoint.cs` - Teleport points and story choices

### Group 3: Player Object Detection
- [ ] Check usage of `VRTK_PlayerObject` and create adapter if needed

---

## 🔄 Migration Strategy

### Step 1: Use Existing VRInteractionAdapter

**Good news!** `VRInteractionAdapter.cs` already exists from earlier work and provides VRTK-compatible events:

```csharp
// Already in: Assets/_StoryCore/Scripts/VR/VRInteractionAdapter.cs
[RequireComponent(typeof(XRBaseInteractable))]
public class VRInteractionAdapter : MonoBehaviour
{
    // VRTK-compatible events
    public event EventHandler<VRInteractionEventArgs> InteractableObjectTouched;
    public event EventHandler<VRInteractionEventArgs> InteractableObjectUntouched;
    public event EventHandler<VRInteractionEventArgs> InteractableObjectUsed;
    public event EventHandler<VRInteractionEventArgs> InteractableObjectUnused;
    public event EventHandler<VRInteractionEventArgs> InteractableObjectGrabbed;
    public event EventHandler<VRInteractionEventArgs> InteractableObjectUngrabbed;
}
```

This means we can directly replace `VRTK_InteractableObject` with `VRInteractionAdapter`!

---

### Step 2: Replace VRTK_Interact Components

**Pattern 1: Replace VRTK_InteractableObject**
```csharp
// OLD (VRTK)
using VRTK;
[SerializeField] private VRTK_InteractableObject m_InteractableObject;

m_InteractableObject.InteractableObjectTouched += OnTouch;
m_InteractableObject.InteractableObjectUsed += OnUse;

private void OnTouch(object sender, InteractableObjectEventArgs e) {
    GameObject obj = e.interactingObject;
}

// NEW (Unity XR)
using StoryCore.VR;
[SerializeField] private VRInteractionAdapter m_InteractionAdapter;

m_InteractionAdapter.InteractableObjectTouched += OnTouch;
m_InteractionAdapter.InteractableObjectUsed += OnUse;

private void OnTouch(object sender, VRInteractionEventArgs e) {
    GameObject obj = e.interactingObject;
}
```

**Pattern 2: Replace VRTK_InteractTouch/Use/Grab on Controllers**
```csharp
// OLD (VRTK)
private VRTK_InteractTouch m_Touch;
private VRTK_InteractUse m_Use;
private VRTK_InteractGrab m_Grab;

m_Touch = GetComponentInParent<VRTK_InteractTouch>();
m_Use = m_Touch.GetComponent<VRTK_InteractUse>();
m_Grab = m_Touch.GetComponent<VRTK_InteractGrab>();

m_Touch.ControllerTouchInteractableObject += OnTouch;
m_Use.ControllerUseInteractableObject += OnUse;
m_Grab.GrabButtonPressed += OnGrab;

// Check if button is pressed
if (m_Grab.IsGrabButtonPressed() || m_Use.IsUseButtonPressed())

// Attempt use
m_Use.AttemptUse();
m_Use.ForceStopUsing();

// NEW (Unity XR)
private XRDirectInteractor m_Interactor;

m_Interactor = GetComponentInParent<XRDirectInteractor>();

// Subscribe to select events (combines grab/use)
m_Interactor.selectEntered.AddListener(OnSelectEntered);
m_Interactor.selectExited.AddListener(OnSelectExited);

// Subscribe to hover events (touch)
m_Interactor.hoverEntered.AddListener(OnHoverEntered);
m_Interactor.hoverExited.AddListener(OnHoverExited);

// Check if selecting
if (m_Interactor.hasSelection)

// Manual select (AttemptUse equivalent)
// Unity XR handles this automatically through XRInteractionManager
```

**Pattern 3: Replace VRTK_PlayerObject**
```csharp
// OLD (VRTK)
using VRTK;
VRTK_PlayerObject playerObject = other.GetComponent<VRTK_PlayerObject>();
if (playerObject && playerObject.objectType == VRTK_PlayerObject.ObjectTypes.Headset)

// NEW (Unity XR)
// Option 1: Tag-based check
if (other.CompareTag("MainCamera"))

// Option 2: Check for Camera component
Camera headsetCamera = other.GetComponent<Camera>();
if (headsetCamera && headsetCamera == VRDeviceFinder.HeadsetCamera())

// Option 3: Create simple VRPlayerObject component if needed
```

---

## 📝 File-by-File Migration Plan

### File 1: HandInteractionFeedback.cs (Deferred from Phase 3)
**Current VRTK Usage:**
```csharp
private VRTK_InteractTouch m_Touch;
private VRTK_InteractUse m_Use;
private VRTK_InteractGrab m_Grab;

m_Touch.ControllerTouchInteractableObject += OnTouch;
m_Touch.ControllerUntouchInteractableObject += OnUntouch;
m_Grab.GrabButtonPressed += OnGrab;
m_Grab.GrabButtonReleased += OnUngrab;
m_Use.ControllerUseInteractableObject += OnUse;
m_Use.ControllerUnuseInteractableObject += OnUnuse;

bool IsPoking => m_Grab.IsGrabButtonPressed() || m_Use.IsUseButtonPressed();
m_Use.AttemptUse();
m_Use.ForceStopUsing();
```

**Migration Strategy:**
- Replace interaction components with `XRDirectInteractor`
- Use XR select/hover events
- Replace button state checking with `VRControllerInput` from Phase 3
- Handle haptics with controller input

**Key Changes:**
1. Get `XRDirectInteractor` from parent
2. Subscribe to `selectEntered/Exited` for grab/use
3. Subscribe to `hoverEntered/Exited` for touch
4. Use `VRControllerInput` for button state checking
5. Simplify AttemptUse/ForceStopUsing (XRI handles this)

---

### File 2: MovePoint.cs
**Current VRTK Usage:**
```csharp
[SerializeField] private VRTK_InteractableObject m_InteractableObject;

m_InteractableObject.InteractableObjectTouched += OnTouch;
m_InteractableObject.InteractableObjectUntouched += OnUntouch;
m_InteractableObject.InteractableObjectUsed += OnUse;

VRTK_PlayerObject playerObject = other.GetComponent<VRTK_PlayerObject>();
if (playerObject && playerObject.objectType == VRTK_PlayerObject.ObjectTypes.Headset)
```

**Migration Strategy:**
- Replace `VRTK_InteractableObject` with `VRInteractionAdapter`
- Handle player object detection via tag or Camera check
- Events already compatible!

**Key Changes:**
1. Change field type from `VRTK_InteractableObject` to `VRInteractionAdapter`
2. Change namespace from `VRTK` to `StoryCore.VR`
3. Update event args from `InteractableObjectEventArgs` to `VRInteractionEventArgs`
4. Replace player object check with Camera/tag check

---

## 🏗️ VRPlayerObject Component (If Needed)

If player object detection is common, create a simple component:

```csharp
namespace StoryCore.VR
{
    /// <summary>
    /// Simple player object identifier for VR components
    /// Replaces VRTK_PlayerObject with lightweight alternative
    /// </summary>
    public class VRPlayerObject : MonoBehaviour
    {
        public enum ObjectType
        {
            Headset,
            LeftController,
            RightController,
            PlayArea
        }

        public ObjectType objectType;
    }
}
```

Then attach to XR Origin camera and controllers.

---

## 🧪 Testing Checklist

After each file migration:
- [ ] File compiles without errors
- [ ] No new warnings introduced
- [ ] Interaction events fire correctly
- [ ] Touch/hover detection works
- [ ] Grab/use/release functional
- [ ] Visual feedback working
- [ ] Teleport points functional

After all migrations:
- [ ] Zero compilation errors
- [ ] Reduced warning count significantly
- [ ] All interactions work in XR
- [ ] Hand feedback visual polish works
- [ ] Move points/teleport functional
- [ ] Ready for Phase 6 cleanup

---

## ⚠️ Key Differences: VRTK vs Unity XR

### 1. Interaction Architecture
**VRTK:**
- Separate components: `VRTK_InteractTouch`, `VRTK_InteractUse`, `VRTK_InteractGrab`
- Custom event system per action
- Manual AttemptUse/ForceStopUsing

**Unity XR:**
- Single component: `XRDirectInteractor` or `XRRayInteractor`
- Unified select/hover events
- Automatic interaction management via `XRInteractionManager`

### 2. Event Flow
**VRTK:**
```
Controller → VRTK_InteractTouch → Custom Events → VRTK_InteractableObject → Game Logic
```

**Unity XR:**
```
Controller → XRDirectInteractor → XRI Events → XRGrabInteractable + VRInteractionAdapter → Game Logic
```

### 3. Button State
**VRTK:**
- `IsGrabButtonPressed()` method on grab component
- `IsUseButtonPressed()` method on use component

**Unity XR:**
- Use `VRControllerInput.gripPressed` from Phase 3
- Use `VRControllerInput.triggerPressed` from Phase 3

---

## 📊 Progress Tracking

- **Total Files:** 2-3 (2 code files + optional VRPlayerObject)
- **Completed:** 0
- **In Progress:** 0
- **Remaining:** 2

---

## 🚀 Next Steps After Phase 5

Once Phase 5 is complete:
1. Validate all interactions in Unity
2. Test teleport/move system
3. Test hand visual feedback
4. Begin **Phase 6: Final Cleanup & Testing**
   - Remove all VRTK stub classes
   - Clean up namespaces
   - Final validation
   - Update documentation

---

## 📝 Migration Log

### HandInteractionFeedback.cs
- **Status:** Pending
- **VRTK Dependencies:** VRTK_InteractTouch, VRTK_InteractUse, VRTK_InteractGrab
- **Migration:** Replace with XRDirectInteractor + VRControllerInput

### MovePoint.cs
- **Status:** Pending
- **VRTK Dependencies:** VRTK_InteractableObject, VRTK_PlayerObject
- **Migration:** Replace with VRInteractionAdapter + tag/camera check

### VRPlayerObject.cs (Optional)
- **Status:** To be decided
- **Purpose:** Simplify player component detection
- **Migration:** Create new lightweight component if needed

---

**Last Updated:** November 16, 2025
**Status:** Ready to Begin
