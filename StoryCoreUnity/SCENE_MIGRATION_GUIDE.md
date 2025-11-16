# Unity Scene Migration Guide - Main.unity

**Goal:** Replace missing VRTK components with Unity XR components in the Main.unity scene

**Status:** 🚧 MANUAL MIGRATION REQUIRED IN UNITY EDITOR

---

## ⚠️ **Important: Why Manual Migration?**

Unity scene files (.unity) are complex YAML files with intricate object references, prefab connections, and serialized data. **Editing them directly as text is extremely risky** and can corrupt the scene.

**The safe approach is to use Unity Editor's built-in tools.**

---

## 🎯 **What Needs to Be Replaced**

Based on the code migration, these VRTK components in your scene need Unity XR equivalents:

### **1. VRTK_SDKManager Prefab**
**Found at:** `[VRTK_SDKManager]` GameObject
**Current Status:** Missing Prefab (VRTK removed)

**Replace with:**
- Create new GameObject: `[XRSetupManager]`
- Add component: `XRSetupManager` (from StoryCore.VR namespace)
- Configure XR Origin reference

---

## 📋 **Step-by-Step Migration in Unity Editor**

### **Step 1: Open the Scene**
1. Open Unity Editor
2. Open `Assets/Main.unity` scene
3. You should see **missing script** warnings in the Console

### **Step 2: Find Missing VRTK Components**

Look for these GameObjects with missing scripts:
- `[VRTK_SDKManager]` - Main SDK manager
- Any controllers with VRTK_ControllerEvents
- Any interactable objects with VRTK_InteractableObject
- Any objects with VRTK player object markers

### **Step 3: Replace VRTK_SDKManager**

**Option A: Clean Setup (Recommended)**
1. **Delete** the old `[VRTK_SDKManager]` GameObject (it has missing prefab)
2. **Create** new empty GameObject
3. **Rename** it to `[XRSetupManager]`
4. **Add Component** → Search for "XRSetupManager"
5. **Configure:**
   - Drag your XR Origin to the "XR Origin" field
   - The component will auto-find camera and controllers

**Option B: Fix in Place**
1. Select `[VRTK_SDKManager]` GameObject
2. **Remove** all missing script components
3. **Rename** to `[XRSetupManager]`
4. **Add Component** → "XRSetupManager"
5. **Configure** as above

### **Step 4: Setup XR Origin (If Not Present)**

If you don't have an XR Origin in your scene:

1. **Right-click** in Hierarchy
2. **XR** → **XR Origin (Action-based)**
3. This creates a complete XR rig with:
   - Camera
   - Left Controller
   - Right Controller
   - Locomotion System

**Configure the XR Origin:**
1. Select the **XR Origin** GameObject
2. Note the Camera Offset → Main Camera
3. Note the Left/Right Controller GameObjects

### **Step 5: Add VR Components to Controllers**

For **EACH controller** (Left and Right):

1. Select **Left Hand Controller** (or Right)
2. Ensure it has these Unity XR components:
   - ✅ `XRController`
   - ✅ `ActionBasedController`
   - ✅ `XRDirectInteractor`
   - ✅ `XRInteractorLineVisual` (optional - for ray visuals)

3. **Add our custom adapter:**
   - **Add Component** → Search for "VRControllerInput"
   - This provides VRTK-compatible events for your migrated scripts

4. **Configure VRControllerInput:**
   - It will auto-find the ActionBasedController
   - Set thresholds if needed (defaults are fine)

### **Step 6: Migrate Interactable Objects**

For any GameObject that was interactable with VRTK:

1. **Find objects** with missing VRTK_InteractableObject scripts
2. **For EACH object:**
   - Remove the missing script component
   - **Add Component** → "XRGrabInteractable" (Unity XR)
   - **Add Component** → "VRInteractionAdapter" (our adapter for compatibility)
   - **Configure:**
     - Set Interaction Layer Mask
     - Choose Movement Type (Kinematic/Velocity Tracking/Instantaneous)
     - Enable/disable throw on detach as needed

