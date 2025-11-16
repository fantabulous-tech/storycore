# Phase 2: Core Infrastructure Migration

**Status:** 🚧 IN PROGRESS
**Goal:** Replace VRTK core infrastructure (SDKManager, DeviceFinder, HeadsetFade) with Unity XR equivalents
**Start Date:** November 16, 2025

---

## 🎯 Phase 2 Objectives

Replace the three core VRTK infrastructure classes with Unity XR equivalents:

1. **VRTK_SDKManager** → **XRSetupManager** (already created)
2. **VRTK_DeviceFinder** → **VRDeviceFinder** (already created)
3. **VRTK_HeadsetFade** → **VRHeadsetFade** (already created)

---

## 📋 Files to Migrate (9 files)

### Group 1: SDK Manager Migration (3 files)
- [ ] `Assets/_StoryCore/Scripts/Utils/Globals.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/FaceTarget.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/StoryCoreSettings.cs`

### Group 2: Device Finder Migration (3 files)
- [ ] `Assets/_StoryCore/Scripts/Utils/VRUtils.cs`
- [ ] `Assets/_StoryCore/Scripts/Utils/FollowPlayerCamera.cs`
- [ ] `Assets/_StoryCore/VR Subtitles/Scripts/Utils/PlaceInFov.cs`

### Group 3: Headset Fade Migration (1 file)
- [ ] `Assets/_StoryCore/Scripts/Utils/HeadsetFade.cs`

### Group 4: Editor Scripts (2 files)
- [ ] `Assets/_StoryCore/Scripts/Utils/Editor/StoryCoreSettingsEditor.cs`
- [ ] `Assets/_StoryCore/Scripts/Environment/LevelManager.cs` (if it exists)

---

## 🔄 Migration Strategy

### Step 1: Update Using Statements
```csharp
// OLD
using VRTK;

// NEW
using StoryCore.VR;
```

### Step 2: Replace VRTK_SDKManager Calls

**Pattern 1: Event Subscription**
```csharp
// OLD
VRTK_SDKManager.instance.LoadedSetupChanged += OnSetupChange;

// NEW
XRSetupManager.instance.LoadedSetupChanged += OnSetupChange;
```

**Pattern 2: Event Handler Signature**
```csharp
// OLD
private void OnSetupChange(VRTK_SDKManager sender, VRTK_SDKManager.LoadedSetupChangeEventArgs e)

// NEW
private void OnSetupChange(object sender, XRSetupChangeEventArgs e)
```

**Pattern 3: Getting Controller Reference**
```csharp
// OLD
VRTK_SDKManager.GetLoadedSDKSetup().actualLeftController

// NEW
XRSetupManager.instance.GetController(InputDeviceCharacteristics.Left)
```

### Step 3: Replace VRTK_DeviceFinder Calls

**Pattern 1: Headset Transform**
```csharp
// OLD
Transform headset = VRTK_DeviceFinder.HeadsetTransform();

// NEW
Transform headset = VRDeviceFinder.GetHeadsetTransform();
```

**Pattern 2: Headset Camera**
```csharp
// OLD
Camera cam = VRTK_DeviceFinder.HeadsetCamera();

// NEW
Camera cam = VRDeviceFinder.GetHeadsetCamera();
```

**Pattern 3: Play Area**
```csharp
// OLD
Transform playArea = VRTK_DeviceFinder.PlayAreaTransform();

// NEW
Transform playArea = VRDeviceFinder.GetPlayAreaTransform();
```

### Step 4: Replace VRTK_HeadsetFade Calls

**Pattern 1: Fade Out**
```csharp
// OLD
VRTK_HeadsetFade.Fade(Color.black, duration);

// NEW
VRHeadsetFade.Instance.Fade(Color.black, duration);
```

**Pattern 2: Fade In**
```csharp
// OLD
VRTK_HeadsetFade.Unfade(duration);

// NEW
VRHeadsetFade.Instance.Unfade(duration);
```

