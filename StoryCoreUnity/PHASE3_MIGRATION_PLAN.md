# Phase 3: Controller Input Migration

**Status:** 🚧 IN PROGRESS
**Goal:** Replace VRTK controller events with Unity XR Input System
**Start Date:** November 16, 2025

---

## 🎯 Phase 3 Objectives

Replace VRTK controller input system with Unity XR equivalents:

1. **VRTK_ControllerEvents** → **VRControllerInput** (Unity Input System adapter)
2. **VRTK_InteractTouch/Use/Grab** → **VRInteractionAdapter** (already created)
3. Migrate hand animation and controller feedback systems
4. Update controller button handling for Unity Input System

---

## 📋 Files to Migrate

### Group 1: Controller Input Core (NEW)
- [ ] **CREATE** `Assets/_StoryCore/Scripts/VR/VRControllerInput.cs` - Controller input adapter

### Group 2: Hand/Controller Scripts (5 files)
- [ ] `Assets/_StoryCore/Scripts/Player/HandAnimator.cs`
- [ ] `Assets/_StoryCore/Scripts/Player/FollowHand.cs`
- [ ] `Assets/_StoryCore/Scripts/Player/HandInteractionFeedback.cs`
- [ ] `Assets/_StoryCore/Scripts/Player/VRHandOffset.cs`
- [ ] `Assets/_StoryCore/Scripts/UI/ToggleMenu.cs`

---

## 🔄 Migration Strategy

### Step 1: Create VRControllerInput Adapter

This adapter wraps Unity XR Input System to provide VRTK-compatible events:

```csharp
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using System;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_ControllerEvents with Unity XR Input System
    /// Provides VRTK-compatible events for backward compatibility
    /// </summary>
    public class VRControllerInput : MonoBehaviour
    {
        // VRTK-compatible button events
        public event EventHandler<VRControllerEventArgs> TriggerPressed;
        public event EventHandler<VRControllerEventArgs> TriggerReleased;
        public event EventHandler<VRControllerEventArgs> GripPressed;
        public event EventHandler<VRControllerEventArgs> GripReleased;
        public event EventHandler<VRControllerEventArgs> TouchpadPressed;
        public event EventHandler<VRControllerEventArgs> TouchpadReleased;

        // Input action references
        private ActionBasedController m_Controller;

        // State tracking
        public bool gripPressed { get; private set; }
        public bool triggerPressed { get; private set; }
        public bool touchpadPressed { get; private set; }
    }
}
```

### Step 2: Replace VRTK_ControllerEvents Usage

**Pattern 1: Component Reference**
```csharp
// OLD (VRTK)
using VRTK;
private VRTK_ControllerEvents m_Events;
m_Events = GetComponentInParent<VRTK_ControllerEvents>();

// NEW (Unity XR)
using StoryCore.VR;
private VRControllerInput m_Input;
m_Input = GetComponentInParent<VRControllerInput>();
```

**Pattern 2: Event Subscription**
```csharp
// OLD (VRTK)
m_Events.GripPressed += OnGripPressed;
m_Events.GripReleased += OnGripReleased;

// NEW (Unity XR)
m_Input.GripPressed += OnGripPressed;
m_Input.GripReleased += OnGripReleased;
```

**Pattern 3: State Checking**
```csharp
// OLD (VRTK)
if (m_Events.gripPressed)
{
    // Do something
}

// NEW (Unity XR)
if (m_Input.gripPressed)
{
    // Do something
}
```

### Step 3: Replace Button Aliases

VRTK uses `ButtonAlias` enum (TriggerClick, GripClick, TouchpadPress, etc.)
Unity XR uses `InputActionReference` directly.

**Migration Pattern:**
```csharp
// OLD (VRTK)
[SerializeField] private VRTK_ControllerEvents.ButtonAlias m_Button;

// NEW (Unity XR)
[SerializeField] private VRControllerInput.ButtonType m_Button;

// Where ButtonType is an enum:
public enum ButtonType
{
    Trigger,
    Grip,
    Primary,     // A/X button
    Secondary,   // B/Y button
    Touchpad,
    Joystick
}
```

---

## 🏗️ VRControllerInput Architecture

### Input Sources
1. **ActionBasedController** - Unity XR component on controller GameObject
2. **Input Actions** - Configured via XR Input Actions asset
3. **XRBaseController** - Base controller component

### Event Flow
```
Unity Input Action → ActionBasedController → VRControllerInput → VRTK-compatible events
```

### Key Features
- ✅ VRTK-compatible event signatures
- ✅ State tracking (button pressed/released)
- ✅ Button pressure support
- ✅ Automatic controller reference management
- ✅ Works with XR Device Simulator

---