### **Step 7: Fix Hand Models (If Present)**

If you have hand models with animations:

1. Find hand model GameObjects
2. Check for **HandAnimator** component
   - Should have **VRControllerInput** on parent controller
   - Should reference the Animator component

3. If hands have missing VRTK components:
   - Remove missing scripts
   - Ensure HandAnimator is present
   - Will auto-find VRControllerInput on parent

### **Step 8: Fix Menu Toggle (If Present)**

If you have a menu toggle system:

1. Find ToggleMenu GameObjects
2. **Configure ToggleMenu component:**
   - Drag VRControllerInput (from controller) to "Controller" field
   - Set Button Type (e.g., "Primary" for A/X button)

### **Step 9: Fix Move Points / Teleport**

For teleport points or story move points:

1. Find MovePoint GameObjects
2. Ensure they have:
   - **VRInteractionAdapter** component
   - **XRSimpleInteractable** or **XRGrabInteractable**
   - Trigger collider

3. **Configure VRInteractionAdapter:**
   - Events will fire when player interacts
   - MovePoint script will handle the teleport

### **Step 10: Fix Player Object Detection**

VRTK_PlayerObject components were used to mark player parts (headset, controllers):

**We migrated these to Camera-based detection**, so:

1. **Remove** any VRTK_PlayerObject components you find
2. **Ensure** Main Camera has tag "MainCamera"
3. The migrated code now uses `Camera` component checking instead

---

## 🔍 **Finding Missing Scripts**

### **Unity Console Method:**
1. Open Console window
2. Look for warnings: "The referenced script on this Behaviour is missing!"
3. Click each warning to highlight the GameObject

### **Hierarchy Search Method:**
1. In Hierarchy, use search bar
2. Type: `t:MissingScript`
3. This shows all objects with missing scripts

### **Manual Inspection:**
1. Expand all GameObjects in Hierarchy
2. Look for pink script icons (missing scripts)
3. Select each and check Inspector

---

## ✅ **Verification Checklist**

After migration, verify:

- [ ] No missing script warnings in Console
- [ ] XRSetupManager present in scene
- [ ] XR Origin present with Camera and Controllers
- [ ] Both controllers have VRControllerInput component
- [ ] Interactable objects have XRGrabInteractable + VRInteractionAdapter
- [ ] Move points have VRInteractionAdapter
- [ ] Hand models have HandAnimator referencing VRControllerInput
- [ ] Menu toggle has VRControllerInput reference
- [ ] Scene saves without errors

---

## 🧪 **Testing in Editor**

Once migration is complete:

1. **Enter Play Mode**
2. **Enable XR Device Simulator:**
   - Window → XR → XR Device Simulator
3. **Test:**
   - Move camera with WASD/Mouse
   - Test controller buttons (grip, trigger)
   - Test object interaction
   - Test menu toggle
   - Test teleport/move points

---

## 🏗️ **Complete XR Origin Setup Example**

Here's the recommended GameObject hierarchy:

```
[XRSetupManager]
  └─ (XRSetupManager component)

XR Origin
  ├─ Camera Offset
  │   └─ Main Camera
  │       └─ (VRHeadsetFade component - optional)
  │
  ├─ Left Controller
  │   ├─ (XRController component)
  │   ├─ (ActionBasedController component)
  │   ├─ (XRDirectInteractor component)
  │   ├─ (VRControllerInput component) ← Our adapter
  │   └─ Hand Model (optional)
  │       ├─ (Animator component)
  │       └─ (HandAnimator component)
  │
  └─ Right Controller
      ├─ (XRController component)
      ├─ (ActionBasedController component)
      ├─ (XRDirectInteractor component)
      ├─ (VRControllerInput component) ← Our adapter
      └─ Hand Model (optional)
          ├─ (Animator component)
          └─ (HandAnimator component)

Interactable Object Example
  ├─ (XRGrabInteractable component)
  ├─ (VRInteractionAdapter component) ← Our adapter
  ├─ (Rigidbody component)
  └─ (Collider component)

Move Point Example
  ├─ (XRSimpleInteractable component)
  ├─ (VRInteractionAdapter component) ← Our adapter
  ├─ (MovePoint component)
  └─ (Trigger Collider component)
```