**Pattern 3: Check if Faded**
```csharp
// OLD
bool isFaded = VRTK_HeadsetFade.IsFaded();

// NEW
bool isFaded = VRHeadsetFade.Instance.IsFaded();
```

---

## 🧪 Testing Checklist

After each file migration:
- [ ] File compiles without errors
- [ ] No new warnings introduced
- [ ] Stub warnings removed for migrated code
- [ ] Functionality preserved (tested in Unity)

After all migrations:
- [ ] Zero compilation errors
- [ ] Reduced warning count (stub warnings removed)
- [ ] Project loads in Unity
- [ ] Can enter Play mode
- [ ] VR headset detection works (if available)

---

## ⚠️ Important Notes

### XRSetupManager vs VRTK_SDKManager Differences

1. **Singleton Access:**
   - VRTK: `VRTK_SDKManager.instance`
   - Unity XR: `XRSetupManager.instance`

2. **Event Signatures:**
   - VRTK uses custom delegate: `LoadedSetupChangeEventHandler(VRTK_SDKManager, VRTK_SDKManager.LoadedSetupChangeEventArgs)`
   - Unity XR uses standard: `EventHandler<XRSetupChangeEventArgs>`

3. **Setup Info:**
   - VRTK: `GetLoadedSDKSetup()` returns `VRTK_SDKSetup` with `actualHeadset`, `actualLeftController`, etc.
   - Unity XR: Access `xrOrigin` directly, use `GetController()` for controllers

### VRDeviceFinder vs VRTK_DeviceFinder Differences

1. **Method Names:**
   - VRTK: `HeadsetTransform()`, `HeadsetCamera()`, `PlayAreaTransform()`
   - Unity XR: `GetHeadsetTransform()`, `GetHeadsetCamera()`, `GetPlayAreaTransform()`

2. **Implementation:**
   - VRTK: Uses SDK wrappers
   - Unity XR: Uses `XROrigin` and `InputDevices`

### VRHeadsetFade vs VRTK_HeadsetFade Differences

1. **Static vs Instance:**
   - VRTK: Static methods (`VRTK_HeadsetFade.Fade()`)
   - Unity XR: Singleton instance (`VRHeadsetFade.Instance.Fade()`)

2. **Rendering:**
   - VRTK: Uses headset compositor
   - Unity XR: Uses UI Canvas overlay

---

## 📊 Progress Tracking

- **Total Files:** 9
- **Completed:** 0
- **In Progress:** 0
- **Remaining:** 9

---

## 🚀 Next Steps After Phase 2

Once Phase 2 is complete:
1. Validate all changes compile
2. Test in Unity Editor
3. Begin **Phase 3: Controller Input Migration**
4. Remove VRTK core infrastructure stubs

---

## 📝 Migration Log

### File 1: Globals.cs
- **Status:** Pending
- **Changes:** Replace VRTK_SDKManager event subscription

### File 2: FaceTarget.cs
- **Status:** Pending
- **Changes:** Replace VRTK_SDKManager events and VRTK_DeviceFinder

### File 3: StoryCoreSettings.cs
- **Status:** Pending
- **Changes:** Replace VRTK_SDKManager reference

### File 4: VRUtils.cs
- **Status:** Pending
- **Changes:** Replace VRTK_DeviceFinder calls

### File 5: FollowPlayerCamera.cs
- **Status:** Pending
- **Changes:** Replace VRTK_DeviceFinder.HeadsetTransform()

### File 6: PlaceInFov.cs
- **Status:** Pending
- **Changes:** Replace VRTK_DeviceFinder.HeadsetCamera()

### File 7: HeadsetFade.cs
- **Status:** Pending
- **Changes:** Replace with VRHeadsetFade wrapper

### File 8: StoryCoreSettingsEditor.cs
- **Status:** Pending
- **Changes:** Replace VRTK_SDKManager reference

### File 9: LevelManager.cs
- **Status:** Pending
- **Changes:** Check if exists, replace if needed

---

**Last Updated:** November 16, 2025