## 📝 File-by-File Migration Plan

### File 1: HandAnimator.cs
**Current VRTK Usage:**
- `VRTK_ControllerEvents` for grip/trigger state
- Event subscriptions for animation triggers

**Migration:**
- Replace `VRTK_ControllerEvents` with `VRControllerInput`
- Update event handler signatures
- Test grip/trigger animations

---

### File 2: FollowHand.cs
**Current VRTK Usage:**
- `VRTK_ControllerEvents` for left/right controller
- Static method access to `VRTK_DeviceFinder`

**Migration:**
- Replace with `VRControllerInput`
- Already migrated `VRTK_DeviceFinder` → `VRDeviceFinder`
- Update controller reference pattern

---

### File 3: HandInteractionFeedback.cs
**Current VRTK Usage:**
- `VRTK_ControllerEvents` for haptic feedback
- Touch/grab events

**Migration:**
- Replace with `VRControllerInput`
- Migrate haptics to `ActionBasedController.SendHapticImpulse()`
- Update interaction event handling

---

### File 4: VRHandOffset.cs
**Current VRTK Usage:**
- May use controller references

**Migration:**
- Check for VRTK dependencies
- Update if needed

---

### File 5: ToggleMenu.cs
**Current VRTK Usage:**
- `VRTK_ControllerEvents` for button input
- `ButtonAlias` for menu toggle button

**Migration:**
- Replace with `VRControllerInput`
- Update button alias to `ButtonType` enum
- Test menu toggle functionality

---

## 🧪 Testing Checklist

After each file migration:
- [ ] File compiles without errors
- [ ] No new warnings introduced
- [ ] Controller events fire correctly
- [ ] Button states tracked properly
- [ ] Hand animations work
- [ ] Haptic feedback functional

After all migrations:
- [ ] Zero compilation errors
- [ ] Reduced warning count
- [ ] All controller interactions work
- [ ] Hand animations smooth
- [ ] Grab/release functional
- [ ] Menu toggles work

---

## ⚠️ Key Differences: VRTK vs Unity XR

### 1. Event Signatures
**VRTK:**
```csharp
public event ControllerInteractionEventHandler GripPressed;
public delegate void ControllerInteractionEventHandler(object sender, ControllerInteractionEventArgs e);
```

**Unity XR:**
```csharp
public event EventHandler<VRControllerEventArgs> GripPressed;
// Standard .NET EventHandler pattern
```

### 2. Button Identification
**VRTK:** Uses `ButtonAlias` enum with predefined mappings
**Unity XR:** Uses `InputActionReference` with flexible binding

### 3. Haptic Feedback
**VRTK:**
```csharp
VRTK_ControllerHaptics.TriggerHapticPulse(controllerReference, strength, duration);
```

**Unity XR:**
```csharp
actionBasedController.SendHapticImpulse(amplitude, duration);
```

### 4. Controller Reference
**VRTK:** Uses `VRTK_ControllerReference` wrapper
**Unity XR:** Direct GameObject/Transform reference or `ActionBasedController`

---

## 📊 Progress Tracking

- **Total Files:** 6 (1 new + 5 to migrate)
- **Completed:** 0
- **In Progress:** 1 (VRControllerInput.cs creation)
- **Remaining:** 5

---

## 🚀 Next Steps After Phase 3

Once Phase 3 is complete:
1. Validate all controller interactions
2. Test in VR (if headset available)
3. Begin **Phase 4: Pointer System Migration**
4. Update interaction prefabs

---

## 📝 Migration Log

### VRControllerInput.cs (NEW)
- **Status:** Pending
- **Purpose:** VRTK_ControllerEvents replacement
- **Features:**
  - Button events (Trigger, Grip, Touchpad, Primary, Secondary)
  - State tracking
  - Haptic feedback wrapper
  - VRTK-compatible API

### HandAnimator.cs
- **Status:** Pending
- **VRTK Dependencies:** VRTK_ControllerEvents
- **Migration:** Replace with VRControllerInput

### FollowHand.cs
- **Status:** Pending
- **VRTK Dependencies:** VRTK_ControllerEvents, VRTK_DeviceFinder (done)
- **Migration:** Replace controller events

### HandInteractionFeedback.cs
- **Status:** Pending
- **VRTK Dependencies:** VRTK_ControllerEvents, haptics
- **Migration:** Controller input + haptics

### VRHandOffset.cs
- **Status:** Pending
- **VRTK Dependencies:** TBD
- **Migration:** Check and update if needed

### ToggleMenu.cs
- **Status:** Pending
- **VRTK Dependencies:** VRTK_ControllerEvents, ButtonAlias
- **Migration:** Controller input + button type

---

**Last Updated:** November 16, 2025