---

## 📦 **Required Unity Packages**

Ensure these are installed in Package Manager:

- ✅ **XR Interaction Toolkit** (installed)
- ✅ **XR Plugin Management** (installed)
- ✅ **Input System** (installed)

---

## ⚙️ **Input Actions Configuration**

If controllers aren't working:

1. **Create XR Input Actions asset:**
   - Right-click in Project
   - Create → XR → XR Input Actions
   - Name it "XRI Default Input Actions"

2. **Assign to controllers:**
   - Select Left/Right Controller
   - Find ActionBasedController component
   - Drag input actions to each property:
     - Position Action → XRI LeftHand/Position
     - Rotation Action → XRI LeftHand/Rotation
     - Select Action → XRI LeftHand/Select
     - Activate Action → XRI LeftHand/Activate
     - UI Press Action → XRI LeftHand/UI Press

3. **Or use preset:**
   - Select controller
   - ActionBasedController → Preset
   - Choose "XR Controller (Action-based)"

---

## 🐛 **Troubleshooting**

### **Issue: "Missing Script" Warnings**
- **Cause:** VRTK components removed from code
- **Fix:** Follow steps above to replace with Unity XR

### **Issue: "XRSetupManager not found"**
- **Cause:** Custom component not compiled
- **Fix:** Ensure migration is complete, check Console for compile errors

### **Issue: "VRControllerInput not found"**
- **Cause:** Custom adapter not compiled
- **Fix:** Ensure `Assets/_StoryCore/Scripts/VR/VRControllerInput.cs` exists

### **Issue: "Controllers don't respond"**
- **Cause:** Input Actions not configured
- **Fix:** Assign Input Actions to ActionBasedController

### **Issue: "Objects can't be grabbed"**
- **Cause:** Missing XRGrabInteractable or wrong interaction layers
- **Fix:** Add XRGrabInteractable, set matching Interaction Layer Mask

---

## 📝 **Quick Reference: Component Replacements**

| Old VRTK Component | New Unity XR Components |
|-------------------|------------------------|
| `VRTK_SDKManager` | `XRSetupManager` (custom) |
| `VRTK_ControllerEvents` | `VRControllerInput` (custom) |
| `VRTK_InteractableObject` | `XRGrabInteractable` + `VRInteractionAdapter` (custom) |
| `VRTK_InteractTouch` | `XRDirectInteractor.hoverEntered` event |
| `VRTK_InteractUse` | `XRDirectInteractor.selectEntered` event |
| `VRTK_InteractGrab` | `XRDirectInteractor.selectEntered` event |
| `VRTK_PlayerObject` | Camera component check (no component needed) |
| `VRTK_HeadsetFade` | `VRHeadsetFade` (custom) |

---

## 💡 **Pro Tips**

1. **Make a backup** of your scene before migrating
2. **Migrate one system at a time** (controllers first, then interactables)
3. **Test frequently** in Play Mode with XR Device Simulator
4. **Use prefabs** for controllers/interactables to avoid repeating work
5. **Save often** - scene migration can be tedious

---

## 🚀 **After Scene Migration**

Once the scene is clean:

1. **Test in VR** (if headset available)
2. **Update other scenes** using the same patterns
3. **Create prefabs** for common setups
4. **Document** any scene-specific configurations

---

**Need Help?**
- Check MIGRATION_COMPLETE.md for code migration patterns
- See Phase docs for component details
- Test with XR Device Simulator before VR hardware

---

*Scene migration guide created: November 16, 2025*
